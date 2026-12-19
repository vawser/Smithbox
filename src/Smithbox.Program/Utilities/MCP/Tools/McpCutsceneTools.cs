using ModelContextProtocol.Server;
using SoulsFormats;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Editors.CutsceneEditor;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using static StudioCore.Utilities.MCP.McpTools;

namespace StudioCore.Utilities.MCP.Tools;

/// <summary>
/// MCP tools for the Cutscene Editor (MQB files in cutscene / remo binders), P6 of Claude/Documentation/MCP
/// Analysis.md §11. A file is read when first used, as the editor reads it. Edits are CutsceneEditActions on the active
/// view's ActionManager, as the properties panel makes them, so they can be undone, mark the file modified and
/// refresh the editor's scene.
/// </summary>
[McpServerToolType]
public static class McpCutsceneTools
{
    private const int MaxEventsListed = 400;

    #region Read
    [McpServerTool(Name = "list_cutscenes", Title = "List cutscenes", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Lists the project's cutscene files: name, path, whether it has unsaved changes and whether it differs " +
                 "from the game's files.")]
    public static Task<string> ListCutscenes(
        [Description("Optional: only names containing this text.")] string filter = null,
        [Description("Skip this many. Default 0.")] int offset = 0,
        [Description("At most this many. Default 300.")] int limit = 300,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var project = RequireProject();
            var (_, data, _) = RequireCutsceneEditor(project);

            var files = data.Files
                .Where(f => string.IsNullOrWhiteSpace(filter) || f.Name.Contains(filter.Trim(), StringComparison.OrdinalIgnoreCase))
                .ToList();

            var page = files.Skip(Math.Max(0, offset)).Take(Math.Clamp(limit, 1, 1000)).Select(f => new
            {
                name = f.Name,
                path = f.Entry?.Path,
                loaded = f.IsLoaded,
                modified = f.IsDirty ? true : (bool?)null,
                status = f.IsNew ? "added" : f.Entry == null ? null : project.VFS.FileStatus(f.Entry.Path).ToString()
            });

            return ToJson(new { total = files.Count, offset, files = page });
        }, cancellationToken);
    }

    [McpServerTool(Name = "get_cutscene", Title = "Read a cutscene", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Reads a cutscene. Without cut: its framerate, resources (models, cameras, effects, sounds…) and cuts. " +
                 "With cut: that cut's events (ID, resource, start frame, duration and parameters), grouped by timeline. " +
                 "Use get_cutscene_event for an event's keys and transforms.")]
    public static Task<string> GetCutscene(
        [Description("Cutscene name from list_cutscenes.")] string file,
        [Description("Optional: cut index or name.")] string cut = null,
        [Description("Optional, with cut: only events of resources whose name contains this text.")] string resourceFilter = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var project = RequireProject();
            var (_, data, _) = RequireCutsceneEditor(project);
            var f = RequireFile(project, data, file);
            var mqb = f.Mqb;

            if (string.IsNullOrWhiteSpace(cut))
            {
                return ToJson(new
                {
                    name = f.Name,
                    framerate = mqb.Framerate,
                    version = mqb.Version.ToString(),
                    resources = mqb.Resources.Select((r, i) => new
                    {
                        index = i,
                        name = r.Name,
                        type = CutsceneResourceTypes.Name(r.Type),
                        path = string.IsNullOrEmpty(r.Path) ? null : r.Path,
                        parent = r.ParentIndex >= 0 ? r.ParentIndex : (int?)null,
                        parameters = Parameters(data, r.Parameters)
                    }),
                    cuts = mqb.Cuts.Select((c, i) => new
                    {
                        index = i,
                        name = c.Name,
                        frames = c.Duration,
                        events = c.Timelines.Sum(t => t.Events.Count)
                    })
                });
            }

            var (cutIndex, c) = RequireCut(f, cut);
            var events = c.Timelines.SelectMany((t, ti) => t.Events.Select(e => (Timeline: ti, Event: e)))
                .Where(x => string.IsNullOrWhiteSpace(resourceFilter)
                            || ResourceName(mqb, x.Event).Contains(resourceFilter.Trim(), StringComparison.OrdinalIgnoreCase))
                .ToList();

            return ToJson(new
            {
                name = f.Name,
                cut = cutIndex,
                cutName = c.Name,
                frames = c.Duration,
                totalEvents = events.Count,
                events = events.Take(MaxEventsListed).Select(x => new
                {
                    id = x.Event.ID,
                    timeline = x.Timeline,
                    parentTimeline = c.Timelines[x.Timeline].ParentIndex >= 0 ? c.Timelines[x.Timeline].ParentIndex : (int?)null,
                    resource = ResourceName(mqb, x.Event),
                    resourceType = x.Event.ResourceIndex >= 0 && x.Event.ResourceIndex < mqb.Resources.Count
                        ? CutsceneResourceTypes.Name(mqb.Resources[x.Event.ResourceIndex].Type) : null,
                    start = x.Event.StartFrame,
                    duration = x.Event.Duration,
                    parameters = Parameters(data, x.Event.Parameters),
                    transforms = x.Event.Transforms.Count > 0 ? x.Event.Transforms.Count : (int?)null
                }),
                note = events.Count > MaxEventsListed ? $"First {MaxEventsListed} events; pass resourceFilter to narrow." : null
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "get_cutscene_event", Title = "Read a cutscene event", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Reads one event of a cut in full: its fields, its parameters with their keyframes (frames are from the " +
                 "event's start), its timeline's parameters, its transforms and its resource.")]
    public static Task<string> GetCutsceneEvent(
        [Description("Cutscene name from list_cutscenes.")] string file,
        [Description("Cut index or name.")] string cut,
        [Description("Event ID from get_cutscene.")] int eventId,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var project = RequireProject();
            var (_, data, _) = RequireCutsceneEditor(project);
            var f = RequireFile(project, data, file);
            var (cutIndex, c) = RequireCut(f, cut);
            var (timeline, e) = RequireEvent(c, eventId);
            var mqb = f.Mqb;
            var resource = e.ResourceIndex >= 0 && e.ResourceIndex < mqb.Resources.Count ? mqb.Resources[e.ResourceIndex] : null;

            return ToJson(new
            {
                name = f.Name,
                cut = cutIndex,
                id = e.ID,
                timeline,
                start = e.StartFrame,
                duration = e.Duration,
                unk14 = e.Unk14,
                unk18 = e.Unk18,
                unk1C = e.Unk1C,
                unk20 = e.Unk20,
                parameters = Parameters(data, e.Parameters, keys: true),
                timelineParameters = Parameters(data, c.Timelines[timeline].Parameters, keys: true),
                transforms = e.Transforms.Select(t => new
                {
                    frame = t.Frame,
                    translation = McpMapTools.FormatMapValue(t.Translation),
                    rotation = McpMapTools.FormatMapValue(t.Rotation),
                    scale = McpMapTools.FormatMapValue(t.Scale)
                }),
                resource = resource == null ? null : new
                {
                    index = e.ResourceIndex,
                    name = resource.Name,
                    type = CutsceneResourceTypes.Name(resource.Type),
                    path = string.IsNullOrEmpty(resource.Path) ? null : resource.Path,
                    parameters = Parameters(data, resource.Parameters)
                }
            });
        }, cancellationToken);
    }
    #endregion

    #region Write
    [McpServerTool(Name = "set_cutscene_event", Title = "Edit a cutscene event", Destructive = true, Idempotent = true, OpenWorld = false)]
    [Description("Changes an event's start frame, duration and/or parameter values (by internal or community name, from " +
                 "get_cutscene_event), as one undoable edit. Values keep the parameter's type: numbers, true/false, " +
                 "'x, y, z' vectors, 'r, g, b' colours (0-255). Keyframed parameters change their base value only.")]
    public static Task<string> SetCutsceneEvent(
        [Description("Cutscene name from list_cutscenes.")] string file,
        [Description("Cut index or name.")] string cut,
        [Description("Event ID from get_cutscene.")] int eventId,
        [Description("Optional: new start frame.")] int? start = null,
        [Description("Optional: new duration in frames (at least 1).")] int? duration = null,
        [Description("Optional: parameter name to new value.")] Dictionary<string, string> @params = null,
        [Description("Optional: parameter of the event's timeline to new value.")] Dictionary<string, string> timelineParams = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var project = RequireProject();
            var (_, data, view) = RequireCutsceneEditor(project);
            var f = RequireFile(project, data, file);
            var (_, c) = RequireCut(f, cut);
            var (timeline, e) = RequireEvent(c, eventId);

            if (start == null && duration == null && (@params == null || @params.Count == 0) && (timelineParams == null || timelineParams.Count == 0))
                throw Error("Nothing to change: pass start, duration, params and/or timelineParams.");

            var actions = new List<EditorAction>();
            var changes = new List<object>();

            if (start != null && start.Value != e.StartFrame)
            {
                if (start.Value < 0)
                    throw Error("start can't be negative.");

                changes.Add(new { field = "start", from = e.StartFrame, to = start.Value });
                actions.Add(CutsceneEditAction.Set(f, () => e.StartFrame, v => e.StartFrame = v, start.Value));
            }

            if (duration != null && duration.Value != e.Duration)
            {
                if (duration.Value < 1)
                    throw Error("duration must be at least 1.");

                // As the properties panel: Unk18 / Unk1C follow the duration when they equal it
                changes.Add(new { field = "duration", from = e.Duration, to = duration.Value });
                actions.Add(CutsceneEditAction.Set(f, () => e.Duration, v => CutsceneMqbOps.SetDuration(e, v), duration.Value));
            }

            ParameterEdits(f, data, e.Parameters, @params, "", actions, changes);
            ParameterEdits(f, data, c.Timelines[timeline].Parameters, timelineParams, "timeline.", actions, changes);

            if (actions.Count == 0)
                return ToJson(new { changed = false, message = "The event already has these values." });

            Execute(view, actions);
            return ToJson(new { name = f.Name, id = e.ID, changed = changes.Count, changes });
        }, cancellationToken);
    }

    [McpServerTool(Name = "set_cutscene_resource", Title = "Edit a cutscene resource", Destructive = true, Idempotent = true, OpenWorld = false)]
    [Description("Changes a resource's parameter values and/or name, as one undoable edit. Models, cameras, offsets " +
                 "and animations can't be renamed (their names tie them to their files).")]
    public static Task<string> SetCutsceneResource(
        [Description("Cutscene name from list_cutscenes.")] string file,
        [Description("Resource index or name from get_cutscene.")] string resource,
        [Description("Optional: parameter name to new value.")] Dictionary<string, string> @params = null,
        [Description("Optional: a new name (at most 31 characters, unique in the file).")] string name = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var project = RequireProject();
            var (_, data, view) = RequireCutsceneEditor(project);
            var f = RequireFile(project, data, file);
            var r = RequireResource(f.Mqb, resource);

            if ((@params == null || @params.Count == 0) && name == null)
                throw Error("Nothing to change: pass params and/or name.");

            var actions = new List<EditorAction>();
            var changes = new List<object>();

            if (name != null && name != r.Name)
            {
                if (!CutsceneMqbOps.CanTemplate(r.Type))
                    throw Error($"A {CutsceneResourceTypes.Name(r.Type)} resource can't be renamed.");
                if (string.IsNullOrWhiteSpace(name) || name.Length > 31)
                    throw Error("A resource name must be 1 to 31 characters.");
                if (f.Mqb.Resources.Any(x => x != r && x.Name == name))
                    throw Error($"The file already has a resource named {name}.");

                changes.Add(new { field = "name", from = r.Name, to = name });
                actions.Add(CutsceneEditAction.Set(f, () => r.Name, v => r.Name = v, name));
            }

            ParameterEdits(f, data, r.Parameters, @params, "", actions, changes);

            if (actions.Count == 0)
                return ToJson(new { changed = false, message = "The resource already has these values." });

            Execute(view, actions);
            return ToJson(new { name = f.Name, resource = r.Name, changed = changes.Count, changes });
        }, cancellationToken);
    }

    [McpServerTool(Name = "duplicate_cutscene_event", Title = "Duplicate a cutscene event", Destructive = false, OpenWorld = false)]
    [Description("Copies an event into a new timeline of the same cut, as one undoable edit, as the editor's Duplicate " +
                 "does. With newResource, the copy also gets its own copy of the resource (a second light, subtitle, " +
                 "effect…). Returns the copy's ID; change it with set_cutscene_event.")]
    public static Task<string> DuplicateCutsceneEvent(
        [Description("Cutscene name from list_cutscenes.")] string file,
        [Description("Cut index or name.")] string cut,
        [Description("Event ID from get_cutscene.")] int eventId,
        [Description("Optional: give the copy its own copy of the resource. Default false.")] bool newResource = false,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var project = RequireProject();
            var (_, data, view) = RequireCutsceneEditor(project);
            var f = RequireFile(project, data, file);
            var (_, c) = RequireCut(f, cut);
            var (_, e) = RequireEvent(c, eventId);

            var newId = CutsceneMqbOps.NextEventId(f.Mqb);
            Execute(view, new List<EditorAction> { CutsceneMqbOps.Duplicate(f, c, e, newResource) });

            var copy = c.Timelines.SelectMany(t => t.Events).FirstOrDefault(x => x.ID == newId);
            return ToJson(new { name = f.Name, copiedFrom = eventId, id = newId, resource = copy == null ? null : ResourceName(f.Mqb, copy) });
        }, cancellationToken);
    }

    [McpServerTool(Name = "delete_cutscene_event", Title = "Delete a cutscene event", Destructive = true, OpenWorld = false)]
    [Description("Deletes an event, as one undoable edit. Its timeline stays (empty if the event was its only one), as in " +
                 "the editor.")]
    public static Task<string> DeleteCutsceneEvent(
        [Description("Cutscene name from list_cutscenes.")] string file,
        [Description("Cut index or name.")] string cut,
        [Description("Event ID from get_cutscene.")] int eventId,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var project = RequireProject();
            var (_, data, view) = RequireCutsceneEditor(project);
            var f = RequireFile(project, data, file);
            var (_, c) = RequireCut(f, cut);
            var (_, e) = RequireEvent(c, eventId);

            var action = CutsceneMqbOps.Delete(f, c, e) ?? throw Error($"Event {eventId} is in no timeline.");
            Execute(view, new List<EditorAction> { action });

            return ToJson(new { name = f.Name, deleted = eventId, resource = ResourceName(f.Mqb, e) });
        }, cancellationToken);
    }

    [McpServerTool(Name = "select_cutscene", Title = "Show a cutscene", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Opens a cutscene and cut in the Cutscene Editor, and optionally selects an event, to show it to the " +
                 "user. Changes no data.")]
    public static Task<string> SelectCutscene(
        [Description("Cutscene name from list_cutscenes.")] string file,
        [Description("Optional: cut index or name. Default the first.")] string cut = null,
        [Description("Optional: an event ID to select.")] int? eventId = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var project = RequireProject();
            var (_, data, view) = RequireCutsceneEditor(project);
            var f = RequireFile(project, data, file);
            var (cutIndex, c) = string.IsNullOrWhiteSpace(cut) ? (0, f.Mqb.Cuts.FirstOrDefault()) : RequireCut(f, cut);

            if (c == null)
                throw Error($"{f.Name} has no cuts.");

            if (view.SelectedFile != f || view.SelectedCut != cutIndex)
                view.Select(f, cutIndex);

            if (eventId != null)
            {
                var (timeline, e) = RequireEvent(c, eventId.Value);
                view.SelectEvent(e, timeline);
            }

            return ToJson(new { selected = $"{f.Name} / {c.Name}", eventId, note = "Shown in the Cutscene Editor." });
        }, cancellationToken);
    }
    #endregion

    #region Lookups
    public static (CutsceneEditorScreen Editor, CutsceneData Data, CutsceneEditorView View) RequireCutsceneEditor(ProjectEntry project)
    {
        var editor = project.Handler?.CutsceneEditor;
        var data = project.Handler?.CutsceneData;

        if (editor == null || data == null)
            throw Error("The Cutscene Editor is not enabled for this project.");

        var view = editor.ActiveView ?? throw Error("The Cutscene Editor has no open view.");
        return (editor, data, view);
    }

    /// <summary>The file, read if it wasn't (as the editor reads it on selection)</summary>
    internal static CutsceneFile RequireFile(ProjectEntry project, CutsceneData data, string file)
    {
        if (string.IsNullOrWhiteSpace(file))
            throw Error("A cutscene name is required. Use list_cutscenes to see them.");

        var name = file.Trim();
        var f = data.Files.FirstOrDefault(x => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
            ?? data.Files.FirstOrDefault(x => x.Entry?.Path != null && x.Entry.Path.Equals(name, StringComparison.OrdinalIgnoreCase));

        if (f == null)
        {
            var near = data.Files.Where(x => x.Name.Contains(name, StringComparison.OrdinalIgnoreCase)).Take(20).Select(x => x.Name).ToList();
            throw Error($"No cutscene '{name}'." + (near.Count > 0 ? $" Similar: {string.Join(", ", near)}." : " Use list_cutscenes."));
        }

        if (!f.Load(project) || f.Mqb == null)
            throw Error($"{f.Name} could not be read: {f.LoadError ?? "see the Smithbox log"}.");

        return f;
    }

    private static (int Index, MQB.Cut Cut) RequireCut(CutsceneFile f, string cut)
    {
        if (string.IsNullOrWhiteSpace(cut))
            throw Error("A cut (index or name) is required. Use get_cutscene to see them.");

        var cuts = f.Mqb.Cuts;
        var t = cut.Trim();

        var byName = cuts.FindIndex(c => string.Equals(c.Name, t, StringComparison.OrdinalIgnoreCase));
        if (byName >= 0)
            return (byName, cuts[byName]);

        if (int.TryParse(t, NumberStyles.Integer, CultureInfo.InvariantCulture, out var i) && i >= 0 && i < cuts.Count)
            return (i, cuts[i]);

        throw Error($"{f.Name} has no cut '{t}'. Cuts: {string.Join(", ", cuts.Select((c, n) => $"{n} {c.Name}"))}.");
    }

    private static (int Timeline, MQB.Event Event) RequireEvent(MQB.Cut cut, int eventId)
    {
        for (var t = 0; t < cut.Timelines.Count; t++)
        {
            var e = cut.Timelines[t].Events.FirstOrDefault(x => x.ID == eventId);
            if (e != null)
                return (t, e);
        }

        throw Error($"Cut {cut.Name} has no event {eventId}. Use get_cutscene with the cut to see them.");
    }

    private static MQB.Resource RequireResource(MQB mqb, string resource)
    {
        if (string.IsNullOrWhiteSpace(resource))
            throw Error("A resource (index or name) is required.");

        var t = resource.Trim();
        var byName = mqb.Resources.FirstOrDefault(r => string.Equals(r.Name, t, StringComparison.OrdinalIgnoreCase));
        if (byName != null)
            return byName;

        if (int.TryParse(t, NumberStyles.Integer, CultureInfo.InvariantCulture, out var i) && i >= 0 && i < mqb.Resources.Count)
            return mqb.Resources[i];

        throw Error($"The file has no resource '{t}'. Use get_cutscene to see them.");
    }

    private static string ResourceName(MQB mqb, MQB.Event e) =>
        e.ResourceIndex >= 0 && e.ResourceIndex < mqb.Resources.Count ? mqb.Resources[e.ResourceIndex].Name : "";

    private static object Parameters(CutsceneData data, List<MQB.Parameter> parameters, bool keys = false)
    {
        if (parameters == null || parameters.Count == 0)
            return null;

        return parameters.Select(p => new
        {
            name = p.Name,
            communityName = data.Meta.NameOf(p.Name),
            type = p.MemberCount > 1 ? $"{p.Type}{p.MemberCount}" : p.Type.ToString(),
            value = Format(p.Value),
            keyframes = !keys || p.Sequences.Count == 0 ? null : p.Sequences.Select(s => s.Points.Select(pt => new { frame = pt.Unk08, value = Format(pt.Value) })),
            keyframed = keys || p.Sequences.Count == 0 ? (bool?)null : true
        });
    }

    private static string Format(object value) => value switch
    {
        Color c => $"{c.R}, {c.G}, {c.B}" + (c.A != 255 ? $", {c.A}" : ""),
        _ => McpMapTools.FormatMapValue(value)
    };

    private static void ParameterEdits(CutsceneFile f, CutsceneData data, List<MQB.Parameter> parameters, Dictionary<string, string> values,
        string prefix, List<EditorAction> actions, List<object> changes)
    {
        if (values == null)
            return;

        foreach (var (key, text) in values)
        {
            var k = key?.Trim() ?? "";
            var p = parameters.FirstOrDefault(x => string.Equals(x.Name, k, StringComparison.OrdinalIgnoreCase))
                ?? parameters.FirstOrDefault(x => string.Equals(data.Meta.NameOf(x.Name), k, StringComparison.OrdinalIgnoreCase))
                ?? throw Error($"No {prefix}parameter '{k}'. It has: {string.Join(", ", parameters.Select(x => x.Name))}.");

            var newValue = Parse(p.Value, text, prefix + p.Name);
            if (Equals(newValue, p.Value))
                continue;

            changes.Add(new { field = prefix + p.Name, from = Format(p.Value), to = Format(newValue) });
            actions.Add(CutsceneEditAction.Set<object>(f, () => p.Value, v => p.Value = v, newValue));
        }
    }

    /// <summary>A value of the parameter's own type, as the properties panel keeps it</summary>
    private static object Parse(object current, string text, string name)
    {
        if (current is Color)
        {
            var parts = (text ?? "").Split(new[] { ',', ' ', ';' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length is < 3 or > 4 || !parts.All(x => byte.TryParse(x, NumberStyles.Integer, CultureInfo.InvariantCulture, out _)))
                throw Error($"{name} is a colour: give 'r, g, b' or 'r, g, b, a' (0-255).");

            var b = parts.Select(x => byte.Parse(x, CultureInfo.InvariantCulture)).ToArray();
            return Color.FromArgb(b.Length == 4 ? b[3] : 255, b[0], b[1], b[2]);
        }

        if (current == null)
            throw Error($"{name} has no value to take the type of.");

        return McpMapTools.ParseMapValue(current.GetType(), text, name);
    }

    private static void Execute(CutsceneEditorView view, List<EditorAction> actions)
    {
        // Through the view, so every open view refreshes its scene as after a UI edit
        view.Execute(actions.Count == 1 ? actions[0] : new CompoundAction(actions));
    }
    #endregion
}
