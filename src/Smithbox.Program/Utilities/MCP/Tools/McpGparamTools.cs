using ModelContextProtocol.Server;
using SoulsFormats;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Editors.GparamEditor;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;
using static StudioCore.Utilities.MCP.McpTools;

namespace StudioCore.Utilities.MCP.Tools;

/// <summary>
/// MCP tools for the Graphics Param Editor (graphics params: lighting, fog, colour grading). A file is read when first used,
/// as selecting it in the editor does. Edits are the editor's own EditValueActions on the active view's ActionManager,
/// so they show in its History, can be undone and mark the file modified.
/// </summary>
[McpServerToolType]
public static class McpGparamTools
{
    private const int MaxValuesPerField = 64;

    #region Files
    [McpServerTool(Name = "list_gparams", Title = "List graphics param files", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Lists the project's graphics param (GPARAM) files: name (e.g. m10_00_0000), extension, and whether " +
                 "it is loaded or has unsaved changes.")]
    public static Task<string> ListGparams(
        [Description("Optional: only files whose name contains this text.")] string filter = null,
        [Description("Files to skip (for paging). Default 0.")] int offset = 0,
        [Description("Files to return, at most 1000. Default 300.")] int limit = 300,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var (_, bank, _) = RequireGparamEditor(RequireProject());

            var matched = bank.Entries
                .Where(e => string.IsNullOrWhiteSpace(filter) || e.Key.Filename.Contains(filter.Trim(), StringComparison.OrdinalIgnoreCase))
                .OrderBy(e => e.Key.Filename, StringComparer.OrdinalIgnoreCase)
                .ToList();

            var page = matched.Skip(Math.Max(0, offset)).Take(Math.Clamp(limit, 1, 1000))
                .Select(e => new
                {
                    name = e.Key.Filename,
                    extension = e.Key.Extension,
                    path = e.Key.Path,
                    loaded = e.Value.IsLoaded() ? true : (bool?)null,
                    modified = e.Value.IsLoaded() && e.Value.IsDirty ? true : (bool?)null
                })
                .ToList();

            return ToJson(new { total = matched.Count, offset = Math.Max(0, offset), files = page });
        }, cancellationToken);
    }

    [McpServerTool(Name = "get_gparam", Title = "Read a graphics param file", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Without group: the file's groups (key, name, field count). With group: its fields with their type and " +
                 "values (each value has an ID and a time of day). Vectors are 'x, y, z'; colours are 'r, g, b, a' (0-255).")]
    public static Task<string> GetGparam(
        [Description("File name from list_gparams.")] string file,
        [Description("Optional: a group key or name, e.g. LightSet.")] string group = null,
        [Description("Optional: only fields whose key or name contains this text.")] string fieldFilter = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var (_, bank, _) = RequireGparamEditor(RequireProject());
            var (entry, gparam) = RequireFile(bank, file);

            if (string.IsNullOrWhiteSpace(group))
            {
                return ToJson(new
                {
                    file = entry.Filename,
                    groups = gparam.Params.Select(g => new { key = g.Key, name = NullIfSame(g.Name, g.Key), fields = g.Fields.Count })
                });
            }

            var g = RequireGroup(gparam, group);

            var fields = g.Fields
                .Where(f => string.IsNullOrWhiteSpace(fieldFilter)
                    || (f.Key ?? "").Contains(fieldFilter.Trim(), StringComparison.OrdinalIgnoreCase)
                    || (f.Name ?? "").Contains(fieldFilter.Trim(), StringComparison.OrdinalIgnoreCase))
                .Select(f => new
                {
                    key = f.Key,
                    name = NullIfSame(f.Name, f.Key),
                    type = ValueType(f).Name,
                    values = f.Values.Take(MaxValuesPerField).Select(v => new
                    {
                        id = v.ID,
                        timeOfDay = v.TimeOfDay == 0 ? (float?)null : v.TimeOfDay,
                        value = FormatGparamValue(v.Value)
                    }),
                    moreValues = f.Values.Count > MaxValuesPerField ? f.Values.Count - MaxValuesPerField : (int?)null
                })
                .ToList();

            return ToJson(new { file = entry.Filename, group = g.Key, fields });
        }, cancellationToken);
    }

    [McpServerTool(Name = "set_gparam_values", Title = "Set graphics param values", Destructive = true, Idempotent = true, OpenWorld = false)]
    [Description("Sets field values in a graphics param file, as one undoable edit. Keys are 'Group.Field' (every value " +
                 "of the field) or 'Group.Field#ID' (the value with that ID), using keys or names from get_gparam. " +
                 "Vectors take 'x, y, z', colours 'r, g, b, a' (0-255), bools true/false. operation 'add' or 'multiply' " +
                 "works on numbers and vectors.")]
    public static Task<string> SetGparamValues(
        [Description("File name from list_gparams.")] string file,
        [Description("Target to new value, e.g. {\"LightSet.GlobalLightIntensity\": \"1.5\", \"FogVolume.FogColor#0\": \"200, 210, 255, 255\"}.")] Dictionary<string, string> values,
        [Description("'set', 'add' or 'multiply'. Default 'set'.")] string operation = "set",
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var project = RequireProject();
            var (_, bank, view) = RequireGparamEditor(project);
            var (entry, gparam) = RequireFile(bank, file);

            if (values == null || values.Count == 0)
                throw Error("No values given.");

            var change = operation?.Trim().ToLowerInvariant() switch
            {
                null or "" or "set" => ValueChangeType.Set,
                "add" => ValueChangeType.Addition,
                "multiply" => ValueChangeType.Multiplication,
                _ => throw Error("operation must be 'set', 'add' or 'multiply'.")
            };

            var actions = new List<EditorAction>();
            var changes = new List<object>();

            // Parsed first, so a bad value leaves the file untouched
            foreach (var (target, text) in values)
            {
                var (group, field, targets) = ResolveTarget(gparam, target);
                var type = ValueType(field);

                if (change != ValueChangeType.Set && (type == typeof(bool) || type == typeof(string) || type == typeof(Color)))
                    throw Error($"{target} is a {type.Name}; only 'set' works on it.");

                var newValue = ParseGparamValue(type, text, target);

                actions.Add(new EditValueAction(project, gparam, group, field, targets, newValue, change));
                changes.Add(new
                {
                    target = target.Trim(),
                    values = targets.Count,
                    from = targets.Count == 1 ? FormatGparamValue(targets[0].Value) : null,
                    to = change == ValueChangeType.Set ? FormatGparamValue(newValue) : $"{operation.Trim().ToLowerInvariant()} {FormatGparamValue(newValue)}"
                });
            }

            view.ActionManager.ExecuteAction(actions.Count == 1 ? actions[0] : new CompoundAction(actions));

            return ToJson(new { file = entry.Filename, changed = changes.Count, changes });
        }, cancellationToken);
    }

    [McpServerTool(Name = "select_gparam", Title = "Show a graphics param", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Selects a graphics param file (and optionally a group and field) in the Graphics Param Editor, to show it to " +
                 "the user. Changes no data.")]
    public static Task<string> SelectGparam(
        [Description("File name from list_gparams.")] string file,
        [Description("Optional: a group key or name.")] string group = null,
        [Description("Optional: a field key or name in the group.")] string field = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var (_, bank, view) = RequireGparamEditor(RequireProject());
            var (entry, gparam) = RequireFile(bank, file);

            view.Selection.SetFileSelection(entry);

            string shown = entry.Filename;

            if (!string.IsNullOrWhiteSpace(group))
            {
                var g = RequireGroup(gparam, group);
                view.Selection.SetGparamGroup(gparam.Params.IndexOf(g), g);
                shown += $" / {g.Key}";

                if (!string.IsNullOrWhiteSpace(field))
                {
                    var f = RequireField(g, field);
                    view.Selection.SetGparamField(g.Fields.IndexOf(f), f);
                    shown += $" / {f.Key}";
                }
            }

            return ToJson(new { selected = shown, note = "Shown in the Graphics Param Editor." });
        }, cancellationToken);
    }
    #endregion

    #region Lookups
    public static (GparamEditorScreen Editor, GparamBank Bank, GparamEditorView View) RequireGparamEditor(ProjectEntry project)
    {
        var editor = project.Handler?.GparamEditor;
        var bank = project.Handler?.GparamData?.PrimaryBank;

        if (editor == null || bank?.Entries == null)
            throw Error("The Graphics Param Editor is not enabled for this project.");

        var view = editor.ViewHandler?.ActiveView
            ?? throw Error("The Graphics Param Editor has no open view.");

        return (editor, bank, view);
    }

    internal static (FileDictionaryEntry Entry, GPARAM Gparam) RequireFile(GparamBank bank, string file)
    {
        if (string.IsNullOrWhiteSpace(file))
            throw Error("A file name is required. Use list_gparams to see them.");

        var wanted = file.Trim().Replace('\\', '/');
        var name = System.IO.Path.GetFileName(wanted);
        var ext = (string)null;

        // name.gparam / name.gparambnd picks the extension (Bloodborne has both for one name)
        foreach (var e in new[] { ".dcx", ".gparambnd", ".gparam" })
        {
            if (!name.EndsWith(e, StringComparison.OrdinalIgnoreCase))
                continue;
            if (e != ".dcx")
                ext = e[1..];
            name = name[..^e.Length];
        }

        var matches = bank.Entries.Keys
            .Where(k => string.Equals(k.Filename, name, StringComparison.OrdinalIgnoreCase))
            .Where(k => ext == null || string.Equals(k.Extension, ext, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (matches.Count == 0)
            throw Error($"Graphics param file '{file}' not found. Use list_gparams to see the names.");

        if (matches.Count > 1)
            throw Error($"'{file}' matches {matches.Count} files; add the extension: " +
                        string.Join(", ", matches.Select(m => $"{m.Filename}.{m.Extension}")));

        var key = matches[0];

        if (!bank.LoadGraphicsParamNow(key) || bank.Entries[key].Gparam == null)
            throw Error($"{key.Filename} could not be read. Check the Smithbox log.");

        return (key, bank.Entries[key].Gparam);
    }

    internal static GPARAM.Param RequireGroup(GPARAM gparam, string group)
    {
        var g = group.Trim();

        return gparam.Params.FirstOrDefault(p => string.Equals(p.Key, g, StringComparison.OrdinalIgnoreCase))
            ?? gparam.Params.FirstOrDefault(p => string.Equals(p.Name, g, StringComparison.OrdinalIgnoreCase))
            ?? throw Error($"The file has no group '{g}'. Groups: {string.Join(", ", gparam.Params.Select(p => p.Key))}.");
    }

    internal static GPARAM.IField RequireField(GPARAM.Param group, string field)
    {
        var f = field.Trim();

        return group.Fields.FirstOrDefault(x => string.Equals(x.Key, f, StringComparison.OrdinalIgnoreCase))
            ?? group.Fields.FirstOrDefault(x => string.Equals(x.Name, f, StringComparison.OrdinalIgnoreCase))
            ?? throw Error($"{group.Key} has no field '{f}'. Use get_gparam with the group to see its fields.");
    }

    internal static (GPARAM.Param Group, GPARAM.IField Field, List<GPARAM.IFieldValue> Values) ResolveTarget(GPARAM gparam, string target)
    {
        if (string.IsNullOrWhiteSpace(target))
            throw Error("A target ('Group.Field' or 'Group.Field#ID') is required.");

        var t = target.Trim();
        int? id = null;

        var hash = t.LastIndexOf('#');
        if (hash >= 0)
        {
            if (!int.TryParse(t[(hash + 1)..], NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed))
                throw Error($"'{t}': the value ID after # must be a number.");
            id = parsed;
            t = t[..hash];
        }

        var dot = t.IndexOf('.');
        if (dot <= 0 || dot == t.Length - 1)
            throw Error($"'{target}' must be 'Group.Field' or 'Group.Field#ID'.");

        var group = RequireGroup(gparam, t[..dot]);
        var field = RequireField(group, t[(dot + 1)..]);

        var values = id == null
            ? field.Values.ToList()
            : field.Values.Where(v => v.ID == id.Value).ToList();

        if (values.Count == 0)
            throw Error(id == null
                ? $"{group.Key}.{field.Key} has no values."
                : $"{group.Key}.{field.Key} has no value with ID {id}. IDs: {string.Join(", ", field.Values.Select(v => v.ID))}.");

        return (group, field, values);
    }

    internal static Type ValueType(GPARAM.IField field)
    {
        for (var t = field.GetType(); t != null; t = t.BaseType)
        {
            if (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(GPARAM.Field<>))
                return t.GetGenericArguments()[0];
        }

        return typeof(object);
    }

    internal static object ParseGparamValue(Type type, string text, string target)
    {
        if (type == typeof(Color))
        {
            var parts = (text ?? "").Split(new[] { ',', ' ', ';' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length is not (3 or 4) || !parts.All(p => byte.TryParse(p, NumberStyles.Integer, CultureInfo.InvariantCulture, out _)))
                throw Error($"'{text}' is not a colour for {target}: give 'r, g, b' or 'r, g, b, a', each 0-255.");

            var c = parts.Select(p => (int)byte.Parse(p, CultureInfo.InvariantCulture)).ToArray();
            return Color.FromArgb(c.Length == 4 ? c[3] : 255, c[0], c[1], c[2]);
        }

        return McpMapTools.ParseMapValue(type, text, target);
    }

    internal static string FormatGparamValue(object value) => value switch
    {
        Color c => $"{c.R}, {c.G}, {c.B}, {c.A}",
        _ => McpMapTools.FormatMapValue(value)
    };

    private static string NullIfSame(string name, string key) =>
        string.IsNullOrWhiteSpace(name) || name == key ? null : name;
    #endregion
}
