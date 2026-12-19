using ModelContextProtocol.Server;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Editors.HavokEditor;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using static StudioCore.Utilities.MCP.McpTools;

namespace StudioCore.Utilities.MCP.Tools;

/// <summary>
/// MCP tools for the Havok Editor's categories other than behaviors (animation, character, collision, navmesh,
/// cutscene, part and rumble binders), P6 of Claude/Documentation/MCP Analysis.md §11. Files are walked with
/// HavokFileOutline, as the editor's outline panel does, and objects are named as the behavior tools name them.
/// Field edits are HavokChangeFields on the Havok Editor's active view, as the properties panel makes them.
/// </summary>
[McpServerToolType]
public static class McpHavokTools
{
    private const int MaxObjectsListed = 500;

    private static readonly HavokCategoryMode[] Categories =
    {
        HavokCategoryMode.Animation, HavokCategoryMode.Character, HavokCategoryMode.Map_Collision,
        HavokCategoryMode.Asset_Collision, HavokCategoryMode.Navmesh, HavokCategoryMode.Cutscene,
        HavokCategoryMode.Part_Collidable, HavokCategoryMode.Rumble
    };

    private const string CategoryList = "'animation', 'character', 'map_collision', 'asset_collision', 'navmesh', " +
                                        "'cutscene', 'part_collidable' or 'rumble'";

    #region Read
    [McpServerTool(Name = "list_havok_files", Title = "List Havok binders", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Lists the binders of a Havok category (behaviors have their own tools) or, with binder, the files in " +
                 "one binder: name, whether it is read and whether it has unsaved changes. Without category, lists the " +
                 "categories and how many binders each has.")]
    public static Task<string> ListHavokFiles(
        [Description("Optional: " + CategoryList + ".")] string category = null,
        [Description("Optional, with category: a binder name, to list its files.")] string binder = null,
        [Description("Optional: only names containing this text.")] string filter = null,
        [Description("Skip this many. Default 0.")] int offset = 0,
        [Description("At most this many. Default 300.")] int limit = 300,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var project = RequireProject();
            var (editor, _) = RequireHavokEditor(project);

            if (string.IsNullOrWhiteSpace(category))
            {
                return ToJson(new
                {
                    categories = Categories.Select(c => new { category = c.ToString().ToLowerInvariant(), binders = Binders(project, c).Count })
                });
            }

            var mode = RequireCategory(category);
            var f = filter?.Trim();
            var bank = editor.HavokBank.GetBank(mode);

            if (string.IsNullOrWhiteSpace(binder))
            {
                var binders = Binders(project, mode)
                    .Where(e => string.IsNullOrEmpty(f) || e.Filename.Contains(f, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                return ToJson(new
                {
                    category = mode.ToString().ToLowerInvariant(),
                    total = binders.Count,
                    offset,
                    binders = binders.Skip(Math.Max(0, offset)).Take(Math.Clamp(limit, 1, 1000)).Select(e => new
                    {
                        name = e.Filename,
                        path = e.Path,
                        modified = bank.ContainsKey(e) && editor.HavokBank.IsBinderDirty(bank, e) ? true : (bool?)null
                    })
                });
            }

            var entry = RequireBinder(project, editor, mode, binder);
            var files = bank[entry]
                .Where(x => string.IsNullOrEmpty(f) || x.Key.Contains(f, StringComparison.OrdinalIgnoreCase))
                .OrderBy(x => x.Key, StringComparer.OrdinalIgnoreCase)
                .ToList();

            return ToJson(new
            {
                category = mode.ToString().ToLowerInvariant(),
                binder = entry.Filename,
                total = files.Count,
                offset,
                files = files.Skip(Math.Max(0, offset)).Take(Math.Clamp(limit, 1, 1000)).Select(x => new
                {
                    file = x.Key,
                    loaded = x.Value.IsLoaded() ? true : (bool?)null,
                    modified = x.Value.IsDirty ? true : (bool?)null
                })
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "get_havok_file", Title = "Read a Havok file", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Reads a Havok file of a category. Without object: its objects (skeletons, animations, physics " +
                 "systems, shapes, navmeshes…) with their class and a reference. With object: that object's fields, " +
                 "lists cut at 64 items and nested objects as '-> reference'.")]
    public static Task<string> GetHavokFile(
        [Description(CategoryList + ".")] string category,
        [Description("Binder name from list_havok_files.")] string binder,
        [Description("File in the binder from list_havok_files.")] string file,
        [Description("Optional: an object reference from the list, to read its fields.")] string @object = null,
        [Description("Optional, without object: only classes or references containing this text.")] string filter = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var project = RequireProject();
            var (editor, _) = RequireHavokEditor(project);
            var mode = RequireCategory(category);
            var (entry, path, wrapper) = RequireFile(project, editor, mode, binder, file);
            var cache = McpBehaviorTools.FieldCache(wrapper);
            var outline = HavokFileOutline.Build(wrapper.Root, cache.GetCachedHavokFields);
            var refs = References(outline);
            var byObject = refs.ToDictionary(r => r.Object, r => r.Reference, ReferenceEqualityComparer.Instance);

            if (string.IsNullOrWhiteSpace(@object))
            {
                var f = filter?.Trim();
                var listed = refs
                    .Where(r => string.IsNullOrEmpty(f) || r.Reference.Contains(f, StringComparison.OrdinalIgnoreCase)
                                || r.Object.GetType().Name.Contains(f, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                return ToJson(new
                {
                    category = mode.ToString().ToLowerInvariant(),
                    binder = entry.Filename,
                    file = path,
                    modified = wrapper.IsDirty ? true : (bool?)null,
                    total = listed.Count,
                    objects = listed.Take(MaxObjectsListed).Select(r => new
                    {
                        @object = r.Reference,
                        @class = r.Object.GetType().Name,
                        children = outline.GetChildren(r.Object).Count is var c && c > 0 ? c : (int?)null
                    }),
                    note = listed.Count > MaxObjectsListed ? $"First {MaxObjectsListed}; pass filter to narrow." : null
                });
            }

            var target = McpBehaviorTools.RequireNode(refs, @object, "get_havok_file", "file");
            var fields = new SortedDictionary<string, object>(StringComparer.Ordinal);
            foreach (var fi in cache.GetCachedHavokFields(target.Object.GetType()))
                fields[fi.Name] = McpBehaviorTools.Describe(fi.GetValue(target.Object), byObject, cache, 0);

            return ToJson(new
            {
                category = mode.ToString().ToLowerInvariant(),
                binder = entry.Filename,
                file = path,
                @object = target.Reference,
                @class = target.Object.GetType().Name,
                fields,
                children = outline.GetChildren(target.Object).Select(c => byObject.TryGetValue(c, out var r) ? r : c.GetType().Name).Take(64)
            });
        }, cancellationToken);
    }
    #endregion

    #region Write
    [McpServerTool(Name = "set_havok_fields", Title = "Set Havok object fields", Destructive = true, Idempotent = true, OpenWorld = false)]
    [Description("Sets value fields of an object in a Havok file, as one undoable edit: 'm_field' or 'm_list[2]'. " +
                 "Numbers, enums by name or number, true/false, strings, and vectors as 'x, y, z, w'. Fields pointing at " +
                 "other objects, and quaternions, can't be set here.")]
    public static Task<string> SetHavokFields(
        [Description(CategoryList + ".")] string category,
        [Description("Binder name from list_havok_files.")] string binder,
        [Description("File in the binder.")] string file,
        [Description("Object reference from get_havok_file.")] string @object,
        [Description("Field to new value, e.g. {\"m_friction\": \"0.5\"}.")] Dictionary<string, string> values,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var project = RequireProject();
            var (editor, view) = RequireHavokEditor(project);
            var mode = RequireCategory(category);
            var (entry, path, wrapper) = RequireFile(project, editor, mode, binder, file);
            var cache = McpBehaviorTools.FieldCache(wrapper);
            var outline = HavokFileOutline.Build(wrapper.Root, cache.GetCachedHavokFields);
            var target = McpBehaviorTools.RequireNode(References(outline), @object, "get_havok_file", "file");

            if (values == null || values.Count == 0)
                throw Error("No values given.");

            var actions = new List<EditorAction>();
            var changes = new List<object>();

            // Parsed first, so a bad value leaves the object untouched
            foreach (var (fieldPath, text) in values)
            {
                var (field, index) = McpBehaviorTools.ResolveField(cache, target.Object, fieldPath);
                var current = field.GetValue(target.Object);
                var type = index >= 0 ? McpBehaviorTools.ElementType(field.FieldType) : field.FieldType;

                if (!McpBehaviorTools.IsSettable(type))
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

            return ToJson(new { binder = entry.Filename, file = path, @object = target.Reference, changed = changes.Count, changes });
        }, cancellationToken);
    }

    [McpServerTool(Name = "select_havok_file", Title = "Show a Havok file", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Opens a Havok file in the Havok Editor, to show it to the user. Changes no data.")]
    public static Task<string> SelectHavokFile(
        [Description(CategoryList + ".")] string category,
        [Description("Binder name from list_havok_files.")] string binder,
        [Description("File in the binder.")] string file,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var project = RequireProject();
            var (editor, view) = RequireHavokEditor(project);
            var mode = RequireCategory(category);
            var (entry, path, _) = RequireFile(project, editor, mode, binder, file);

            // As the editor shows an undone action's file: category, then binder, then file
            if (view.Selection.CategoryMode != mode)
            {
                view.Selection.ClearSelection();
                view.Selection.CategoryMode = mode;
                view.Selection.RebuildBinderAliasCache();
            }

            if (!Equals(view.Selection.BinderFileEntry, entry))
            {
                view.Selection.ClearFileSelection();
                view.Selection.BinderFileEntry = entry;
                view.BinderView.PopulateFileList();
            }

            if (view.Selection.FilePath != path)
                view.FileView.SelectFile(path);

            return ToJson(new { selected = $"{entry.Filename} / {path}", note = "Shown in the Havok Editor." });
        }, cancellationToken);
    }
    #endregion

    #region Lookups
    public static (HavokEditorScreen Editor, HavokEditorView View) RequireHavokEditor(ProjectEntry project)
    {
        var editor = project.Handler?.HavokEditor ?? throw Error("The Havok Editor is not enabled for this project.");
        var view = editor.ViewHandler?.ActiveView ?? throw Error("The Havok Editor has no open view.");
        return (editor, view);
    }

    private static HavokCategoryMode RequireCategory(string category)
    {
        var text = category?.Trim().Replace(' ', '_').Replace('-', '_');

        if (string.Equals(text, "behavior", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "behaviors", StringComparison.OrdinalIgnoreCase))
            throw Error("Behaviors have their own tools: list_behavior_files and the other *_behavior_* tools.");

        return Categories.FirstOrDefault(c => string.Equals(c.ToString(), text, StringComparison.OrdinalIgnoreCase)) is var mode
               && mode != HavokCategoryMode.None
            ? mode
            : throw Error($"Unknown category '{category}'. Use {CategoryList}.");
    }

    private static List<FileDictionaryEntry> Binders(ProjectEntry project, HavokCategoryMode mode)
    {
        var locator = project.Locator;
        var files = mode switch
        {
            HavokCategoryMode.Animation => locator.HavokAnimationFiles,
            HavokCategoryMode.Character => locator.HavokCharacterFiles,
            HavokCategoryMode.Map_Collision => locator.HavokCollisionFiles,
            HavokCategoryMode.Asset_Collision => locator.HavokAssetFiles,
            HavokCategoryMode.Navmesh => locator.HavokNavmeshFiles,
            HavokCategoryMode.Cutscene => locator.HavokCutsceneFiles,
            HavokCategoryMode.Part_Collidable => locator.HavokPartFiles,
            HavokCategoryMode.Rumble => locator.HavokRumbleFiles,
            _ => null
        };

        return files?.Entries?.ToList() ?? new List<FileDictionaryEntry>();
    }

    private static FileDictionaryEntry RequireBinder(ProjectEntry project, HavokEditorScreen editor, HavokCategoryMode mode, string binder)
    {
        if (string.IsNullOrWhiteSpace(binder))
            throw Error("A binder name is required. Use list_havok_files to see them.");

        var name = System.IO.Path.GetFileName(binder.Trim().Replace('\\', '/'));
        var entries = Binders(project, mode);
        var entry = entries.FirstOrDefault(e => string.Equals(e.Filename, name, StringComparison.OrdinalIgnoreCase))
            ?? entries.FirstOrDefault(e => string.Equals(System.IO.Path.GetFileName(e.Path), name, StringComparison.OrdinalIgnoreCase))
            ?? throw Error($"No {mode} binder '{binder}'. Use list_havok_files to see them.");

        var bank = editor.HavokBank;
        if (!bank.GetBank(mode).ContainsKey(entry))
        {
            switch (mode)
            {
                case HavokCategoryMode.Animation: bank.PopulateAnimationBank(entry); break;
                case HavokCategoryMode.Character: bank.PopulateCharacterBank(entry); break;
                case HavokCategoryMode.Map_Collision: bank.PopulateMapCollisionBank(entry); break;
                case HavokCategoryMode.Asset_Collision: bank.PopulateAssetCollisionBank(entry); break;
                case HavokCategoryMode.Navmesh: bank.PopulateNavmeshBank(entry); break;
                case HavokCategoryMode.Cutscene: bank.PopulateCutsceneBank(entry); break;
                case HavokCategoryMode.Part_Collidable: bank.PopulatePartBank(entry); break;
                case HavokCategoryMode.Rumble: bank.PopulateRumbleBank(entry); break;
            }
        }

        if (!bank.GetBank(mode).ContainsKey(entry))
            throw Error($"{entry.Filename} could not be read. Check the Smithbox log.");

        return entry;
    }

    private static (FileDictionaryEntry Entry, string Path, HavokFileWrapper Wrapper) RequireFile(ProjectEntry project,
        HavokEditorScreen editor, HavokCategoryMode mode, string binder, string file)
    {
        var entry = RequireBinder(project, editor, mode, binder);
        var files = editor.HavokBank.GetBank(mode)[entry];

        if (string.IsNullOrWhiteSpace(file))
            throw Error("A file is required. Use list_havok_files with the binder to see them.");

        var wanted = file.Trim().Replace('/', '\\');
        var key = files.Keys.FirstOrDefault(k => string.Equals(k.Replace('/', '\\'), wanted, StringComparison.OrdinalIgnoreCase));

        if (key == null)
        {
            var byName = files.Keys.Where(k => string.Equals(System.IO.Path.GetFileName(k.Replace('\\', '/')),
                System.IO.Path.GetFileName(wanted.Replace('\\', '/')), StringComparison.OrdinalIgnoreCase)).ToList();

            if (byName.Count > 1)
                throw Error($"'{file}' matches {byName.Count} files; use the full path from list_havok_files.");

            key = byName.FirstOrDefault()
                ?? throw Error($"{entry.Filename} has no file '{file}'. Use list_havok_files with the binder to see them.");
        }

        var bank = editor.HavokBank;
        switch (mode)
        {
            case HavokCategoryMode.Animation: bank.LoadAnimationFile(entry, key); break;
            case HavokCategoryMode.Character: bank.LoadCharacterFile(entry, key); break;
            case HavokCategoryMode.Map_Collision: bank.LoadMapCollisionFile(entry, key); break;
            case HavokCategoryMode.Asset_Collision: bank.LoadAssetCollisionFile(entry, key); break;
            case HavokCategoryMode.Navmesh: bank.LoadNavmeshFile(entry, key); break;
            case HavokCategoryMode.Cutscene: bank.LoadCutsceneFile(entry, key); break;
            case HavokCategoryMode.Part_Collidable: bank.LoadPartFile(entry, key); break;
            case HavokCategoryMode.Rumble: bank.LoadRumbleFile(entry, key); break;
        }

        var wrapper = files[key];
        if (!wrapper.IsLoaded())
            throw Error($"{key} could not be read as a Havok file. Check the Smithbox log.");

        return (entry, key, wrapper);
    }

    /// <summary>Every object of the outline, root first, breadth first, with the outline's label as its name</summary>
    private static List<McpBehaviorTools.NodeRef> References(HavokFileOutline outline)
    {
        var order = new List<object>();
        var seen = new HashSet<object>(ReferenceEqualityComparer.Instance);
        var queue = new Queue<object>();

        if (outline.Root != null)
        {
            queue.Enqueue(outline.Root);
            seen.Add(outline.Root);
        }

        while (queue.Count > 0)
        {
            var node = queue.Dequeue();
            order.Add(node);

            foreach (var child in outline.GetChildren(node))
                if (seen.Add(child))
                    queue.Enqueue(child);
        }

        return McpBehaviorTools.References(order.Select(o =>
        {
            var label = outline.GetLabel(o);
            return (o, string.IsNullOrWhiteSpace(label) || label == o.GetType().Name ? null : label);
        }));
    }
    #endregion
}
