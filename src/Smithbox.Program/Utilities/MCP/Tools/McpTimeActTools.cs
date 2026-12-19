using ModelContextProtocol.Server;
using SoulsFormats;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Editors.TimeActEditor;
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
/// MCP tools for the Time Act Editor (TAE: the timed events of each animation). A source (a character's or asset's
/// anibnd) has its time acts read when first used, as opening it does. Edits are the editor's own TimeActActions on
/// the active view's ViewportActionManager (as its mass edit across sources does), so they show in its History, can
/// be undone and mark the time act modified.
/// </summary>
[McpServerToolType]
public static class McpTimeActTools
{
    private const int MaxAnimationsPerCall = 1000;

    #region Sources
    [McpServerTool(Name = "list_time_act_sources", Title = "List time act sources", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Lists the project's time act sources (a character's or asset's animation binder; for AC6 also " +
                 "behaviors): name (e.g. c0000, c2010), list (Character, Asset, Behavior) and unsaved changes. The list " +
                 "is built in the background after the project loads; 'scanning' is true until it is complete.")]
    public static Task<string> ListTimeActSources(
        [Description("Optional: only sources whose name contains this text.")] string filter = null,
        [Description("Optional: 'character', 'asset' or 'behavior'.")] string list = null,
        [Description("Sources to skip (for paging). Default 0.")] int offset = 0,
        [Description("Sources to return, at most 1000. Default 300.")] int limit = 300,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var (_, bank, _) = RequireTimeActEditor(RequireProject());

            TimeActSourceListType? wanted = list?.Trim().ToLowerInvariant() switch
            {
                null or "" or "all" => null,
                "character" or "characters" => TimeActSourceListType.Character,
                "asset" or "assets" => TimeActSourceListType.Asset,
                "behavior" or "behaviors" or "behaviour" => TimeActSourceListType.Behavior,
                _ => throw Error("list must be 'character', 'asset' or 'behavior'.")
            };

            var matched = bank.GetAllSources()
                .Where(s => wanted == null || s.ListType == wanted)
                .Where(s => string.IsNullOrWhiteSpace(filter) || s.Name.Contains(filter.Trim(), StringComparison.OrdinalIgnoreCase))
                .ToList();

            var page = matched.Skip(Math.Max(0, offset)).Take(Math.Clamp(limit, 1, 1000))
                .Select(s => new
                {
                    name = s.Name,
                    list = s.ListType.ToString(),
                    path = s.SourcePath,
                    modified = s.HasUnsavedTimeActs ? true : (bool?)null
                })
                .ToList();

            return ToJson(new
            {
                scanning = bank.IsScanning ? true : (bool?)null,
                total = matched.Count,
                offset = Math.Max(0, offset),
                sources = page
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "list_time_act_animations", Title = "List a source's animations", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Lists the animations of a time act source: name (e.g. a000_003000, used by the other time act tools), " +
                 "the time act file holding it, and its event count. Reads the source's time acts if needed.")]
    public static Task<string> ListTimeActAnimations(
        [Description("Source name from list_time_act_sources, e.g. c2010.")] string source,
        [Description("Optional: only animations whose name contains this text.")] string filter = null,
        [Description("Optional: only animations with an event of this type ID.")] int? eventType = null,
        [Description("Animations to skip (for paging). Default 0.")] int offset = 0,
        [Description("Animations to return, at most 1000. Default 300.")] int limit = 300,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var (_, bank, _) = RequireTimeActEditor(RequireProject());
            var src = RequireSource(bank, source);

            var matched = new List<object>();

            foreach (var entry in src.TimeActs)
            {
                entry.Load();
                if (entry.TimeAct == null)
                    continue;

                foreach (var anim in entry.TimeAct.Animations)
                {
                    var name = src.GetAnimationName(entry, anim);

                    if (!string.IsNullOrWhiteSpace(filter) && !name.Contains(filter.Trim(), StringComparison.OrdinalIgnoreCase))
                        continue;
                    if (eventType != null && !anim.Events.Any(e => e.Type == eventType.Value))
                        continue;

                    matched.Add(new { name, timeAct = entry.Name, events = anim.Events.Count });
                }
            }

            var page = matched.Skip(Math.Max(0, offset)).Take(Math.Clamp(limit, 1, MaxAnimationsPerCall)).ToList();

            return ToJson(new
            {
                source = src.Name,
                timeActs = src.TimeActs.Count,
                failed = src.TimeActs.Where(t => t.LoadFailed).Select(t => t.Name).ToList() is { Count: > 0 } f ? f : null,
                total = matched.Count,
                offset = Math.Max(0, offset),
                animations = page
            });
        }, cancellationToken);
    }
    #endregion

    #region Animations
    [McpServerTool(Name = "get_time_act_animation", Title = "Read an animation's events", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("The events of an animation: index (used by set_time_act_event), type ID and name, start and end time " +
                 "(seconds), and parameters by name. Events with no matching template show no parameters.")]
    public static Task<string> GetTimeActAnimation(
        [Description("Source name from list_time_act_sources.")] string source,
        [Description("Animation name from list_time_act_animations, e.g. a000_003000 (or its full ID).")] string animation,
        [Description("Optional: only events of this type ID.")] int? eventType = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var project = RequireProject();
            var (_, bank, _) = RequireTimeActEditor(project);
            var src = RequireSource(bank, source);
            var (entry, anim) = RequireAnimation(src, animation);
            var data = project.Handler.TimeActData;
            var template = data.GetTemplate(src);

            var events = anim.Events
                .Select((ev, index) => (ev, index))
                .Where(x => eventType == null || x.ev.Type == eventType.Value)
                .Select(x =>
                {
                    var readable = entry.GetReadableEvent(x.ev, template);

                    return new
                    {
                        index = x.index,
                        type = x.ev.Type,
                        typeName = NullIfEmpty(readable.TypeName),
                        start = x.ev.StartTime,
                        end = x.ev.EndTime,
                        @params = readable.Parameters?.Values.ToDictionary(
                            kv => kv.Key,
                            kv => new
                            {
                                value = McpMapTools.FormatMapValue(kv.Value),
                                label = NullIfSame(data.GetFieldDisplayName(readable, kv.Key), kv.Key)
                            })
                    };
                })
                .ToList();

            return ToJson(new
            {
                source = src.Name,
                animation = src.GetAnimationName(entry, anim),
                timeAct = entry.Name,
                modified = entry.IsDirty ? true : (bool?)null,
                events
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "set_time_act_event", Title = "Edit a time act event", Destructive = true, Idempotent = true, OpenWorld = false)]
    [Description("Changes one event of an animation, as one undoable edit: its start and/or end time (seconds) and/or " +
                 "parameters by name (from get_time_act_animation). Values keep the parameter's type; true/false for bools.")]
    public static Task<string> SetTimeActEvent(
        [Description("Source name from list_time_act_sources.")] string source,
        [Description("Animation name from list_time_act_animations.")] string animation,
        [Description("Event index from get_time_act_animation.")] int eventIndex,
        [Description("Optional: parameter name to new value, e.g. {\"BehaviorJudgeID\": \"100\"}.")] Dictionary<string, string> @params = null,
        [Description("Optional: new start time in seconds.")] float? start = null,
        [Description("Optional: new end time in seconds.")] float? end = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var project = RequireProject();
            var (_, bank, view) = RequireTimeActEditor(project);
            var src = RequireSource(bank, source);
            var (entry, anim) = RequireAnimation(src, animation);

            if (eventIndex < 0 || eventIndex >= anim.Events.Count)
                throw Error($"The animation has {anim.Events.Count} events; eventIndex must be 0 to {anim.Events.Count - 1}.");

            if ((@params == null || @params.Count == 0) && start == null && end == null)
                throw Error("Nothing to change: pass params, start and/or end.");

            var ev = anim.Events[eventIndex];
            var actions = new List<ViewportAction>();
            var changes = new List<object>();

            if (start != null || end != null)
            {
                var newStart = start ?? ev.StartTime;
                var newEnd = end ?? ev.EndTime;

                if (newEnd < newStart)
                    throw Error($"The end ({newEnd}) is before the start ({newStart}).");

                if (newStart != ev.StartTime || newEnd != ev.EndTime)
                {
                    actions.Add(new TimeActMoveEventAction(entry, ev, ev.StartTime, ev.EndTime, newStart, newEnd));
                    changes.Add(new { field = "time", from = $"{ev.StartTime} - {ev.EndTime}", to = $"{newStart} - {newEnd}" });
                }
            }

            if (@params?.Count > 0)
            {
                // As selecting the animation does: events take their template where it writes them back exactly
                entry.ApplyTemplate(anim, project.Handler.TimeActData.GetTemplate(src));

                if (ev.Parameters == null)
                    throw Error($"Event {eventIndex} (type {ev.Type}) has no template that fits it, so its parameters can't be edited.");

                foreach (var (key, text) in @params)
                {
                    var name = ev.Parameters.Values.Keys.FirstOrDefault(k => k == key?.Trim())
                        ?? ev.Parameters.Values.Keys.FirstOrDefault(k => string.Equals(k, key?.Trim(), StringComparison.OrdinalIgnoreCase))
                        ?? throw Error($"Event {eventIndex} has no parameter '{key}'. Parameters: {string.Join(", ", ev.Parameters.Values.Keys)}.");

                    var old = ev.Parameters[name];
                    if (old == null || old is Array)
                        throw Error($"{name} can't be set here.");

                    var value = McpMapTools.ParseMapValue(old.GetType(), text, name);

                    if (Equals(old, value))
                        continue;

                    actions.Add(new TimeActSetParameterAction(entry, ev, name, value));
                    changes.Add(new { field = name, from = McpMapTools.FormatMapValue(old), to = McpMapTools.FormatMapValue(value) });
                }
            }

            if (actions.Count == 0)
                return ToJson(new { changed = 0, message = "The event already has these values." });

            view.ViewportActionManager.ExecuteAction(actions.Count == 1 ? actions[0] : new TimeActCompoundAction(actions));

            return ToJson(new { source = src.Name, animation = src.GetAnimationName(entry, anim), eventIndex, changed = changes.Count, changes });
        }, cancellationToken);
    }

    [McpServerTool(Name = "select_time_act_animation", Title = "Show an animation", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Opens a source in the Time Act Editor and selects an animation, to show it to the user (this loads " +
                 "the source's model in the viewport). Changes no data.")]
    public static Task<string> SelectTimeActAnimation(
        [Description("Source name from list_time_act_sources.")] string source,
        [Description("Animation name from list_time_act_animations.")] string animation,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var (_, bank, view) = RequireTimeActEditor(RequireProject());
            var src = RequireSource(bank, source);
            var (entry, anim) = RequireAnimation(src, animation);

            var shown = view.SourceWindow.SelectSource(src) ?? view;
            shown.SelectionWindow.SelectTimeAct(entry);
            shown.AnimationSelectionWindow.SelectAnimation(anim);

            return ToJson(new { selected = $"{src.Name} / {src.GetAnimationName(entry, anim)}", note = "Shown in the Time Act Editor." });
        }, cancellationToken);
    }
    #endregion

    #region Lookups
    public static (TimeActEditorScreen Editor, TimeActBank Bank, TimeActEditorView View) RequireTimeActEditor(ProjectEntry project)
    {
        var editor = project.Handler?.TimeActEditor;
        var bank = project.Handler?.TimeActData?.PrimaryBank;

        if (editor == null || bank == null)
            throw Error("The Time Act Editor is not enabled for this project.");

        var view = editor.ViewHandler?.ActiveView
            ?? throw Error("The Time Act Editor has no open view.");

        return (editor, bank, view);
    }

    internal static TimeActContainerWrapper RequireSource(TimeActBank bank, string source)
    {
        if (string.IsNullOrWhiteSpace(source))
            throw Error("A source name is required (e.g. c2010). Use list_time_act_sources to see them.");

        var name = source.Trim();
        var matches = bank.GetAllSources().Where(s => string.Equals(s.Name, name, StringComparison.OrdinalIgnoreCase)).ToList();

        if (matches.Count == 0)
            throw Error(bank.IsScanning
                ? $"Source '{name}' not found yet: the source list is still being built. Try again in a moment."
                : $"Source '{name}' not found. Use list_time_act_sources to see the names.");

        if (matches.Count > 1)
        {
            // e.g. an AC6 character and its behavior share a name: prefer the character's
            matches = matches.OrderBy(s => s.ListType).ToList();
        }

        var src = matches[0];

        if (src.TimeActs == null || src.TimeActs.Count == 0)
        {
            try
            {
                src.PopulateTimeActList();
            }
            catch (Exception e)
            {
                throw Error($"{src.Name} could not be read: {e.Message}");
            }
        }

        if (src.TimeActs == null || src.TimeActs.Count == 0)
            throw Error($"{src.Name} holds no time acts.");

        return src;
    }

    internal static (TimeActEntry Entry, TAE.Animation Animation) RequireAnimation(TimeActContainerWrapper src, string animation)
    {
        if (string.IsNullOrWhiteSpace(animation))
            throw Error("An animation name is required (e.g. a000_003000). Use list_time_act_animations to see them.");

        var wanted = animation.Trim();

        if (long.TryParse(wanted, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id)
            && src.TryFindAnimation(id, out var byIdEntry, out var byId))
            return (byIdEntry, byId);

        foreach (var entry in src.TimeActs)
        {
            entry.Load();

            var anim = entry.TimeAct?.Animations.FirstOrDefault(a =>
                string.Equals(src.GetAnimationName(entry, a), wanted, StringComparison.OrdinalIgnoreCase));

            if (anim != null)
                return (entry, anim);
        }

        throw Error($"{src.Name} has no animation '{wanted}'. Use list_time_act_animations to see them.");
    }

    private static string NullIfEmpty(string s) => string.IsNullOrWhiteSpace(s) ? null : s;

    private static string NullIfSame(string label, string key) =>
        string.IsNullOrWhiteSpace(label) || label == key ? null : label;
    #endregion
}
