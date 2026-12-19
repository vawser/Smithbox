using ModelContextProtocol.Server;
using SoulsFormats;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Editors.MaterialEditor;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using static StudioCore.Utilities.MCP.McpTools;
using MaterialReference = StudioCore.Editors.MaterialEditor.MaterialReference;

namespace StudioCore.Utilities.MCP.Tools;

/// <summary>
/// MCP tools for the Material Editor (MTD and MATBIN files in the material binders). Every material is in memory once
/// the project loads. Edits are MatPropertyChange actions on the active view's ActionManager, as the editor's own
/// search-and-set tool makes them, so they show in its History, can be undone and mark the material modified.
/// </summary>
[McpServerToolType]
public static class McpMaterialTools
{
    #region Materials
    [McpServerTool(Name = "list_materials", Title = "List materials", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Lists the project's materials (MTD and MATBIN files): short name (used by the other material tools), " +
                 "type, the binder holding it, and unsaved changes. Models refer to materials by short name.")]
    public static Task<string> ListMaterials(
        [Description("'mtd', 'matbin' or 'all'. Default 'all'.")] string type = "all",
        [Description("Optional: only materials whose name contains this text.")] string filter = null,
        [Description("Optional: only materials using a shader whose path contains this text.")] string shader = null,
        [Description("Materials to skip (for paging). Default 0.")] int offset = 0,
        [Description("Materials to return, at most 1000. Default 300.")] int limit = 300,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var (_, bank, _) = RequireMaterialEditor(RequireProject());
            var wanted = ParseType(type, allowAll: true);

            var matched = new List<object>();

            foreach (var binder in bank.BindersInLoadOrder())
            {
                if (wanted != null && binder.SourceType != wanted)
                    continue;

                foreach (var key in binder.FileOrder)
                {
                    var name = MaterialBank.ShortNameOf(key);

                    if (!string.IsNullOrWhiteSpace(filter) && !name.Contains(filter.Trim(), StringComparison.OrdinalIgnoreCase))
                        continue;

                    var file = binder.GetFile(key);
                    var shaderPath = ShaderPath(file);

                    if (!string.IsNullOrWhiteSpace(shader) && !(shaderPath ?? "").Contains(shader.Trim(), StringComparison.OrdinalIgnoreCase))
                        continue;

                    matched.Add(new
                    {
                        name,
                        type = binder.SourceType.ToString(),
                        binder = binder.Name,
                        shader = shaderPath,
                        unreadable = file == null ? true : (bool?)null,
                        modified = file?.IsDirty == true ? true : (bool?)null
                    });
                }
            }

            var page = matched.Skip(Math.Max(0, offset)).Take(Math.Clamp(limit, 1, 1000)).ToList();

            return ToJson(new { total = matched.Count, offset = Math.Max(0, offset), materials = page });
        }, cancellationToken);
    }

    [McpServerTool(Name = "get_material", Title = "Get a material", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("A material's shader, params (name, type, value; vectors as comma-separated numbers) and samplers or " +
                 "textures (type and texture path), plus Smithbox's checks of it (errors block saving).")]
    public static Task<string> GetMaterial(
        [Description("Material short name from list_materials, e.g. c2010_body.")] string name,
        [Description("Optional: 'mtd' or 'matbin', when both exist (MATBIN is used otherwise, as the game does).")] string type = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var (_, bank, _) = RequireMaterialEditor(RequireProject());
            var reference = RequireMaterial(bank, name, type);
            var material = MaterialOf(reference.File);

            var checks = MaterialChecks.Check(material)
                .Select(f => new { severity = f.Severity.ToString(), check = f.Code, target = NullIfEmpty(f.Target) })
                .ToList();

            object body = material switch
            {
                MTD m => new
                {
                    shader = m.ShaderPath,
                    description = NullIfEmpty(m.Description),
                    @params = m.Params.Select(p => new { name = p.Name, type = p.Type.ToString(), value = MaterialQueryMatcher.ValueText(p.Value) }),
                    textures = m.Textures.Select(t => new { type = t.Type, path = t.Path, uv = t.UVNumber })
                },
                MATBIN m => new
                {
                    shader = m.ShaderPath,
                    sourcePath = m.SourcePath,
                    @params = m.Params.Select(p => new { name = p.Name, type = p.Type.ToString(), value = MaterialQueryMatcher.ValueText(p.Value) }),
                    samplers = m.Samplers.Select(s => new { type = s.Type, path = s.Path })
                },
                _ => null
            };

            return ToJson(new
            {
                name = MaterialBank.ShortNameOf(reference.FileKey),
                type = reference.SourceType.ToString(),
                binder = reference.BinderEntry.Filename,
                modified = reference.File.IsDirty ? true : (bool?)null,
                material = body,
                checks = checks.Count > 0 ? checks : null
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "set_material_values", Title = "Set material values", Destructive = true, Idempotent = true, OpenWorld = false)]
    [Description("Sets param values and/or texture paths of a material, as one undoable edit. A param value keeps its " +
                 "type and length: give one number per component ('1, 0.5, 0.5, 1'), one number for all components, or " +
                 "true/false for a bool. Textures are set by sampler or texture type (e.g. g_DiffuseTexture). Params and " +
                 "textures can't be added or removed here.")]
    public static Task<string> SetMaterialValues(
        [Description("Material short name from list_materials.")] string name,
        [Description("Optional: param name to new value, e.g. {\"g_DiffuseColor\": \"1, 0, 0, 1\"}.")] Dictionary<string, string> @params = null,
        [Description("Optional: sampler/texture type to new texture path, e.g. {\"g_DiffuseTexture\": \"N:\\\\...\\\\c2010_a.tif\"}.")] Dictionary<string, string> textures = null,
        [Description("Optional: 'mtd' or 'matbin', when both exist.")] string type = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var (_, bank, view) = RequireMaterialEditor(RequireProject());
            var reference = RequireMaterial(bank, name, type);
            var file = reference.File;
            var material = MaterialOf(file);

            if ((@params == null || @params.Count == 0) && (textures == null || textures.Count == 0))
                throw Error("No values given: pass params and/or textures.");

            var actions = new List<EditorAction>();
            var changes = new List<object>();

            // Everything is parsed first, so a bad value leaves the material untouched
            foreach (var (paramName, text) in @params ?? new())
            {
                var (entry, value, prop) = FindParam(material, paramName);

                if (!MaterialValueEdit.TryApply(value, MaterialValueEdit.Operation.Set, text, out var newValue))
                    throw Error($"'{text}' doesn't fit {paramName} (currently '{MaterialQueryMatcher.ValueText(value)}'): give " +
                                "one number per component, one number for all, or true/false for a bool.");

                if (MaterialQueryMatcher.ValueText(newValue) == MaterialQueryMatcher.ValueText(value))
                    continue;

                actions.Add(new MatPropertyChange(view, file, prop, entry, newValue));
                changes.Add(new { param = paramName.Trim(), from = MaterialQueryMatcher.ValueText(value), to = MaterialQueryMatcher.ValueText(newValue) });
            }

            foreach (var (textureType, path) in textures ?? new())
            {
                var (entry, oldPath, prop) = FindTexture(material, textureType);

                if (path == null)
                    throw Error($"No path given for {textureType}.");

                if (oldPath == path)
                    continue;

                actions.Add(new MatPropertyChange(view, file, prop, entry, path));
                changes.Add(new { texture = textureType.Trim(), from = oldPath, to = path });
            }

            if (actions.Count == 0)
                return ToJson(new { changed = 0, message = "All values already had these values." });

            view.ActionManager.ExecuteAction(actions.Count == 1 ? actions[0] : new CompoundAction(actions));

            return ToJson(new { name = MaterialBank.ShortNameOf(reference.FileKey), type = reference.SourceType.ToString(), changed = changes.Count, changes });
        }, cancellationToken);
    }

    [McpServerTool(Name = "select_material", Title = "Show a material", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Selects a material in the Material Editor, to show it to the user. Changes no data.")]
    public static Task<string> SelectMaterial(
        [Description("Material short name from list_materials.")] string name,
        [Description("Optional: 'mtd' or 'matbin', when both exist.")] string type = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var (_, bank, view) = RequireMaterialEditor(RequireProject());
            var reference = RequireMaterial(bank, name, type);

            view.Selection.JumpTo(bank, reference);

            return ToJson(new { selected = MaterialBank.ShortNameOf(reference.FileKey), type = reference.SourceType.ToString(), note = "Shown in the Material Editor." });
        }, cancellationToken);
    }
    #endregion

    #region Lookups
    public static (MaterialEditorScreen Editor, MaterialBank Bank, MaterialEditorView View) RequireMaterialEditor(ProjectEntry project)
    {
        var editor = project.Handler?.MaterialEditor;
        var bank = project.Handler?.MaterialData?.PrimaryBank;

        if (editor == null || bank == null)
            throw Error("The Material Editor is not enabled for this project.");

        var view = editor.ViewHandler?.ActiveView
            ?? throw Error("The Material Editor has no open view.");

        return (editor, bank, view);
    }

    private static MaterialSourceType? ParseType(string type, bool allowAll)
    {
        var t = type?.Trim().ToLowerInvariant();

        return t switch
        {
            null or "" => null,
            "all" when allowAll => null,
            "mtd" => MaterialSourceType.MTD,
            "matbin" => MaterialSourceType.MATBIN,
            _ => throw Error(allowAll ? "type must be 'mtd', 'matbin' or 'all'." : "type must be 'mtd' or 'matbin'.")
        };
    }

    internal static MaterialReference RequireMaterial(MaterialBank bank, string name, string type)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw Error("A material name is required. Use list_materials to see them.");

        // A path or file name works too
        var shortName = MaterialBank.ShortNameOf(name.Trim());
        var wanted = ParseType(type, allowAll: false);

        var reference = wanted == null ? bank.FindReference(shortName) : bank.FindReference(wanted.Value, shortName);

        if (reference?.File == null)
            throw Error($"Material '{name}' not found{(wanted == null ? "" : $" as {wanted}")}. Use list_materials to see the names.");

        return reference;
    }

    internal static object MaterialOf(MaterialFileWrapper file) => file switch
    {
        MTDFileWrapper m => m.MTD,
        MATBINFileWrapper m => m.MATBIN,
        _ => throw Error("That material can't be read.")
    };

    private static string ShaderPath(MaterialFileWrapper file) => file switch
    {
        MTDFileWrapper m => m.MTD?.ShaderPath,
        MATBINFileWrapper m => m.MATBIN?.ShaderPath,
        _ => null
    };

    private static (object Entry, object Value, PropertyInfo Property) FindParam(object material, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw Error("A param name is required.");

        var n = name.Trim();

        switch (material)
        {
            case MTD m:
            {
                var p = m.Params.FirstOrDefault(x => string.Equals(x.Name, n, StringComparison.OrdinalIgnoreCase))
                    ?? throw Error($"The material has no param '{n}'. Use get_material to see them.");
                return (p, p.Value, typeof(MTD.Param).GetProperty(nameof(MTD.Param.Value)));
            }
            case MATBIN m:
            {
                var p = m.Params.FirstOrDefault(x => string.Equals(x.Name, n, StringComparison.OrdinalIgnoreCase))
                    ?? throw Error($"The material has no param '{n}'. Use get_material to see them.");
                return (p, p.Value, typeof(MATBIN.Param).GetProperty(nameof(MATBIN.Param.Value)));
            }
            default:
                throw Error("That material can't be edited.");
        }
    }

    private static (object Entry, string Path, PropertyInfo Property) FindTexture(object material, string type)
    {
        if (string.IsNullOrWhiteSpace(type))
            throw Error("A sampler or texture type is required.");

        var t = type.Trim();

        switch (material)
        {
            case MTD m:
            {
                var tex = m.Textures.FirstOrDefault(x => string.Equals(x.Type, t, StringComparison.OrdinalIgnoreCase))
                    ?? throw Error($"The material has no texture '{t}'. Use get_material to see them.");
                return (tex, tex.Path, typeof(MTD.Texture).GetProperty(nameof(MTD.Texture.Path)));
            }
            case MATBIN m:
            {
                var s = m.Samplers.FirstOrDefault(x => string.Equals(x.Type, t, StringComparison.OrdinalIgnoreCase))
                    ?? throw Error($"The material has no sampler '{t}'. Use get_material to see them.");
                return (s, s.Path, typeof(MATBIN.Sampler).GetProperty(nameof(MATBIN.Sampler.Path)));
            }
            default:
                throw Error("That material can't be edited.");
        }
    }

    private static string NullIfEmpty(string s) => string.IsNullOrWhiteSpace(s) ? null : s;
    #endregion
}
