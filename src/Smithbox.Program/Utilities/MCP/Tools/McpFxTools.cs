using ModelContextProtocol.Server;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Editors.FxEditor;
using StudioCore.Editors.FxEditor.Model;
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
/// MCP tools for the FX Editor, P6 of Claude/Documentation/MCP Analysis.md §11. They work on the editor's
/// format-neutral effect model (FXR3, DLSE and FXR1 alike), so one address scheme covers every game:
/// <c>r</c> is the root node, <c>r/0/2</c> a child by index, <c>r/0/2#3</c> a node's action, <c>r/0/2@1#3</c> an
/// action of the node's config 1 (FXR3), and <c>s1#3</c> an action of state 1 (DLSE). Value edits are
/// FxEditValueActions on the active view's ActionManager, as the Inspector makes them.
/// </summary>
[McpServerToolType]
public static class McpFxTools
{
    private const int MaxNodesListed = 300;

    #region Read
    [McpServerTool(Name = "list_effects", Title = "List effects", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Lists the project's effects (SFX): ID, name (the Particles alias), the binders holding it, whether it " +
                 "has unsaved changes and how it differs from the game's files. The first call waits for the effect " +
                 "index to be built.")]
    public static Task<string> ListEffects(
        [Description("Optional: only IDs or names containing this text.")] string filter = null,
        [Description("Optional: only effects that differ from the game's files.")] bool changedOnly = false,
        [Description("Skip this many. Default 0.")] int offset = 0,
        [Description("At most this many. Default 200.")] int limit = 200,
        CancellationToken cancellationToken = default)
    {
        return WhenIndexed((_, data, _) =>
        {
            var f = filter?.Trim();
            var entries = data.Bank.Entries.Values
                .Where(e => string.IsNullOrEmpty(f)
                            || e.Id.ToString(CultureInfo.InvariantCulture).Contains(f, StringComparison.Ordinal)
                            || e.Alias?.Contains(f, StringComparison.OrdinalIgnoreCase) == true)
                .Where(e => !changedOnly || e.CombinedVanilla != FxVanillaState.Same)
                .ToList();

            var page = entries.Skip(Math.Max(0, offset)).Take(Math.Clamp(limit, 1, 1000)).Select(e => new
            {
                id = e.Id,
                name = string.IsNullOrEmpty(e.Alias) ? null : e.Alias,
                binders = e.AllVersions.SelectMany(v => v.Binders).Select(b => b.Binder.Filename).Distinct().ToList(),
                modified = e.AnyUnsaved ? true : (bool?)null,
                status = e.CombinedVanilla == FxVanillaState.Same ? null : e.CombinedVanilla.ToString()
            });

            return ToJson(new { total = entries.Count, format = data.Format.ToString(), offset, effects = page });
        }, cancellationToken);
    }

    [McpServerTool(Name = "get_effect", Title = "Read an effect", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Reads an effect's structure: its states (with exits and conditions), and its node tree with each " +
                 "node's kind, the effect a proxy starts, and its actions by address (e.g. 'r/0/2#3'). Pass node to " +
                 "read one branch. Use get_effect_action for an action's values.")]
    public static Task<string> GetEffect(
        [Description("Effect ID from list_effects.")] int id,
        [Description("Optional: a node address, e.g. 'r/0', to list only that branch.")] string node = null,
        CancellationToken cancellationToken = default)
    {
        return WhenIndexed((_, data, _) =>
        {
            var (entry, effect) = RequireEffect(data, id);
            var (top, topPath) = string.IsNullOrWhiteSpace(node) ? (effect.Root, "r") : RequireNode(effect, node);

            var nodes = new List<object>();
            var total = 0;
            Walk(top, topPath, (n, path, depth) =>
            {
                total++;
                if (nodes.Count < MaxNodesListed)
                    nodes.Add(DescribeNode(n, path, depth));
            });

            return ToJson(new
            {
                id = entry.Id,
                name = string.IsNullOrEmpty(entry.Alias) ? null : entry.Alias,
                format = effect.Format.ToString(),
                modified = entry.IsDirty ? true : (bool?)null,
                states = string.IsNullOrWhiteSpace(node) ? effect.States.Select(s => new
                {
                    state = s.Index,
                    exits = s.Transitions.Select(t => new
                    {
                        to = t.TargetState < 0 ? "end" : t.TargetState.ToString(CultureInfo.InvariantCulture),
                        condition = Describe(t.Condition)
                    }),
                    actions = s.Actions.Count == 0 ? null : s.Actions.Select((a, i) => Summary(a, $"s{s.Index}#{i}"))
                }) : null,
                nodes,
                note = total > MaxNodesListed ? $"First {MaxNodesListed} of {total} nodes; pass node to read a branch." : null
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "get_effect_action", Title = "Read an effect action", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Reads one action of an effect (by address from get_effect): its type and each value's name, kind, " +
                 "value (display units, as the Inspector shows them), enum choices and description. Curves are " +
                 "described, not listed point by point.")]
    public static Task<string> GetEffectAction(
        [Description("Effect ID from list_effects.")] int id,
        [Description("Action address from get_effect, e.g. 'r/0/2#3'.")] string action,
        [Description("Optional: include values the editor marks as unknown. Default false.")] bool includeUnknown = false,
        CancellationToken cancellationToken = default)
    {
        return WhenIndexed((_, data, _) =>
        {
            var (entry, effect) = RequireEffect(data, id);
            var a = RequireAction(effect, action);

            var values = a.Values.Where(v => includeUnknown || !v.IsUnknown).Select(DescribeValue).ToList();

            return ToJson(new
            {
                id = entry.Id,
                action = action.Trim(),
                type = a.TypeId,
                name = a.Name,
                slot = a.Slot,
                description = string.IsNullOrEmpty(a.Description) ? null : a.Description,
                typed = a.IsTyped ? (bool?)null : false,
                values,
                unknownValues = includeUnknown ? (int?)null : a.Values.Count(v => v.IsUnknown),
                calls = a.Calls?.Count > 0 ? a.Calls.Select(c => new { type = c.TypeId, name = c.Name }) : null
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "find_effect_uses", Title = "Find where an effect is used", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Lists what an effect starts (its proxies' targets), the effects that start it, and the param rows that " +
                 "name it. Time act and map uses are included when the FX Editor's reference scan has run (it is " +
                 "started from the editor's Usage tool). The first call may wait for the effect scan.")]
    public static Task<string> FindEffectUses(
        [Description("Effect ID.")] int id,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.RunUntil<string>(() =>
        {
            var (editor, data, _) = RequireFxEditor(RequireProject());

            return () =>
            {
                if (!Indexed(data))
                    return McpPoll<string>.Wait("Indexing the effects");

                if (!editor.Usage.HasScan)
                {
                    editor.Usage.StartScan();
                    editor.Usage.Update();
                    if (!editor.Usage.HasScan)
                        return McpPoll<string>.Wait($"Scanning the effects ({editor.Usage.ScanDone}/{editor.Usage.ScanTotal})");
                }

                data.Bank.Entries.TryGetValue(id, out var entry);
                var starts = entry == null ? new List<int>() : editor.Usage.Starts(entry);
                var startedBy = editor.Usage.StartedBy(id);
                var parms = editor.Usage.ParamsAvailable ? editor.Usage.ParamsUsing(id) : null;
                var external = editor.External.HasScan ? editor.External.UsesOf(id) : null;

                return McpPoll<string>.Done(ToJson(new
                {
                    id,
                    exists = entry != null,
                    starts,
                    startedBy = startedBy.Select(e => e.Id),
                    paramRows = parms?.Select(p => new { param = p.Param, row = p.RowId, name = p.RowName, field = p.Field }),
                    timeActsAndMaps = external?.Select(u => new { kind = u.Kind, source = u.Source, label = u.Label }),
                    note = external == null ? "Time act and map uses need the FX Editor's reference scan (Usage tool)." : null
                }));
            };
        }, TimeSpan.FromMinutes(5), "The effect scan didn't finish in 5 minutes.", cancellationToken: cancellationToken);
    }
    #endregion

    #region Write
    [McpServerTool(Name = "set_effect_values", Title = "Edit effect values", Destructive = true, Idempotent = true, OpenWorld = false)]
    [Description("Changes values of one effect action (from get_effect_action), as one undoable edit. Give numbers in " +
                 "the display units get_effect_action shows; vectors and colours as 'a, b, c'; true/false for bools; " +
                 "an enum value by number or name; int lists as '1, 2, 3'. Curves can't be set here.")]
    public static Task<string> SetEffectValues(
        [Description("Effect ID.")] int id,
        [Description("Action address from get_effect, e.g. 'r/0/2#3'.")] string action,
        [Description("Value name to new value.")] Dictionary<string, string> values,
        CancellationToken cancellationToken = default)
    {
        return WhenIndexed((editor, data, view) =>
        {
            RequireEditsAllowed();

            if (values == null || values.Count == 0)
                throw Error("Nothing to change: pass values.");

            var (entry, effect) = RequireEffect(data, id);
            var a = RequireAction(effect, action);

            var sets = new List<(string Name, double[] Numbers, List<int> List)>();
            var changes = new List<object>();

            foreach (var (key, text) in values)
            {
                var v = a.Values.FirstOrDefault(x => string.Equals(x.Name, key?.Trim(), StringComparison.OrdinalIgnoreCase))
                    ?? throw Error($"Action {action} has no value '{key}'. It has: {string.Join(", ", a.Values.Select(x => x.Name))}.");

                if (v is IFxListValue list && v.Kind == FxValueKind.IntList)
                {
                    var newList = ParseList(text, v.Name);
                    if (!newList.SequenceEqual(list.GetList()))
                    {
                        changes.Add(new { value = v.Name, from = string.Join(", ", list.GetList()), to = string.Join(", ", newList) });
                        sets.Add((v.Name, null, newList));
                    }
                    continue;
                }

                if (v.Kind is not (FxValueKind.Int or FxValueKind.Float or FxValueKind.Bool or FxValueKind.Vector))
                    throw Error($"{v.Name} is a {v.Kind} value, which this tool can't set. Use the FX Editor.");

                var current = v.Get();
                var numbers = ParseNumbers(v, text);
                if (current != null && numbers.SequenceEqual(current))
                    continue;

                changes.Add(new { value = v.Name, from = FormatNumbers(v, current), to = FormatNumbers(v, numbers) });
                sets.Add((v.Name, numbers, null));
            }

            if (sets.Count == 0)
                return ToJson(new { changed = false, message = "The action already has these values." });

            // As the Inspector: a value being edited is committed first, and the layout is read fresh for each value
            view.FlushEdits();

            FxEditValueAction edit;
            try
            {
                var applied = sets.Select(s => (s.Name, Numbers: (double[])s.Numbers?.Clone(), s.List)).ToList();
                edit = new FxEditValueAction(data.Bank, entry, a, target =>
                {
                    foreach (var s in applied)
                    {
                        var value = FxEditValueAction.Value(target, s.Name);
                        if (s.List != null && value is IFxListValue l)
                            l.SetList(new List<int>(s.List));
                        else
                            value.Set(s.Numbers);
                    }
                });
            }
            catch (ArgumentException ex)
            {
                throw Error($"This action can't be edited: {ex.Message}");
            }

            view.ActionManager.ExecuteAction(edit);
            return ToJson(new { id = entry.Id, action = action.Trim(), changed = changes.Count, changes });
        }, cancellationToken, edits: true);
    }

    [McpServerTool(Name = "select_effect", Title = "Show an effect", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Opens an effect in the FX Editor, to show it to the user. Changes no data.")]
    public static Task<string> SelectEffect(
        [Description("Effect ID.")] int id,
        CancellationToken cancellationToken = default)
    {
        return WhenIndexed((_, data, view) =>
        {
            if (!data.Bank.Entries.ContainsKey(id))
                throw Error($"No effect {id}. Use list_effects.");

            if (view.Selection.Entry?.Id != id && view.Selection.PendingEntry?.Id != id && !view.JumpTo(id))
                throw Error($"Effect {id} could not be opened. Check the Smithbox log.");

            return ToJson(new { selected = id, note = "Shown in the FX Editor." });
        }, cancellationToken);
    }
    #endregion

    #region Lookups
    public static (FxEditorScreen Editor, FxData Data, FxEditorView View) RequireFxEditor(ProjectEntry project)
    {
        var editor = project.Handler?.FxEditor;
        var data = project.Handler?.FxData;

        if (editor == null || data?.Bank == null)
            throw Error("The FX Editor is not enabled for this project.");

        var view = editor.ActiveView ?? throw Error("The FX Editor has no open view.");
        return (editor, data, view);
    }

    /// <summary>Indexes the effects as the editor does each frame (both calls are safe to repeat)</summary>
    private static bool Indexed(FxData data)
    {
        data.Bank.StartIndexing();
        data.Bank.Update();
        return data.Bank.IsIndexed;
    }

    /// <summary>Runs the body on the UI thread once the effect index is built</summary>
    private static Task<string> WhenIndexed(Func<FxEditorScreen, FxData, FxEditorView, string> body, CancellationToken ct, bool edits = false)
    {
        return McpMainThread.RunUntil<string>(() =>
        {
            if (edits)
                RequireEditsAllowed();

            var (editor, data, view) = RequireFxEditor(RequireProject());

            return () => Indexed(data)
                ? McpPoll<string>.Done(body(editor, data, view))
                : McpPoll<string>.Wait($"Indexing the effects ({data.Bank.IndexedBinders}/{data.Bank.TotalBinders} binders)");
        }, TimeSpan.FromMinutes(5), "The effect index wasn't built in 5 minutes.", cancellationToken: ct);
    }

    private static (FxEntry Entry, IFxEffect Effect) RequireEffect(FxData data, int id)
    {
        if (!data.Bank.Entries.TryGetValue(id, out var entry))
        {
            var near = data.Bank.Entries.Keys.OrderBy(k => Math.Abs((long)k - id)).Take(8).OrderBy(k => k);
            throw Error($"No effect {id}. Nearby IDs: {string.Join(", ", near)}.");
        }

        if (!data.Bank.Load(entry))
            throw Error($"Effect {id} could not be read. Check the Smithbox log.");

        var effect = data.Effect(entry) ?? throw Error($"Effect {id} has a format the editor can't show.");
        return (entry, effect);
    }

    private static (IFxNode Node, string Path) RequireNode(IFxEffect effect, string address)
    {
        var path = address.Trim();
        var parts = path.Split('/', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length == 0 || parts[0] != "r")
            throw Error($"'{address}' is not a node address: they start with 'r' (the root), e.g. 'r/0/2'.");

        var node = effect.Root ?? throw Error("The effect has no node tree.");
        foreach (var p in parts.Skip(1))
        {
            if (!int.TryParse(p, NumberStyles.Integer, CultureInfo.InvariantCulture, out var i) || i < 0 || i >= node.Children.Count)
                throw Error($"No node '{path}': a node on the way has {node.Children.Count} children.");
            node = node.Children[i];
        }

        return (node, string.Join("/", parts));
    }

    private static IFxAction RequireAction(IFxEffect effect, string address)
    {
        if (string.IsNullOrWhiteSpace(address) || !address.Contains('#'))
            throw Error("An action address is required, e.g. 'r/0/2#3' or 's1#0'. Use get_effect to see them.");

        var text = address.Trim();
        var hash = text.LastIndexOf('#');
        var owner = text[..hash];

        if (!int.TryParse(text[(hash + 1)..], NumberStyles.Integer, CultureInfo.InvariantCulture, out var index))
            throw Error($"'{address}' has no action index after '#'.");

        IReadOnlyList<IFxAction> actions;

        if (owner.StartsWith('s'))
        {
            if (!int.TryParse(owner[1..], NumberStyles.Integer, CultureInfo.InvariantCulture, out var s))
                throw Error($"'{owner}' is not a state.");
            var state = effect.States.FirstOrDefault(x => x.Index == s) ?? throw Error($"The effect has no state {s}.");
            actions = state.Actions;
        }
        else
        {
            var at = owner.IndexOf('@');
            var (node, _) = RequireNode(effect, at < 0 ? owner : owner[..at]);

            if (at < 0)
            {
                actions = node.Actions;
            }
            else
            {
                if (node is not IFxConfigured configured)
                    throw Error($"Node {owner[..at]} has no configs.");
                if (!int.TryParse(owner[(at + 1)..], NumberStyles.Integer, CultureInfo.InvariantCulture, out var c) || c < 0 || c >= configured.Configs.Count)
                    throw Error($"Node {owner[..at]} has {configured.Configs.Count} configs.");
                actions = configured.Configs[c].Actions;
            }
        }

        if (index < 0 || index >= actions.Count)
            throw Error($"'{owner}' has {actions.Count} actions.");

        return actions[index];
    }

    private static void Walk(IFxNode node, string path, Action<IFxNode, string, int> visit, int depth = 0)
    {
        if (node == null)
            return;

        visit(node, path, depth);
        for (var i = 0; i < node.Children.Count; i++)
            Walk(node.Children[i], $"{path}/{i}", visit, depth + 1);
    }

    private static object DescribeNode(IFxNode n, string path, int depth)
    {
        var configured = n as IFxConfigured;

        return new
        {
            node = path,
            depth,
            kind = n.Kind.ToString(),
            type = n.TypeId,
            starts = n is IFxProxy proxy ? proxy.TargetEffect : (int?)null,
            children = n.Children.Count > 0 ? n.Children.Count : (int?)null,
            actions = n.Actions.Count == 0 ? null : n.Actions.Select((a, i) => Summary(a, $"{path}#{i}")),
            configs = configured == null || configured.Configs.Count == 0 ? null : configured.Configs.Select((c, ci) => new
            {
                config = ci,
                kind = c.Kind.ToString(),
                actions = c.Actions.Select((a, i) => Summary(a, $"{path}@{ci}#{i}"))
            }),
            stateConfigs = configured?.StateConfigMap?.Count > 0 ? configured.StateConfigMap : null
        };
    }

    private static object Summary(IFxAction a, string address) => new
    {
        action = address,
        type = a.TypeId,
        name = a.Name,
        slot = string.IsNullOrEmpty(a.Slot) ? null : a.Slot
    };

    private static string Describe(IFxExpression e)
    {
        if (e == null)
            return null;

        return e.Kind switch
        {
            FxExpressionKind.Compare when e.Operands.Count == 2 => $"{Describe(e.Operands[0])} {e.Operator} {Describe(e.Operands[1])}",
            FxExpressionKind.And or FxExpressionKind.Or => $"({string.Join($" {e.Kind.ToString().ToLowerInvariant()} ", e.Operands.Select(Describe))})",
            FxExpressionKind.Not when e.Operands.Count == 1 => $"not {Describe(e.Operands[0])}",
            FxExpressionKind.Constant => e.Value?.ToString(CultureInfo.InvariantCulture) ?? "?",
            FxExpressionKind.External => $"external[{e.Index}]",
            _ => e.Kind.ToString() + (e.Value != null ? $" {e.Value.Value.ToString(CultureInfo.InvariantCulture)}" : "")
        };
    }

    private static object DescribeValue(IFxValue v)
    {
        string value;
        string choice = null;

        try
        {
            if (v is IFxListValue list && v.Kind == FxValueKind.IntList)
                value = string.Join(", ", list.GetList());
            else if (v.Kind == FxValueKind.Curve)
                value = v is IFxCurveValue curve ? DescribeCurve(curve) : "(curve)";
            else
                value = FormatNumbers(v, v.Get());

            if (v.EnumMembers?.Count > 0 && v.Get() is { Length: 1 } n)
                choice = v.EnumMembers.FirstOrDefault(m => m.Value == (int)n[0])?.Name;
        }
        catch (Exception ex)
        {
            value = $"(unreadable: {ex.Message})";
        }

        return new
        {
            name = v.Name,
            kind = v.Kind.ToString(),
            value,
            choice,
            choices = v.EnumMembers?.Count > 0 && v.EnumMembers.Count <= 24 ? v.EnumMembers.Select(m => $"{m.Value} {m.Name}") : null,
            colour = v.IsColor ? true : (bool?)null,
            stored = v.IsStored ? (bool?)null : false,
            unknown = v.IsUnknown ? true : (bool?)null,
            resource = string.IsNullOrEmpty(v.Resource) ? null : v.Resource,
            argument = string.IsNullOrEmpty(v.Argument) ? null : v.Argument,
            description = string.IsNullOrEmpty(v.Description) ? null : v.Description
        };
    }

    private static string DescribeCurve(IFxCurveValue curve)
    {
        var c = curve.GetCurve();
        if (c == null)
            return "(curve)";

        if (c.Constant != null)
            return $"constant {string.Join(", ", c.Constant.Select(x => x.ToString("R", CultureInfo.InvariantCulture)))}";

        var keys = c.ComponentKeyframes?.Sum(k => k?.Count ?? 0) ?? c.Keyframes.Count;
        return $"{c.Function} curve, {keys} key(s), {c.Duration.ToString("R", CultureInfo.InvariantCulture)} s" + (c.Loop ? ", looping" : "");
    }

    private static string FormatNumbers(IFxValue v, double[] numbers)
    {
        if (numbers == null)
            return null;

        if (v.Kind == FxValueKind.Bool && numbers.Length == 1)
            return numbers[0] != 0 ? "true" : "false";

        return string.Join(", ", numbers.Select(n => n.ToString("R", CultureInfo.InvariantCulture)));
    }

    private static double[] ParseNumbers(IFxValue v, string text)
    {
        var parts = (text ?? "").Split(new[] { ',', ' ', ';' }, StringSplitOptions.RemoveEmptyEntries);
        var count = Math.Max(1, v.Components);

        if (parts.Length != count)
            throw Error($"{v.Name} takes {count} number(s); got '{text}'.");

        var result = new double[count];
        for (var i = 0; i < count; i++)
        {
            var p = parts[i];

            if (v.Kind == FxValueKind.Bool && bool.TryParse(p, out var b))
                result[i] = b ? 1 : 0;
            else if (double.TryParse(p, NumberStyles.Float, CultureInfo.InvariantCulture, out var d))
                result[i] = d;
            else if (v.EnumMembers?.FirstOrDefault(m => string.Equals(m.Name, p, StringComparison.OrdinalIgnoreCase)) is { } member)
                result[i] = member.Value;
            else
                throw Error($"'{p}' is not a value for {v.Name}.");

            if (v.Kind is FxValueKind.Int && result[i] != Math.Floor(result[i]))
                throw Error($"{v.Name} takes whole numbers.");
        }

        return result;
    }

    private static List<int> ParseList(string text, string name)
    {
        var list = new List<int>();
        foreach (var p in (text ?? "").Split(new[] { ',', ' ', ';' }, StringSplitOptions.RemoveEmptyEntries))
        {
            if (!int.TryParse(p, NumberStyles.Integer, CultureInfo.InvariantCulture, out var i))
                throw Error($"'{p}' in {name} is not a whole number.");
            list.Add(i);
        }

        return list;
    }
    #endregion
}
