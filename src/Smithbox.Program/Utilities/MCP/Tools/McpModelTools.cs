using ModelContextProtocol.Server;
using SoulsFormats;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Editors.ModelEditor;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using static StudioCore.Utilities.MCP.McpTools;

namespace StudioCore.Utilities.MCP.Tools;

/// <summary>
/// MCP tools for the Model Editor (FLVER models), P6 of Claude/Documentation/MCP Analysis.md §11. Reading needs no
/// viewport: the FLVER is read as the editor would save it. An edit loads the model into the active view, as the
/// editor does, and is a ModelPropertyChangeAction on its viewport history, as the properties panel makes them.
/// </summary>
[McpServerToolType]
public static partial class McpModelTools
{
    private const int MaxItems = 200;

    private static readonly string[] Kinds = { "character", "asset", "part", "mappiece", "collision" };

    #region Read
    [McpServerTool(Name = "list_models", Title = "List models", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Lists the project's model files of a kind ('character', 'asset', 'part', 'mappiece' or " +
                 "'collision'; default all), and whether each has unsaved changes. Pass file to list the FLVER " +
                 "models inside one file.")]
    public static Task<string> ListModels(
        [Description("Optional: the kind of model file.")] string kind = null,
        [Description("Optional: a model file, to list its models.")] string file = null,
        [Description("Optional: only names containing this text.")] string filter = null,
        [Description("Skip this many. Default 0.")] int offset = 0,
        [Description("At most this many. Default 300.")] int limit = 300,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var (_, bank, _) = RequireModelEditor(RequireProject());

            if (!string.IsNullOrWhiteSpace(file))
            {
                var container = RequireContainer(bank, file);

                return ToJson(new
                {
                    file = container.Name,
                    models = container.Models.Select(m => new
                    {
                        model = m.Name,
                        loaded = m.Container != null ? true : (bool?)null,
                        modified = m.IsDirty ? true : (bool?)null
                    })
                });
            }

            var source = string.IsNullOrWhiteSpace(kind) ? bank.Models : kind.Trim().ToLowerInvariant() switch
            {
                "character" or "characters" or "chr" => bank.Characters,
                "asset" or "assets" or "object" or "objects" => bank.Assets,
                "part" or "parts" => bank.Parts,
                "mappiece" or "mappieces" or "map" => bank.MapPieces,
                "collision" or "collisions" => bank.Collisions,
                _ => throw Error($"Unknown kind '{kind}'. Use one of: {string.Join(", ", Kinds)}.")
            };

            var f = filter?.Trim();
            var files = source.Values
                .Where(c => string.IsNullOrEmpty(f) || c.Name.Contains(f, StringComparison.OrdinalIgnoreCase))
                .OrderBy(c => c.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();

            return ToJson(new
            {
                total = files.Count,
                offset,
                files = files.Skip(Math.Max(0, offset)).Take(Math.Clamp(limit, 1, 1000)).Select(c => new
                {
                    file = c.Name,
                    map = string.IsNullOrEmpty(c.MapID) ? null : c.MapID,
                    modified = c.IsDirty() ? true : (bool?)null
                })
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "get_model", Title = "Read a model", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Reads a FLVER model, with unsaved edits: counts, and its dummies, nodes (bones), materials (with " +
                 "textures) and meshes by index. Pass part to list one kind in full, and index for one object's " +
                 "properties (the names set_model_properties takes).")]
    public static Task<string> GetModel(
        [Description("Model file from list_models, e.g. c1000.")] string file,
        [Description("Optional: the model in the file. Default the first.")] string model = null,
        [Description("Optional: 'dummies', 'nodes', 'materials' or 'meshes'.")] string part = null,
        [Description("Optional, with part: one object's index, to read all its properties.")] int? index = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var project = RequireProject();
            var (_, bank, _) = RequireModelEditor(project);
            var (container, wrapper) = RequireModel(bank, file, model);
            var flver = wrapper.GetFlverForReading() ?? throw Error($"{wrapper.Name} could not be read. Check the Smithbox log.");

            if (string.IsNullOrWhiteSpace(part))
            {
                return ToJson(new
                {
                    file = container.Name,
                    model = wrapper.Name,
                    modified = wrapper.IsDirty ? true : (bool?)null,
                    loaded = wrapper.Container != null ? true : (bool?)null,
                    counts = new
                    {
                        dummies = flver.Dummies.Count,
                        nodes = flver.Nodes.Count,
                        materials = flver.Materials.Count,
                        meshes = flver.Meshes.Count,
                        vertices = flver.Meshes.Sum(m => m.Vertices.Count)
                    },
                    materials = flver.Materials.Take(MaxItems).Select((m, i) => Material(m, i)),
                    meshes = flver.Meshes.Take(MaxItems).Select((m, i) => Mesh(flver, m, i)),
                    dummies = flver.Dummies.Take(MaxItems).Select((d, i) => Dummy(d, i)),
                    nodes = flver.Nodes.Count <= 64 ? flver.Nodes.Select((n, i) => Node(n, i)) : null,
                    note = flver.Nodes.Count > 64 ? "Pass part 'nodes' to list the nodes." : null
                });
            }

            var items = Items(flver, part);

            if (index != null)
            {
                if (index < 0 || index >= items.Count)
                    throw Error($"{wrapper.Name} has {items.Count} {Part(part)}.");

                return ToJson(new
                {
                    file = container.Name,
                    model = wrapper.Name,
                    part = Part(part),
                    index,
                    properties = Properties(items[index.Value])
                });
            }

            return ToJson(new
            {
                file = container.Name,
                model = wrapper.Name,
                part = Part(part),
                total = items.Count,
                items = items.Cast<object>().Take(MaxItems * 5).Select((o, i) => o switch
                {
                    FLVER.Dummy d => Dummy(d, i),
                    FLVER.Node n => Node(n, i),
                    FLVER2.Material m => Material(m, i),
                    FLVER2.Mesh m => Mesh(flver, m, i),
                    _ => (object)null
                })
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "check_model", Title = "Check a model", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Runs the Model Editor's check on a model, with unsaved edits: out-of-range material, node and " +
                 "layout indices, broken parent chains, duplicate dummy IDs… The check's errors (or warnings, as " +
                 "set) stop a save.")]
    public static Task<string> CheckModel(
        [Description("Model file from list_models.")] string file,
        [Description("Optional: the model in the file. Default the first.")] string model = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var project = RequireProject();
            var (_, bank, _) = RequireModelEditor(project);
            var (container, wrapper) = RequireModel(bank, file, model);
            var flver = wrapper.GetFlverForReading() ?? throw Error($"{wrapper.Name} could not be read. Check the Smithbox log.");

            var findings = ModelCheckRules.Run(flver, project.Descriptor.ProjectType is ProjectType.DES);
            var issues = findings.Select(f => new ModelCheckIssue(wrapper, f)).OrderBy(i => i.Severity).ToList();

            return ToJson(new
            {
                file = container.Name,
                model = wrapper.Name,
                errors = issues.Count(i => i.Severity == ModelCheckSeverity.Error),
                warnings = issues.Count(i => i.Severity == ModelCheckSeverity.Warning),
                stopsSave = CFG.Current.ModelEditor.ModelEditor_SaveCheck_Enabled
                            && ModelCheck.StopsSave(issues, CFG.Current.ModelEditor.ModelEditor_SaveCheck_Stop_On_Warnings),
                issues = issues.Take(MaxItems).Select(i => new
                {
                    severity = i.Severity.ToString(),
                    kind = i.Finding.Kind.ToString(),
                    on = i.DescribeObject(),
                    text = i.Describe()
                })
            });
        }, cancellationToken);
    }
    #endregion

    #region Write
    [McpServerTool(Name = "set_model_properties", Title = "Edit a model object", Destructive = true, Idempotent = true, OpenWorld = false)]
    [Description("Sets properties of one dummy, node, material or mesh (names from get_model with part and index), as " +
                 "one undoable edit, as the Model Editor's properties panel does. Loads the model into the editor first " +
                 "(the model it had open keeps its history). Paths: 'Name', 'Position', 'Textures[0].Path'. Values: " +
                 "numbers, true/false, enums by name or number, text, 'x, y, z' vectors, 'r, g, b, a' colours. Changing " +
                 "a parent index moves the object in the hierarchy.")]
    public static Task<string> SetModelProperties(
        [Description("Model file from list_models.")] string file,
        [Description("The model in the file, or empty for the first.")] string model,
        [Description("'dummies', 'nodes', 'materials' or 'meshes'.")] string part,
        [Description("The object's index.")] int index,
        [Description("Property path to new value.")] Dictionary<string, string> values,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.RunUntil<string>(() =>
        {
            RequireEditsAllowed();
            var project = RequireProject();
            var (_, bank, view) = RequireModelEditor(project);
            var (container, wrapper) = RequireModel(bank, file, model);

            if (values == null || values.Count == 0)
                throw Error("No values given.");

            Part(part);
            LoadIntoView(view, container, wrapper);

            return () =>
            {
                if (view.Selection.SelectedModelWrapper != wrapper)
                    throw Error($"{wrapper.Name} was unloaded from the Model Editor while it loaded.");

                if (wrapper.Container == null || view.IsLoadingModel)
                    return McpPoll<string>.Wait($"Loading {wrapper.Name}");

                var entities = Part(part) switch
                {
                    "dummies" => wrapper.Container.Dummies,
                    "nodes" => wrapper.Container.Nodes,
                    "materials" => wrapper.Container.Materials,
                    _ => wrapper.Container.Meshes
                };

                if (index < 0 || index >= entities.Count)
                    throw Error($"{wrapper.Name} has {entities.Count} {Part(part)}.");

                var entity = entities[index];
                var actions = new List<ViewportAction>();
                var changes = new List<object>();

                // Parsed first, so a bad value leaves the model untouched
                foreach (var (path, text) in values)
                {
                    var (owner, prop, element) = ResolveProperty(entity.WrappedObject, path);
                    var current = prop.GetValue(owner);
                    var type = element >= 0 ? McpBehaviorTools.ElementType(prop.PropertyType) : prop.PropertyType;
                    var oldValue = element >= 0 ? ((IList)current)[element] : current;
                    var newValue = ParseValue(type, text, path.Trim());

                    if (Equals(oldValue, newValue))
                        continue;

                    actions.Add(new ModelPropertyChangeAction(view, prop, new HashSet<Entity> { entity }, newValue, element, ownerObject: owner));
                    changes.Add(new { property = path.Trim(), from = FormatValue(oldValue), to = FormatValue(newValue) });
                }

                if (actions.Count == 0)
                    return McpPoll<string>.Done(ToJson(new { changed = 0, message = "The object already has these values." }));

                view.ViewportActionManager.ExecuteAction(actions.Count == 1 ? actions[0] : new ViewportCompoundAction(actions));

                return McpPoll<string>.Done(ToJson(new
                {
                    file = container.Name,
                    model = wrapper.Name,
                    part = Part(part),
                    index,
                    changed = changes.Count,
                    changes
                }));
            };
        }, TimeSpan.FromMinutes(2), "The model didn't load in 2 minutes.", cancellationToken: cancellationToken);
    }

    [McpServerTool(Name = "select_model", Title = "Show a model", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Opens a model in the Model Editor, to show it to the user. The model it had open keeps its unsaved " +
                 "changes and history. Changes no data.")]
    public static Task<string> SelectModel(
        [Description("Model file from list_models.")] string file,
        [Description("Optional: the model in the file. Default the first.")] string model = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var (_, bank, view) = RequireModelEditor(RequireProject());
            var (container, wrapper) = RequireModel(bank, file, model);

            LoadIntoView(view, container, wrapper);
            return ToJson(new { selected = $"{container.Name} / {wrapper.Name}", note = "Opening in the Model Editor." });
        }, cancellationToken);
    }
    #endregion

    #region Lookups
    public static (ModelEditorScreen Editor, ModelBank Bank, ModelEditorView View) RequireModelEditor(ProjectEntry project)
    {
        var editor = project.Handler?.ModelEditor;
        var bank = project.Handler?.ModelData?.PrimaryBank;

        if (editor == null || bank == null)
            throw Error("The Model Editor is not enabled for this project.");

        var view = editor.ViewHandler?.ActiveView ?? throw Error("The Model Editor has no open view.");
        return (editor, bank, view);
    }

    private static ModelContainerWrapper RequireContainer(ModelBank bank, string file)
    {
        if (string.IsNullOrWhiteSpace(file))
            throw Error("A model file is required (e.g. c1000). Use list_models.");

        var name = file.Trim();
        var container = bank.Models.FirstOrDefault(e => e.Key.Filename.Equals(name, StringComparison.OrdinalIgnoreCase)).Value
            ?? bank.Models.Values.FirstOrDefault(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
            ?? throw Error($"Model file '{file}' not found. Use list_models.");

        container.PopulateModelList();
        return container;
    }

    private static (ModelContainerWrapper Container, ModelWrapper Wrapper) RequireModel(ModelBank bank, string file, string model)
    {
        var container = RequireContainer(bank, file);
        var wrapper = string.IsNullOrWhiteSpace(model)
            ? container.Models?.FirstOrDefault()
            : container.Models?.FirstOrDefault(m => m.Name.Equals(model.Trim(), StringComparison.OrdinalIgnoreCase));

        if (wrapper == null)
            throw Error(string.IsNullOrWhiteSpace(model)
                ? $"{container.Name} holds no models."
                : $"{container.Name} has no model '{model}'. It has: {string.Join(", ", container.Models.Select(m => m.Name))}.");

        if (wrapper.IsReading)
            wrapper.WaitForRead();

        return (container, wrapper);
    }

    private static void LoadIntoView(ModelEditorView view, ModelContainerWrapper container, ModelWrapper wrapper)
    {
        // Loading the same model again would reload it, dropping its unsaved history
        if (view.Selection.SelectedModelWrapper == wrapper)
            return;

        view.Selection.SelectedModelContainerWrapper = container;

        if (!view.LoadModel(wrapper))
            throw Error($"{wrapper.Name} is open in another Model Editor view.");
    }

    private static string Part(string part) => part?.Trim().ToLowerInvariant() switch
    {
        "dummy" or "dummies" or "dummypoly" => "dummies",
        "node" or "nodes" or "bone" or "bones" => "nodes",
        "material" or "materials" => "materials",
        "mesh" or "meshes" => "meshes",
        _ => throw Error($"Unknown part '{part}'. Use 'dummies', 'nodes', 'materials' or 'meshes'.")
    };

    private static IList Items(FLVER2 flver, string part) => Part(part) switch
    {
        "dummies" => flver.Dummies,
        "nodes" => flver.Nodes,
        "materials" => flver.Materials,
        _ => flver.Meshes
    };

    private static object Dummy(FLVER.Dummy d, int i) => new
    {
        index = i,
        referenceId = d.ReferenceID,
        position = FormatValue(d.Position),
        parentNode = d.ParentBoneIndex,
        attachNode = d.AttachBoneIndex
    };

    private static object Node(FLVER.Node n, int i) => new
    {
        index = i,
        name = n.Name,
        parent = n.ParentIndex,
        translation = FormatValue(n.Translation)
    };

    private static object Material(FLVER2.Material m, int i) => new
    {
        index = i,
        name = m.Name,
        mtd = m.MTD,
        textures = m.Textures.Where(t => !string.IsNullOrEmpty(t.Path)).Select(t => $"{t.ParamName}: {t.Path}")
    };

    private static object Mesh(FLVER2 flver, FLVER2.Mesh m, int i) => new
    {
        index = i,
        material = m.MaterialIndex,
        materialName = m.MaterialIndex >= 0 && m.MaterialIndex < flver.Materials.Count ? flver.Materials[m.MaterialIndex].Name : null,
        node = m.NodeIndex,
        vertices = m.Vertices.Count,
        faceSets = m.FaceSets.Count
    };

    /// <summary>The object's settable properties, and its lists of objects (textures) by index</summary>
    private static SortedDictionary<string, object> Properties(object obj)
    {
        var result = new SortedDictionary<string, object>(StringComparer.Ordinal);

        foreach (var p in obj.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (p.GetIndexParameters().Length > 0)
                continue;

            var value = p.GetValue(obj);

            if (IsSimple(p.PropertyType))
            {
                result[p.Name] = FormatValue(value);
            }
            else if (value is IList list && list.Count > 0)
            {
                var element = McpBehaviorTools.ElementType(p.PropertyType);

                if (IsSimple(element) && list.Count <= 16)
                    result[p.Name] = Enumerable.Range(0, list.Count).Select(i => FormatValue(list[i])).ToList();
                else if (!IsSimple(element) && list.Count <= 32 && element != typeof(FLVER.Vertex))
                    result[p.Name] = Enumerable.Range(0, list.Count).Select(i => Properties(list[i])).ToList();
                else
                    result[p.Name] = $"({list.Count} items)";
            }
        }

        return result;
    }

    [GeneratedRegex(@"^(?<name>[A-Za-z_]\w*)(\[(?<index>\d+)\])?$")]
    private static partial Regex Segment();

    /// <summary>The object holding the property a path names, the property, and the element index (-1 for none)</summary>
    private static (object Owner, PropertyInfo Property, int Element) ResolveProperty(object root, string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw Error("A property name is required.");

        var segments = path.Trim().Split('.');
        var owner = root;

        for (var s = 0; s < segments.Length; s++)
        {
            var match = Segment().Match(segments[s]);
            if (!match.Success)
                throw Error($"'{path}' is not a property path (e.g. 'Name', 'Textures[0].Path').");

            var name = match.Groups["name"].Value;
            var prop = owner.GetType().GetProperty(name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase)
                ?? throw Error($"{owner.GetType().Name} has no property '{name}'. Use get_model with part and index.");

            var index = match.Groups["index"].Success ? int.Parse(match.Groups["index"].Value, CultureInfo.InvariantCulture) : -1;
            var value = prop.GetValue(owner);

            if (index >= 0)
            {
                var list = value as IList ?? throw Error($"'{prop.Name}' is not a list, so it can't take [{index}].");
                if (index >= list.Count)
                    throw Error($"'{prop.Name}' has {list.Count} items; [{index}] is out of range.");

                if (s == segments.Length - 1)
                {
                    if (!IsSimple(McpBehaviorTools.ElementType(prop.PropertyType)))
                        throw Error($"'{segments[s]}' is an object: set one of its properties, e.g. '{segments[s]}.Path'.");
                    if (prop.PropertyType.IsArray && !prop.CanRead)
                        throw Error($"'{prop.Name}' can't be set.");
                    return (owner, prop, index);
                }

                owner = list[index];
                continue;
            }

            if (s == segments.Length - 1)
            {
                if (!prop.CanWrite || !IsSimple(prop.PropertyType))
                    throw Error($"'{path.Trim()}' is a {prop.PropertyType.Name}, which can't be set with a value here.");
                return (owner, prop, -1);
            }

            owner = value ?? throw Error($"'{prop.Name}' is empty.");
        }

        throw Error($"'{path}' is not a property path.");
    }

    private static bool IsSimple(Type t) =>
        t.IsPrimitive || t.IsEnum || t == typeof(string) || t == typeof(Color)
        || t == typeof(System.Numerics.Vector2) || t == typeof(System.Numerics.Vector3) || t == typeof(System.Numerics.Vector4);

    private static object ParseValue(Type type, string text, string path)
    {
        if (type != typeof(Color))
            return McpMapTools.ParseMapValue(type, text, path);

        var parts = (text ?? "").Split(new[] { ',', ' ', ';' }, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length is < 3 or > 4 || !parts.All(x => byte.TryParse(x, NumberStyles.Integer, CultureInfo.InvariantCulture, out _)))
            throw Error($"{path} is a colour: give 'r, g, b' or 'r, g, b, a' (0-255).");

        var b = parts.Select(x => byte.Parse(x, CultureInfo.InvariantCulture)).ToArray();
        return Color.FromArgb(b.Length == 4 ? b[3] : 255, b[0], b[1], b[2]);
    }

    private static string FormatValue(object value) => value switch
    {
        Color c => $"{c.R}, {c.G}, {c.B}, {c.A}",
        _ => McpMapTools.FormatMapValue(value)
    };
    #endregion
}
