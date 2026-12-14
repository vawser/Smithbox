namespace StudioCore.Editors.LuaEditor;

/// <summary>One place a script uses an ID: the call (method or function name) and its line</summary>
public readonly record struct LuaReferenceUse(string Call, int Line);

/// <summary>An ID the script uses, with every place it does, in source order</summary>
public sealed class LuaReference
{
    public long Id;
    public List<LuaReferenceUse> Uses { get; } = new();
}

/// <summary>
/// The SpEffects and animations a script uses, read from the whole syntax tree (every function, Goal.X = function …
/// included), for the Act Outline's quick links. An argument is read as a number when it is a literal, or a local
/// set once to a literal (in the same function, else in the main chunk).
/// <list type="bullet">
/// <item>SpEffects: HasSpecialEffectId(target, id), Add/DeleteObserveSpecialEffectAttribute(target, id),
/// GetSpecialEffectActivateInterruptId(id).</item>
/// <item>Animations: AddSubGoal / AddTopGoal / AddSubGoal_Front(GOAL_…, life, anim, …) and SetCoolTime(ai, goal, anim, …),
/// when the number looks like an animation ID (as <see cref="LuaAct.AnimationCandidates"/>): candidates, as some
/// goals take other numbers in that place.</item>
/// </list>
/// </summary>
public sealed class LuaReferences
{
    public List<LuaReference> SpEffects { get; } = new();
    public List<LuaReference> Animations { get; } = new();

    // Method name → the argument holding the SpEffect ID
    private static readonly Dictionary<string, int> SpEffectMethods = new()
    {
        ["HasSpecialEffectId"] = 1,
        ["AddObserveSpecialEffectAttribute"] = 1,
        ["DeleteObserveSpecialEffectAttribute"] = 1,
        ["GetSpecialEffectActivateInterruptId"] = 0,
    };

    // Method name → the argument holding the animation ID
    private static readonly Dictionary<string, int> AnimationMethods = new()
    {
        ["AddSubGoal"] = 2,
        ["AddTopGoal"] = 2,
        ["AddSubGoal_Front"] = 2,
    };

    // Global function name → the argument holding the animation ID
    private static readonly Dictionary<string, int> AnimationFunctions = new()
    {
        ["SetCoolTime"] = 2,
    };

    /// <summary>The references in a valid parse; empty for an invalid one</summary>
    public static LuaReferences Read(LuaParseResult parse)
    {
        var result = new LuaReferences();
        if (parse?.Tree == null)
            return result;

        var t = parse.Tokens;
        var spEffects = new Dictionary<long, LuaReference>();
        var animations = new Dictionary<long, LuaReference>();

        void Add(Dictionary<long, LuaReference> into, List<LuaReference> list, long id, string call, int line)
        {
            if (!into.TryGetValue(id, out var r))
            {
                r = new LuaReference { Id = id };
                into[id] = r;
                list.Add(r);
            }
            r.Uses.Add(new LuaReferenceUse(call, line));
        }

        // Each function body is read on its own, so its locals are its own; the main chunk's constants are the fallback
        var chunkConstants = Constants(parse.Tree);
        var pending = new Queue<LuaBlock>();
        pending.Enqueue(parse.Tree);
        while (pending.Count > 0)
        {
            var body = pending.Dequeue();
            var statements = Statements(body, pending).ToList();
            var constants = body == parse.Tree ? chunkConstants : Constants(statements);

            double? Number(LuaExpr e)
            {
                if (e.AsNumber() is { } v)
                    return v;
                if (e is LuaNameExpr n)
                {
                    if (constants.TryGetValue(n.Name, out var c))
                        return c;
                    if (body != parse.Tree && !constants.ContainsKey(n.Name) && chunkConstants.TryGetValue(n.Name, out var g))
                        return g;
                }
                return null;
            }

            foreach (var s in statements)
            {
                foreach (var c in s.Calls())
                {
                    // Functions passed as arguments (callbacks) are read as bodies of their own
                    foreach (var a in c.Arguments)
                        if (a is LuaFunctionExpr fn)
                            pending.Enqueue(fn.Body);

                    var line = t[c.First].Line;
                    if (c.Method != null)
                    {
                        if (SpEffectMethods.TryGetValue(c.Method, out var si) && c.Arguments.Count > si &&
                            Number(c.Arguments[si]) is { } se && IsId(se) && se > 0)
                            Add(spEffects, result.SpEffects, (long)se, c.Method, line);
                        else if (AnimationMethods.TryGetValue(c.Method, out var ai) && c.Arguments.Count > ai &&
                                 Number(c.Arguments[ai]) is { } anim && IsAnimationId(anim))
                            Add(animations, result.Animations, (long)anim, GoalOf(c) ?? c.Method, line);
                    }
                    else if (c.Callee is LuaNameExpr { Name: var name } && AnimationFunctions.TryGetValue(name, out var fi) &&
                             c.Arguments.Count > fi && Number(c.Arguments[fi]) is { } anim && IsAnimationId(anim))
                        Add(animations, result.Animations, (long)anim, name, line);
                }
            }
        }

        // Each use in line order (bodies are read breadth first)
        foreach (var r in result.SpEffects.Concat(result.Animations))
            r.Uses.Sort((a, b) => a.Line.CompareTo(b.Line));
        result.SpEffects.Sort((a, b) => a.Id.CompareTo(b.Id));
        result.Animations.Sort((a, b) => a.Id.CompareTo(b.Id));
        return result;
    }

    /// <summary>The goal a sub-goal call adds (GOAL_COMMON_Attack), shown as where the animation is used</summary>
    private static string GoalOf(LuaCallExpr c) => c.Arguments.Count > 0 && c.Arguments[0] is LuaNameExpr g ? g.Name : null;

    private static bool IsId(double v) => v == Math.Floor(v) && v < int.MaxValue;

    private static bool IsAnimationId(double v) => v == Math.Floor(v) && v >= LuaAct.MinAnimationId && v < 1_000_000;

    /// <summary>
    /// A body's statements, depth first, without going into the functions it defines: those (function X … end, and
    /// function values assigned or declared local) are queued as bodies of their own
    /// </summary>
    private static IEnumerable<LuaStat> Statements(LuaBlock block, Queue<LuaBlock> functions)
    {
        foreach (var s in block.Stats)
        {
            yield return s;

            IEnumerable<LuaExpr> values = s switch
            {
                LuaAssignStat a => a.Values,
                LuaLocalStat l => l.Values,
                _ => Array.Empty<LuaExpr>(),
            };
            foreach (var v in values)
                if (v is LuaFunctionExpr fn)
                    functions.Enqueue(fn.Body);

            if (s is LuaFunctionStat f)
            {
                functions.Enqueue(f.Function.Body);
                continue;
            }
            foreach (var child in LuaSyntaxExtensions.ChildBlocks(s))
                foreach (var inner in Statements(child, functions))
                    yield return inner;
        }
    }

    private static Dictionary<string, double?> Constants(LuaBlock chunk) =>
        Constants(chunk.Stats);

    /// <summary>
    /// Locals set once to a number and never assigned again (local anim = 3000): their value. A name declared twice
    /// maps to null, so it isn't read as either value.
    /// </summary>
    private static Dictionary<string, double?> Constants(IEnumerable<LuaStat> statements)
    {
        var list = statements.ToList();
        var assigned = list.OfType<LuaAssignStat>().SelectMany(a => a.Targets).OfType<LuaNameExpr>().Select(n => n.Name).ToHashSet();
        var constants = new Dictionary<string, double?>();
        foreach (var l in list.OfType<LuaLocalStat>())
        {
            for (var i = 0; i < l.Names.Count; i++)
            {
                var name = l.Names[i];
                double? value = !assigned.Contains(name) && i < l.Values.Count ? l.Values[i].AsNumber() : null;
                if (!constants.TryAdd(name, value))
                    constants[name] = null;
            }
        }
        return constants;
    }
}
