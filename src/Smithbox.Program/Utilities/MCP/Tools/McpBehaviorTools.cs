using ModelContextProtocol.Server;
using StudioCore.Application;
using StudioCore.Editors.BehaviorEditor;
using StudioCore.Editors.Common;
using StudioCore.Editors.HavokEditor;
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
/// MCP tools for the Behavior Editor's Havok behaviors (hkbBehaviorGraph files in *.behbnd: state machines, states,
/// clip generators, selectors, modifiers). Objects are found with the editor's own walker (HavokBehaviorSymbols) and
/// read by reflection on the Havok fields the file's profile has. Edits are HavokChangeField actions on the Behavior
/// Editor's active view, so they show in its History and can be undone. AC6's own .bhv format has its own tools (McpBhvTools).
/// </summary>
[McpServerToolType]
public static class McpBehaviorTools
{
    private const int MaxNodesPerCall = 1000;
    private const int MaxListItems = 64;

    private static readonly Regex SegmentPattern = new(@"^(?<name>[A-Za-z_][A-Za-z0-9_]*)(\[(?<index>\d+)\])?$", RegexOptions.Compiled);
    private static readonly Regex NodePattern = new(@"^(?:(?<class>[A-Za-z_][A-Za-z0-9_]*):)?(?<name>.*?)(?:#(?<n>\d+))?$", RegexOptions.Compiled);

    #region Files
    [McpServerTool(Name = "list_behavior_files", Title = "List behavior binders", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Lists the project's behavior binders (*.behbnd, e.g. c0000, c2010; in Bloodborne chr/cNNNN.anibnd, " +
                 "which also hold the clips: saving writes the graph files back into the anibnd) and whether they have unsaved " +
                 "changes. Not for AC6, whose behaviors use FromSoftware's .bhv format: use list_bhv_files.")]
    public static Task<string> ListBehaviorFiles(
        [Description("Optional: only binders whose name contains this text.")] string filter = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var project = RequireProject();
            var (havok, _) = RequireBehaviorEditor(project);
            var bank = havok.HavokBank.BehaviorBank;

            var binders = project.Locator.HavokBehaviorFiles.Entries
                .Where(e => string.IsNullOrWhiteSpace(filter) || e.Filename.Contains(filter.Trim(), StringComparison.OrdinalIgnoreCase))
                .OrderBy(e => e.Filename, StringComparer.OrdinalIgnoreCase)
                .Select(e => new
                {
                    name = e.Filename,
                    path = e.Path,
                    modified = havok.HavokBank.IsBinderDirty(bank, e) ? true : (bool?)null
                })
                .ToList();

            return ToJson(new { count = binders.Count, binders });
        }, cancellationToken);
    }

    [McpServerTool(Name = "list_behavior_graphs", Title = "List the graphs in a behavior binder", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Lists the behavior graph files in a binder (internal paths, used by the other behavior tools), with " +
                 "whether each is loaded or modified.")]
    public static Task<string> ListBehaviorGraphs(
        [Description("Binder name from list_behavior_files, e.g. c0000.")] string binder,
        [Description("Include the binder's other Havok files too. Default false.")] bool allFiles = false,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var project = RequireProject();
            var (havok, _) = RequireBehaviorEditor(project);
            var entry = RequireBinder(project, havok, binder);
            var files = havok.HavokBank.BehaviorBank[entry];

            var list = files
                .Where(f => allFiles || HavokBehaviorScan.IsBehaviorGraphPath(f.Key))
                .OrderBy(f => f.Key, StringComparer.OrdinalIgnoreCase)
                .Select(f => new
                {
                    file = f.Key,
                    loaded = f.Value.IsLoaded() ? true : (bool?)null,
                    modified = f.Value.IsDirty ? true : (bool?)null
                })
                .ToList();

            return ToJson(new { binder = entry.Filename, count = list.Count, files = list });
        }, cancellationToken);
    }

    [McpServerTool(Name = "get_behavior_names", Title = "Behavior name tables", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("A behavior graph's name tables, by index: events, variables, character properties or animations. " +
                 "Integer fields such as m_eventId or m_variableIndex refer to these.")]
    public static Task<string> GetBehaviorNames(
        [Description("Binder name from list_behavior_files.")] string binder,
        [Description("Graph file from list_behavior_graphs.")] string file,
        [Description("'events', 'variables', 'properties' or 'animations'.")] string table,
        [Description("Optional: only names containing this text.")] string filter = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var project = RequireProject();
            var (havok, _) = RequireBehaviorEditor(project);
            var (entry, path, _, symbols) = RequireGraph(project, havok, binder, file);

            var role = table?.Trim().ToLowerInvariant() switch
            {
                "events" or "event" => HavokIndexRole.Event,
                "variables" or "variable" => HavokIndexRole.Variable,
                "properties" or "property" or "characterproperties" => HavokIndexRole.CharacterProperty,
                "animations" or "animation" => HavokIndexRole.Animation,
                _ => throw Error("table must be 'events', 'variables', 'properties' or 'animations'.")
            };

            var names = symbols.GetNames(role);
            var list = new List<object>();

            for (var i = 0; names != null && i < names.Count; i++)
            {
                var name = HavokBehaviorSymbols.GetName(names, i);
                if (!string.IsNullOrWhiteSpace(filter) && !(name ?? "").Contains(filter.Trim(), StringComparison.OrdinalIgnoreCase))
                    continue;
                list.Add(new { index = i, name });
            }

            return ToJson(new { binder = entry.Filename, file = path, table = role.ToString(), count = list.Count, names = list });
        }, cancellationToken);
    }
    #endregion

    #region Nodes
    [McpServerTool(Name = "list_behavior_nodes", Title = "List behavior objects", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Lists the objects of a behavior graph: node reference (used by the other behavior tools: the object's " +
                 "name, 'Class:Name' when a name is shared, '#n' for repeats, or 'Class#n' for an unnamed object), class " +
                 "(e.g. hkbStateMachine, hkbClipGenerator, CustomManualSelectorGenerator) and name.")]
    public static Task<string> ListBehaviorNodes(
        [Description("Binder name from list_behavior_files.")] string binder,
        [Description("Graph file from list_behavior_graphs.")] string file,
        [Description("Optional: only objects of a class whose name contains this text.")] string @class = null,
        [Description("Optional: only objects whose name contains this text.")] string nameFilter = null,
        [Description("Include unnamed objects (binding sets, data). Default false.")] bool includeUnnamed = false,
        [Description("Objects to skip (for paging). Default 0.")] int offset = 0,
        [Description("Objects to return, at most 1000. Default 300.")] int limit = 300,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var project = RequireProject();
            var (havok, _) = RequireBehaviorEditor(project);
            var (entry, path, _, symbols) = RequireGraph(project, havok, binder, file);

            var matched = References(symbols)
                .Where(r => includeUnnamed || r.Name != null)
                .Where(r => string.IsNullOrWhiteSpace(@class) || r.Object.GetType().Name.Contains(@class.Trim(), StringComparison.OrdinalIgnoreCase))
                .Where(r => string.IsNullOrWhiteSpace(nameFilter) || (r.Name ?? "").Contains(nameFilter.Trim(), StringComparison.OrdinalIgnoreCase))
                .ToList();

            var page = matched.Skip(Math.Max(0, offset)).Take(Math.Clamp(limit, 1, MaxNodesPerCall))
                .Select(r => new { node = r.Reference, @class = r.Object.GetType().Name, name = r.Name })
                .ToList();

            return ToJson(new { binder = entry.Filename, file = path, total = matched.Count, offset = Math.Max(0, offset), nodes = page });
        }, cancellationToken);
    }

    [McpServerTool(Name = "get_behavior_node", Title = "Read a behavior object", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("The fields of a behavior object. Value fields show their value; fields pointing at other objects show " +
                 "that object's node reference ('-> ...'), which get_behavior_node can read in turn; lists are expanded. " +
                 "For a state machine, its states (ID and name) are listed too, and the objects referencing this one.")]
    public static Task<string> GetBehaviorNode(
        [Description("Binder name from list_behavior_files.")] string binder,
        [Description("Graph file from list_behavior_graphs.")] string file,
        [Description("Node reference from list_behavior_nodes.")] string node,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var project = RequireProject();
            var (havok, _) = RequireBehaviorEditor(project);
            var (entry, path, wrapper, symbols) = RequireGraph(project, havok, binder, file);
            var refs = References(symbols);
            var target = RequireNode(refs, node);
            var cache = FieldCache(wrapper);
            var byObject = refs.ToDictionary(r => r.Object, r => r.Reference, ReferenceEqualityComparer.Instance);

            var fields = new SortedDictionary<string, object>(StringComparer.Ordinal);
            foreach (var f in cache.GetCachedHavokFields(target.Object.GetType()))
                fields[f.Name] = Describe(f.GetValue(target.Object), byObject, cache, 0);

            var states = target.Object.GetType().Name == "hkbStateMachine"
                ? HavokBehaviorSymbols.GetStates(target.Object).Select(s => new { id = s.StateId, name = s.Name }).ToList()
                : null;

            var parents = symbols.GetParents(target.Object)?
                .Select(p => byObject.TryGetValue(p, out var r) ? r : p.GetType().Name)
                .Distinct()
                .Take(MaxListItems)
                .ToList();

            return ToJson(new
            {
                binder = entry.Filename,
                file = path,
                node = target.Reference,
                @class = target.Object.GetType().Name,
                fields,
                states,
                referencedBy = parents?.Count > 0 ? parents : null
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "set_behavior_node_fields", Title = "Set behavior object fields", Destructive = true, Idempotent = true, OpenWorld = false)]
    [Description("Sets value fields of a behavior object, as one undoable edit: 'm_field' or 'm_list[2]'. Numbers, " +
                 "enums by name or number, true/false, strings, and vectors as 'x, y, z, w'. Fields pointing at other " +
                 "objects can't be set here.")]
    public static Task<string> SetBehaviorNodeFields(
        [Description("Binder name from list_behavior_files.")] string binder,
        [Description("Graph file from list_behavior_graphs.")] string file,
        [Description("Node reference from list_behavior_nodes.")] string node,
        [Description("Field to new value, e.g. {\"m_playbackSpeed\": \"1.2\", \"m_enable\": \"false\"}.")] Dictionary<string, string> values,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var project = RequireProject();
            var (havok, view) = RequireBehaviorEditor(project);
            var (entry, path, wrapper, symbols) = RequireGraph(project, havok, binder, file);
            var target = RequireNode(References(symbols), node);
            var cache = FieldCache(wrapper);

            if (values == null || values.Count == 0)
                throw Error("No values given.");

            var actions = new List<EditorAction>();
            var changes = new List<object>();

            // Parsed first, so a bad value leaves the object untouched
            foreach (var (fieldPath, text) in values)
            {
                var (field, index) = ResolveField(cache, target.Object, fieldPath);
                var current = field.GetValue(target.Object);
                var type = index >= 0 ? ElementType(field.FieldType) : field.FieldType;

                if (!IsSettable(type))
                    throw Error($"{fieldPath.Trim()} is a {type.Name}, which can't be set with a value here.");

                var oldValue = index >= 0 ? ((IList)current)[index] : current;
                var newValue = McpMapTools.ParseMapValue(type, text, fieldPath.Trim());

                if (Equals(oldValue, newValue))
                    continue;

                actions.Add(new HavokChangeField(wrapper, field, target.Object, newValue, index));
                changes.Add(new { field = fieldPath.Trim(), from = McpMapTools.FormatMapValue(oldValue), to = McpMapTools.FormatMapValue(newValue) });
            }

            if (actions.Count == 0)
                return ToJson(new { changed = 0, message = "The fields already have these values." });

            view.ActionManager.ExecuteAction(actions.Count == 1 ? actions[0] : new HavokCompoundAction(wrapper, actions));

            return ToJson(new { binder = entry.Filename, file = path, node = target.Reference, changed = changes.Count, changes });
        }, cancellationToken);
    }

    [McpServerTool(Name = "select_behavior_file", Title = "Show a behavior graph", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Opens a behavior graph in the Behavior Editor and, when it is already open there, selects an object in " +
                 "its outline, to show it to the user. Changes no data.")]
    public static Task<string> SelectBehaviorFile(
        [Description("Binder name from list_behavior_files.")] string binder,
        [Description("Graph file from list_behavior_graphs.")] string file,
        [Description("Optional: node reference to select.")] string node = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var project = RequireProject();
            var (havok, view) = RequireBehaviorEditor(project);
            var (entry, path, wrapper, symbols) = RequireGraph(project, havok, binder, file);

            var alreadyOpen = view.Selection.SelectedFileWrapper == wrapper;

            if (!alreadyOpen)
                view.FileView.SelectBehaviorFile(entry, path);

            string selected = null;

            if (!string.IsNullOrWhiteSpace(node))
            {
                var target = RequireNode(References(symbols), node);
                var outline = view.PropertyView?.BehaviorView?.OutlineView;

                // The outline is built from the file on the next frame after it is opened
                if (alreadyOpen && outline != null)
                {
                    outline.Navigate(target.Object);
                    selected = target.Reference;
                }
            }

            return ToJson(new
            {
                opened = $"{entry.Filename} / {path}",
                selected,
                note = node != null && selected == null
                    ? "The graph was opened; call this again to select the object once its outline has been built."
                    : "Shown in the Behavior Editor."
            });
        }, cancellationToken);
    }
    #endregion

    #region Lookups
    public static (HavokEditorScreen Havok, HavokEditorView View) RequireBehaviorEditor(ProjectEntry project)
    {
        var editor = project.Handler?.BehaviorEditor
            ?? throw Error("The Behavior Editor is not enabled for this project.");

        var havok = editor.HavokBehaviors
            ?? throw Error("This project's behaviors use FromSoftware's .bhv format (AC6), : use list_bhv_files and the other bhv tools.");

        var view = havok.ViewHandler?.ActiveView
            ?? throw Error("The Behavior Editor has no open view.");

        return (havok, view);
    }

    internal static FileDictionaryEntry RequireBinder(ProjectEntry project, HavokEditorScreen havok, string binder)
    {
        if (string.IsNullOrWhiteSpace(binder))
            throw Error("A binder name is required (e.g. c0000). Use list_behavior_files to see them.");

        var name = System.IO.Path.GetFileName(binder.Trim().Replace('\\', '/'));
        foreach (var e in new[] { ".dcx", ".behbnd" })
            if (name.EndsWith(e, StringComparison.OrdinalIgnoreCase))
                name = name[..^e.Length];

        var entry = project.Locator.HavokBehaviorFiles.Entries
            .FirstOrDefault(e => string.Equals(e.Filename, name, StringComparison.OrdinalIgnoreCase))
            ?? throw Error($"Behavior binder '{binder}' not found. Use list_behavior_files to see the names.");

        // The binder's file list (not the files themselves); keeps what is already there
        if (!havok.HavokBank.BehaviorBank.ContainsKey(entry))
            havok.HavokBank.PopulateBehaviorBank(entry);

        if (!havok.HavokBank.BehaviorBank.ContainsKey(entry))
            throw Error($"{entry.Filename} could not be read. Check the Smithbox log.");

        return entry;
    }

    internal static (FileDictionaryEntry Entry, string Path, HavokFileWrapper Wrapper, HavokBehaviorSymbols Symbols) RequireGraph(
        ProjectEntry project, HavokEditorScreen havok, string binder, string file)
    {
        var entry = RequireBinder(project, havok, binder);
        var files = havok.HavokBank.BehaviorBank[entry];

        if (string.IsNullOrWhiteSpace(file))
            throw Error("A graph file is required. Use list_behavior_graphs to see them.");

        var wanted = file.Trim().Replace('/', '\\');
        var key = files.Keys.FirstOrDefault(k => string.Equals(k.Replace('/', '\\'), wanted, StringComparison.OrdinalIgnoreCase));

        // A file name alone, when unique
        if (key == null)
        {
            var byName = files.Keys.Where(k => string.Equals(System.IO.Path.GetFileName(k.Replace('\\', '/')),
                System.IO.Path.GetFileName(wanted.Replace('\\', '/')), StringComparison.OrdinalIgnoreCase)).ToList();

            if (byName.Count > 1)
                throw Error($"'{file}' matches {byName.Count} files; use the full path from list_behavior_graphs.");

            key = byName.FirstOrDefault();
        }

        if (key == null)
            throw Error($"{entry.Filename} has no file '{file}'. Use list_behavior_graphs to see them.");

        havok.HavokBank.LoadBehaviorFile(entry, key);

        var wrapper = files[key];
        if (!wrapper.IsLoaded())
            throw Error($"{key} could not be read. Check the Smithbox log.");

        var cache = FieldCache(wrapper);
        var symbols = HavokBehaviorSymbols.Build(wrapper.Root, cache.GetCachedHavokFields)
            ?? throw Error($"{key} is not a behavior graph (it has no behavior string data).");

        return (entry, key, wrapper, symbols);
    }

    internal static HavokPropertyCache FieldCache(HavokFileWrapper wrapper) =>
        new() { ProfileSource = () => wrapper.Document.Profile };

    internal record NodeRef(object Object, string Name, string Reference);

    /// <summary>
    /// Every object with a reference that stays the same between calls (as long as objects aren't added or removed):
    /// its name, Class:Name when the name is shared by several classes, #n for repeats, Class#n for unnamed objects.
    /// </summary>
    internal static List<NodeRef> References(HavokBehaviorSymbols symbols) =>
        References(symbols.Objects.Select(o => (o, NullIfEmpty(HavokBehaviorSymbols.GetValue(o, "m_name") as string))));

    /// <summary>The same references for any objects, with the names given (null for an unnamed object)</summary>
    internal static List<NodeRef> References(IEnumerable<(object Object, string Name)> named)
    {
        var objects = named.ToList();

        var nameClasses = objects.Where(o => o.Name != null)
            .GroupBy(o => o.Name, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.Select(x => x.Object.GetType().Name).Distinct().Count(), StringComparer.Ordinal);

        var seen = new Dictionary<string, int>(StringComparer.Ordinal);
        var result = new List<NodeRef>(objects.Count);

        foreach (var (obj, name) in objects)
        {
            var baseRef = name == null
                ? obj.GetType().Name
                : nameClasses[name] > 1 ? $"{obj.GetType().Name}:{name}" : name;

            var n = seen.TryGetValue(baseRef, out var c) ? c : 0;
            seen[baseRef] = n + 1;

            var reference = name == null ? $"{baseRef}#{n}" : n == 0 ? baseRef : $"{baseRef}#{n}";
            result.Add(new NodeRef(obj, name, reference));
        }

        return result;
    }

    internal static NodeRef RequireNode(List<NodeRef> refs, string node, string listTool = "list_behavior_nodes", string where = "graph")
    {
        if (string.IsNullOrWhiteSpace(node))
            throw Error($"A node reference is required. Use {listTool} to see them.");

        var wanted = node.Trim();

        var exact = refs.FirstOrDefault(r => r.Reference == wanted)
            ?? refs.FirstOrDefault(r => string.Equals(r.Reference, wanted, StringComparison.OrdinalIgnoreCase));

        if (exact != null)
            return exact;

        // A plain name that is shared: say which references it could be
        var match = NodePattern.Match(wanted);
        var name = match.Success ? match.Groups["name"].Value : wanted;
        var candidates = refs.Where(r => string.Equals(r.Name, name, StringComparison.OrdinalIgnoreCase)).Take(10).ToList();

        throw Error(candidates.Count > 0
            ? $"'{wanted}' is ambiguous or not found. Did you mean: {string.Join(", ", candidates.Select(c => c.Reference))}?"
            : $"No object '{wanted}' in this {where}. Use {listTool} to see them.");
    }

    internal static (FieldInfo Field, int Index) ResolveField(HavokPropertyCache cache, object obj, string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw Error("A field name is required.");

        var match = SegmentPattern.Match(path.Trim());
        if (!match.Success)
            throw Error($"'{path}' is not a field (use m_field or m_field[2]; nested objects are set through their own node).");

        var fields = cache.GetCachedHavokFields(obj.GetType());
        var name = match.Groups["name"].Value;
        var field = fields.FirstOrDefault(f => f.Name == name)
            ?? fields.FirstOrDefault(f => string.Equals(f.Name, name, StringComparison.OrdinalIgnoreCase))
            ?? throw Error($"{obj.GetType().Name} has no field '{name}'. Read the object to see its fields (a nested object's fields are set through that object).");

        var index = -1;

        if (match.Groups["index"].Success)
        {
            index = int.Parse(match.Groups["index"].Value, CultureInfo.InvariantCulture);
            var list = field.GetValue(obj) as IList ?? throw Error($"'{field.Name}' is not a list, so it can't take [{index}].");
            if (index >= list.Count)
                throw Error($"'{field.Name}' has {list.Count} items; [{index}] is out of range.");
        }

        return (field, index);
    }

    internal static Type ElementType(Type collectionType)
    {
        if (collectionType.IsArray)
            return collectionType.GetElementType();
        if (collectionType.IsGenericType)
            return collectionType.GetGenericArguments()[0];
        if (collectionType.BaseType is { IsGenericType: true } b)
            return b.GetGenericArguments()[0];
        return typeof(object);
    }

    private static bool IsSimple(Type type) =>
        type.IsPrimitive || type.IsEnum || type == typeof(string) || type == typeof(decimal)
        || type == typeof(Vector2) || type == typeof(Vector3) || type == typeof(Vector4) || type == typeof(Quaternion);

    internal static bool IsSettable(Type type) =>
        type != typeof(Quaternion) && type != typeof(decimal) && IsSimple(type);

    internal static object Describe(object value, Dictionary<object, string> byObject, HavokPropertyCache cache, int depth)
    {
        if (value == null)
            return null;

        var type = value.GetType();

        if (value is Quaternion q)
            return $"{q.X.ToString("R", CultureInfo.InvariantCulture)}, {q.Y.ToString("R", CultureInfo.InvariantCulture)}, " +
                   $"{q.Z.ToString("R", CultureInfo.InvariantCulture)}, {q.W.ToString("R", CultureInfo.InvariantCulture)}";

        if (IsSimple(type))
            return McpMapTools.FormatMapValue(value);

        if (!type.IsValueType && byObject.TryGetValue(value, out var reference))
            return $"-> {reference}";

        if (value is IList list)
        {
            var items = new List<object>();
            for (var i = 0; i < list.Count && i < MaxListItems; i++)
                items.Add(Describe(list[i], byObject, cache, depth + 1));
            if (list.Count > MaxListItems)
                items.Add($"... {list.Count - MaxListItems} more");
            return items;
        }

        // A struct or an object that isn't one of the graph's nodes: its fields, a little way down
        if (depth >= 2)
            return type.Name;

        var fields = new SortedDictionary<string, object>(StringComparer.Ordinal);
        foreach (var f in cache.GetCachedHavokFields(type))
        {
            try
            {
                fields[f.Name] = Describe(f.GetValue(value), byObject, cache, depth + 1);
            }
            catch (Exception)
            {
                // A field that can't be read for this object: leave it out
            }
        }

        return fields;
    }

    private static string NullIfEmpty(string s) => string.IsNullOrWhiteSpace(s) ? null : s;
    #endregion
}
