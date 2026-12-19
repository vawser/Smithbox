using ModelContextProtocol.Server;
using SoulsFormats;
using StudioCore.Application;
using StudioCore.Editors.EsdEditor;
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
/// MCP tools for the ESD Editor (state machines: talk, menu, character and event scripts). Expressions (condition
/// tests and command args) are read and written as the editor's own expression text (EsdExprText), so they round-trip
/// through its compiler; Recompile keeps the original bytes wherever the expression is unchanged. Edits are
/// EsdEditActions on the active view's ActionManager, with the same Demon's Souls (DLSE) check the editor runs.
/// </summary>
[McpServerToolType]
public static class McpEsdTools
{
    #region Files
    [McpServerTool(Name = "list_esd_files", Title = "List state machine files", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Lists the project's ESD files (binders such as t000000.talkesdbnd, or loose .esd files): name (used by " +
                 "the other ESD tools), kind (Talk, Menu, Chr, AI, Event, Other), the ESD count once read, and unsaved changes.")]
    public static Task<string> ListEsdFiles(
        [Description("Optional: only files whose name contains this text.")] string filter = null,
        [Description("Optional: only this kind (Talk, Menu, Chr, AI, Event, Other).")] string kind = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var (_, data, _) = RequireEsdEditor(RequireProject());

            var files = data.PrimaryBank.Containers
                .Where(c => string.IsNullOrWhiteSpace(filter) || c.Name.Contains(filter.Trim(), StringComparison.OrdinalIgnoreCase))
                .Where(c => string.IsNullOrWhiteSpace(kind) || string.Equals(c.Kind.ToString(), kind.Trim(), StringComparison.OrdinalIgnoreCase))
                .Select(c => new
                {
                    name = c.Name,
                    kind = c.Kind.ToString(),
                    binder = c.IsBinder ? true : (bool?)null,
                    inProject = c.InProject ? true : (bool?)null,
                    esds = c.IsLoaded ? c.Files.Count : (int?)null,
                    modified = c.IsDirty ? true : (bool?)null
                })
                .ToList();

            return ToJson(new { count = files.Count, files });
        }, cancellationToken);
    }

    [McpServerTool(Name = "get_esd", Title = "Read a state machine", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Without machine: the file's ESDs and each one's machines (ID, label, name, state count). With machine: " +
                 "every state with its entry/exit/while commands and its conditions (test expression, target state, " +
                 "pass commands, sub-conditions). Each condition has a path ('0', '0.1' for a sub-condition) used by " +
                 "set_esd_condition. Expressions are in the editor's text form, e.g. GetEventFlag(1234) == 1.")]
    public static Task<string> GetEsd(
        [Description("File name from list_esd_files.")] string file,
        [Description("Optional: the ESD in a binder (its name); default the first.")] string esd = null,
        [Description("Optional: machine ID (as get_esd lists it; sub-machines as x1, x2...).")] string machine = null,
        [Description("Optional: only this state ID.")] long? state = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var (_, data, _) = RequireEsdEditor(RequireProject());
            var container = RequireContainer(data.PrimaryBank, file);
            var wrapper = RequireEsd(container, esd);
            var cat = data.Catalog?.For(wrapper.Kind);

            if (string.IsNullOrWhiteSpace(machine))
            {
                return ToJson(new
                {
                    file = container.Name,
                    esds = container.Files.Select(f => f.Name).ToList(),
                    esd = wrapper.Name,
                    machines = wrapper.Esd.StateGroups.OrderBy(m => m.Key).Select(m => new
                    {
                        id = EsdLayout.MachineLabel(m.Key),
                        name = NullIfEmpty(EsdFormat.MachineName(wrapper, m.Key)),
                        states = m.Value.Count
                    })
                });
            }

            var (machineId, states) = RequireMachine(wrapper, machine);
            var shared = EsdLayout.ReferenceCounts(states);

            var stateList = states.OrderBy(s => s.Key)
                .Where(s => state == null || s.Key == state.Value)
                .Select(s => new
                {
                    id = s.Key,
                    name = wrapper.StateNames.TryGetValue((machineId, s.Key), out var n) && !string.IsNullOrEmpty(n) ? n : null,
                    entry = Commands(cat, s.Value.EntryCommands),
                    exit = Commands(cat, s.Value.ExitCommands),
                    @while = Commands(cat, s.Value.WhileCommands),
                    conditions = s.Value.Conditions.Select((c, i) => Condition(cat, c, i.ToString(CultureInfo.InvariantCulture), shared)).ToList()
                })
                .ToList();

            if (state != null && stateList.Count == 0)
                throw Error($"Machine {EsdLayout.MachineLabel(machineId)} has no state {state}.");

            return ToJson(new { file = container.Name, esd = wrapper.Name, machine = EsdLayout.MachineLabel(machineId), states = stateList });
        }, cancellationToken);
    }
    #endregion

    #region Edits
    [McpServerTool(Name = "set_esd_condition", Title = "Edit an ESD condition", Destructive = true, Idempotent = true, OpenWorld = false)]
    [Description("Changes a condition of a state, as one undoable edit: its test expression (editor text form, e.g. " +
                 "'GetEventFlag(1234) == 1 && f57(0) != 1'), and/or the state it goes to ('none' for a condition that " +
                 "only leads to sub-conditions). A condition shared by several states changes in all of them.")]
    public static Task<string> SetEsdCondition(
        [Description("File name from list_esd_files.")] string file,
        [Description("Machine ID.")] string machine,
        [Description("State ID.")] long state,
        [Description("Condition path from get_esd, e.g. '0' or '0.1'.")] string condition,
        [Description("Optional: the new test expression.")] string test = null,
        [Description("Optional: the new target state ID, or 'none'.")] string target = null,
        [Description("Optional: the ESD in a binder; default the first.")] string esd = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var (_, data, view) = RequireEsdEditor(RequireProject());
            var container = RequireContainer(data.PrimaryBank, file);
            var wrapper = RequireEsd(container, esd);
            var cat = data.Catalog?.For(wrapper.Kind);
            var (machineId, states) = RequireMachine(wrapper, machine);
            var s = RequireState(states, machineId, state);
            var c = RequireCondition(s, condition);

            if (test == null && target == null)
                throw Error("Nothing to change: pass test and/or target.");

            var ops = new List<IEsdOp>();
            var changes = new List<object>();

            if (test != null)
            {
                var bytes = EsdExprText.Recompile(c.Evaluator, test, cat, out var error);
                if (bytes == null || error != null)
                    throw Error($"The test doesn't compile: {error?.Message ?? "unknown error"} (at character {error?.Position ?? 0}).");

                if (!bytes.AsSpan().SequenceEqual(c.Evaluator))
                {
                    ops.Add(new EsdSetOp<byte[]>(() => c.Evaluator, v => c.Evaluator = v, bytes));
                    changes.Add(new { field = "test", from = Expr(cat, c.Evaluator), to = Expr(cat, bytes) });
                }
            }

            if (target != null)
            {
                long? newTarget;

                if (string.Equals(target.Trim(), "none", StringComparison.OrdinalIgnoreCase))
                    newTarget = null;
                else if (long.TryParse(target.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var t))
                    newTarget = states.ContainsKey(t) ? t : throw Error($"Machine {EsdLayout.MachineLabel(machineId)} has no state {t}.");
                else
                    throw Error("target must be a state ID or 'none'.");

                if (newTarget != c.TargetState)
                {
                    ops.Add(new EsdSetOp<long?>(() => c.TargetState, v => c.TargetState = v, newTarget));
                    changes.Add(new { field = "target", from = c.TargetState?.ToString(CultureInfo.InvariantCulture) ?? "none", to = newTarget?.ToString(CultureInfo.InvariantCulture) ?? "none" });
                }
            }

            if (ops.Count == 0)
                return ToJson(new { changed = 0, message = "The condition already has these values." });

            Execute(view, container, wrapper, ops, "MCP condition edit");

            var sharedBy = EsdLayout.ReferenceCounts(states).TryGetValue(c, out var count) && count > 1 ? count : (int?)null;

            return ToJson(new { file = container.Name, machine = EsdLayout.MachineLabel(machineId), state, condition, changed = changes.Count, changes, sharedBy });
        }, cancellationToken);
    }

    [McpServerTool(Name = "set_esd_command_args", Title = "Edit ESD command args", Destructive = true, Idempotent = true, OpenWorld = false)]
    [Description("Sets args of one command, as one undoable edit. The command is in a state's 'entry', 'exit' or 'while' " +
                 "list, or a condition's 'pass' list (give the condition path). Args are by position ('0', '1', ...) and " +
                 "take expressions in the editor's text form (usually a number).")]
    public static Task<string> SetEsdCommandArgs(
        [Description("File name from list_esd_files.")] string file,
        [Description("Machine ID.")] string machine,
        [Description("State ID.")] long state,
        [Description("'entry', 'exit', 'while' or 'pass'.")] string list,
        [Description("Command index in that list (from get_esd).")] int command,
        [Description("Arg position to new expression, e.g. {\"0\": \"10010100\", \"2\": \"1\"}.")] Dictionary<string, string> args,
        [Description("For 'pass': the condition path, e.g. '0'.")] string condition = null,
        [Description("Optional: the ESD in a binder; default the first.")] string esd = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var (_, data, view) = RequireEsdEditor(RequireProject());
            var container = RequireContainer(data.PrimaryBank, file);
            var wrapper = RequireEsd(container, esd);
            var cat = data.Catalog?.For(wrapper.Kind);
            var (machineId, states) = RequireMachine(wrapper, machine);
            var s = RequireState(states, machineId, state);

            var commands = list?.Trim().ToLowerInvariant() switch
            {
                "entry" => s.EntryCommands,
                "exit" => s.ExitCommands,
                "while" => s.WhileCommands,
                "pass" => RequireCondition(s, condition ?? throw Error("'pass' needs the condition path.")).PassCommands,
                _ => throw Error("list must be 'entry', 'exit', 'while' or 'pass'.")
            };

            if (command < 0 || command >= commands.Count)
                throw Error($"That list has {commands.Count} commands; command must be 0 to {commands.Count - 1}.");

            if (args == null || args.Count == 0)
                throw Error("No args given.");

            var cmd = commands[command];
            var ops = new List<IEsdOp>();
            var changes = new List<object>();

            foreach (var (key, text) in args)
            {
                if (!int.TryParse(key?.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var index) || index < 0 || index >= cmd.Arguments.Count)
                    throw Error($"Arg '{key}' must be a position from 0 to {cmd.Arguments.Count - 1}.");

                var bytes = EsdExprText.Recompile(cmd.Arguments[index], text ?? "", cat, out var error);
                if (bytes == null || error != null)
                    throw Error($"Arg {index} doesn't compile: {error?.Message ?? "unknown error"} (at character {error?.Position ?? 0}).");

                if (bytes.AsSpan().SequenceEqual(cmd.Arguments[index]))
                    continue;

                var i = index;
                ops.Add(new EsdSetOp<byte[]>(() => cmd.Arguments[i], v => cmd.Arguments[i] = v, bytes));
                changes.Add(new { arg = index, from = Expr(cat, cmd.Arguments[index]), to = Expr(cat, bytes) });
            }

            if (ops.Count == 0)
                return ToJson(new { changed = 0, message = "The args already have these values." });

            Execute(view, container, wrapper, ops, "MCP command edit");

            return ToJson(new
            {
                file = container.Name,
                machine = EsdLayout.MachineLabel(machineId),
                state,
                command = EsdFormat.CommandName(cat, cmd),
                changed = changes.Count,
                changes
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "select_esd_state", Title = "Show an ESD state", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Selects a machine (and optionally a state) in the ESD Editor, to show it to the user. Changes no data.")]
    public static Task<string> SelectEsdState(
        [Description("File name from list_esd_files.")] string file,
        [Description("Machine ID.")] string machine,
        [Description("Optional: state ID.")] long? state = null,
        [Description("Optional: the ESD in a binder; default the first.")] string esd = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var (_, data, view) = RequireEsdEditor(RequireProject());
            var container = RequireContainer(data.PrimaryBank, file);
            var wrapper = RequireEsd(container, esd);
            var (machineId, states) = RequireMachine(wrapper, machine);

            view.Selection.SelectFile(wrapper);
            view.Selection.SelectMachine(machineId);
            view.FileList.ScrollToSelection = true;

            if (state != null)
                view.Selection.SelectItem(RequireState(states, machineId, state.Value), state.Value);

            return ToJson(new { selected = $"{container.Name} / {wrapper.Name} / {EsdLayout.MachineLabel(machineId)}{(state != null ? $" / {state}" : "")}", note = "Shown in the ESD Editor." });
        }, cancellationToken);
    }
    #endregion

    #region Lookups
    public static (EsdEditorScreen Editor, EsdData Data, EsdEditorView View) RequireEsdEditor(ProjectEntry project)
    {
        var editor = project.Handler?.EsdEditor;
        var data = project.Handler?.EsdData;

        if (editor == null || data?.PrimaryBank == null)
            throw Error("The ESD Editor is not enabled for this project.");

        var view = editor.ViewHandler?.ActiveView
            ?? throw Error("The ESD Editor has no open view.");

        return (editor, data, view);
    }

    internal static EsdContainer RequireContainer(EsdBank bank, string file)
    {
        if (string.IsNullOrWhiteSpace(file))
            throw Error("A file name is required. Use list_esd_files to see them.");

        var name = System.IO.Path.GetFileName(file.Trim().Replace('\\', '/'));
        if (name.EndsWith(".dcx", StringComparison.OrdinalIgnoreCase))
            name = name[..^4];

        var container = bank.FindContainer(name)
            ?? bank.Containers.FirstOrDefault(c => string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase))
            ?? throw Error($"ESD file '{file}' not found. Use list_esd_files to see the names.");

        if (!container.EnsureLoaded())
            throw Error($"{container.Name} could not be read: {container.LoadError ?? "see the Smithbox log"}.");

        return container;
    }

    internal static EsdFileWrapper RequireEsd(EsdContainer container, string esd)
    {
        if (container.Files.Count == 0)
            throw Error($"{container.Name} holds no ESDs.");

        var wrapper = string.IsNullOrWhiteSpace(esd)
            ? container.Files[0]
            : container.Files.FirstOrDefault(f => string.Equals(f.Name, esd.Trim(), StringComparison.OrdinalIgnoreCase)
                                                  || string.Equals(f.EntryName, esd.Trim(), StringComparison.OrdinalIgnoreCase))
              ?? throw Error($"{container.Name} has no ESD '{esd}'. ESDs: {string.Join(", ", container.Files.Select(f => f.Name).Take(30))}.");

        if (wrapper.Esd == null)
            throw Error($"{wrapper.Name} could not be read: {wrapper.LoadError ?? "see the Smithbox log"}.");

        return wrapper;
    }

    internal static (long Id, Dictionary<long, ESD.State> States) RequireMachine(EsdFileWrapper wrapper, string machine)
    {
        if (string.IsNullOrWhiteSpace(machine))
            throw Error("A machine ID is required. Use get_esd without machine to see them.");

        var m = machine.Trim();
        var id = wrapper.Esd.StateGroups.Keys.FirstOrDefault(k => EsdLayout.MachineLabel(k) == m, long.MinValue);

        if (id == long.MinValue && long.TryParse(m, NumberStyles.Integer, CultureInfo.InvariantCulture, out var raw) && wrapper.Esd.StateGroups.ContainsKey(raw))
            id = raw;

        if (id == long.MinValue)
            throw Error($"{wrapper.Name} has no machine '{m}'. Machines: {string.Join(", ", wrapper.Esd.StateGroups.Keys.OrderBy(k => k).Select(EsdLayout.MachineLabel).Take(40))}.");

        return (id, wrapper.Esd.StateGroups[id]);
    }

    internal static ESD.State RequireState(Dictionary<long, ESD.State> states, long machineId, long state)
    {
        return states.TryGetValue(state, out var s) ? s : throw Error($"Machine {EsdLayout.MachineLabel(machineId)} has no state {state}.");
    }

    private static ESD.Condition RequireCondition(ESD.State state, string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw Error("A condition path is required (e.g. '0' or '0.1').");

        var list = state.Conditions;
        ESD.Condition current = null;

        foreach (var part in path.Trim().Split('.'))
        {
            if (!int.TryParse(part, NumberStyles.Integer, CultureInfo.InvariantCulture, out var i) || i < 0 || i >= list.Count)
                throw Error($"Condition path '{path}' doesn't exist in this state. Use get_esd to see the paths.");

            current = list[i];
            list = current.Subconditions;
        }

        return current;
    }

    internal static void Execute(EsdEditorView view, EsdContainer container, EsdFileWrapper wrapper, List<IEsdOp> ops, string description)
    {
        var op = ops.Count == 1 ? ops[0] : new EsdCompoundOp(ops);
        var action = new EsdEditAction(container, op, description) { File = wrapper };

        // As the editor's Flush does: a Demon's Souls edit that leaves something DLSE can't hold is refused
        if (wrapper.IsDlse)
        {
            var before = EsdDlseConvert.Problems(wrapper.Esd);
            op.Do();
            var after = EsdDlseConvert.Problems(wrapper.Esd);
            op.Undo();

            if (after.Count > before.Count)
            {
                var problem = after.FirstOrDefault(p => !before.Contains(p)) ?? after[^1];
                throw Error($"Demon's Souls can't hold this edit: {EsdEditCommands.DesProblemText(problem)}");
            }
        }

        view.ActionManager.ExecuteAction(action);
    }

    private static string Expr(EsdKindCatalog cat, byte[] code)
    {
        if (code == null)
            return null;

        try
        {
            return EsdExprText.Format(EsdExpr.Decode(code), cat);
        }
        catch (Exception)
        {
            return "hex:" + EsdFormat.Hex(code);
        }
    }

    private static List<object> Commands(EsdKindCatalog cat, List<ESD.CommandCall> commands)
    {
        if (commands == null || commands.Count == 0)
            return null;

        return commands.Select((c, i) => (object)new
        {
            index = i,
            command = EsdFormat.CommandName(cat, c),
            key = $"{c.CommandBank}:{c.CommandID}",
            args = c.Arguments.Select(a => Expr(cat, a)).ToList()
        }).ToList();
    }

    private static object Condition(EsdKindCatalog cat, ESD.Condition c, string path, Dictionary<ESD.Condition, int> shared)
    {
        return new
        {
            path,
            test = Expr(cat, c.Evaluator),
            target = c.TargetState,
            sharedBy = shared.TryGetValue(c, out var n) && n > 1 ? n : (int?)null,
            pass = Commands(cat, c.PassCommands),
            sub = c.Subconditions?.Count > 0
                ? c.Subconditions.Select((s, i) => Condition(cat, s, $"{path}.{i}", shared)).ToList()
                : null
        };
    }

    private static string NullIfEmpty(string s) => string.IsNullOrWhiteSpace(s) ? null : s;
    #endregion
}
