using StudioCore.Editors.Common;
using StudioCore.Editors.MapEditor;
using System.Reflection;

namespace StudioCore.Editors.HavokEditor;

/// <summary>
/// The kinds of behavior object the mass edit's find narrows down to
/// </summary>
public enum HavokMassEditCategory { All, Clips, Selectors, StateMachines, States, Generators, Modifiers }

/// <summary>
/// The inputs of a mass edit find: category, type, name, animation, state machine, then any number of field
/// conditions, all of which must match
/// </summary>
public class HavokMassEditFilter
{
    public HavokMassEditCategory Category = HavokMassEditCategory.All;
    public string Type = "";
    public string Name = "";
    public string Animation = "";
    public string StateMachine = "";
    public bool Exact;
    public List<HavokAssignCondition> Conditions = new();
}

/// <summary>
/// A field of a matched object, as it was when the plan was made
/// </summary>
public record HavokMassEditField(FieldInfo Field, object Value);

/// <summary>
/// A field the matches have, as the steps list it: its name, its kind, and how many of the matches have it
/// </summary>
public record HavokMassEditFieldInfo(string Path, Type ValueType, MsbMassEditFieldKind Kind, int Count);

/// <summary>
/// A field of a matched object, and what an edit will make of it. Bound is set when a variable or character property
/// drives the field, so the game overrides the stored value.
/// </summary>
public record HavokPlannedChange(HavokAssignMatch Match, FieldInfo Field, object OldValue, object NewValue,
    string OldText, string NewText, bool Bound);

/// <summary>
/// A matched object an edit leaves alone, and why
/// </summary>
public record HavokPlannedSkip(HavokAssignMatch Match, string Reason);

/// <summary>
/// What an edit will do: each change to a field, the objects it leaves alone, and how many it changes
/// </summary>
public class HavokMassEditPlan
{
    public readonly List<HavokPlannedChange> Changes = new();
    public readonly List<HavokPlannedSkip> Skips = new();

    /// <summary>
    /// The objects with at least one change
    /// </summary>
    public readonly HashSet<HavokAssignMatch> Objects = new();

    /// <summary>
    /// The objects every step applied to that still came out as they were
    /// </summary>
    public int Unchanged;

    public int FileCount => Objects.Select(e => e.File).Distinct().Count();

    public int BoundCount => Changes.Count(e => e.Bound);
}

/// <summary>
/// Mass Edit (Behavior Editor): finds behavior objects, works out what a list of field steps does to each of them
/// without changing anything (so the preview and the apply are the same), and builds the undo step that applies it.
/// The steps are the Map Editor mass edit's (<see cref="MsbMassEditStep"/>). Only an object's own value fields are
/// edited: numbers, bools, enums, text and vectors; references to other objects are left to the structure tools.
/// See Claude/Documentation/Behavior.md (Havok behavior tools).
/// </summary>
public static class HavokMassEditPlanner
{
    // Fields the editor keeps out of reach: m_userData is the runtime's own pointer-sized slot
    private static readonly HashSet<string> HiddenFields = new() { "m_userData" };

    #region Find
    /// <summary>
    /// The objects of one file that match the filter, in the symbols' order, each once
    /// </summary>
    public static List<HavokAssignMatch> Find(HavokAssignFile file, HavokMassEditFilter filter)
    {
        var symbols = file.Symbols;
        var results = new List<HavokAssignMatch>();

        IEnumerable<object> candidates = filter.Category switch
        {
            HavokMassEditCategory.Clips => symbols.Clips,
            HavokMassEditCategory.Selectors => symbols.Selectors,
            HavokMassEditCategory.Modifiers => symbols.Modifiers,
            HavokMassEditCategory.StateMachines => symbols.Objects.Where(o => o.GetType().Name == "hkbStateMachine"),
            HavokMassEditCategory.States => symbols.Objects.Where(o => o.GetType().Name == "hkbStateMachineStateInfo"),
            HavokMassEditCategory.Generators => symbols.Objects.Where(IsGenerator),
            _ => symbols.Objects
        };

        var animationPatterns = HavokVariableAssignmentPlanner.ParsePatterns(filter.Animation);
        var seen = new HashSet<object>(ReferenceEqualityComparer.Instance);

        foreach (var obj in candidates)
        {
            if (obj == null || !seen.Add(obj))
                continue;

            if (filter.Type.Length > 0 && !HavokVariableAssignmentPlanner.MatchText(obj.GetType().Name, filter.Type, filter.Exact))
                continue;

            if (filter.Name.Length > 0 &&
                !HavokVariableAssignmentPlanner.MatchText(HavokBehaviorSymbols.GetValue(obj, "m_name") as string, filter.Name, filter.Exact))
                continue;

            if (animationPatterns.Count > 0 &&
                !HavokVariableAssignmentPlanner.GetAnimationNames(symbols, obj).Any(a => animationPatterns.Any(p => p.IsMatch(a))))
                continue;

            if (filter.StateMachine.Length > 0)
            {
                var machine = symbols.FindOwningStateMachine(obj);

                if (machine == null || !HavokVariableAssignmentPlanner.MatchText(
                        HavokBehaviorSymbols.GetValue(machine, "m_name") as string, filter.StateMachine, filter.Exact))
                    continue;
            }

            if (!filter.Conditions.All(c => c.IsEmpty || HavokVariableAssignmentPlanner.MatchCondition(obj, c)))
                continue;

            results.Add(new HavokAssignMatch(file, obj, HavokVariableAssignmentPlanner.Describe(symbols, obj)));
        }

        return results;
    }

    private static readonly System.Collections.Concurrent.ConcurrentDictionary<Type, bool> GeneratorTypes = new();

    /// <summary>Whether the object is a generator (derives from hkbGenerator)</summary>
    private static bool IsGenerator(object obj)
    {
        return GeneratorTypes.GetOrAdd(obj.GetType(), type =>
        {
            for (var t = type; t != null; t = t.BaseType)
            {
                if (t.Name == "hkbGenerator")
                    return true;
            }

            return false;
        });
    }
    #endregion

    #region Fields
    /// <summary>
    /// The value fields of an object, in declaration order: anything that isn't a reference to another object.
    /// The field provider is the editor's, so a field the file's Havok version doesn't write is left out.
    /// </summary>
    public static List<HavokMassEditField> GetFields(object obj, Func<Type, FieldInfo[]> fieldProvider)
    {
        var fields = new List<HavokMassEditField>();

        foreach (var field in fieldProvider(obj.GetType()))
        {
            if (field.IsInitOnly || field.IsLiteral || HiddenFields.Contains(field.Name))
                continue;

            if (!field.FieldType.IsValueType && field.FieldType != typeof(string))
                continue;

            fields.Add(new HavokMassEditField(field, field.GetValue(obj)));
        }

        return fields;
    }

    /// <summary>
    /// The fields of the matches, in the order they are first met, with how many of the matches have each
    /// </summary>
    public static List<HavokMassEditFieldInfo> GetFieldInfos(List<HavokAssignMatch> matches, Func<Type, FieldInfo[]> fieldProvider)
    {
        var order = new List<string>();
        var infos = new Dictionary<string, (Type ValueType, int Count)>();
        var perType = new Dictionary<Type, List<HavokMassEditField>>();

        foreach (var match in matches)
        {
            var type = match.Object.GetType();

            // The fields of a type are the same for every object of it; only their names and types are needed here
            if (!perType.TryGetValue(type, out var fields))
                perType[type] = fields = GetFields(match.Object, fieldProvider);

            foreach (var field in fields)
            {
                var name = field.Field.Name;

                if (infos.TryGetValue(name, out var info))
                {
                    infos[name] = (info.ValueType, info.Count + 1);
                }
                else
                {
                    infos[name] = (field.Field.FieldType, 1);
                    order.Add(name);
                }
            }
        }

        return order.Select(name =>
        {
            var (valueType, count) = infos[name];

            return new HavokMassEditFieldInfo(name, valueType, MsbMassEditStep.GetKind(valueType), count);
        }).ToList();
    }

    /// <summary>
    /// The member paths of the object's bindings, in the form its fields are named (m_ dropped)
    /// </summary>
    private static HashSet<string> GetBoundPaths(object obj)
    {
        var paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        if (!HavokBehaviorOperations.IsBindable(obj))
            return paths;

        foreach (var binding in HavokBehaviorOperations.GetOwnBindings(obj))
            paths.Add(HavokBehaviorSymbols.GetMemberPath(binding));

        return paths;
    }
    #endregion

    #region Plan
    /// <summary>
    /// Applies the steps in order to the fields of each match. An object is changed by every step or, if any can't
    /// apply to it, by none, and is then listed under the reason.
    /// </summary>
    public static HavokMassEditPlan Plan(List<HavokAssignMatch> matches, List<MsbMassEditStep> steps, Func<Type, FieldInfo[]> fieldProvider)
    {
        var plan = new HavokMassEditPlan();

        steps = steps.Where(e => !string.IsNullOrWhiteSpace(e.Field)).ToList();

        if (steps.Count == 0)
            return plan;

        // Drawn once per plan, so the preview shows the values that are applied
        var random = new Random();

        foreach (var match in matches)
        {
            var fields = GetFields(match.Object, fieldProvider).ToDictionary(e => e.Field.Name);
            var values = new Dictionary<string, object>();
            string skip = null;

            foreach (var step in steps)
            {
                if (!fields.TryGetValue(step.Field, out var field))
                {
                    skip = LOC.Get("HAVOK_MassEdit_Skip_No_Field", step.Field);
                    break;
                }

                var current = values.TryGetValue(step.Field, out var value) ? value : field.Value;

                if (!step.TryApply(field.Field.FieldType, current, random, out var result, out var reason))
                {
                    skip = reason;
                    break;
                }

                values[step.Field] = result;
            }

            if (skip != null)
            {
                plan.Skips.Add(new HavokPlannedSkip(match, skip));
                continue;
            }

            HashSet<string> bound = null;
            var changed = false;

            foreach (var (name, value) in values)
            {
                var field = fields[name];

                if (Equals(field.Value, value))
                    continue;

                bound ??= GetBoundPaths(match.Object);

                plan.Changes.Add(new HavokPlannedChange(match, field.Field, field.Value, value,
                    MsbMassEditPlanner.FormatValue(field.Value), MsbMassEditPlanner.FormatValue(value),
                    bound.Contains(HavokBehaviorOperations.MemberPathOf(field.Field))));

                changed = true;
            }

            if (changed)
                plan.Objects.Add(match);
            else
                plan.Unchanged++;
        }

        return plan;
    }
    #endregion

    #region Apply
    /// <summary>
    /// What an apply did
    /// </summary>
    public class ApplyResult
    {
        /// <summary>The objects changed</summary>
        public int Applied;

        /// <summary>The objects left alone, as a field had changed since the plan was made</summary>
        public int Stale;

        /// <summary>The files changed</summary>
        public int Files;
    }

    /// <summary>
    /// One undo step for the whole edit: an action per file that sets each changed field, together. Every object is
    /// checked against the values the plan was made from first; one that has changed since is left alone and counted
    /// as stale, so an edit never builds on values it didn't show. Null when nothing is left to change.
    /// </summary>
    public static EditorAction BuildAction(HavokMassEditPlan plan, HavokFileWrapper shown, out ApplyResult result)
    {
        result = new ApplyResult();

        var actions = new List<(HavokFileWrapper Wrapper, EditorAction Action)>();

        foreach (var fileGroup in plan.Changes.GroupBy(e => e.Match.File))
        {
            var wrapper = fileGroup.Key.Wrapper;
            var changes = new List<HavokPlannedChange>();

            foreach (var objectGroup in fileGroup.GroupBy(e => e.Match))
            {
                var obj = objectGroup.Key.Object;

                if (!fileGroup.Key.Symbols.Contains(obj) ||
                    objectGroup.Any(c => !Equals(c.Field.GetValue(obj), c.OldValue)))
                {
                    result.Stale++;
                    continue;
                }

                changes.AddRange(objectGroup);
                result.Applied++;
            }

            if (changes.Count == 0)
                continue;

            actions.Add((wrapper, new HavokDelegateAction(wrapper,
                () =>
                {
                    foreach (var change in changes)
                        change.Field.SetValue(change.Match.Object, change.NewValue);
                },
                () =>
                {
                    for (var i = changes.Count - 1; i >= 0; i--)
                        changes[i].Field.SetValue(changes[i].Match.Object, changes[i].OldValue);
                })));
        }

        result.Files = actions.Count;

        if (actions.Count == 0)
            return null;

        if (actions.Count == 1)
            return actions[0].Action;

        // Undo jumps back to the shown file if it's one of them, else to the first
        var owner = actions.Any(a => ReferenceEquals(a.Wrapper, shown)) ? shown : actions[0].Wrapper;

        return new HavokCompoundAction(owner, actions.Select(a => a.Action).ToList());
    }
    #endregion
}
