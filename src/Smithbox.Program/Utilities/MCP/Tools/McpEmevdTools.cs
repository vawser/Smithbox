using ModelContextProtocol.Server;
using SoulsFormats;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Editors.EmevdEditor;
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
/// MCP tools for the EMEVD Editor (event scripts: events made of instructions with typed args). A file is read when
/// first used. Instruction names and arg layouts come from the editor's catalog. Edits are EmevdArgChange actions
/// through the active view's Edit (its ActionManager), so they show in History, can be undone and mark the file
/// modified.
/// </summary>
[McpServerToolType]
public static class McpEmevdTools
{
    #region Files and events
    [McpServerTool(Name = "list_emevd_files", Title = "List event script files", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Lists the project's event script (EMEVD) files: name (common, common_func, or a map ID such as " +
                 "m10_00_00_00), whether the project has its own copy, the event count once read, and unsaved changes.")]
    public static Task<string> ListEmevdFiles(
        [Description("Optional: only files whose name contains this text.")] string filter = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var (_, data, _) = RequireEmevdEditor(RequireProject());

            var files = data.PrimaryBank.Files
                .Where(f => string.IsNullOrWhiteSpace(filter) || f.Name.Contains(filter.Trim(), StringComparison.OrdinalIgnoreCase))
                .Select(f => new
                {
                    name = f.Name,
                    path = f.Path,
                    inProject = f.InProject ? true : (bool?)null,
                    events = f.IsLoaded ? f.Emevd.Events.Count : (int?)null,
                    modified = f.IsDirty ? true : (bool?)null
                })
                .ToList();

            return ToJson(new { count = files.Count, files });
        }, cancellationToken);
    }

    [McpServerTool(Name = "list_emevd_events", Title = "List the events of a script", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Lists the events in an event script file: ID, name, instruction count, parameter count and rest " +
                 "behaviour. Reads the file if needed.")]
    public static Task<string> ListEmevdEvents(
        [Description("File name from list_emevd_files, e.g. m10_00_00_00 or common_func.")] string file,
        [Description("Optional: only events whose ID or name contains this text.")] string filter = null,
        [Description("Optional: only events using this instruction (its name, or bank[id] such as 2003[66]).")] string instruction = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var (_, data, _) = RequireEmevdEditor(RequireProject());
            var wrapper = RequireFile(data.PrimaryBank, file);
            var (bank, id) = instruction == null ? (-1, -1) : RequireInstructionKey(data.Catalog, instruction);

            var events = wrapper.Emevd.Events
                .Where(e => string.IsNullOrWhiteSpace(filter)
                    || e.ID.ToString(CultureInfo.InvariantCulture).Contains(filter.Trim())
                    || (e.Name ?? "").Contains(filter.Trim(), StringComparison.OrdinalIgnoreCase))
                .Where(e => instruction == null || e.Instructions.Any(i => i.Bank == bank && i.ID == id))
                .Select(e => new
                {
                    id = e.ID,
                    name = NullIfEmpty(e.Name),
                    instructions = e.Instructions.Count,
                    parameters = e.Parameters.Count > 0 ? e.Parameters.Count : (int?)null,
                    rest = e.RestBehavior == EMEVD.Event.RestBehaviorType.Default ? null : e.RestBehavior.ToString()
                })
                .ToList();

            return ToJson(new { file = wrapper.Name, count = events.Count, events });
        }, cancellationToken);
    }

    [McpServerTool(Name = "get_emevd_event", Title = "Read an event", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("An event's instructions in order: index (used by set_emevd_args), bank[id], name, and args with their " +
                 "name, type and value (enum values by name). An arg filled from the event's parameters at run time " +
                 "shows 'param' (e.g. X0_4: source byte 0, 4 bytes); setting it changes only the default. Instructions " +
                 "whose bytes fit no known layout show raw hex.")]
    public static Task<string> GetEmevdEvent(
        [Description("File name from list_emevd_files.")] string file,
        [Description("Event ID from list_emevd_events.")] long eventId,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var (_, data, _) = RequireEmevdEditor(RequireProject());
            var wrapper = RequireFile(data.PrimaryBank, file);
            var ev = RequireEvent(wrapper, eventId);

            var instructions = ev.Instructions.Select((instr, index) =>
            {
                var def = data.Catalog?.Find(instr.Bank, instr.ID);
                var decoded = EmevdDecoded.Decode(def, instr);
                var substituted = ev.Parameters.Where(p => p.InstructionIndex == index).ToList();

                return new
                {
                    index,
                    key = $"{instr.Bank}[{instr.ID}]",
                    name = def?.HasName == true ? def.Name : null,
                    layer = instr.Layer,
                    args = decoded.Fits
                        ? decoded.Args.Select(a => new
                        {
                            name = EmevdFormat.ArgName(a),
                            type = EmevdDecoded.TypeName(a.Type),
                            value = EmevdFormat.Value(data.Catalog, a),
                            number = EmevdFormat.Value(data.Catalog, a) != EmevdFormat.RawValue(a) && !a.IsFloat ? EmevdFormat.RawValue(a) : null,
                            param = substituted.FirstOrDefault(p => p.TargetStartByte == a.Offset) is { } p
                                ? $"X{p.SourceStartByte}_{p.ByteCount}"
                                : null
                        }).ToList()
                        : null,
                    raw = decoded.Fits ? null : EmevdFormat.Hex(instr.ArgData),
                    problem = decoded.Fits ? null : decoded.Problem
                };
            }).ToList();

            return ToJson(new
            {
                file = wrapper.Name,
                id = ev.ID,
                name = NullIfEmpty(ev.Name),
                rest = ev.RestBehavior.ToString(),
                modified = wrapper.IsDirty ? true : (bool?)null,
                instructions
            });
        }, cancellationToken);
    }
    #endregion

    #region Edits
    [McpServerTool(Name = "set_emevd_args", Title = "Set instruction args", Destructive = true, Idempotent = true, OpenWorld = false)]
    [Description("Sets args of one instruction of an event, as one undoable edit. Args are named as get_emevd_event " +
                 "shows them (or by position, '0', '1', ...); values are numbers or enum value names. The instruction " +
                 "keeps its layout: this changes values, not which instruction it is.")]
    public static Task<string> SetEmevdArgs(
        [Description("File name from list_emevd_files.")] string file,
        [Description("Event ID from list_emevd_events.")] long eventId,
        [Description("Instruction index from get_emevd_event.")] int instructionIndex,
        [Description("Arg name (or position) to new value, e.g. {\"Event Flag ID\": \"11000800\", \"State\": \"ON\"}.")] Dictionary<string, string> args,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var (_, data, view) = RequireEmevdEditor(RequireProject());
            var wrapper = RequireFile(data.PrimaryBank, file);
            var ev = RequireEvent(wrapper, eventId);

            if (instructionIndex < 0 || instructionIndex >= ev.Instructions.Count)
                throw Error($"Event {ev.ID} has {ev.Instructions.Count} instructions; instructionIndex must be 0 to {ev.Instructions.Count - 1}.");

            if (args == null || args.Count == 0)
                throw Error("No args given.");

            var instr = ev.Instructions[instructionIndex];
            var def = data.Catalog?.Find(instr.Bank, instr.ID);
            var decoded = EmevdDecoded.Decode(def, instr);

            if (!decoded.Fits)
                throw Error($"Instruction {instructionIndex} ({instr.Bank}[{instr.ID}]) doesn't fit a known layout " +
                            $"({decoded.Problem}), so its args can't be set by name.");

            var actions = new List<EditorAction>();
            var changes = new List<object>();
            var substituted = ev.Parameters.Where(p => p.InstructionIndex == instructionIndex).ToList();

            foreach (var (key, text) in args)
            {
                var arg = RequireArg(decoded, key);
                var bytes = Encode(data.Catalog, arg, text);
                var oldText = EmevdFormat.Value(data.Catalog, arg);

                if (bytes.AsSpan().SequenceEqual(instr.ArgData.AsSpan(arg.Offset, arg.Size)))
                    continue;

                actions.Add(new EmevdArgChange(wrapper, instr, arg.Offset, bytes));
                changes.Add(new
                {
                    arg = EmevdFormat.ArgName(arg),
                    from = oldText,
                    to = text.Trim(),
                    note = substituted.Any(p => p.TargetStartByte == arg.Offset)
                        ? "This arg is filled from the event's parameters at run time; only its default changed."
                        : null
                });
            }

            if (actions.Count == 0)
                return ToJson(new { changed = 0, message = "The args already have these values." });

            view.Edit(actions.Count == 1 ? actions[0] : new CompoundAction(actions));

            return ToJson(new { file = wrapper.Name, eventId = ev.ID, instructionIndex, changed = changes.Count, changes });
        }, cancellationToken);
    }
    #endregion

    #region Structure edits
    [McpServerTool(Name = "insert_emevd_instruction", Title = "Insert an instruction", Destructive = true, Idempotent = false, OpenWorld = false)]
    [Description("Inserts one instruction into an event, as one undoable edit: either a new one from the game's instruction " +
                 "layouts ('instruction': its name or bank[id], required args at their defaults), or a copy of an existing " +
                 "instruction ('copyFromIndex', from this event or another event or file). 'args' then sets its values by " +
                 "name or position, as set_emevd_args does. It goes after the instruction at 'afterIndex' (-1: the top of " +
                 "the event); when that instruction heads a block (a skip or goto with the lines it covers) it goes after " +
                 "the whole block. Skip counts and parameters of the other lines are kept right. A copy keeps the " +
                 "parameters that fill its args only within the same event. Refused when the edit would add a problem " +
                 "the event didn't have (as the editor's Problems tool sees it).")]
    public static Task<string> InsertEmevdInstruction(
        [Description("File name from list_emevd_files.")] string file,
        [Description("Event ID from list_emevd_events.")] long eventId,
        [Description("Insert after this instruction index (from get_emevd_event); -1 for the top of the event.")] int afterIndex,
        [Description("For a new instruction: its name or bank[id], e.g. 2003[66] or 'Set Event Flag'. Leave out when copying.")] string instruction = null,
        [Description("For a copy: the index of the instruction to copy. Leave out (-1) for a new instruction.")] int copyFromIndex = -1,
        [Description("For a copy from another event: its ID. Default: this event.")] long? copyFromEventId = null,
        [Description("For a copy from another file: its name. Default: this file.")] string copyFromFile = null,
        [Description("Optional: arg name (or position) to value for the new instruction, e.g. {\"Target Event Flag ID\": \"1042360002\"}.")] Dictionary<string, string> args = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var (_, data, view) = RequireEmevdEditor(RequireProject());
            var catalog = data.Catalog;
            var wrapper = RequireFile(data.PrimaryBank, file);
            var ev = RequireEvent(wrapper, eventId);

            if (afterIndex < -1 || afterIndex >= ev.Instructions.Count)
                throw Error($"Event {ev.ID} has {ev.Instructions.Count} instructions; afterIndex must be -1 to {ev.Instructions.Count - 1}.");

            var isNew = !string.IsNullOrWhiteSpace(instruction);
            var isCopy = copyFromIndex >= 0;

            if (isNew == isCopy)
                throw Error("Give either 'instruction' (a new instruction) or 'copyFromIndex' (a copy of one), not both.");

            EmevdClipLine clip;
            string source;
            var droppedParams = 0;

            if (isNew)
            {
                var (bank, id) = RequireInstructionKey(catalog, instruction);
                var def = catalog?.Find(bank, id)
                    ?? throw Error($"{bank}[{id}] has no layout for this game, so it can't be made new; copy an existing one with copyFromIndex instead.");

                clip = EmevdStructureEdit.NewInstruction(def);
                source = $"new {bank}[{id}]";
            }
            else
            {
                var srcFile = string.IsNullOrWhiteSpace(copyFromFile) ? wrapper : RequireFile(data.PrimaryBank, copyFromFile);
                var srcEvent = ReferenceEquals(srcFile, wrapper) && copyFromEventId == null
                    ? ev
                    : RequireEvent(srcFile, copyFromEventId ?? eventId);

                if (copyFromIndex >= srcEvent.Instructions.Count)
                    throw Error($"Event {srcEvent.ID} has {srcEvent.Instructions.Count} instructions; copyFromIndex must be 0 to {srcEvent.Instructions.Count - 1}.");

                var instr = srcEvent.Instructions[copyFromIndex];
                clip = new EmevdClipLine
                {
                    Bank = instr.Bank,
                    ID = instr.ID,
                    Args = (byte[])(instr.ArgData ?? Array.Empty<byte>()).Clone(),
                    Layer = instr.Layer
                };

                var srcParams = srcEvent.Parameters.Where(p => p.InstructionIndex == copyFromIndex).ToList();

                // Parameters read the event's own parameter slots: they only mean the same thing within that event
                if (ReferenceEquals(srcEvent, ev))
                {
                    foreach (var p in srcParams)
                        clip.Params.Add((p.TargetStartByte, p.SourceStartByte, p.ByteCount, p.UnkID));
                }
                else
                {
                    droppedParams = srcParams.Count;
                }

                source = $"copy of {srcFile.Name} / {srcEvent.ID} [{copyFromIndex}] ({instr.Bank}[{instr.ID}])";
            }

            // Arg values, written into the new instruction before it goes in (so the whole insert is one undo step)
            var changes = new List<object>();

            if (args != null && args.Count > 0)
            {
                var def = catalog?.Find(clip.Bank, clip.ID);
                var decoded = EmevdDecoded.Decode(def, clip.Make());

                if (!decoded.Fits)
                    throw Error($"{clip.Bank}[{clip.ID}] doesn't fit a known layout ({decoded.Problem}), so its args can't be set by name.");

                foreach (var (key, text) in args)
                {
                    var arg = RequireArg(decoded, key);
                    Encode(catalog, arg, text).CopyTo(clip.Args, arg.Offset);
                    changes.Add(new
                    {
                        arg = EmevdFormat.ArgName(arg),
                        value = text.Trim(),
                        note = clip.Params.Any(p => p.Target == arg.Offset)
                            ? "This arg is filled from the event's parameters at run time; only its default changed."
                            : null
                    });
                }
            }

            var lines = new List<EmevdClipLine> { clip };

            var (newLines, warnings) = CommitStructure(data, view, wrapper, ev, "insert the instruction", (script, tree) =>
            {
                var nodes = new List<EmevdNode> { new EmevdNode { Kind = EmevdNodeKind.Line, Line = script.Lines.Count } };

                if (afterIndex < 0)
                {
                    tree.InsertRange(0, nodes);
                    return lines;
                }

                var unit = EmevdStructureEdit.UnitOf(script, tree, afterIndex);
                if (unit.List == null)
                    return null;

                unit.List.InsertRange(unit.Index + unit.Count, nodes);
                return lines;
            });

            return ToJson(new
            {
                file = wrapper.Name,
                eventId = ev.ID,
                inserted = source,
                instructionIndex = newLines.Count > 0 ? newLines[0] : -1,
                instructionCount = ev.Instructions.Count,
                args = changes.Count > 0 ? changes : null,
                note = droppedParams > 0
                    ? $"The source instruction had {droppedParams} parameter(s) from its own event; they weren't copied, so the copy uses its stored values."
                    : null,
                warnings = warnings.Count > 0 ? warnings : null
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "delete_emevd_instruction", Title = "Delete an instruction", Destructive = true, Idempotent = false, OpenWorld = false)]
    [Description("Deletes one instruction from an event, as one undoable edit. When it heads a block (a skip or goto with " +
                 "the lines it covers, or a condition of one) the whole block goes, as in the editor. Skip counts and " +
                 "parameters of the other lines are kept right; the instruction's own parameters go with it. Refused when " +
                 "the edit would add a problem the event didn't have (e.g. a goto losing its label).")]
    public static Task<string> DeleteEmevdInstruction(
        [Description("File name from list_emevd_files.")] string file,
        [Description("Event ID from list_emevd_events.")] long eventId,
        [Description("Instruction index from get_emevd_event.")] int instructionIndex,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var (_, data, view) = RequireEmevdEditor(RequireProject());
            var wrapper = RequireFile(data.PrimaryBank, file);
            var ev = RequireEvent(wrapper, eventId);

            if (instructionIndex < 0 || instructionIndex >= ev.Instructions.Count)
                throw Error($"Event {ev.ID} has {ev.Instructions.Count} instructions; instructionIndex must be 0 to {ev.Instructions.Count - 1}.");

            var oldCount = ev.Instructions.Count;
            var instr = ev.Instructions[instructionIndex];

            var (_, warnings) = CommitStructure(data, view, wrapper, ev, "delete the instruction", (script, tree) =>
                EmevdStructureEdit.DeleteMany(script, tree, EmevdStructureEdit.UnitLeads(script, tree, new[] { instructionIndex }))
                    ? new List<EmevdClipLine>()
                    : null);

            return ToJson(new
            {
                file = wrapper.Name,
                eventId = ev.ID,
                deleted = $"{instr.Bank}[{instr.ID}] at {instructionIndex}",
                instructionsRemoved = oldCount - ev.Instructions.Count,
                instructionCount = ev.Instructions.Count,
                warnings = warnings.Count > 0 ? warnings : null
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "add_emevd_event", Title = "Add an event", Destructive = false, Idempotent = false, OpenWorld = false)]
    [Description("Adds an event to a file, as one undoable edit: an empty one, or a copy of an existing event (its " +
                 "instructions and parameters) from this file or another. It is placed in ID order. A new event does " +
                 "nothing until something starts it: add an Initialize Event instruction (2000[0]) to event 0 or 50 " +
                 "with insert_emevd_instruction.")]
    public static Task<string> AddEmevdEvent(
        [Description("File name from list_emevd_files.")] string file,
        [Description("ID for the new event. Must not be in use in the file.")] long eventId,
        [Description("Optional: ID of an event to copy.")] long? copyFromEventId = null,
        [Description("Optional: file to copy from. Default: this file.")] string copyFromFile = null,
        [Description("For an empty event: 'Default', 'Restart' or 'End' (what it does when the player rests). Default 'Default'.")] string restBehavior = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var (_, data, view) = RequireEmevdEditor(RequireProject());
            var wrapper = RequireFile(data.PrimaryBank, file);

            if (eventId < 0)
                throw Error("eventId must be 0 or more.");

            if (wrapper.FindEvent(eventId) != null)
                throw Error($"{wrapper.Name} already has event {eventId}. Next free ID from there: {EmevdEventOps.NextFreeId(wrapper.Emevd.Events, eventId)}.");

            EMEVD.Event ev;
            string source;

            if (copyFromEventId != null)
            {
                var srcFile = string.IsNullOrWhiteSpace(copyFromFile) ? wrapper : RequireFile(data.PrimaryBank, copyFromFile);
                var src = RequireEvent(srcFile, copyFromEventId.Value);
                ev = EmevdEventOps.Copy(src, eventId);
                source = $"copy of {srcFile.Name} / {src.ID}";
            }
            else
            {
                var rest = EMEVD.Event.RestBehaviorType.Default;

                if (!string.IsNullOrWhiteSpace(restBehavior)
                    && !Enum.TryParse(restBehavior.Trim(), true, out rest))
                    throw Error($"'{restBehavior}' is not a rest behaviour; use Default, Restart or End.");

                ev = new EMEVD.Event(eventId, rest);
                source = "empty";
            }

            var events = wrapper.Emevd.Events;
            var index = events.FindIndex(e => e.ID > eventId);
            view.Edit(EmevdEventListChange.Insert(wrapper, ev, index < 0 ? events.Count : index));

            return ToJson(new
            {
                file = wrapper.Name,
                eventId = ev.ID,
                added = source,
                rest = ev.RestBehavior.ToString(),
                instructionCount = ev.Instructions.Count
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "delete_emevd_event", Title = "Delete an event", Destructive = true, Idempotent = false, OpenWorld = false)]
    [Description("Deletes an event from a file, as one undoable edit. Instructions in the file that start it are left in " +
                 "place, and counted in the result.")]
    public static Task<string> DeleteEmevdEvent(
        [Description("File name from list_emevd_files.")] string file,
        [Description("Event ID from list_emevd_events.")] long eventId,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var (_, data, view) = RequireEmevdEditor(RequireProject());
            var wrapper = RequireFile(data.PrimaryBank, file);
            var ev = RequireEvent(wrapper, eventId);

            var events = wrapper.Emevd.Events;
            var index = events.IndexOf(ev);
            var calls = events.Sum(e => EmevdEventOps.CallLines(EmevdScript.Build(data.Catalog, e), ev.ID).Count);

            view.Edit(EmevdEventListChange.Remove(wrapper, ev));

            if (ReferenceEquals(view.Selection.SelectedEvent, ev))
                view.Selection.SelectEvent(events.Count > 0 ? events[Math.Min(index, events.Count - 1)] : null);

            return ToJson(new
            {
                file = wrapper.Name,
                deletedEventId = eventId,
                callsLeft = calls,
                note = calls > 0 ? $"{calls} instruction(s) in {wrapper.Name} still start event {eventId}; remove them with delete_emevd_instruction if they're no longer wanted." : null
            });
        }, cancellationToken);
    }

    /// <summary>
    /// A structural edit the way the editor's own commands make it (EmevdStructureEditor.Commit): the edit runs on a copy
    /// of the structured tree, EmevdStructureEdit.Apply works out the new event, and it's refused when a skip overflows or
    /// the event gets a problem its old lines didn't have. Then it goes through the view's undo stack. Returns the indices
    /// of the new lines and the problems found on them (new lines are the caller's work, so they warn rather than refuse).
    /// </summary>
    private static (List<int> NewLines, List<string> Warnings) CommitStructure(EmevdData data, EmevdEditorView view,
        EmevdFileWrapper wrapper, EMEVD.Event ev, string what, Func<EmevdScript, List<EmevdNode>, List<EmevdClipLine>> edit)
    {
        var catalog = data.Catalog;
        var script = EmevdScript.Build(catalog, ev);
        var tree = EmevdStructureEdit.CopyTree(EmevdStructure.Decompile(script));

        var added = edit(script, tree)
            ?? throw Error($"Couldn't {what}: the line isn't part of the event's structure.");

        var result = EmevdStructureEdit.Apply(catalog, script, tree, added);

        if (result.Overflows.Count > 0)
        {
            var (line, count) = result.Overflows[0];
            throw Error($"Couldn't {what}: the skip at line {line} would need to skip {count} lines, more than its count arg can hold.");
        }

        var bank = data.PrimaryBank;
        EMEVD.Event Find(long id) => bank?.ResolveEvent(wrapper, id).ev;

        var old = ev.Instructions.ToHashSet(ReferenceEqualityComparer.Instance);
        var newLines = Enumerable.Range(0, result.Instructions.Count).Where(i => !old.Contains(result.Instructions[i])).ToList();
        var newSet = newLines.ToHashSet();

        var before = EmevdChecks.Run(script, Find).GroupBy(p => p.Kind).ToDictionary(g => g.Key, g => g.Count());
        var after = EmevdChecks.Run(EmevdScript.Build(catalog, Preview(ev, result)), Find);

        var worse = after.Where(p => !newSet.Contains(p.Line)).GroupBy(p => p.Kind)
            .Where(g => g.Count() > before.GetValueOrDefault(g.Key))
            .Select(g => $"{g.Key}: {string.Join("; ", g.Select(p => $"line {p.Line} {p.Detail}"))}")
            .ToList();

        if (worse.Count > 0)
            throw Error($"Couldn't {what}: it would add problems to event {ev.ID}: {string.Join(" | ", worse)}.");

        var warnings = after.Where(p => newSet.Contains(p.Line)).Select(p => $"{p.Kind} at line {p.Line}: {p.Detail}").ToList();

        view.Edit(new EmevdStructureChange(wrapper, ev, result));

        return (newLines, warnings);
    }

    /// <summary>The edited event on cloned instructions, for checking without changing anything (as EmevdStructureEditor.Preview)</summary>
    private static EMEVD.Event Preview(EMEVD.Event ev, EmevdEditResult result)
    {
        var clones = new Dictionary<EMEVD.Instruction, EMEVD.Instruction>(ReferenceEqualityComparer.Instance);
        foreach (var i in result.Instructions)
            clones[i] = new EMEVD.Instruction(i.Bank, i.ID, (byte[])(i.ArgData ?? Array.Empty<byte>()).Clone()) { Layer = i.Layer };

        foreach (var (instr, offset, bytes) in result.Patches)
            bytes.CopyTo(clones[instr].ArgData, offset);

        return new EMEVD.Event(ev.ID, ev.RestBehavior)
        {
            Instructions = result.Instructions.Select(i => clones[i]).ToList(),
            Parameters = result.Parameters,
        };
    }
    #endregion

    #region Selection
    [McpServerTool(Name = "select_emevd_event", Title = "Show an event", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Selects an event (and optionally an instruction) in the EMEVD Editor, to show it to the user. Changes no data.")]
    public static Task<string> SelectEmevdEvent(
        [Description("File name from list_emevd_files.")] string file,
        [Description("Event ID from list_emevd_events.")] long eventId,
        [Description("Optional: instruction index to select.")] int instructionIndex = -1,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var (_, data, view) = RequireEmevdEditor(RequireProject());
            var wrapper = RequireFile(data.PrimaryBank, file);
            var ev = RequireEvent(wrapper, eventId);

            view.Selection.JumpTo(wrapper, ev, instructionIndex >= 0 && instructionIndex < ev.Instructions.Count ? instructionIndex : -1);
            view.Selection.ScrollToEvent = true;
            view.Selection.ScrollToInstruction = instructionIndex >= 0;

            return ToJson(new { selected = $"{wrapper.Name} / {ev.ID}", note = "Shown in the EMEVD Editor." });
        }, cancellationToken);
    }
    #endregion

    #region Lookups
    public static (EmevdEditorScreen Editor, EmevdData Data, EmevdEditorView View) RequireEmevdEditor(ProjectEntry project)
    {
        var editor = project.Handler?.EmevdEditor;
        var data = project.Handler?.EmevdData;

        if (editor == null || data?.PrimaryBank == null)
            throw Error("The EMEVD Editor is not enabled for this project.");

        var view = editor.ViewHandler?.ActiveView
            ?? throw Error("The EMEVD Editor has no open view.");

        return (editor, data, view);
    }

    internal static EmevdFileWrapper RequireFile(EmevdBank bank, string file)
    {
        if (string.IsNullOrWhiteSpace(file))
            throw Error("A file name is required (e.g. m10_00_00_00). Use list_emevd_files to see them.");

        var name = System.IO.Path.GetFileName(file.Trim().Replace('\\', '/'));
        foreach (var e in new[] { ".dcx", ".emevd" })
            if (name.EndsWith(e, StringComparison.OrdinalIgnoreCase))
                name = name[..^e.Length];

        var wrapper = bank.FindFile(name)
            ?? throw Error($"Event script file '{file}' not found. Use list_emevd_files to see the names.");

        if (!wrapper.EnsureLoaded())
            throw Error($"{wrapper.Name} could not be read: {wrapper.LoadError ?? "see the Smithbox log"}.");

        return wrapper;
    }

    internal static EMEVD.Event RequireEvent(EmevdFileWrapper wrapper, long eventId)
    {
        return wrapper.FindEvent(eventId)
            ?? throw Error($"{wrapper.Name} has no event {eventId}. Use list_emevd_events to see them.");
    }

    private static (int Bank, int Id) RequireInstructionKey(EmevdCatalog catalog, string instruction)
    {
        var s = instruction.Trim();
        var open = s.IndexOf('[');

        if (open > 0 && s.EndsWith(']')
            && int.TryParse(s[..open], NumberStyles.Integer, CultureInfo.InvariantCulture, out var b)
            && int.TryParse(s[(open + 1)..^1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var i))
            return (b, i);

        var def = catalog?.Classes.Values.SelectMany(c => c.Instructions.Values)
            .FirstOrDefault(d => string.Equals(d.Name, s, StringComparison.OrdinalIgnoreCase));

        return def != null ? (def.Bank, def.ID) : throw Error($"Instruction '{s}' not found; give its name or bank[id], e.g. 2003[66].");
    }

    private static EmevdArg RequireArg(EmevdDecoded decoded, string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw Error("An arg name is required.");

        var k = key.Trim();

        if (int.TryParse(k, NumberStyles.Integer, CultureInfo.InvariantCulture, out var position))
        {
            if (position < 0 || position >= decoded.Args.Count)
                throw Error($"The instruction has {decoded.Args.Count} args; position must be 0 to {decoded.Args.Count - 1}.");
            return decoded.Args[position];
        }

        var matches = decoded.Args.Where(a => string.Equals(EmevdFormat.ArgName(a), k, StringComparison.OrdinalIgnoreCase)
                                              || string.Equals(a.Def.Name, k, StringComparison.OrdinalIgnoreCase)).ToList();

        if (matches.Count == 0)
            throw Error($"The instruction has no arg '{k}'. Args: {string.Join(", ", decoded.Args.Select(EmevdFormat.ArgName))}.");

        return matches[0];
    }

    private static byte[] Encode(EmevdCatalog catalog, EmevdArg arg, string text)
    {
        if (text == null)
            throw Error($"No value given for {EmevdFormat.ArgName(arg)}.");

        var s = text.Trim();

        if (arg.IsFloat)
        {
            if (!float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var f))
                throw Error($"'{text}' is not a number for {EmevdFormat.ArgName(arg)}.");
            return EmevdDecoded.EncodeFloat(f);
        }

        long value;

        if (!long.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
        {
            // An enum value by name
            var e = catalog?.FindEnum(arg.Def.EnumKey);
            var matches = e?.Values.Where(v => string.Equals(v.Value, s, StringComparison.OrdinalIgnoreCase)).ToList();

            if (matches == null || matches.Count == 0)
                throw Error(e == null
                    ? $"'{text}' is not a number for {EmevdFormat.ArgName(arg)}."
                    : $"'{text}' is not a value of {EmevdFormat.ArgName(arg)}. Values: {string.Join(", ", e.Values.Values.Take(30))}.");

            value = matches[0].Key;
        }

        if (!EmevdDecoded.EncodeInt(arg.Type, value, out var bytes))
        {
            var (min, max) = EmevdDecoded.Range(arg.Type);
            throw Error($"{value} is out of range for {EmevdFormat.ArgName(arg)} ({EmevdDecoded.TypeName(arg.Type)}: {min} to {max}).");
        }

        return bytes;
    }

    private static string NullIfEmpty(string s) => string.IsNullOrWhiteSpace(s) ? null : s;
    #endregion
}
