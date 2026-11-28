using SoulsFormats;
using System;
using System.Collections.Generic;
using System.Linq;

namespace StudioCore.Editors.EmevdEditor;

/// <summary>
/// Their calls to events taken as a new ID, pointed at the new ID (Claude/Documentation/EMEVD Merge Plan.md §5). Only
/// what goes in from their side is rewritten: lines of mine keep calling mine's event under the old ID.
/// </summary>
public class EmevdMergeRetarget
{
    public EmevdCatalog Catalog { get; init; }

    /// <summary>Old ID → new ID, for calls made from the file this is for</summary>
    public IReadOnlyDictionary<long, long> Map { get; init; }

    /// <summary>Every fixed call in the event (a copy of theirs) whose target is renumbered</summary>
    public void Apply(EMEVD.Event ev)
    {
        if (Map.Count == 0)
            return;

        var script = EmevdScript.Build(Catalog, ev);
        foreach (var line in script.Lines)
            ApplyLine(line.Instr, line);
    }

    /// <summary>One line: <paramref name="instr"/> is the copy that goes in, <paramref name="line"/> its decoded source</summary>
    public void ApplyLine(EMEVD.Instruction instr, EmevdLine line)
    {
        if (line.Kind != EmevdBlockKind.Call || line.CallTargetIsParam || !Map.TryGetValue(line.CallTarget, out var id))
            return;

        var arg = line.Decoded.Args.First(a => a.Offset == line.FlowArgOffset);
        if (EmevdDecoded.EncodeInt(arg.Type, id, out var bytes))
            bytes.CopyTo(instr.ArgData, arg.Offset);
    }
}

/// <summary>
/// Links between merge items across files (Claude/Documentation/EMEVD Merge Plan.md §4, §5): which events they added
/// their taken content starts, free IDs for Take as new ID, and the call retargeting that goes with it. Calls resolve
/// as the game does: the calling file's own event first, then the shared files in order (common_func, common; DS2 /
/// SotFS: SpEffectMustSub). No editor dependencies.
/// </summary>
public static class EmevdMergeLinks
{
    /// <summary>Their events by ID for one plan's file (empty when the file has no plan: theirs is mine or the game's there)</summary>
    private static Dictionary<long, EMEVD.Event> TheirEvents(EmevdMergeFilePlan plan)
    {
        var events = new Dictionary<long, EMEVD.Event>();
        foreach (var ev in plan?.Theirs?.Emevd?.Events ?? Enumerable.Empty<EMEVD.Event>())
            events.TryAdd(ev.ID, ev);
        return events;
    }

    /// <summary>
    /// Sets <see cref="EmevdMergeItem.Needs"/> / <see cref="EmevdMergeItem.NeededBy"/>: an item that takes their
    /// content (an added or changed event, a body, a merged body) needs every event only they added that a call in
    /// that content starts. A conflict needs one too (shown when it's resolved Theirs).
    /// </summary>
    public static void Link(EmevdMergeAnalysisResult result, EmevdCatalog catalog, IReadOnlyList<string> sharedFiles)
    {
        if (catalog == null)
            return;

        var plans = result.Plans.ToDictionary(p => EmevdMergeSource.KeyOf(p.FileName), p => p);
        var theirs = plans.ToDictionary(p => p.Key, p => TheirEvents(p.Value));
        var shared = sharedFiles.Select(EmevdMergeSource.KeyOf).ToList();

        // The events only they added, by file and ID (Added, re-added over my deletion, or added by both)
        var added = new Dictionary<(string, long), EmevdMergeItem>();
        foreach (var (key, plan) in plans)
            foreach (var item in plan.Items.Where(i => i.Level == EmevdMergeLevel.Event && i.Kind is EmevdMergeKind.Added or EmevdMergeKind.Conflict))
                added[(key, item.EventID)] = item;

        foreach (var (key, plan) in plans)
        {
            foreach (var item in plan.Items)
            {
                if (item.Theirs is not EMEVD.Event ev || item.Level is EmevdMergeLevel.Header or EmevdMergeLevel.Lines)
                    continue;

                foreach (var line in EmevdScript.Build(catalog, ev).Lines)
                {
                    if (line.Kind != EmevdBlockKind.Call || line.CallTargetIsParam || line.CallTarget < 0)
                        continue;

                    var target = Resolve(key, line.CallTarget, theirs, shared);
                    if (target == null || !added.TryGetValue((target, line.CallTarget), out var need) || need == item)
                        continue;

                    if (!item.Needs.Contains(need))
                    {
                        item.Needs.Add(need);
                        need.NeededBy.Add(item);
                    }
                }
            }
        }
    }

    /// <summary>The file a call from <paramref name="fromKey"/> to <paramref name="id"/> reaches on their side, or null</summary>
    private static string Resolve(string fromKey, long id, Dictionary<string, Dictionary<long, EMEVD.Event>> theirs, List<string> shared)
    {
        if (theirs.TryGetValue(fromKey, out var own) && own.ContainsKey(id))
            return fromKey;

        foreach (var s in shared)
            if (s != fromKey && theirs.TryGetValue(s, out var events) && events.ContainsKey(id))
                return s;

        return null;
    }

    /// <summary>
    /// Ticks an item and, through <see cref="EmevdMergeItem.Needs"/>, every added event it needs (conflicts are left
    /// as they are: they need a choice)
    /// </summary>
    public static void Include(EmevdMergeItem item)
    {
        var stack = new Stack<EmevdMergeItem>();
        stack.Push(item);

        while (stack.Count > 0)
        {
            var i = stack.Pop();
            if (i.Included && i != item)
                continue;

            i.Included = true;
            foreach (var need in i.Needs.Where(n => n.Kind == EmevdMergeKind.Added && !n.Included))
                stack.Push(need);
        }
    }

    /// <summary>Taken items whose needed events don't go in, as "needer: needed" for the report</summary>
    public static List<string> MissingDependencies(EmevdMergeAnalysisResult result)
    {
        var missing = new List<string>();
        foreach (var item in result.Items.Where(i => i.TakesTheirs))
            foreach (var need in item.Needs.Where(n => !n.TakesTheirs))
                missing.Add($"{item.Path}: {need.Path}");
        return missing;
    }

    #region New IDs

    /// <summary>
    /// What new IDs must avoid: every event ID of mine and theirs in the file, and of the shared files (a map file's
    /// own event would shadow a shared one its calls reach). A shared file's new ID must avoid every file's IDs,
    /// as any file's calls may reach it.
    /// </summary>
    public class IdContext
    {
        /// <summary>Mine's event IDs by file key (all of this project's files)</summary>
        public Func<string, IReadOnlyCollection<long>> MineIds { get; init; }

        public IReadOnlyList<string> AllFiles { get; init; }

        public IReadOnlyList<string> SharedFiles { get; init; }

        internal EmevdMergeAnalysisResult Result;
    }

    /// <summary>
    /// Gives every Both_Added item a free ID near theirs (theirs' ID + 1 up), each distinct from the others chosen.
    /// Keeps the context on the result for <see cref="IsNewIdFree"/>.
    /// </summary>
    public static void SuggestNewIds(EmevdMergeAnalysisResult result, IdContext context)
    {
        context.Result = result;
        result.IdContext = context;

        foreach (var item in result.Items.Where(i => i.CanTakeAsNewId))
        {
            var id = item.EventID + 1;
            for (var tries = 0; tries < 100_000 && !IsNewIdFree(result, item, id); tries++)
                id++;

            item.NewID = IsNewIdFree(result, item, id) ? id : -1;
        }
    }

    /// <summary>Whether <paramref name="id"/> can be the new ID of <paramref name="item"/> (a Both_Added item)</summary>
    public static bool IsNewIdFree(EmevdMergeAnalysisResult result, EmevdMergeItem item, long id)
    {
        var context = result.IdContext;
        if (context == null || id < 0 || id > uint.MaxValue)
            return false;

        var key = EmevdMergeSource.KeyOf(item.FileName);
        var shared = context.SharedFiles.Select(EmevdMergeSource.KeyOf).ToHashSet();
        var files = shared.Contains(key) ? context.AllFiles.Select(EmevdMergeSource.KeyOf).Append(key).Distinct() : shared.Append(key).Distinct();

        foreach (var file in files)
        {
            if (context.MineIds(file)?.Contains(id) == true)
                return false;

            var plan = result.Plans.FirstOrDefault(p => EmevdMergeSource.KeyOf(p.FileName) == file);
            if (plan?.Theirs?.Emevd?.Events.Any(e => e.ID == id) == true)
                return false;
        }

        // Another item's new ID in a file this one's can be reached from
        return !result.Items.Any(i => i != item && i.CanTakeAsNewId && i.NewID == id &&
                                      (EmevdMergeSource.KeyOf(i.FileName) == key || shared.Contains(key) || shared.Contains(EmevdMergeSource.KeyOf(i.FileName))));
    }

    /// <summary>
    /// The retargeting for what goes into one plan's file: its own items taken as a new ID, and shared files' ones
    /// that calls from this file reach (their side has no event of that ID in this file)
    /// </summary>
    public static EmevdMergeRetarget RetargetFor(EmevdMergeAnalysisResult result, EmevdMergeFilePlan plan, EmevdCatalog catalog)
    {
        var map = new Dictionary<long, long>();
        var key = EmevdMergeSource.KeyOf(plan.FileName);
        var own = TheirEvents(plan);
        var shared = (result.IdContext?.SharedFiles ?? Array.Empty<string>()).Select(EmevdMergeSource.KeyOf).ToList();

        foreach (var item in plan.Items.Where(i => i.CanTakeAsNewId && i.TakesTheirs && i.Choice == EmevdMergeChoice.NewID && i.NewID >= 0))
            map[item.EventID] = item.NewID;

        // Shared files, in resolution order: the first that has the ID on their side is the one reached
        var taken = new HashSet<long>(own.Keys);
        foreach (var s in shared.Where(s => s != key))
        {
            var sharedPlan = result.Plans.FirstOrDefault(p => EmevdMergeSource.KeyOf(p.FileName) == s);
            if (sharedPlan == null)
                continue;

            foreach (var item in sharedPlan.Items.Where(i => i.CanTakeAsNewId && i.TakesTheirs && i.Choice == EmevdMergeChoice.NewID && i.NewID >= 0))
                if (!taken.Contains(item.EventID))
                    map.TryAdd(item.EventID, item.NewID);

            taken.UnionWith(TheirEvents(sharedPlan).Keys);
        }

        return map.Count == 0 || catalog == null ? null : new EmevdMergeRetarget { Catalog = catalog, Map = map };
    }

    #endregion
}
