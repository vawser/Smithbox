using ModelContextProtocol.Server;
using SoulsFormats;
using StudioCore.Editors.Common;
using StudioCore.Editors.EsdEditor;
using StudioCore.Editors.MapEditor;
using StudioCore.Editors.TimeActEditor;
using StudioCore.Application;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;
using static StudioCore.Utilities.MCP.McpTools;

namespace StudioCore.Utilities.MCP.Tools;

// P3 structure edits, second part (Claude/Documentation/MCP Analysis.md §11.12): map objects, time act events, ESD
// states and machines.

/// <summary>Map objects: create, delete, change type</summary>
[McpServerToolType]
public static class McpMapStructureTools
{
    [McpServerTool(Name = "list_map_entity_types", Title = "List map object types", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Lists the part, region and event types the project's game can create (what create_map_entity and " +
                 "change_map_entity_type take).")]
    public static Task<string> ListMapEntityTypes(CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var (_, view) = McpMapTools.RequireMapEditor(RequireProject());
            var create = view.CreateAction;

            return ToJson(new
            {
                parts = create.PartsClasses.Select(c => c.Item1).OrderBy(n => n),
                regions = create.RegionClasses.Select(c => c.Item1).OrderBy(n => n),
                events = create.EventClasses.Select(c => c.Item1).OrderBy(n => n)
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "create_map_entity", Title = "Create a map object", Destructive = false, OpenWorld = false)]
    [Description("Creates a part, region or event of a type (from list_map_entity_types) in a loaded map, as one " +
                 "undoable edit, as the Map Editor's Create does: the type's default values, a unique name (a part's " +
                 "from its model, with an instance number). Returns its name; use set_map_entity_fields to fill it in.")]
    public static Task<string> CreateMapEntity(
        [Description("Map ID of a loaded map.")] string map,
        [Description("Type name, e.g. 'Enemy', 'Asset', 'SpawnPoint', 'Treasure'.")] string type,
        [Description("Optional: 'parts', 'regions' or 'events', when the type name is in more than one.")] string kind = null,
        [Description("Optional, parts: the model name, e.g. 'c2010' or 'AEG099_001'.")] string model = null,
        [Description("Optional: position 'x, y, z' in the map's space. Default: the origin.")] string position = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var project = RequireProject();
            var (_, view) = McpMapTools.RequireMapEditor(project);
            var container = McpMapTools.RequireLoadedMap(project, view, map);
            McpMapTools.RequireNotLoading(view);
            var (typeKind, msbType) = RequireType(view, type, kind);

            Vector3? place = null;
            if (!string.IsNullOrWhiteSpace(position))
                place = McpViewportCapture.ParseVector(position, "position");

            if (model != null && typeKind != "parts")
                throw Error("Only parts have a model.");

            void Setup(object o)
            {
                if (model != null && o is IMsbPart part)
                    part.ModelName = model.Trim();

                if (place != null && o.GetType().GetProperty("Position") is { CanWrite: true } prop && prop.PropertyType == typeof(Vector3))
                    prop.SetValue(o, place.Value);
            }

            // Not at the placement orb, which an assistant can't see, and not selected, so the user's selection stays
            var created = view.CreateAction.CreateInMap(msbType, container, Setup, placeAtOrb: false, select: false)
                ?? throw Error($"A {type} can't be created in {container.Name}.");

            return ToJson(new { map = container.Name, kind = typeKind, type = msbType.Name, name = created.Name, model = (created.WrappedObject as IMsbPart)?.ModelName });
        }, cancellationToken);
    }

    [McpServerTool(Name = "delete_map_entities", Title = "Delete map objects", Destructive = true, Idempotent = true, OpenWorld = false)]
    [Description("Deletes parts, regions and/or events of a loaded map by name, as one undoable edit. When other objects " +
                 "refer to them by name, the call fails and lists those references, unless clearReferences is true " +
                 "(then they are emptied in the same edit).")]
    public static Task<string> DeleteMapEntities(
        [Description("Map ID of a loaded map.")] string map,
        [Description("Object names from list_map_entities.")] string[] names,
        [Description("Optional: 'parts', 'regions' or 'events', when a name is used in more than one.")] string kind = null,
        [Description("Optional: empty the references other objects have to them. Default false.")] bool clearReferences = false,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var project = RequireProject();
            var (_, view) = McpMapTools.RequireMapEditor(project);
            var container = McpMapTools.RequireLoadedMap(project, view, map);
            McpMapTools.RequireNotLoading(view);

            if (names == null || names.Length == 0)
                throw Error("No names given.");

            var entities = new List<MsbEntity>();
            foreach (var name in names.Distinct())
            {
                var (entity, _) = McpMapTools.RequireEntity(container, name, kind);
                entities.Add(entity as MsbEntity ?? throw Error($"{name} can't be deleted."));
            }

            // As the editor's Delete: references from objects that stay would point at nothing
            var deleted = entities.Cast<Entity>().ToHashSet();
            var broken = MsbReferences.FindReferencesTo(container, deleted)
                .Where(r => !deleted.Contains(r.Slot.Referrer))
                .ToList();

            if (broken.Count > 0 && !clearReferences)
                throw Error("Other objects refer to these, so nothing was deleted: " +
                            string.Join("; ", broken.Take(20).Select(r => $"{r.Slot.Referrer.Name}.{r.Slot.Property.Name} → {r.Target.Name}")) +
                            (broken.Count > 20 ? $" (and {broken.Count - 20} more)" : "") +
                            ". Pass clearReferences: true to empty them, or change them first.");

            ViewportAction action = new EntDeleteAction(view, entities, true);
            if (broken.Count > 0)
                action = new ViewportCompoundAction(new List<ViewportAction> { new ClearReferencesAction(broken.Select(r => r.Slot)), action });

            view.ViewportActionManager.ExecuteAction(action);

            return ToJson(new
            {
                map = container.Name,
                deleted = entities.Select(e => e.Name),
                clearedReferences = broken.Select(r => $"{r.Slot.Referrer.Name}.{r.Slot.Property.Name}")
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "change_map_entity_type", Title = "Change a map object's type", Destructive = true, Idempotent = true, OpenWorld = false)]
    [Description("Changes a part's, region's or event's type within its kind (e.g. Enemy to DummyEnemy), as one " +
                 "undoable edit. Fields both types have are kept; the others take the new type's defaults.")]
    public static Task<string> ChangeMapEntityType(
        [Description("Map ID of a loaded map.")] string map,
        [Description("Object name from list_map_entities.")] string name,
        [Description("The new type, from list_map_entity_types (same kind).")] string type,
        [Description("Optional: 'parts', 'regions' or 'events', when the name is used in more than one.")] string kind = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var project = RequireProject();
            var (_, view) = McpMapTools.RequireMapEditor(project);
            var container = McpMapTools.RequireLoadedMap(project, view, map);
            McpMapTools.RequireNotLoading(view);
            var (entity, entityKind) = McpMapTools.RequireEntity(container, name, kind);

            if (entity is not MsbEntity msbEntity || entity.WrappedObject == null)
                throw Error($"{name}'s type can't be changed.");

            var oldType = entity.WrappedObject.GetType();
            var kindName = entityKind switch { "part" => "parts", "region" => "regions", _ => "events" };
            var (_, newType) = RequireType(view, type, kindName);

            if (newType == oldType)
                return ToJson(new { changed = false, message = $"{name} is already a {oldType.Name}." });

            // MSBE.Part.Enemy: the MSB class is two levels up, the kind's base class one
            var msbClass = oldType.DeclaringType?.DeclaringType;
            var paramName = oldType.DeclaringType?.Name;

            if (msbClass == null || newType.DeclaringType != oldType.DeclaringType)
                throw Error($"A {oldType.Name} can't become a {newType.Name}.");

            var action = new EntChangeTypeAction(view, msbClass, new List<MsbEntity> { msbEntity },
                new[] { oldType.Name }, new[] { newType.Name }, paramName, false);

            view.ViewportActionManager.ExecuteAction(action);

            return ToJson(new { changed = true, map = container.Name, name = entity.Name, from = oldType.Name, to = entity.WrappedObject.GetType().Name });
        }, cancellationToken);
    }

    private static (string Kind, Type Type) RequireType(MapEditorView view, string type, string kind)
    {
        if (string.IsNullOrWhiteSpace(type))
            throw Error("A type is required. Use list_map_entity_types to see them.");

        var create = view.CreateAction;
        var lists = new List<(string Kind, List<(string, Type)> Classes)>
        {
            ("parts", create.PartsClasses), ("regions", create.RegionClasses), ("events", create.EventClasses)
        };

        if (!string.IsNullOrWhiteSpace(kind))
        {
            var k = kind.Trim().ToLowerInvariant();
            k = k.EndsWith('s') ? k : k + "s";
            lists = lists.Where(l => l.Kind == k).ToList();

            if (lists.Count == 0)
                throw Error("kind must be 'parts', 'regions' or 'events'.");
        }

        var matches = lists
            .SelectMany(l => l.Classes.Where(c => string.Equals(c.Item1, type.Trim(), StringComparison.OrdinalIgnoreCase)).Select(c => (l.Kind, c.Item2)))
            .ToList();

        if (matches.Count == 0)
            throw Error($"'{type}' is not a type this game can create{(string.IsNullOrWhiteSpace(kind) ? "" : $" in {kind}")}. Use list_map_entity_types.");

        if (matches.Count > 1)
            throw Error($"'{type}' is a type of {string.Join(" and ", matches.Select(m => m.Kind))}. Pass kind.");

        return matches[0];
    }
}

/// <summary>Time act events: add, delete</summary>
[McpServerToolType]
public static class McpTimeActStructureTools
{
    /// <summary>The editor's default length of a new event: 10 frames at 30 fps</summary>
    private const float DefaultLength = 10f / 30f;

    [McpServerTool(Name = "add_time_act_event", Title = "Add a time act event", Destructive = false, OpenWorld = false)]
    [Description("Adds an event to an animation, with the type's default parameters, as one undoable edit. Returns its " +
                 "index; set its parameters afterwards with set_time_act_event.")]
    public static Task<string> AddTimeActEvent(
        [Description("Source name from list_time_act_sources.")] string source,
        [Description("Animation name from list_time_act_animations.")] string animation,
        [Description("Event type: its number, or its name from the game's templates (as get_time_act_animation shows).")] string type,
        [Description("Start time in seconds.")] float start,
        [Description("Optional: end time in seconds. Default: start + 10 frames.")] float? end = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var project = RequireProject();
            var (_, bank, view) = McpTimeActTools.RequireTimeActEditor(project);
            var src = McpTimeActTools.RequireSource(bank, source);
            var (entry, anim) = McpTimeActTools.RequireAnimation(src, animation);
            var data = project.Handler.TimeActData;

            if (anim.MiniHeader is TAE.Animation.AnimMiniHeader.ImportOtherAnim)
                throw Error("This animation uses another animation's events; add them there.");

            var template = data.GetTemplate(src) ?? throw Error("This game has no time act templates, so events can't be built.");
            var eventTemplate = RequireEventType(template, type);

            var stop = end ?? start + DefaultLength;
            if (start < 0 || stop < start)
                throw Error("start must be 0 or more, and end at or after start.");

            var unk04 = anim.Events.FirstOrDefault(e => e.Type == eventTemplate.ID)?.Unk04 ?? 0;
            var ev = new TAE.Event(start, stop, eventTemplate.ID, unk04, entry.TimeAct.BigEndian, eventTemplate);

            view.ViewportActionManager.ExecuteAction(new TimeActAddEventAction(view.Selection, entry, anim, ev, groupMap: data.GetGroupMap()));

            var index = anim.Events.IndexOf(ev);
            if (index < 0)
                throw Error("Smithbox did not add the event. Check the Smithbox log.");

            return ToJson(new { source = src.Name, animation = anim.ID, eventIndex = index, type = eventTemplate.ID, name = eventTemplate.Name, start, end = stop });
        }, cancellationToken);
    }

    [McpServerTool(Name = "delete_time_act_events", Title = "Delete time act events", Destructive = true, OpenWorld = false)]
    [Description("Deletes events of an animation by index (from get_time_act_animation), as one undoable edit. The " +
                 "events after them move down, so read the animation again before using indices.")]
    public static Task<string> DeleteTimeActEvents(
        [Description("Source name from list_time_act_sources.")] string source,
        [Description("Animation name from list_time_act_animations.")] string animation,
        [Description("Event indices.")] int[] eventIndices,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var project = RequireProject();
            var (_, bank, view) = McpTimeActTools.RequireTimeActEditor(project);
            var src = McpTimeActTools.RequireSource(bank, source);
            var (entry, anim) = McpTimeActTools.RequireAnimation(src, animation);

            if (eventIndices == null || eventIndices.Length == 0)
                throw Error("No event indices given.");

            var bad = eventIndices.Where(i => i < 0 || i >= anim.Events.Count).ToList();
            if (bad.Count > 0)
                throw Error($"The animation has {anim.Events.Count} events; {string.Join(", ", bad)} is not an index. Nothing was deleted.");

            var events = eventIndices.Distinct().OrderBy(i => i).Select(i => anim.Events[i]).ToList();
            var described = events.Select(e => new { type = e.Type, start = e.StartTime, end = e.EndTime }).ToList();

            view.ViewportActionManager.ExecuteAction(new TimeActDeleteEventsAction(view.Selection, entry, anim, events));

            return ToJson(new { source = src.Name, animation = anim.ID, deleted = described, left = anim.Events.Count });
        }, cancellationToken);
    }

    private static TAE.Template.EventTemplate RequireEventType(TAE.Template.BankTemplate template, string type)
    {
        if (string.IsNullOrWhiteSpace(type))
            throw Error("An event type is required.");

        var t = type.Trim();

        if (int.TryParse(t, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id))
            return template.TryGetValue(id, out var byId) ? byId : throw Error($"This game's templates have no event type {id}.");

        var byName = template.Values.FirstOrDefault(e => string.Equals(e.Name, t, StringComparison.OrdinalIgnoreCase));
        if (byName != null)
            return byName;

        var near = template.Values.Where(e => e.Name != null && e.Name.Contains(t, StringComparison.OrdinalIgnoreCase))
            .Take(30).Select(e => $"{e.ID} {e.Name}").ToList();

        throw Error($"No event type is named '{t}'." + (near.Count > 0 ? $" Similar: {string.Join(", ", near)}." : ""));
    }
}

/// <summary>ESD states and machines: add, copy, delete</summary>
[McpServerToolType]
public static class McpEsdStructureTools
{
    [McpServerTool(Name = "add_esd_state", Title = "Add an ESD state", Destructive = false, OpenWorld = false)]
    [Description("Adds a state to a machine, empty or a copy of another state, as one undoable edit. It gets the next " +
                 "free ID. Nothing leads to it yet: add a condition to another state with set_esd_condition.")]
    public static Task<string> AddEsdState(
        [Description("File name from list_esd_files.")] string file,
        [Description("Machine ID.")] string machine,
        [Description("Optional: a state to copy (its commands and conditions).")] long? copyOf = null,
        [Description("Optional: the state to put it after in the list. Default: the copied state, else the end.")] long? after = null,
        [Description("Optional: the ESD in a binder; default the first.")] string esd = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var (_, data, view) = McpEsdTools.RequireEsdEditor(RequireProject());
            var container = McpEsdTools.RequireContainer(data.PrimaryBank, file);
            var wrapper = McpEsdTools.RequireEsd(container, esd);
            var (machineId, states) = McpEsdTools.RequireMachine(wrapper, machine);

            var state = copyOf != null ? EsdEdits.CloneState(McpEsdTools.RequireState(states, machineId, copyOf.Value)) : new ESD.State();
            var afterId = after ?? copyOf;

            if (afterId != null)
                McpEsdTools.RequireState(states, machineId, afterId.Value);

            var id = EsdEdits.NextStateId(states);
            McpEsdTools.Execute(view, container, wrapper, new List<IEsdOp> { EsdStateOp.AddState(states, id, state, afterId) },
                copyOf != null ? "duplicate state" : "add state");

            return ToJson(new { file = wrapper.Name, machine = EsdLayout.MachineLabel(machineId), state = id, copiedFrom = copyOf });
        }, cancellationToken);
    }

    [McpServerTool(Name = "delete_esd_state", Title = "Delete an ESD state", Destructive = true, OpenWorld = false)]
    [Description("Deletes a state, as one undoable edit. Refused for state 0 (where the machine starts) and for a state " +
                 "a condition still leads to: change those conditions first.")]
    public static Task<string> DeleteEsdState(
        [Description("File name from list_esd_files.")] string file,
        [Description("Machine ID.")] string machine,
        [Description("State ID.")] long state,
        [Description("Optional: the ESD in a binder; default the first.")] string esd = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var (_, data, view) = McpEsdTools.RequireEsdEditor(RequireProject());
            var container = McpEsdTools.RequireContainer(data.PrimaryBank, file);
            var wrapper = McpEsdTools.RequireEsd(container, esd);
            var (machineId, states) = McpEsdTools.RequireMachine(wrapper, machine);
            McpEsdTools.RequireState(states, machineId, state);

            // As the editor's Delete refuses
            if (state == 0)
                throw Error("State 0 is where the machine starts; it can't be deleted.");

            var leading = states.Where(s => s.Key != state && EsdChecks.TransitionsTo(new Dictionary<long, ESD.State> { [s.Key] = s.Value }, state) > 0)
                .Select(s => s.Key).ToList();
            var count = EsdChecks.TransitionsTo(states, state);

            if (count > 0)
                throw Error($"{count} condition(s) lead to state {state}" +
                            (leading.Count > 0 ? $", in state(s) {string.Join(", ", leading)}" : "") + ". Change them first.");

            McpEsdTools.Execute(view, container, wrapper, new List<IEsdOp> { EsdStateOp.RemoveState(states, state) }, "delete state");

            // As the editor's Delete: the deleted state isn't left shown
            if (view.Selection.SelectedFile == wrapper && view.Selection.SelectedMachine == machineId && view.Selection.SelectedState == state)
                view.Selection.ClearItem();

            return ToJson(new { file = wrapper.Name, machine = EsdLayout.MachineLabel(machineId), deleted = state });
        }, cancellationToken);
    }

    [McpServerTool(Name = "add_esd_machine", Title = "Add an ESD machine", Destructive = false, OpenWorld = false)]
    [Description("Adds a state machine, as one undoable edit: a copy of another, or a new one (state 0 going to state 1, " +
                 "which returns; in Demon's Souls an entry machine with one empty state). It gets the next free ID.")]
    public static Task<string> AddEsdMachine(
        [Description("File name from list_esd_files.")] string file,
        [Description("Optional: a machine to copy.")] string copyOf = null,
        [Description("Optional: the ESD in a binder; default the first.")] string esd = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var (_, data, view) = McpEsdTools.RequireEsdEditor(RequireProject());
            var container = McpEsdTools.RequireContainer(data.PrimaryBank, file);
            var wrapper = McpEsdTools.RequireEsd(container, esd);

            long? source = copyOf != null ? McpEsdTools.RequireMachine(wrapper, copyOf).Id : null;
            var plan = source != null ? EsdStructureEdit.DuplicateMachine(wrapper.Esd, source.Value)
                : wrapper.IsDlse ? EsdStructureEdit.NewEntryMachine(wrapper.Esd)
                : EsdStructureEdit.NewMachine(wrapper.Esd);

            RunPlan(view, container, wrapper, plan, source != null ? "duplicate machine" : "new machine");

            return ToJson(new { file = wrapper.Name, machine = EsdLayout.MachineLabel(plan.NewId), copiedFrom = source != null ? EsdLayout.MachineLabel(source.Value) : null });
        }, cancellationToken);
    }

    [McpServerTool(Name = "delete_esd_machine", Title = "Delete an ESD machine", Destructive = true, OpenWorld = false)]
    [Description("Deletes a state machine, as one undoable edit. Refused for the last machine and for one another " +
                 "machine still calls.")]
    public static Task<string> DeleteEsdMachine(
        [Description("File name from list_esd_files.")] string file,
        [Description("Machine ID.")] string machine,
        [Description("Optional: the ESD in a binder; default the first.")] string esd = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var (_, data, view) = McpEsdTools.RequireEsdEditor(RequireProject());
            var container = McpEsdTools.RequireContainer(data.PrimaryBank, file);
            var wrapper = McpEsdTools.RequireEsd(container, esd);
            var (machineId, _) = McpEsdTools.RequireMachine(wrapper, machine);

            RunPlan(view, container, wrapper, EsdStructureEdit.DeleteMachine(wrapper.Esd, machineId), "delete machine");

            // As the editor's Delete: another machine is shown in its place
            if (view.Selection.SelectedFile == wrapper && view.Selection.SelectedMachine == machineId)
                view.Selection.SelectMachine(wrapper.Esd.StateGroups.Keys.OrderBy(k => EsdLayout.IsSubMachine(k) ? 1 : 0).ThenBy(k => k).FirstOrDefault());

            return ToJson(new { file = wrapper.Name, deleted = EsdLayout.MachineLabel(machineId) });
        }, cancellationToken);
    }

    private static void RunPlan(EsdEditorView view, EsdContainer container, EsdFileWrapper wrapper, EsdEditPlan plan, string description)
    {
        if (plan.Op == null)
            throw Error(string.IsNullOrEmpty(plan.Refusal) ? "Smithbox refused the edit." : LOC.Get(plan.Refusal));

        McpEsdTools.Execute(view, container, wrapper, new List<IEsdOp> { plan.Op }, description);
    }
}
