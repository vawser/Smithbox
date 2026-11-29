using StudioCore.Editors.Common;
using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;

namespace StudioCore.Editors.HavokEditor;

/// <summary>
/// What the Variable Assignment tool finds: clips, animation selectors, or any object that can hold bindings
/// </summary>
public enum HavokAssignTarget { Clips, Selectors, AnyBindable }

public enum HavokAssignComparison { Equals, NotEquals, Less, Greater, Contains }

/// <summary>
/// What happens to a matched object whose member is already bound to another variable
/// </summary>
public enum HavokAssignWhenBound { Skip, Replace }

/// <summary>
/// One field condition of the find: the object's field, compared with the value
/// </summary>
public record HavokAssignCondition(string Field, HavokAssignComparison Comparison, string Value)
{
    public bool IsEmpty => string.IsNullOrWhiteSpace(Field);
}

/// <summary>
/// The inputs of a find
/// </summary>
public class HavokAssignFilter
{
    public HavokAssignTarget Target = HavokAssignTarget.Clips;
    public string Type = "";
    public string Name = "";
    public string Animation = "";
    public string StateMachine = "";
    public bool Exact;
    public List<HavokAssignCondition> Conditions = new();
}

/// <summary>
/// A behavior file the find looked in: its wrapper (loaded), its symbols, and where it is
/// </summary>
public record HavokAssignFile(FileDictionaryEntry Binder, string Path, HavokFileWrapper Wrapper, HavokBehaviorSymbols Symbols)
{
    public string Label => $"{Binder?.Filename}/{System.IO.Path.GetFileName(Path.Replace('\\', '/'))}";
}

/// <summary>
/// A matched object, live in its file
/// </summary>
public record HavokAssignMatch(HavokAssignFile File, object Object, string Label);

public enum HavokAssignStatus
{
    /// <summary>A new binding</summary>
    Bind,
    /// <summary>Bound to another variable, which is replaced</summary>
    Replace,
    /// <summary>Already bound to the variable: nothing to do</summary>
    Already,
    /// <summary>Bound to another variable (or a character property), left alone</summary>
    SkipBound,
    /// <summary>The object has no such member</summary>
    SkipNoMember,
    /// <summary>The file lacks the variable, and it isn't to be created</summary>
    SkipNoVariable,
    /// <summary>The variable's type doesn't suit the member</summary>
    SkipType
}

public record HavokAssignRow(HavokAssignMatch Match, HavokAssignStatus Status, string Detail)
{
    public bool Changes => Status is HavokAssignStatus.Bind or HavokAssignStatus.Replace;
}

/// <summary>
/// What one file gets: the variable (found, or to be created) and a row per match
/// </summary>
public class HavokAssignFilePlan
{
    public HavokAssignFile File;
    public int VariableIndex = -1;
    public string VariableType;
    public bool CreateVariable;
    public List<HavokAssignRow> Rows = new();

    public int ChangeCount => Rows.Count(r => r.Changes);
}

/// <summary>
/// The inputs of the assignment
/// </summary>
public record HavokAssignSettings(string VariableName, string VariableType, double InitialValue, bool CreateMissing,
    string MemberName, HavokAssignWhenBound WhenBound);

/// <summary>
/// Variable Assignment: finds behavior objects by type, name, animation, state machine and field conditions, then binds one
/// of their members (a clip's m_playbackSpeed, say) to a variable, creating the variable in each file that lacks it.
/// A script (HKS) can then set the variable by name to drive the member at runtime.
/// See Claude/Documentation/Behavior.md (Havok behavior tools).
/// </summary>
public static class HavokVariableAssignmentPlanner
{
    #region Find
    /// <summary>
    /// The objects of one file that match the filter, in the symbols' order, each once
    /// </summary>
    public static List<HavokAssignMatch> Find(HavokAssignFile file, HavokAssignFilter filter)
    {
        var symbols = file.Symbols;
        var results = new List<HavokAssignMatch>();

        IEnumerable<object> candidates = filter.Target switch
        {
            HavokAssignTarget.Clips => symbols.Clips,
            HavokAssignTarget.Selectors => symbols.Selectors,
            _ => symbols.Objects.Where(HavokBehaviorOperations.IsBindable)
        };

        var animationPatterns = ParsePatterns(filter.Animation);
        var seen = new HashSet<object>(ReferenceEqualityComparer.Instance);

        foreach (var obj in candidates)
        {
            if (obj == null || !seen.Add(obj))
                continue;

            if (!HavokBehaviorOperations.IsBindable(obj))
                continue;

            if (filter.Target is HavokAssignTarget.AnyBindable && filter.Type.Length > 0 &&
                !obj.GetType().Name.Contains(filter.Type, StringComparison.OrdinalIgnoreCase))
                continue;

            if (filter.Name.Length > 0 && !MatchText(HavokBehaviorSymbols.GetValue(obj, "m_name") as string, filter.Name, filter.Exact))
                continue;

            if (animationPatterns.Count > 0 && !GetAnimationNames(symbols, obj).Any(a => animationPatterns.Any(p => p.IsMatch(a))))
                continue;

            if (filter.StateMachine.Length > 0)
            {
                var machine = symbols.FindOwningStateMachine(obj);

                if (machine == null || !MatchText(HavokBehaviorSymbols.GetValue(machine, "m_name") as string, filter.StateMachine, filter.Exact))
                    continue;
            }

            if (!filter.Conditions.All(c => c.IsEmpty || MatchCondition(obj, c)))
                continue;

            results.Add(new HavokAssignMatch(file, obj, Describe(symbols, obj)));
        }

        return results;
    }

    private static bool MatchText(string value, string text, bool exact)
    {
        if (value == null)
            return false;

        return exact
            ? string.Equals(value, text, StringComparison.OrdinalIgnoreCase)
            : value.Contains(text, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Animation patterns, separated by commas or spaces. A pattern with * or ? matches the whole name; one without
    /// matches any name that contains it.
    /// </summary>
    public static List<Regex> ParsePatterns(string text)
    {
        var patterns = new List<Regex>();

        foreach (var part in (text ?? "").Split(new[] { ',', ' ', ';' }, StringSplitOptions.RemoveEmptyEntries))
        {
            var escaped = Regex.Escape(part).Replace(@"\*", ".*").Replace(@"\?", ".");
            var wildcard = part.Contains('*') || part.Contains('?');

            patterns.Add(new Regex(wildcard ? $"^{escaped}$" : escaped, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant));
        }

        return patterns;
    }

    /// <summary>
    /// The animations an object plays: a clip's own, or the clips of a selector
    /// </summary>
    private static IEnumerable<string> GetAnimationNames(HavokBehaviorSymbols symbols, object obj)
    {
        if (obj.GetType().Name == "hkbClipGenerator")
        {
            if (HavokBehaviorSymbols.GetValue(obj, "m_animationName") is string name)
                yield return name;

            yield break;
        }

        if (HavokBehaviorSymbols.GetValue(obj, "m_generators") is IList generators)
        {
            foreach (var generator in generators)
            {
                if (generator?.GetType().Name == "hkbClipGenerator" &&
                    HavokBehaviorSymbols.GetValue(generator, "m_animationName") is string name)
                    yield return name;
            }
        }
    }

    private static bool MatchCondition(object obj, HavokAssignCondition condition)
    {
        var fieldName = condition.Field.Trim();

        var field = HavokBehaviorSymbols.GetField(obj.GetType(), fieldName)
            ?? HavokBehaviorSymbols.GetField(obj.GetType(), $"m_{fieldName}");

        if (field == null)
            return false;

        var value = field.GetValue(obj);
        var text = condition.Value.Trim();

        if (condition.Comparison is HavokAssignComparison.Contains)
            return Convert.ToString(value, CultureInfo.InvariantCulture)?.Contains(text, StringComparison.OrdinalIgnoreCase) == true;

        if (TryNumber(value, out var number) && double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var wanted))
        {
            return condition.Comparison switch
            {
                HavokAssignComparison.Equals => number == wanted,
                HavokAssignComparison.NotEquals => number != wanted,
                HavokAssignComparison.Less => number < wanted,
                HavokAssignComparison.Greater => number > wanted,
                _ => false
            };
        }

        var valueText = Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";

        return condition.Comparison switch
        {
            HavokAssignComparison.Equals => string.Equals(valueText, text, StringComparison.OrdinalIgnoreCase),
            HavokAssignComparison.NotEquals => !string.Equals(valueText, text, StringComparison.OrdinalIgnoreCase),
            _ => false
        };
    }

    private static bool TryNumber(object value, out double number)
    {
        number = 0;

        switch (value)
        {
            case null:
            case string:
                return false;
            case bool b:
                number = b ? 1 : 0;
                return true;
            case Enum e:
                number = Convert.ToInt64(e, CultureInfo.InvariantCulture);
                return true;
            case IConvertible c when value.GetType().IsPrimitive:
                number = c.ToDouble(CultureInfo.InvariantCulture);
                return true;
            default:
                return false;
        }
    }

    /// <summary>
    /// A match's line: what it is, its animation, and its state machine
    /// </summary>
    private static string Describe(HavokBehaviorSymbols symbols, object obj)
    {
        var name = HavokBehaviorSymbols.GetValue(obj, "m_name") as string ?? "";
        var typeName = obj.GetType().Name;

        var what = typeName switch
        {
            "hkbClipGenerator" => $"{name}  ({HavokBehaviorSymbols.GetValue(obj, "m_animationName") as string ?? ""})",
            "CustomManualSelectorGenerator" => $"{name}  [anim {HavokBehaviorSymbols.GetValue(obj, "m_animId") ?? "-"}]",
            _ => $"{typeName}  {name}"
        };

        var machine = symbols.FindOwningStateMachine(obj);

        return machine == null ? what : $"{what}  in {HavokBehaviorSymbols.GetValue(machine, "m_name") as string ?? ""}";
    }
    #endregion

    #region Members
    /// <summary>
    /// The members the matches could have bound, by name, with how many matches have each, in the first match's order
    /// </summary>
    public static List<(string Name, Type FieldType, int Count)> GetMembers(IEnumerable<HavokAssignMatch> matches)
    {
        var counts = new Dictionary<string, (Type FieldType, int Count, int Order)>();
        var perType = new Dictionary<Type, List<FieldInfo>>();

        foreach (var match in matches)
        {
            var type = match.Object.GetType();

            if (!perType.TryGetValue(type, out var members))
                perType[type] = members = HavokBehaviorOperations.GetBindableMembers(match.Object);

            foreach (var member in members)
            {
                counts[member.Name] = counts.TryGetValue(member.Name, out var c)
                    ? (c.FieldType, c.Count + 1, c.Order)
                    : (member.FieldType, 1, counts.Count);
            }
        }

        return counts.OrderBy(e => e.Value.Order).Select(e => (e.Key, e.Value.FieldType, e.Value.Count)).ToList();
    }

    /// <summary>
    /// A sensible variable type for a member's field type
    /// </summary>
    public static string SuggestVariableType(Type fieldType)
    {
        if (fieldType == typeof(float) || fieldType == typeof(double))
            return "VARIABLE_TYPE_REAL";

        if (fieldType == typeof(bool))
            return "VARIABLE_TYPE_BOOL";

        if (fieldType == typeof(System.Numerics.Quaternion))
            return "VARIABLE_TYPE_QUATERNION";

        if (fieldType == typeof(System.Numerics.Vector4) || fieldType == typeof(System.Numerics.Vector3))
            return "VARIABLE_TYPE_VECTOR4";

        return "VARIABLE_TYPE_INT32";
    }
    #endregion

    #region Plan
    /// <summary>
    /// Works out what each file and match gets
    /// </summary>
    public static List<HavokAssignFilePlan> Plan(IEnumerable<HavokAssignMatch> matches, HavokAssignSettings settings)
    {
        var plans = new List<HavokAssignFilePlan>();
        var name = settings.VariableName.Trim();

        foreach (var group in matches.GroupBy(m => m.File))
        {
            var file = group.Key;
            var symbols = file.Symbols;
            var plan = new HavokAssignFilePlan { File = file };

            plan.VariableIndex = HavokBehaviorSymbols.IndexOfName(symbols.VariableNames, name, 0);

            if (plan.VariableIndex >= 0)
            {
                plan.VariableType = HavokBehaviorOperations.GetVariableTypeName(symbols, plan.VariableIndex);
            }
            else if (settings.CreateMissing)
            {
                plan.CreateVariable = true;
                plan.VariableType = settings.VariableType;
            }

            foreach (var match in group)
                plan.Rows.Add(PlanRow(plan, match, settings));

            plans.Add(plan);
        }

        return plans;
    }

    private static HavokAssignRow PlanRow(HavokAssignFilePlan plan, HavokAssignMatch match, HavokAssignSettings settings)
    {
        var symbols = plan.File.Symbols;
        var member = HavokBehaviorOperations.GetBindableMembers(match.Object).FirstOrDefault(f => f.Name == settings.MemberName);

        if (member == null)
            return new(match, HavokAssignStatus.SkipNoMember, settings.MemberName);

        if (plan.VariableType == null)
            return new(match, HavokAssignStatus.SkipNoVariable, settings.VariableName);

        if (!HavokBehaviorOperations.IsSuitableVariableType(member.FieldType, plan.VariableType))
            return new(match, HavokAssignStatus.SkipType, $"{member.FieldType.Name} / {plan.VariableType}");

        var path = HavokBehaviorOperations.MemberPathOf(member);

        var existing = HavokBehaviorOperations.GetOwnBindings(match.Object).FirstOrDefault(b =>
            string.Equals(HavokBehaviorSymbols.GetMemberPath(b), path, StringComparison.OrdinalIgnoreCase));

        if (existing == null)
            return new(match, HavokAssignStatus.Bind, "");

        var characterProperty = HavokBehaviorSymbols.IsCharacterPropertyBinding(existing);
        var index = HavokBehaviorSymbols.GetBindingIndex(existing);

        if (!characterProperty && !plan.CreateVariable && index == plan.VariableIndex)
            return new(match, HavokAssignStatus.Already, "");

        var current = characterProperty
            ? HavokBehaviorSymbols.GetName(symbols.CharacterPropertyNames, index) ?? $"#{index}"
            : HavokBehaviorSymbols.GetName(symbols.VariableNames, index) ?? $"#{index}";

        return settings.WhenBound is HavokAssignWhenBound.Replace
            ? new(match, HavokAssignStatus.Replace, current)
            : new(match, HavokAssignStatus.SkipBound, current);
    }
    #endregion

    #region Apply
    /// <summary>
    /// One undo step per file: the variable (if new), then each binding. Null if the file gets nothing.
    /// </summary>
    public static EditorAction BuildFileAction(ProjectEntry project, HavokAssignFilePlan plan, HavokAssignSettings settings, out List<string> errors)
    {
        errors = new List<string>();

        var rows = plan.Rows.Where(r => r.Changes).ToList();

        if (rows.Count == 0)
            return null;

        var context = new HavokBehaviorContext(plan.File.Wrapper, plan.File.Symbols, project);
        var variableIndex = plan.VariableIndex;
        var builders = new List<Func<(EditorAction, string)>>();

        if (plan.CreateVariable)
        {
            builders.Add(() =>
            {
                var action = HavokBehaviorOperations.AddVariable(context, settings.VariableName.Trim(), plan.VariableType,
                    settings.InitialValue, out var index, out var error);

                variableIndex = index;

                return (action, error);
            });
        }

        foreach (var row in rows)
        {
            builders.Add(() =>
            {
                var member = HavokBehaviorOperations.GetBindableMembers(row.Match.Object).FirstOrDefault(f => f.Name == settings.MemberName);

                if (member == null)
                    return (null, LOC.Get("HAVOK_VarAssign_Error_No_Member", row.Match.Label, settings.MemberName));

                if (variableIndex < 0)
                    return (null, LOC.Get("HAVOK_VarAssign_Error_No_Variable", row.Match.Label));

                var action = HavokBehaviorOperations.BindVariable(context, row.Match.Object, member, variableIndex, out var error);

                return (action, error == null ? null : $"{row.Match.Label}: {error}");
            });
        }

        var result = HavokBehaviorOperations.Sequence(context, builders, out errors);

        // A new variable with no binding made would be left over: drop the edit for the file
        if (plan.CreateVariable && errors.Count >= rows.Count)
            return null;

        return result;
    }
    #endregion
}
