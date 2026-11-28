using MoonSharp.Interpreter;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace StudioCore.Editors.HavokEditor;

/// <summary>
/// Runs an action script's top level the way the game does when it loads the script (MoonSharp, Lua 5.2, with the
/// engine's functions stood in for), to check it still loads: no syntax error, no error while its top level runs (the
/// function definitions, tables and names), no function overwritten by something else (a name defined twice, as in
/// the community c0000.hks's SetTurnSpeed), and no env/act ID that's an undefined name (env(nil) in game).
///
/// What it can't check: the functions' bodies only run when the game calls them each frame, with the game's answers,
/// so a mistake inside one shows only in game. The scripts end with setmetatable(_G, …) so that any undefined name is
/// a function that does nothing (vanilla calls a few: NR LadderFunction, DS3 ExecEventw), so those aren't errors.
/// See Claude/Documentation/Behavior.md (Script check).
/// </summary>
public static class HavokScriptCheck
{
    public enum Severity { Error, Warning }

    public record Problem(Severity Severity, int Line, string Message);

    public class Result
    {
        public List<Problem> Problems { get; } = new();

        public bool Passed => Problems.All(p => p.Severity != Severity.Error);

        /// <summary>The top level ran to its end</summary>
        public bool Ran { get; set; }

        public int Functions { get; set; }
        public int Names { get; set; }
        public TimeSpan Time { get; set; }
    }

    // The engine functions the scripts call (every one called in vanilla ER, NR, DS3, SDT and DB_NT scripts, BehaviorSurvey
    // envact): they answer a neutral value, so a top level that calls one still runs
    private static readonly string[] EngineNumber = { "env", "hkbGetVariable" };

    // The Havok math types (NR c0000.hks builds tables of hkVector4 / hkQuaternion at its top level; the bone
    // functions return transforms): objects whose every method does nothing and returns another such object
    private const string EngineTypes = @"
        local function hkObject()
            return setmetatable({}, { __index = function () return function () return hkObject() end end })
        end
        local function hkType() return { new = function () return hkObject() end } end
        hkVector4 = hkType()
        hkQuaternion = hkType()
        hkQsTransform = hkType()
        hkbGetBoneLocalSpace = hkObject
        hkbGetBoneModelSpace = hkObject
        hkbGetOldBoneModelSpace = hkObject
        hkbGetWorldFromModel = hkObject";

    private static readonly string[] EngineNothing =
    {
        "act", "hkbFireEvent", "hkbSetVariable", "hkbSetBoneLocalSpace", "hkbSetBoneModelSpace",
    };

    private static readonly string[] EngineFalse = { "hkbIsNodeActive", "hkbIsBoneValid" };

    // A top level that loops: stopped after this many instructions (vanilla ER c0000.hks runs in well under 1M)
    private const int InstructionsPerStep = 100_000;
    private const int MaxSteps = 2_000;

    private static readonly Regex LineOf = new(@"\((\d+),\d+", RegexOptions.Compiled);
    private static readonly Regex EnvActName = new(@"(?<![\w\.:])(env|act)\(\s*([A-Za-z_]\w*)\s*[,)]", RegexOptions.Compiled);
    private static readonly Regex DecompilerName = new(@"^f\d+_local\d+$", RegexOptions.Compiled);

    public static Result Run(string text, string name, IReadOnlyList<(string Name, string Text)> companions = null)
    {
        var result = new Result();
        var watch = Stopwatch.StartNew();

        try
        {
            RunScript(text, name, companions ?? Array.Empty<(string, string)>(), result);
        }
        catch (Exception e)
        {
            result.Problems.Add(new(Severity.Error, -1, LOC.Get("HAVOK_Script_Check_Internal", e.Message)));
        }

        result.Time = watch.Elapsed;
        return result;
    }

    private static void RunScript(string text, string name, IReadOnlyList<(string Name, string Text)> companions, Result result)
    {
        var attempt = Attempt(text, name, companions, false);

        // The top level failed after reading names no script defines: the game provides some (DB_NT's HKB_ state
        // constants, used as table keys, are defined by no script), so run it again with those standing for numbers
        if (attempt.Error != null && !attempt.IsSyntax && attempt.Undefined.Count > 0)
        {
            var retry = Attempt(text, name, companions, true);

            if (retry.Error == null)
            {
                result.Problems.Add(new(Severity.Warning, -1, LOC.Get("HAVOK_Script_Check_Game_Names",
                    string.Join(", ", retry.Undefined.OrderBy(n => n, StringComparer.Ordinal).Take(12)) + (retry.Undefined.Count > 12 ? ", …" : ""))));
                attempt = retry;
            }
        }

        // A paired script that couldn't load leaves out the names it defines
        if (attempt.FailedCompanions.Count > 0)
            result.Problems.Add(new(Severity.Warning, -1, LOC.Get("HAVOK_Script_Check_Companion_Failed", string.Join(", ", attempt.FailedCompanions))));

        if (attempt.Error != null)
        {
            result.Problems.Add(attempt.Error);
            return;
        }

        Inspect(text, attempt.Globals, attempt.First, result);
    }

    private record AttemptResult(Table Globals, Dictionary<string, DataType> First, Problem Error, bool IsSyntax, HashSet<string> Undefined)
    {
        public List<string> FailedCompanions { get; init; } = new();
    }

    // Loads and runs the top level once. provide: answer every undefined name with a number (else nil, as in Lua)
    private static AttemptResult Attempt(string text, string name, IReadOnlyList<(string Name, string Text)> companions, bool provide)
    {
        var script = new Script(CoreModules.Preset_SoftSandbox);
        var g = script.Globals;
        var undefined = new HashSet<string>(StringComparer.Ordinal);

        // HavokScript is Lua 5.1-based: the 5.0/5.1 names the scripts use (math.mod, math.pow), and unpack/table.getn
        script.DoString(@"
            math.mod = math.mod or math.fmod
            math.pow = math.pow or function (a, b) return a ^ b end
            unpack = unpack or table.unpack
            table.getn = table.getn or function (t) return #t end
            collectgarbage = collectgarbage or function () return 0 end");
        script.DoString(EngineTypes);

        foreach (var f in EngineNumber)
            g[f] = (Func<DynValue>)(() => DynValue.NewNumber(0));
        foreach (var f in EngineNothing)
            g[f] = (Func<DynValue>)(() => DynValue.Nil);
        foreach (var f in EngineFalse)
            g[f] = (Func<DynValue>)(() => DynValue.False);
        g["hkbGetHandleEventName"] = (Func<DynValue>)(() => DynValue.NewString(""));

        // What each global first held (new keys only reach __newindex), to find one overwritten by another kind
        var first = new Dictionary<string, DataType>(StringComparer.Ordinal);
        var meta = new Table(script);
        meta["__newindex"] = (Action<Table, DynValue, DynValue>)((t, k, v) =>
        {
            if (k.Type == DataType.String)
                first.TryAdd(k.String, v.Type);
            t.Set(k, v);
        });

        // Names read before any script defines them (until the script's own catch-all metatable replaces this one)
        var placeholder = -1_000_000;
        meta["__index"] = (Func<Table, DynValue, DynValue>)((t, k) =>
        {
            if (k.Type != DataType.String)
                return DynValue.Nil;

            undefined.Add(k.String);

            if (!provide)
                return DynValue.Nil;

            // A distinct number per name, so table keys built from them stay apart
            var value = DynValue.NewNumber(placeholder--);
            t.Set(k, value);
            return value;
        });
        g.MetaTable = meta;

        // The character's other scripts first, as the game loads them together (DB_NT c9997_define.hks uses FALSE and
        // the CTRL_TYPE_ names c9997.hks defines). Their problems are their own: ignored here
        var failedCompanions = new List<string>();

        foreach (var (otherName, otherText) in companions)
        {
            try
            {
                var other = script.CreateCoroutine(script.LoadString(otherText, null, otherName)).Coroutine;
                other.AutoYieldCounter = InstructionsPerStep;
                other.Resume();

                for (var steps = 0; other.State != CoroutineState.Dead && steps < MaxSteps; steps++)
                    other.Resume();
            }
            catch (SyntaxErrorException)
            {
                // It can't load in game either; a runtime error may only be the load order here
                failedCompanions.Add(otherName);
            }
            catch (InterpreterException)
            {
            }

            // Each script ends by setting its catch-all metatable on _G: this check's own goes back on
            g.MetaTable = meta;
        }

        first.Clear();
        undefined.Clear();

        DynValue chunk;

        try
        {
            chunk = script.LoadString(text, null, name);
        }
        catch (SyntaxErrorException e)
        {
            return new(g, first, new(Severity.Error, LineFrom(e.DecoratedMessage), LOC.Get("HAVOK_Script_Check_Syntax", Clean(e))), true, undefined) { FailedCompanions = failedCompanions };
        }

        // The top level, as a coroutine so a loop that never ends can be stopped
        var co = script.CreateCoroutine(chunk).Coroutine;
        co.AutoYieldCounter = InstructionsPerStep;

        try
        {
            var steps = 0;
            co.Resume();

            while (co.State != CoroutineState.Dead)
            {
                if (++steps > MaxSteps)
                    return new(g, first, new(Severity.Error, -1, LOC.Get("HAVOK_Script_Check_Endless")), false, undefined) { FailedCompanions = failedCompanions };

                co.Resume();
            }
        }
        catch (InterpreterException e)
        {
            return new(g, first, new(Severity.Error, LineFrom(e.DecoratedMessage), LOC.Get("HAVOK_Script_Check_Runtime", Clean(e))), false, undefined) { FailedCompanions = failedCompanions };
        }

        return new(g, first, null, false, undefined) { FailedCompanions = failedCompanions };
    }

    // After the top level ran: functions overwritten, env/act names that aren't numbers
    private static void Inspect(string text, Table g, Dictionary<string, DataType> first, Result result)
    {
        result.Ran = true;

        var lines = text.Replace("\r\n", "\n").Split('\n');

        // A global that first held a function and now holds something else: calling it in game fails
        foreach (var (key, type) in first)
        {
            if (DecompilerName.IsMatch(key))
                continue;

            var now = RawGlobal(g, key);

            if (type == DataType.Function && now.Type != DataType.Function && now.Type != DataType.ClrFunction)
            {
                result.Problems.Add(new(Severity.Error, LastAssignment(lines, key),
                    LOC.Get("HAVOK_Script_Check_Overwritten", key, now.Type.ToErrorTypeString())));
            }
        }

        result.Functions = first.Count(p => !DecompilerName.IsMatch(p.Key) && RawGlobal(g, p.Key).Type == DataType.Function);

        // env/act given a name: a global holding no number means env(nil) in game (a local or argument can't be seen here)
        var locals = LocalNames(text);
        var reported = new HashSet<string>(StringComparer.Ordinal);
        var named = new HashSet<string>(StringComparer.Ordinal);

        for (var i = 0; i < lines.Length; i++)
        {
            foreach (Match m in EnvActName.Matches(lines[i]))
            {
                var id = m.Groups[2].Value;

                if (locals.Contains(id))
                    continue;

                var value = RawGlobal(g, id);

                if (value.Type == DataType.Number)
                {
                    named.Add(id);
                    continue;
                }

                if (reported.Add(id))
                {
                    result.Problems.Add(new(Severity.Error, i + 1, value.IsNil()
                        ? LOC.Get("HAVOK_Script_Check_Undefined_ID", m.Groups[1].Value, id)
                        : LOC.Get("HAVOK_Script_Check_Not_Number_ID", m.Groups[1].Value, id, value.Type.ToErrorTypeString())));
                }
            }
        }

        result.Names = named.Count;
    }

    // A global without the script's own catch-all metatable (it answers every missing name with a function)
    private static DynValue RawGlobal(Table g, string key) => g.RawGet(key) ?? DynValue.Nil;

    // Every name declared local or as a function argument anywhere (env(hand) passes an argument)
    private static HashSet<string> LocalNames(string text)
    {
        var names = new HashSet<string>(StringComparer.Ordinal);

        foreach (Match m in Regex.Matches(text, @"\blocal\s+(?:function\s+)?([A-Za-z_][\w\s,]*)"))
            foreach (var n in m.Groups[1].Value.Split(','))
                names.Add(n.Trim().Split(' ')[0]);

        foreach (Match m in Regex.Matches(text, @"\bfunction\b[^(\n]*\(([^)]*)\)"))
            foreach (var n in m.Groups[1].Value.Split(','))
                names.Add(n.Trim());

        foreach (Match m in Regex.Matches(text, @"\bfor\s+([A-Za-z_][\w\s,]*?)\s*(?:=|\bin\b)"))
            foreach (var n in m.Groups[1].Value.Split(','))
                names.Add(n.Trim());

        return names;
    }

    // The last line (1-based) assigning the name at the start of a line, or -1
    private static int LastAssignment(string[] lines, string name)
    {
        var assign = new Regex($@"^\s*{Regex.Escape(name)}\s*=[^=]");

        for (var i = lines.Length - 1; i >= 0; i--)
            if (assign.IsMatch(lines[i]))
                return i + 1;

        return -1;
    }

    private static int LineFrom(string message)
    {
        var m = message == null ? Match.Empty : LineOf.Match(message);
        return m.Success ? int.Parse(m.Groups[1].Value) : -1;
    }

    // The message without MoonSharp's "chunk:(line,col-col): " prefix (the line is shown apart)
    private static string Clean(InterpreterException e)
    {
        var message = e.DecoratedMessage ?? e.Message;
        var at = message.IndexOf("): ", StringComparison.Ordinal);
        return at >= 0 ? message[(at + 3)..] : message;
    }
}
