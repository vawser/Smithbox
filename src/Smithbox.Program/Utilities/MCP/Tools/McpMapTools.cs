using ModelContextProtocol;
using ModelContextProtocol.Server;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Editors.MapEditor;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using static StudioCore.Utilities.MCP.McpTools;

namespace StudioCore.Utilities.MCP.Tools;

/// <summary>
/// MCP tools for the Map Editor (MSB parts, regions and events). Map objects only exist for loaded maps, so the
/// tools work on loaded maps and load_map loads one as the Map List does. Edits are the Map Editor's own
/// ViewportActions on the active view, so they show in its History, can be undone and mark the map modified.
/// </summary>
[McpServerToolType]
public static class McpMapTools
{
    private const int MaxEntitiesPerCall = 500;
    private const int MaxDepth = 3;
    private const int MaxListItems = 64;

    private static readonly TimeSpan LoadTimeout = TimeSpan.FromMinutes(2);

    private static readonly Regex SegmentPattern = new(@"^(?<name>[A-Za-z_][A-Za-z0-9_]*)(\[(?<index>\d+)\])?$", RegexOptions.Compiled);

    #region Maps
    [McpServerTool(Name = "list_maps", Title = "List maps", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Lists the project's maps: ID (e.g. m10_00_00_00), Smithbox's name for it, and whether it is loaded in the " +
                 "Map Editor, loading, or has unsaved changes. Map objects can only be read or edited once the map is loaded.")]
    public static Task<string> ListMaps(
        [Description("Optional: only maps whose ID or name contains this text.")] string filter = null,
        [Description("Only maps that are loaded. Default false.")] bool loadedOnly = false,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var project = RequireProject();
            var (_, view) = RequireMapEditor(project);

            var maps = new List<object>();

            foreach (var (entry, _) in project.Handler.MapData.PrimaryBank.Maps.OrderBy(e => e.Key.Filename))
            {
                var id = entry.Filename;
                var name = NullIfEmpty(AliasHelper.GetMapNameAlias(project, id));

                if (!string.IsNullOrWhiteSpace(filter)
                    && !id.Contains(filter.Trim(), StringComparison.OrdinalIgnoreCase)
                    && !(name?.Contains(filter.Trim(), StringComparison.OrdinalIgnoreCase) ?? false))
                    continue;

                var container = view.Selection.GetMapContainerFromMapID(id);
                var loaded = container != null && container.LoadState is MapListType.Loaded;

                if (loadedOnly && !loaded)
                    continue;

                maps.Add(new
                {
                    id,
                    name,
                    loaded,
                    loading = view.Universe.IsMapLoading(id) || view.Universe.IsMapQueued(id) ? true : (bool?)null,
                    modified = loaded && container.HasUnsavedChanges ? true : (bool?)null
                });
            }

            return ToJson(new { count = maps.Count, maps });
        }, cancellationToken);
    }

    [McpServerTool(Name = "load_map", Title = "Load a map", ReadOnly = false, Destructive = false, Idempotent = true, OpenWorld = false)]
    [Description("Loads a map in the Map Editor (as the Map List does) and waits until it is ready, up to 2 minutes. " +
                 "Large maps can take a while. Already loaded maps return at once.")]
    public static async Task<string> LoadMap(
        [Description("Map ID, e.g. m10_00_00_00.")] string map,
        IProgress<ProgressNotificationValue> progress = null,
        CancellationToken cancellationToken = default)
    {
        var start = DateTime.UtcNow;
        string id = null;

        return await McpMainThread.RunUntil<string>(() =>
        {
            var project = RequireProject();
            var (_, view) = RequireMapEditor(project);
            id = RequireMapId(project, map);

            if (!IsLoaded(view, id) && !view.Universe.IsMapLoading(id) && !view.Universe.IsMapQueued(id))
                view.Universe.LoadMap(id, false);

            return () =>
            {
                var (_, current) = RequireMapEditor(RequireProject());

                // Loaded, and built: edits are paused until every map load ends
                if (IsLoaded(current, id) && !current.IsAnyMapLoading())
                    return McpPoll<string>.Done(ToJson(new { map = id, loaded = true, seconds = (int)(DateTime.UtcNow - start).TotalSeconds }));

                return McpPoll<string>.Wait(current.Universe.IsMapQueued(id) ? $"{id} is queued" : $"Loading {id}");
            };
        }, LoadTimeout, $"{map} is still loading after {LoadTimeout.TotalMinutes:0} minutes. Check list_maps later.",
            progress, cancellationToken);
    }
    #endregion

    #region Entities
    [McpServerTool(Name = "list_map_entities", Title = "List map objects", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Lists the parts, regions and events of a loaded map: name (used by the other map tools), kind, MSB type " +
                 "(e.g. Enemy, Asset, Treasure), and for parts the model and entity ID.")]
    public static Task<string> ListMapEntities(
        [Description("Map ID of a loaded map.")] string map,
        [Description("'parts', 'regions', 'events' or 'all'. Default 'all'.")] string kind = "all",
        [Description("Optional: only this MSB type (e.g. Enemy, Asset, Collision).")] string type = null,
        [Description("Optional: only objects whose name or model contains this text.")] string nameFilter = null,
        [Description("Objects to skip (for paging). Default 0.")] int offset = 0,
        [Description("Objects to return, at most 500. Default 200.")] int limit = 200,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var project = RequireProject();
            var (_, view) = RequireMapEditor(project);
            var container = RequireLoadedMap(project, view, map);

            var matched = Entities(container, kind)
                .Where(e => string.IsNullOrWhiteSpace(type) || string.Equals(TypeName(e.Entity), type.Trim(), StringComparison.OrdinalIgnoreCase))
                .Where(e => string.IsNullOrWhiteSpace(nameFilter)
                    || (e.Entity.Name ?? "").Contains(nameFilter.Trim(), StringComparison.OrdinalIgnoreCase)
                    || (ReadString(e.Entity, "ModelName") ?? "").Contains(nameFilter.Trim(), StringComparison.OrdinalIgnoreCase))
                .ToList();

            var page = matched.Skip(Math.Max(0, offset)).Take(Math.Clamp(limit, 1, MaxEntitiesPerCall))
                .Select(e => new
                {
                    name = e.Entity.Name,
                    kind = e.Kind,
                    type = TypeName(e.Entity),
                    model = NullIfEmpty(ReadString(e.Entity, "ModelName")),
                    entityId = ReadEntityId(e.Entity)
                })
                .ToList();

            return ToJson(new { map = container.Name, total = matched.Count, offset = Math.Max(0, offset), entities = page });
        }, cancellationToken);
    }

    [McpServerTool(Name = "get_map_entity", Title = "Get a map object", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("All fields of a part, region or event. Nested objects and arrays are expanded; vectors are 'x, y, z'. " +
                 "Field paths for set_map_entity_fields are the keys joined with '.', with [i] for array items.")]
    public static Task<string> GetMapEntity(
        [Description("Map ID of a loaded map.")] string map,
        [Description("Object name from list_map_entities.")] string name,
        [Description("Optional: 'parts', 'regions' or 'events', when a name is used in more than one.")] string kind = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var project = RequireProject();
            var (_, view) = RequireMapEditor(project);
            var container = RequireLoadedMap(project, view, map);
            var (entity, entityKind) = RequireEntity(container, name, kind);

            return ToJson(new
            {
                map = container.Name,
                name = entity.Name,
                kind = entityKind,
                type = TypeName(entity),
                fields = Describe(entity.WrappedObject, 0)
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "set_map_entity_fields", Title = "Set map object fields", Destructive = true, Idempotent = true, OpenWorld = false)]
    [Description("Sets fields of a part, region or event, as one undoable edit. Paths as in get_map_entity, e.g. " +
                 "'Position', 'EntityID', 'EntityGroupIDs[2]', 'Unk1.SomeField'. Vectors take 'x, y, z'; enums take a name " +
                 "or number; true/false for bools. Setting 'Name' renames the object.")]
    public static Task<string> SetMapEntityFields(
        [Description("Map ID of a loaded map.")] string map,
        [Description("Object name from list_map_entities.")] string name,
        [Description("Field path to new value, e.g. {\"Position\": \"10, 0, -5\", \"EntityID\": \"10001234\"}.")] Dictionary<string, string> values,
        [Description("Optional: 'parts', 'regions' or 'events', when a name is used in more than one.")] string kind = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var project = RequireProject();
            var (_, view) = RequireMapEditor(project);
            var container = RequireLoadedMap(project, view, map);
            RequireNotLoading(view);
            var (entity, _) = RequireEntity(container, name, kind);

            if (values == null || values.Count == 0)
                throw Error("No values given.");

            // One PropChangeAction per object that changes (the entity's MSB object, or a nested one)
            var actions = new Dictionary<object, PropChangeAction>(ReferenceEqualityComparer.Instance);
            var changes = new List<object>();

            // Parse everything first, so a bad value leaves the object untouched
            foreach (var (path, text) in values)
            {
                var (owner, prop, index) = ResolvePath(entity.WrappedObject, path);
                var targetType = index >= 0 ? ElementType(prop.PropertyType) : prop.PropertyType;
                var newValue = ParseMapValue(targetType, text, path);
                var oldValue = index >= 0 ? GetIndexed(prop.GetValue(owner), index) : prop.GetValue(owner);

                if (Equals(oldValue, newValue))
                    continue;

                if (!actions.TryGetValue(owner, out var action))
                {
                    action = new PropChangeAction(entity, owner);
                    action.SetPostExecutionAction(_ => entity.UpdateRenderModel());
                    actions[owner] = action;
                }

                action.AddPropertyChange(prop, newValue, index);
                changes.Add(new { field = path.Trim(), from = FormatMapValue(oldValue), to = FormatMapValue(newValue) });
            }

            if (changes.Count == 0)
                return ToJson(new { changed = 0, message = "All fields already had these values." });

            var list = actions.Values.Cast<ViewportAction>().ToList();
            view.ViewportActionManager.ExecuteAction(list.Count == 1 ? list[0] : new ViewportCompoundAction(list));

            return ToJson(new { map = container.Name, name = entity.Name, changed = changes.Count, changes });
        }, cancellationToken);
    }

    [McpServerTool(Name = "duplicate_map_entity", Title = "Duplicate a map object", Destructive = false, OpenWorld = false)]
    [Description("Copies a part, region or event in the same map, as one undoable edit. The copy gets a new name (its " +
                 "instance number goes up) and its entity ID is cleared. Returns the copy's name; use set_map_entity_fields " +
                 "to move or change it.")]
    public static Task<string> DuplicateMapEntity(
        [Description("Map ID of a loaded map.")] string map,
        [Description("Object name from list_map_entities.")] string name,
        [Description("Optional: 'parts', 'regions' or 'events', when a name is used in more than one.")] string kind = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var project = RequireProject();
            var (_, view) = RequireMapEditor(project);
            var container = RequireLoadedMap(project, view, map);
            RequireNotLoading(view);
            var (entity, entityKind) = RequireEntity(container, name, kind);

            if (entity is not MsbEntity msbEntity)
                throw Error($"{name} can't be duplicated.");

            var action = new EntDuplicateAction(view, new List<MsbEntity> { msbEntity },
                incrementInstanceID: true, clearEntityID: true);

            view.ViewportActionManager.ExecuteAction(action);

            var copies = action.CreatedClones.Select(c => c.Name).ToList();
            if (copies.Count == 0)
                throw Error($"Smithbox did not duplicate {name}. Check the Smithbox log.");

            return ToJson(new { map = container.Name, kind = entityKind, source = entity.Name, copies });
        }, cancellationToken);
    }

    [McpServerTool(Name = "select_map_entity", Title = "Show a map object", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Selects a part, region or event in the Map Editor and frames it in the viewport, to show it to the user. " +
                 "Changes no data.")]
    public static Task<string> SelectMapEntity(
        [Description("Map ID of a loaded map.")] string map,
        [Description("Object name from list_map_entities.")] string name,
        [Description("Optional: 'parts', 'regions' or 'events', when a name is used in more than one.")] string kind = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var project = RequireProject();
            var (_, view) = RequireMapEditor(project);
            var container = RequireLoadedMap(project, view, map);
            var (entity, _) = RequireEntity(container, name, kind);

            view.ViewportSelection.ClearSelection();
            view.ViewportSelection.AddSelection(entity);
            view.FrameAction.ApplyViewportFrame();

            return ToJson(new { selected = entity.Name, map = container.Name, note = "Shown in the Map Editor's viewport." });
        }, cancellationToken);
    }
    #endregion

    #region Lookups
    public static (MapEditorScreen Editor, MapEditorView View) RequireMapEditor(ProjectEntry project)
    {
        var editor = project.Handler?.MapEditor;

        if (editor == null || project.Handler.MapData?.PrimaryBank == null)
            throw Error("The Map Editor is not enabled for this project.");

        var view = editor.ViewHandler?.ActiveView;
        if (view == null)
            throw Error("The Map Editor has no open view.");

        return (editor, view);
    }

    internal static string RequireMapId(ProjectEntry project, string map)
    {
        if (string.IsNullOrWhiteSpace(map))
            throw Error("A map ID is required (e.g. m10_00_00_00). Use list_maps to see them.");

        var wanted = map.Trim();
        var id = project.Handler.MapData.PrimaryBank.Maps.Keys
            .Select(k => k.Filename)
            .FirstOrDefault(f => string.Equals(f, wanted, StringComparison.OrdinalIgnoreCase));

        return id ?? throw Error($"Map '{wanted}' not found. Use list_maps to see the IDs.");
    }

    internal static bool IsLoaded(MapEditorView view, string mapId)
    {
        var container = view.Selection.GetMapContainerFromMapID(mapId);
        return container != null && container.LoadState is MapListType.Loaded;
    }

    internal static MapContainer RequireLoadedMap(ProjectEntry project, MapEditorView view, string map)
    {
        var id = RequireMapId(project, map);

        if (!IsLoaded(view, id))
            throw Error(view.Universe.IsMapLoading(id) || view.Universe.IsMapQueued(id)
                ? $"{id} is still loading. Try again in a moment."
                : $"{id} is not loaded. Call load_map first.");

        return view.Selection.GetMapContainerFromMapID(id);
    }

    internal static IEnumerable<(Entity Entity, string Kind)> Entities(MapContainer container, string kind)
    {
        var k = string.IsNullOrWhiteSpace(kind) ? "all" : kind.Trim().ToLowerInvariant();

        if (k is not ("all" or "parts" or "part" or "regions" or "region" or "events" or "event"))
            throw Error("kind must be 'parts', 'regions', 'events' or 'all'.");

        IEnumerable<(Entity, string)> Of(List<Entity> list, string name) =>
            (list ?? new List<Entity>()).Where(e => e?.WrappedObject != null).Select(e => (e, name));

        var result = Enumerable.Empty<(Entity, string)>();

        if (k is "all" or "parts" or "part")
            result = result.Concat(Of(container.Parts, "part"));
        if (k is "all" or "regions" or "region")
            result = result.Concat(Of(container.Regions, "region"));
        if (k is "all" or "events" or "event")
            result = result.Concat(Of(container.Events, "event"));

        return result;
    }

    internal static (Entity Entity, string Kind) RequireEntity(MapContainer container, string name, string kind)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw Error("An object name is required. Use list_map_entities to see them.");

        var matches = Entities(container, kind).Where(e => e.Entity.Name == name.Trim()).ToList();

        if (matches.Count == 0)
            throw Error($"{container.Name} has no {(string.IsNullOrWhiteSpace(kind) ? "object" : kind.Trim())} named '{name}'.");

        if (matches.Select(m => m.Kind).Distinct().Count() > 1)
            throw Error($"'{name}' is used by more than one kind ({string.Join(", ", matches.Select(m => m.Kind).Distinct())}). Pass kind.");

        return matches[0];
    }

    /// <summary>
    /// The Map Editor pauses edits, undo and redo while any map is loading (its build runs after it is listed as
    /// loaded), and would drop the edit with only a log line, so map edits are refused with the reason instead
    /// </summary>
    internal static void RequireNotLoading(MapEditorView view)
    {
        if (view.IsAnyMapLoading())
            throw Error("A map is still loading, and the Map Editor makes no edits until it finishes. Try again in a moment.");
    }

    internal static string TypeName(Entity entity) => entity.WrappedObject?.GetType().Name;

    private static string ReadString(Entity entity, string property)
    {
        return entity.WrappedObject?.GetType().GetProperty(property)?.GetValue(entity.WrappedObject) as string;
    }

    private static string ReadEntityId(Entity entity)
    {
        var value = entity.WrappedObject?.GetType().GetProperty("EntityID")?.GetValue(entity.WrappedObject);
        return value == null || Convert.ToInt64(value, CultureInfo.InvariantCulture) is 0 or -1 ? null : FormatMapValue(value);
    }

    private static string NullIfEmpty(string s) => string.IsNullOrWhiteSpace(s) ? null : s;
    #endregion

    #region Field paths
    /// <summary>
    /// The object, property and array index (-1 for none) a path like "Unk1.Values[2]" sets.
    /// </summary>
    private static (object Owner, PropertyInfo Property, int Index) ResolvePath(object root, string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw Error("A field path is required.");

        var segments = path.Trim().Split('.');
        var current = root;

        for (var i = 0; i < segments.Length; i++)
        {
            var match = SegmentPattern.Match(segments[i].Trim());
            if (!match.Success)
                throw Error($"'{path}' is not a valid field path (use Name, Name[2] or Outer.Inner).");

            var prop = current.GetType().GetProperty(match.Groups["name"].Value,
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

            if (prop == null || prop.GetIndexParameters().Length > 0)
                throw Error($"{current.GetType().Name} has no field '{match.Groups["name"].Value}'. Use get_map_entity to see the fields.");

            var index = match.Groups["index"].Success ? int.Parse(match.Groups["index"].Value, CultureInfo.InvariantCulture) : -1;
            var isLast = i == segments.Length - 1;

            if (isLast)
            {
                if (index >= 0)
                {
                    var collection = prop.GetValue(current) as IList
                        ?? throw Error($"'{prop.Name}' is not a list, so it can't take [{index}].");
                    if (index >= collection.Count)
                        throw Error($"'{prop.Name}' has {collection.Count} items; [{index}] is out of range.");
                }
                else if (!prop.CanWrite)
                {
                    throw Error($"'{prop.Name}' can't be set.");
                }

                return (current, prop, index);
            }

            var next = prop.GetValue(current);
            if (index >= 0)
                next = GetIndexed(next, index);

            if (next == null || next.GetType().IsValueType || next is string)
                throw Error($"'{segments[i]}' in '{path}' is not an object with fields.");

            current = next;
        }

        throw Error($"'{path}' is not a valid field path.");
    }

    private static object GetIndexed(object collection, int index)
    {
        if (collection is not IList list)
            throw Error("That field is not a list.");
        if (index < 0 || index >= list.Count)
            throw Error($"Index {index} is out of range (the list has {list.Count} items).");
        return list[index];
    }

    private static Type ElementType(Type collectionType)
    {
        if (collectionType.IsArray)
            return collectionType.GetElementType();
        if (collectionType.IsGenericType)
            return collectionType.GetGenericArguments()[0];
        return typeof(object);
    }

    internal static object ParseMapValue(Type type, string text, string path)
    {
        if (text == null)
            throw Error($"No value given for {path}.");

        var s = text.Trim();
        var inv = CultureInfo.InvariantCulture;

        try
        {
            if (type == typeof(string)) return text;
            if (type == typeof(bool))
            {
                if (s == "1") return true;
                if (s == "0") return false;
                return bool.Parse(s);
            }
            if (type.IsEnum)
            {
                if (Enum.TryParse(type, s, true, out var e))
                    return e;
                throw new FormatException();
            }
            if (type == typeof(Vector3))
            {
                var p = Components(s, 3);
                return new Vector3(p[0], p[1], p[2]);
            }
            if (type == typeof(Vector2))
            {
                var p = Components(s, 2);
                return new Vector2(p[0], p[1]);
            }
            if (type == typeof(Vector4))
            {
                var p = Components(s, 4);
                return new Vector4(p[0], p[1], p[2], p[3]);
            }
            if (type == typeof(float)) return float.Parse(s, NumberStyles.Float, inv);
            if (type == typeof(double)) return double.Parse(s, NumberStyles.Float, inv);
            if (type == typeof(sbyte)) return sbyte.Parse(s, inv);
            if (type == typeof(byte)) return byte.Parse(s, inv);
            if (type == typeof(short)) return short.Parse(s, inv);
            if (type == typeof(ushort)) return ushort.Parse(s, inv);
            if (type == typeof(int)) return int.Parse(s, inv);
            if (type == typeof(uint)) return uint.Parse(s, inv);
            if (type == typeof(long)) return long.Parse(s, inv);
            if (type == typeof(ulong)) return ulong.Parse(s, inv);
        }
        catch (Exception e) when (e is FormatException or OverflowException or ArgumentException)
        {
            throw Error($"'{text}' is not a valid {type.Name} value for {path}.");
        }

        throw Error($"{path} is a {type.Name}, which can't be set with a value. Set its fields instead (e.g. {path}.Field).");
    }

    private static float[] Components(string s, int count)
    {
        var parts = s.Split(new[] { ',', ' ', ';' }, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != count)
            throw new FormatException();
        return parts.Select(p => float.Parse(p, NumberStyles.Float, CultureInfo.InvariantCulture)).ToArray();
    }
    #endregion

    #region Formatting
    internal static string FormatMapValue(object value)
    {
        return value switch
        {
            null => null,
            Vector3 v => $"{F(v.X)}, {F(v.Y)}, {F(v.Z)}",
            Vector2 v => $"{F(v.X)}, {F(v.Y)}",
            Vector4 v => $"{F(v.X)}, {F(v.Y)}, {F(v.Z)}, {F(v.W)}",
            bool b => b ? "true" : "false",
            Enum e => e.ToString(),
            _ => FormatValue(value)
        };

        static string F(float f) => f.ToString("R", CultureInfo.InvariantCulture);
    }

    private static bool IsSimple(Type type) =>
        type.IsPrimitive || type.IsEnum || type == typeof(string) || type == typeof(decimal)
        || type == typeof(Vector2) || type == typeof(Vector3) || type == typeof(Vector4);

    /// <summary>
    /// The object's public fields as a tree: simple values as text, nested objects and lists expanded to MaxDepth.
    /// </summary>
    private static object Describe(object obj, int depth)
    {
        if (obj == null)
            return null;

        var type = obj.GetType();

        if (IsSimple(type))
            return FormatMapValue(obj);

        if (obj is IList list)
        {
            var items = new List<object>();
            for (var i = 0; i < list.Count && i < MaxListItems; i++)
                items.Add(depth >= MaxDepth && list[i] != null && !IsSimple(list[i].GetType()) ? list[i].GetType().Name : Describe(list[i], depth + 1));
            if (list.Count > MaxListItems)
                items.Add($"... {list.Count - MaxListItems} more");
            return items;
        }

        if (depth >= MaxDepth)
            return type.Name;

        var fields = new SortedDictionary<string, object>(StringComparer.Ordinal);

        foreach (var prop in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (!prop.CanRead || prop.GetIndexParameters().Length > 0)
                continue;

            try
            {
                fields[prop.Name] = Describe(prop.GetValue(obj), depth + 1);
            }
            catch (Exception)
            {
                // A computed property that can't be read for this object: leave it out
            }
        }

        return fields;
    }
    #endregion
}
