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

    private static EmevdFileWrapper RequireFile(EmevdBank bank, string file)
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

    private static EMEVD.Event RequireEvent(EmevdFileWrapper wrapper, long eventId)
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
