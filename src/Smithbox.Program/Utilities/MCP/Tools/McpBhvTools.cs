using ModelContextProtocol.Server;
using SoulsFormats;
using StudioCore.Application;
using StudioCore.Editors.BehaviorEditor;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using static StudioCore.Utilities.MCP.McpTools;

namespace StudioCore.Utilities.MCP.Tools;

/// <summary>
/// Tools for Armored Core VI's behavior files (.bhv, FromSoftware's own format, not Havok), P9 of
/// Claude/Documentation/MCP Analysis.md §11. A file is named by its behbnd (binder) and entry name (e.g. c0200,
/// w315.bhv). Its parts are addressed by a path: 'file', 'preamble', 'state/3', 'state/3/transition/1',
/// 'state/3/transition/1/condition/0', 'animation/5', 'structc/2', 'structd/2' or 'structd/2/da/1'.
/// Edits go through the Behavior Editor's undo stack (undo('behaviors')) and save with save('behaviors').
/// </summary>
[McpServerToolType]
public static class McpBhvTools
{
    private const string PathHelp = "Paths: file, preamble, state/<i>, state/<i>/transition/<j>, state/<i>/transition/<j>/condition/<k>, " +
                                    "animation/<i>, structc/<i>, structd/<i>, structd/<i>/da/<j> (indices from get_bhv_file).";

    [McpServerTool(Name = "list_bhv_files", Title = "List AC6 behavior files", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Lists Armored Core VI's behavior files (.bhv inside each character's behbnd): binder, file, kind " +
                 "(base, weapon), state and animation counts, and unsaved changes.")]
    public static Task<string> ListBhvFiles(
        [Description("Optional: only binders or files whose name contains this text.")] string filter = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var (_, bank, _) = RequireBhv(RequireProject());
            var f = filter?.Trim();

            var binders = bank.Binders
                .Select(b => (Binder: b, Files: b.Files.Where(x => string.IsNullOrEmpty(f)
                                                                   || b.Name.Contains(f, StringComparison.OrdinalIgnoreCase)
                                                                   || x.Name.Contains(f, StringComparison.OrdinalIgnoreCase)).ToList()))
                .Where(x => x.Files.Count > 0)
                .ToList();

            return ToJson(new
            {
                binders = binders.Take(500).Select(x => new
                {
                    binder = x.Binder.Name,
                    files = x.Files.Select(file => new
                    {
                        name = file.Name,
                        entryId = file.EntryID,
                        kind = file.BHV.Kind.ToString(),
                        states = file.BHV.States.Count,
                        animations = file.BHV.Animations.Count,
                        unsaved = file.IsDirty ? true : (bool?)null
                    }),
                    unreadable = x.Binder.UnreadableFiles.Count > 0 ? x.Binder.UnreadableFiles : null
                })
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "get_bhv_file", Title = "Read an AC6 behavior file", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Reads a .bhv file: version and kind, the preamble's fields, its states (index, ID, kind, animation, " +
                 "transitions), its animations (index, TAE animation ID), and the struct counts. Read one part in " +
                 "detail with get_bhv_part.")]
    public static Task<string> GetBhvFile(
        [Description("Binder (behbnd) name, e.g. c0200.")] string binder,
        [Description("File name, e.g. w315.bhv or basenormal.bhv.")] string file,
        [Description("Skip this many states. Default 0.")] int offset = 0,
        [Description("At most this many states and animations. Default 300.")] int limit = 300,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var (view, bank, _) = RequireBhv(RequireProject());
            var w = RequireFile(bank, binder, file);
            var b = w.BHV;
            var take = Math.Clamp(limit, 1, 2000);

            return ToJson(new
            {
                binder = w.Binder.Name,
                file = w.Name,
                version = b.Version,
                kind = b.Kind.ToString(),
                unk02 = b.Unk02,
                unsaved = w.IsDirty ? true : (bool?)null,
                preamble = Fields(view, b, b.Preamble, BhvLayout.PreambleFields(b)),
                stateCount = b.States.Count,
                states = b.States.Select((s, i) => (s, i)).Skip(Math.Max(0, offset)).Take(take).Select(x => new
                {
                    index = x.i,
                    id = x.s.ID,
                    kind = x.s.Kind,
                    animation = BhvDisplay.StateAnimationIndex(x.s) is var a && a >= 0 ? BhvDisplay.AnimationLabel(b, a) : null,
                    transitions = x.s.Transitions.Select(t => t.TargetStateIndex)
                }),
                animationCount = b.Animations.Count,
                animations = b.Animations.Select((_, i) => new { index = i, taeAnimation = BhvDisplay.AnimationId(b, i) }).Take(take),
                structC = b.StructCs.Count,
                structD = b.StructDs.Count,
                strings = b.Strings?.Count > 0 ? b.Strings.Count : (int?)null
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "get_bhv_part", Title = "Read part of an AC6 behavior file", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Reads one part of a .bhv file by path: its record values (ID, Kind, TargetStateIndex, condition Type " +
                 "and flags…) and the known fields in its data (name, offset, type, value, meaning: enum name, state, " +
                 "animation or param row), plus the raw bytes. A state also lists its transitions and conditions and " +
                 "how many transitions lead into it. " + PathHelp)]
    public static Task<string> GetBhvPart(
        [Description("Binder (behbnd) name, e.g. c0200.")] string binder,
        [Description("File name, e.g. w315.bhv.")] string file,
        [Description("The part's path, e.g. state/3 or state/3/transition/0.")] string path,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var (view, bank, _) = RequireBhv(RequireProject());
            var w = RequireFile(bank, binder, file);
            var part = ResolvePart(w.BHV, path);
            var b = w.BHV;

            object transitions = null;
            object incoming = null;
            if (part.Kind == "state")
            {
                var s = b.States[part.State];
                transitions = s.Transitions.Select((t, j) => new
                {
                    index = j,
                    target = BhvDisplay.StateLabel(b, t.TargetStateIndex),
                    targetIndex = t.TargetStateIndex,
                    parameters = Fields(view, b, t.Params, BhvLayout.TransitionParamFields(b, t.Params)),
                    conditions = t.Conditions.Select((c, k) => new
                    {
                        index = k,
                        type = c.Type,
                        unk02 = c.Unk02,
                        unk03 = c.Unk03,
                        unk08 = c.Unk08,
                        unk0B = c.Unk0B,
                        data = Fields(view, b, c.Data, BhvLayout.ConditionDataFields(b, c))
                    })
                });

                var refs = BhvIndexRemap.CountStateRefs(b, part.State);
                incoming = new { transitions = refs.Transitions, preambleSlots = refs.Preamble };
            }
            else if (part.Kind == "animation")
            {
                incoming = new { states = BhvIndexRemap.CountAnimationRefs(b, part.Index) };
            }

            var blob = part.Blob?.Invoke();

            return ToJson(new
            {
                binder = w.Binder.Name,
                file = w.Name,
                path = part.Path,
                location = part.Label,
                values = part.Values.ToDictionary(v => v.Name, v => v.Get()),
                fields = blob == null ? null : Fields(view, b, blob, part.Fields),
                extraData = part.Kind == "state" ? Hex(b.States[part.State].Data) : null,
                bytes = blob == null ? null : Hex(blob),
                usedBy = incoming,
                transitions
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "set_bhv_values", Title = "Set values in an AC6 behavior file", Destructive = true, Idempotent = true, OpenWorld = false)]
    [Description("Sets values of one part of a .bhv file, as the Behavior Editor's Properties panel does: record " +
                 "values by name (ID, Kind, TargetStateIndex, Type, Unk02, Unk03, Unk08, Unk0B, Unk10) and data fields " +
                 "by the name get_bhv_part shows (e.g. State_Animation), or raw data as '@<offset>:<u8|s16|s32|f32>' " +
                 "(e.g. '@0x1C:s32'). One undoable edit per value. " + PathHelp)]
    public static Task<string> SetBhvValues(
        [Description("Binder (behbnd) name.")] string binder,
        [Description("File name.")] string file,
        [Description("The part's path, e.g. state/3/transition/0.")] string path,
        [Description("Name → value, e.g. {\"TargetStateIndex\":\"12\",\"State_Animation\":\"4\"}.")] Dictionary<string, string> values,
        CancellationToken cancellationToken = default)
    {
        RequireEditsAllowed();

        if (values == null || values.Count == 0)
            throw Error("No values given.");

        return McpMainThread.Run(() =>
        {
            var (view, bank, _) = RequireBhv(RequireProject());
            var w = RequireFile(bank, binder, file);
            var part = ResolvePart(w.BHV, path);

            // Check everything first, so a bad name changes nothing
            var edits = new List<(string Name, Action Apply)>();
            foreach (var (name, text) in values)
            {
                var record = part.Values.FirstOrDefault(v => v.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase));
                if (record != null)
                {
                    var parsed = ParseNumber(text, name);
                    var r = record;
                    if (r.Name == "TargetStateIndex" && (parsed < 0 || parsed >= w.BHV.States.Count))
                        throw Error($"TargetStateIndex must be a state index, 0 to {w.BHV.States.Count - 1}.");
                    if (r.Name == "ID" && part.Kind == "state" && w.BHV.States.Where((s, i) => i != part.State).Any(s => s.ID == (short)parsed))
                        throw Error($"Another state already has ID {parsed}: state IDs must be unique. The next free ID is {BhvStructureOps.NextStateId(w.BHV)}.");
                    edits.Add((r.Name, () => r.Set(view, w, parsed)));
                    continue;
                }

                if (part.Blob == null)
                    throw Error($"{part.Label} has no '{name}'. Its values: {string.Join(", ", part.Values.Select(v => v.Name))}.");

                var blob = part.Blob();
                var field = FindField(part.Fields, name);
                if (field == null)
                    throw Error($"{part.Label} has no '{name}'. Its values: {string.Join(", ", part.Values.Select(v => v.Name).Concat(part.Fields.Select(FieldName)))}, or raw '@offset:type'.");

                if (field.Offset < 0 || field.Offset + field.Size > blob.Length)
                    throw Error($"{name} (offset {field.Offset}) is past the end of the data ({blob.Length} bytes).");

                var value = ParseNumber(text, name);
                var (min, max) = field.Range;
                if (field.Type != BhvFieldType.F32 && (value < min || value > max))
                    throw Error($"{name} must be {min} to {max}.");

                var getBlob = part.Blob;
                var f = field;
                edits.Add((FieldName(f), () => view.Edit(new BhvBytesChange(w, getBlob, f.Offset, f.Encode(value)))));
            }

            foreach (var (_, apply) in edits)
                apply();

            return ToJson(new
            {
                binder = w.Binder.Name,
                file = w.Name,
                path = part.Path,
                set = edits.Select(e => e.Name),
                note = "Undo with undo('behaviors'); save with save('behaviors')."
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "add_bhv_entry", Title = "Add to an AC6 behavior file", Destructive = false, Idempotent = false, OpenWorld = false)]
    [Description("Adds a state, animation, transition or condition to a .bhv file, or duplicates one (copyOf). New " +
                 "states and animations go at the end (a new state gets a free ID); a new transition goes at the end of " +
                 "its state, a duplicate right after the original. One undoable edit.")]
    public static Task<string> AddBhvEntry(
        [Description("Binder (behbnd) name.")] string binder,
        [Description("File name.")] string file,
        [Description("What to add: state, animation, transition or condition.")] string kind,
        [Description("For a transition or condition: the state index.")] int? state = null,
        [Description("For a condition: the transition index.")] int? transition = null,
        [Description("Optional: the index of the entry to duplicate (a state, animation, transition or condition of the same parent).")] int? copyOf = null,
        [Description("Optional, for a new transition: the target state index.")] int? target = null,
        CancellationToken cancellationToken = default)
    {
        RequireEditsAllowed();

        return McpMainThread.Run(() =>
        {
            var (view, bank, _) = RequireBhv(RequireProject());
            var w = RequireFile(bank, binder, file);
            var b = w.BHV;

            void Need(int? i, int count, string what)
            {
                if (i == null || i < 0 || i >= count)
                    throw Error($"{what} must be an index from 0 to {count - 1}.");
            }

            Action<BHV> apply;
            string added;
            switch (kind?.Trim().ToLowerInvariant())
            {
                case "state":
                    if (copyOf != null) Need(copyOf, b.States.Count, "copyOf");
                    apply = copyOf != null ? x => BhvStructureOps.DuplicateState(x, copyOf.Value) : BhvStructureOps.AddState;
                    added = $"state/{b.States.Count}";
                    break;
                case "animation":
                    if (copyOf != null) Need(copyOf, b.Animations.Count, "copyOf");
                    apply = copyOf != null ? x => BhvStructureOps.DuplicateAnimation(x, copyOf.Value) : BhvStructureOps.AddAnimation;
                    added = $"animation/{b.Animations.Count}";
                    break;
                case "transition":
                {
                    Need(state, b.States.Count, "state");
                    var s = state.Value;
                    var count = b.States[s].Transitions.Count;
                    if (copyOf != null) Need(copyOf, count, "copyOf");
                    if (target != null) Need(target, b.States.Count, "target");
                    apply = copyOf != null ? x => BhvStructureOps.DuplicateTransition(x, s, copyOf.Value) : x => BhvStructureOps.AddTransition(x, s, target ?? -1);
                    added = $"state/{s}/transition/{(copyOf != null ? copyOf.Value + 1 : count)}";
                    break;
                }
                case "condition":
                {
                    Need(state, b.States.Count, "state");
                    Need(transition, b.States[state.Value].Transitions.Count, "transition");
                    var s = state.Value;
                    var t = transition.Value;
                    var count = b.States[s].Transitions[t].Conditions.Count;
                    if (copyOf != null) Need(copyOf, count, "copyOf");
                    apply = copyOf != null ? x => BhvStructureOps.DuplicateCondition(x.States[s].Transitions[t], copyOf.Value) : x => BhvStructureOps.AddCondition(x.States[s].Transitions[t]);
                    added = $"state/{s}/transition/{t}/condition/{(copyOf != null ? copyOf.Value + 1 : count)}";
                    break;
                }
                default:
                    throw Error("kind must be state, animation, transition or condition.");
            }

            view.Edit(new BhvStructureChange(w, apply) { OnDone = _ => view.Selection.Validate() });

            return ToJson(new { binder = w.Binder.Name, file = w.Name, added, note = "Undo with undo('behaviors'); save with save('behaviors')." });
        }, cancellationToken);
    }

    [McpServerTool(Name = "delete_bhv_entry", Title = "Delete from an AC6 behavior file", Destructive = true, Idempotent = false, OpenWorld = false)]
    [Description("Deletes a state, animation, transition or condition of a .bhv file. Deleting a state drops the " +
                 "transitions into it and renumbers the rest (and the preamble's state slots); deleting an animation " +
                 "renumbers the states' animation references. One undoable edit. " + PathHelp)]
    public static Task<string> DeleteBhvEntry(
        [Description("Binder (behbnd) name.")] string binder,
        [Description("File name.")] string file,
        [Description("Path of what to delete: state/<i>, animation/<i>, state/<i>/transition/<j> or state/<i>/transition/<j>/condition/<k>.")] string path,
        CancellationToken cancellationToken = default)
    {
        RequireEditsAllowed();

        return McpMainThread.Run(() =>
        {
            var (view, bank, _) = RequireBhv(RequireProject());
            var w = RequireFile(bank, binder, file);
            var part = ResolvePart(w.BHV, path);
            var b = w.BHV;
            object effect = null;

            Action<BHV> apply = part.Kind switch
            {
                "state" => x => BhvStructureOps.DeleteState(x, part.State),
                "animation" => x => BhvStructureOps.DeleteAnimation(x, part.Index),
                "transition" => x => BhvStructureOps.DeleteTransition(x, part.State, part.Transition),
                "condition" => x => BhvStructureOps.DeleteCondition(x.States[part.State].Transitions[part.Transition], part.Condition),
                _ => throw Error("Only a state, animation, transition or condition can be deleted.")
            };

            if (part.Kind == "state")
            {
                var refs = BhvIndexRemap.CountStateRefs(b, part.State);
                effect = new { droppedTransitions = refs.Transitions, clearedPreambleSlots = refs.Preamble };
            }
            else if (part.Kind == "animation")
                effect = new { statesReferencingIt = BhvIndexRemap.CountAnimationRefs(b, part.Index) };

            view.Edit(new BhvStructureChange(w, apply) { OnDone = _ => view.Selection.Validate() });

            return ToJson(new { binder = w.Binder.Name, file = w.Name, deleted = part.Path, effect, note = "Undo with undo('behaviors')." });
        }, cancellationToken);
    }

    [McpServerTool(Name = "select_bhv", Title = "Show an AC6 behavior file part", Destructive = false, Idempotent = true, OpenWorld = false)]
    [Description("Shows a .bhv file, and optionally a state, transition, condition or animation in it, in the " +
                 "Behavior Editor. " + PathHelp)]
    public static Task<string> SelectBhv(
        [Description("Binder (behbnd) name.")] string binder,
        [Description("File name.")] string file,
        [Description("Optional: the part's path.")] string path = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var (view, bank, _) = RequireBhv(RequireProject());
            var w = RequireFile(bank, binder, file);
            var sel = view.Selection;

            sel.SelectFile(w);
            view.FileList.ScrollToSelection = true;

            var shown = "file";
            if (!string.IsNullOrWhiteSpace(path))
            {
                var part = ResolvePart(w.BHV, path);
                switch (part.Kind)
                {
                    case "state": sel.SelectState(part.State, true); break;
                    case "transition": sel.SelectState(part.State, true); sel.SelectTransition(part.Transition); break;
                    case "condition": sel.SelectState(part.State, true); sel.SelectCondition(part.Transition, part.Condition); break;
                    case "animation": sel.SelectAnimation(part.Index, true); break;
                    case "structc": sel.SelectStructC(part.Index); break;
                    case "structd": sel.SelectStructD(part.Index); break;
                }
                shown = part.Path;
            }

            return ToJson(new { binder = w.Binder.Name, file = w.Name, shown });
        }, cancellationToken);
    }

    #region Checks
    /// <summary>The Behavior Editor's .bhv checks over every file (or the files of one binder), for run_checks</summary>
    internal static List<(BhvFileWrapper File, BhvFinding Finding)> RunChecks(ProjectEntry project, string binder, out string skipped)
    {
        var (_, bank, _) = RequireBhv(project);
        var files = bank.Binders
            .Where(b => string.IsNullOrWhiteSpace(binder) || b.Name.Equals(binder.Trim(), StringComparison.OrdinalIgnoreCase))
            .SelectMany(b => b.Files).ToList();

        var notes = new List<string>();
        HashSet<int> Rows(string param) => project.Handler.ParamData?.PrimaryBank?.Params is { } ps && ps.TryGetValue(param, out var p)
            ? p.Rows.Select(r => r.ID).ToHashSet()
            : null;

        var matrix = Rows(BhvDisplay.ChangeStateMatrixParam);
        var spEffects = Rows(BhvDisplay.SpEffectParam);
        if (matrix == null || spEffects == null)
            notes.Add("param references (params not loaded)");

        var tae = new Dictionary<string, HashSet<long>>(StringComparer.OrdinalIgnoreCase);
        foreach (var name in files.Select(f => f.Binder.Name).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            var source = project.Handler.TimeActData?.PrimaryBank?.GetCharacters()
                .FirstOrDefault(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (source?.TimeActs == null)
                continue;

            var ids = new HashSet<long>();
            foreach (var entry in source.TimeActs)
            {
                entry.Load();
                if (entry.TimeAct == null)
                    continue;
                foreach (var animation in entry.TimeAct.Animations)
                    ids.Add(entry.GetFullAnimationID(animation, source.AnimationCategorySize));
            }

            if (ids.Count > 0)
                tae[name] = ids;
        }

        var noTae = files.Select(f => f.Binder.Name).Distinct(StringComparer.OrdinalIgnoreCase).Where(n => !tae.ContainsKey(n)).ToList();
        if (noTae.Count > 0)
            notes.Add($"time act animations for {string.Join(", ", noTae.Take(8))}");

        skipped = notes.Count > 0 ? "Not checked: " + string.Join("; ", notes) + "." : null;

        var findings = new List<(BhvFileWrapper, BhvFinding)>();
        foreach (var file in files)
        {
            var ctx = new BhvCheckContext();
            if (matrix != null) ctx.HasChangeStateMatrixRow = id => matrix.Contains(id);
            if (spEffects != null) ctx.HasSpEffectRow = id => spEffects.Contains(id);
            if (tae.TryGetValue(file.Binder.Name, out var ids)) ctx.HasTaeAnimation = id => ids.Contains(id);

            findings.AddRange(BhvChecks.Check(file.BHV, ctx).Select(f => (file, f)));
        }

        return findings;
    }
    #endregion

    #region Helpers
    internal static (BhvEditorView View, BhvBank Bank, BehaviorEditorScreen Editor) RequireBhv(ProjectEntry project)
    {
        var editor = project.Handler?.BehaviorEditor ?? throw Error("The Behavior Editor is not enabled for this project.");

        if (editor.View == null || project.Handler.BehaviorData?.PrimaryBank == null)
            throw Error("This project's behaviors are Havok behavior graphs, not AC6 .bhv files: use list_behavior_files and the other behavior tools.");

        return (editor.View, project.Handler.BehaviorData.PrimaryBank, editor);
    }

    private static BhvFileWrapper RequireFile(BhvBank bank, string binder, string file)
    {
        if (string.IsNullOrWhiteSpace(binder) || string.IsNullOrWhiteSpace(file))
            throw Error("A binder and a file are required (e.g. c0200, w315.bhv). Use list_bhv_files.");

        var b = bank.Binders.FirstOrDefault(x => x.Name.Equals(binder.Trim(), StringComparison.OrdinalIgnoreCase))
                ?? throw Error($"No behavior binder '{binder}'. Use list_bhv_files.");

        var wanted = file.Trim();
        return b.Files.FirstOrDefault(x => x.Name.Equals(wanted, StringComparison.OrdinalIgnoreCase)
                                           || x.Name.Equals(wanted + ".bhv", StringComparison.OrdinalIgnoreCase)
                                           || x.Key.Equals(wanted, StringComparison.OrdinalIgnoreCase))
               ?? throw Error($"{b.Name} has no file '{file}'. It has: {string.Join(", ", b.Files.Select(x => x.Name))}.");
    }

    private sealed record RecordValue(string Name, Func<double> Get, Action<BhvEditorView, BhvFileWrapper, double> Set);

    private sealed record Part(string Kind, string Path, string Label, int State, int Transition, int Condition, int Index,
        Func<byte[]> Blob, List<BhvField> Fields, List<RecordValue> Values);

    private static Part ResolvePart(BHV b, string path)
    {
        var p = (path ?? "").Trim().ToLowerInvariant().Trim('/');
        var t = p.Split('/', StringSplitOptions.RemoveEmptyEntries);

        int Index(int at, int count, string what)
        {
            if (t.Length <= at || !int.TryParse(t[at], NumberStyles.Integer, CultureInfo.InvariantCulture, out var i))
                throw Error($"'{path}' needs a {what} index. {PathHelp}");
            if (i < 0 || i >= count)
                throw Error($"{what} {i} doesn't exist: there are {count}.");
            return i;
        }

        static RecordValue Short(string name, Func<short> get, Action<short> set) =>
            new(name, () => get(), (v, f, x) => v.SetValue(f, get, set, (short)x));
        static RecordValue Byte(string name, Func<byte> get, Action<byte> set) =>
            new(name, () => get(), (v, f, x) => v.SetValue(f, get, set, (byte)x));
        static RecordValue Int(string name, Func<int> get, Action<int> set) =>
            new(name, () => get(), (v, f, x) => v.SetValue(f, get, set, (int)x));

        switch (t.Length > 0 ? t[0] : "")
        {
            case "file":
                return new("file", "file", "file", -1, -1, -1, -1, null, new(),
                    new() { Short("Unk02", () => b.Unk02, v => b.Unk02 = v) });

            case "preamble":
                return new("preamble", "preamble", "preamble", -1, -1, -1, -1, () => b.Preamble, BhvLayout.PreambleFields(b), new());

            case "state":
            {
                var s = Index(1, b.States.Count, "state");
                var state = b.States[s];

                if (t.Length <= 2)
                    return new("state", $"state/{s}", BhvDisplay.StateLabel(b, s), s, -1, -1, -1, () => b.States[s].Body, BhvLayout.StateBodyFields(b),
                        new() { Short("ID", () => state.ID, v => state.ID = v), Short("Kind", () => state.Kind, v => state.Kind = v) });

                if (t[2] != "transition")
                    throw Error($"'{path}' is not a path. {PathHelp}");

                var j = Index(3, state.Transitions.Count, "transition");
                var tr = state.Transitions[j];

                if (t.Length <= 4)
                    return new("transition", $"state/{s}/transition/{j}", BhvDisplay.LocationLabel(b, BhvRecordKind.TransitionParams, s, j, -1, -1),
                        s, j, -1, -1, () => tr.Params, BhvLayout.TransitionParamFields(b, tr.Params),
                        new() { Int("TargetStateIndex", () => tr.TargetStateIndex, v => tr.TargetStateIndex = v) });

                if (t[4] != "condition")
                    throw Error($"'{path}' is not a path. {PathHelp}");

                var k = Index(5, tr.Conditions.Count, "condition");
                var c = tr.Conditions[k];
                return new("condition", $"state/{s}/transition/{j}/condition/{k}", BhvDisplay.LocationLabel(b, BhvRecordKind.ConditionData, s, j, k, -1),
                    s, j, k, -1, () => c.Data, BhvLayout.ConditionDataFields(b, c),
                    new()
                    {
                        Byte("Type", () => c.Type, v => c.Type = v), Byte("Unk02", () => c.Unk02, v => c.Unk02 = v),
                        Byte("Unk03", () => c.Unk03, v => c.Unk03 = v), Byte("Unk08", () => c.Unk08, v => c.Unk08 = v),
                        Byte("Unk0B", () => c.Unk0B, v => c.Unk0B = v)
                    });
            }

            case "animation":
            {
                var i = Index(1, b.Animations.Count, "animation");
                return new("animation", $"animation/{i}", BhvDisplay.AnimationLabel(b, i), -1, -1, -1, i, () => b.Animations[i],
                    BhvLayout.AnimationFields(b, b.Kind == BHVKind.Weapon), new());
            }

            case "structc":
            {
                var i = Index(1, b.StructCs.Count, "structc");
                return new("structc", $"structc/{i}", $"StructC {i}", -1, -1, -1, i, () => b.StructCs[i], new(), new());
            }

            case "structd":
            {
                var i = Index(1, b.StructDs.Count, "structd");
                var d = b.StructDs[i];

                if (t.Length <= 2)
                    return new("structd", $"structd/{i}", $"StructD {i}", -1, -1, -1, i, null, new(),
                        new() { Int("Unk10", () => d.Unk10, v => d.Unk10 = v) });

                var j = Index(3, d.StructDAs.Count, "da");
                return new("structda", $"structd/{i}/da/{j}", $"StructD {i} DA {j}", -1, -1, -1, i, () => d.StructDAs[j], new(), new());
            }
        }

        throw Error($"'{path}' is not a path. {PathHelp}");
    }

    private static string FieldName(BhvField f) => f.LabelKey.StartsWith("BHV_Field_") ? f.LabelKey["BHV_Field_".Length..] : f.LabelKey;

    private static BhvField FindField(List<BhvField> fields, string name)
    {
        var n = name.Trim();

        if (n.StartsWith('@'))
        {
            var bits = n[1..].Split(':');
            var offsetText = bits[0].Trim();
            var ok = offsetText.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
                ? int.TryParse(offsetText[2..], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var offset)
                : int.TryParse(offsetText, NumberStyles.Integer, CultureInfo.InvariantCulture, out offset);
            if (!ok || bits.Length != 2 || !Enum.TryParse<BhvFieldType>(bits[1].Trim(), true, out var type))
                throw Error($"'{name}' is not raw data: write '@<offset>:<u8|s16|s32|f32>', e.g. '@0x1C:s32'.");
            return new BhvField(offset, type, n);
        }

        return fields.FirstOrDefault(f => FieldName(f).Equals(n, StringComparison.OrdinalIgnoreCase)
                                          || f.LabelKey.Equals(n, StringComparison.OrdinalIgnoreCase)
                                          || LOC.Get(f.LabelKey).Equals(n, StringComparison.OrdinalIgnoreCase));
    }

    private static List<object> Fields(BhvEditorView view, BHV b, byte[] blob, List<BhvField> fields)
    {
        var list = new List<object>();
        if (blob == null)
            return list;

        foreach (var f in fields)
        {
            var value = f.Read(blob);
            if (value == null)
                continue;

            var meaning = view.Format?.Meaning(b, f, value.Value);
            list.Add(new
            {
                name = FieldName(f),
                label = LOC.Get(f.LabelKey),
                offset = f.Offset,
                type = f.Type.ToString().ToLowerInvariant(),
                value = BhvDisplay.FormatValue(f, value.Value),
                meaning = string.IsNullOrEmpty(meaning) ? null : meaning
            });
        }

        return list;
    }

    private static double ParseNumber(string text, string name)
    {
        var t = text?.Trim() ?? "";
        if (t.StartsWith("0x", StringComparison.OrdinalIgnoreCase) && long.TryParse(t[2..], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var hex))
            return hex;
        if (double.TryParse(t, NumberStyles.Float, CultureInfo.InvariantCulture, out var v))
            return v;
        throw Error($"{name}: '{text}' is not a number.");
    }

    private static string Hex(byte[] bytes) => bytes == null ? null : Convert.ToHexString(bytes.AsSpan(0, Math.Min(bytes.Length, 256))) + (bytes.Length > 256 ? "…" : "");
    #endregion
}
