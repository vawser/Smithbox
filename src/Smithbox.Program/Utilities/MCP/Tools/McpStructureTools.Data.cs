using Andre.Formats;
using ModelContextProtocol.Server;
using SoulsFormats;
using StudioCore.Editors.Common;
using StudioCore.Editors.GparamEditor;
using StudioCore.Editors.MaterialEditor;
using StudioCore.Editors.ParamEditor;
using StudioCore.Editors.TextEditor;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using static StudioCore.Utilities.MCP.McpTools;

namespace StudioCore.Utilities.MCP.Tools;

// P3 structure edits (Claude/Documentation/MCP Analysis.md §11.12): adding, removing and renumbering entries, with the
// editors' own actions, so each call is one undoable edit that marks the file modified. One class per editor, so each
// joins its editor's tool group.

/// <summary>Param rows: add, delete, change ID and name</summary>
[McpServerToolType]
public static class McpParamStructureTools
{
    private const int MaxRowsPerCall = 500;

    private static readonly PropertyInfo RowIdProperty = typeof(Param.Row).GetProperty(nameof(Param.Row.ID));
    private static readonly PropertyInfo RowNameProperty = typeof(Param.Row).GetProperty(nameof(Param.Row.Name));

    [McpServerTool(Name = "add_row", Title = "Add a param row", Destructive = false, OpenWorld = false)]
    [Description("Adds a row at a new ID with the paramdef's default values, as one undoable edit. To start from an " +
                 "existing row instead, use duplicate_row. Use set_fields afterwards to fill it in.")]
    public static Task<string> AddRow(
        [Description("Param name.")] string param,
        [Description("ID for the new row. Must not be in use.")] int id,
        [Description("Optional: the row's name.")] string name = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var editor = RequireParamEditor(RequireProject());
            var p = RequireParam(Bank(editor), param);

            if (id < 0)
                throw Error("A row ID can't be negative.");

            if (p.Rows.Any(r => r.ID == id))
                throw Error($"{p.ParamType} already has a row with ID {id}.");

            // As the table group's New group does: the paramdef's defaults, where the type takes them
            var row = new Param.Row(id, name ?? "", p);
            foreach (var col in p.Columns)
            {
                var def = col.Def?.Default;
                if (def == null || col.ValueType.IsArray || col.ValueType == typeof(string))
                    continue;

                try
                {
                    row[col].SetValue(Convert.ChangeType(def, col.ValueType, CultureInfo.InvariantCulture));
                }
                catch
                {
                    // A default the field's type can't hold stays at zero
                }
            }

            var action = new AddParamsAction(editor, p, "legacystring", new List<Param.Row> { row }, false, false);

            if (!editor.ActionManager.ExecuteAction(action))
                throw Error("Smithbox refused the edit (a save may be running). Try again in a moment.");

            return ToJson(new { param = p.ParamType, id, name = string.IsNullOrEmpty(name) ? null : name });
        }, cancellationToken);
    }

    [McpServerTool(Name = "delete_rows", Title = "Delete param rows", Destructive = true, Idempotent = true, OpenWorld = false)]
    [Description("Deletes rows by ID, as one undoable edit. Every row with a given ID goes (in table-group params, rows " +
                 "of one group share an ID). Fails without deleting anything if an ID has no row.")]
    public static Task<string> DeleteRows(
        [Description("Param name.")] string param,
        [Description("Row IDs to delete.")] int[] ids,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var editor = RequireParamEditor(RequireProject());
            var p = RequireParam(Bank(editor), param);

            if (ids == null || ids.Length == 0)
                throw Error("No IDs given.");

            var wanted = ids.ToHashSet();
            var rows = p.Rows.Where(r => wanted.Contains(r.ID)).ToList();
            var missing = wanted.Where(id => rows.All(r => r.ID != id)).OrderBy(id => id).ToList();

            if (missing.Count > 0)
                throw Error($"{p.ParamType} has no row with ID {string.Join(", ", missing)}. Nothing was deleted.");

            if (rows.Count > MaxRowsPerCall)
                throw Error($"That is {rows.Count} rows; at most {MaxRowsPerCall} per call. Use run_mass_edit for more.");

            if (!ParamRowDelete.ApplyDelete(editor, p, rows))
                throw Error("Smithbox refused the edit (a save may be running). Try again in a moment.");

            return ToJson(new { param = p.ParamType, deleted = rows.Count, ids = wanted.OrderBy(id => id) });
        }, cancellationToken);
    }

    [McpServerTool(Name = "set_row_id_and_name", Title = "Change a param row's ID or name", Destructive = true, Idempotent = true, OpenWorld = false)]
    [Description("Changes a row's ID and/or name, as one undoable edit. The new ID must not be in use. References to " +
                 "the old ID from other params are not changed: check them first with find_row_references.")]
    public static Task<string> SetRowIdAndName(
        [Description("Param name.")] string param,
        [Description("The row's current ID.")] int id,
        [Description("Optional: the new ID.")] int? newId = null,
        [Description("Optional: the new name ('' clears it).")] string name = null,
        [Description("Optional: which row when several share the ID (0 = first). Default 0.")] int occurrence = 0,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var editor = RequireParamEditor(RequireProject());
            var p = RequireParam(Bank(editor), param);
            var row = RequireRow(p, id, occurrence);

            if (newId == null && name == null)
                throw Error("Nothing to change: pass newId and/or name.");

            var actions = new List<EditorAction>();

            if (newId != null && newId.Value != row.ID)
            {
                if (newId.Value < 0)
                    throw Error("A row ID can't be negative.");

                if (p.Rows.Any(r => r.ID == newId.Value))
                    throw Error($"{p.ParamType} already has a row with ID {newId.Value}.");

                actions.Add(new PropertiesChangedAction(RowIdProperty, -1, row, newId.Value));
            }

            var oldName = row.Name ?? "";
            if (name != null && name != oldName)
                actions.Add(new PropertiesChangedAction(RowNameProperty, -1, row, name));

            if (actions.Count == 0)
                return ToJson(new { changed = false, message = "The row already has this ID and name." });

            if (!editor.ActionManager.ExecuteAction(new CompoundAction(actions)))
                throw Error("Smithbox refused the edit (a save may be running). Try again in a moment.");

            // As ParamRowOperations does after an ID or name change
            editor.Project.Handler.ParamData.RefreshParamDifferenceCacheTask();

            return ToJson(new
            {
                changed = true,
                param = p.ParamType,
                id = row.ID,
                fromId = newId != null && newId.Value != id ? id : (int?)null,
                name = string.IsNullOrEmpty(row.Name) ? null : row.Name,
                fromName = name != null && name != oldName ? oldName : null
            });
        }, cancellationToken);
    }
}

/// <summary>Text entries: delete, change ID, duplicate; with their entry group (title, summary, description…)</summary>
[McpServerToolType]
public static class McpTextStructureTools
{
    private const string GroupDescription =
        "Default true: also the entries with this ID in the FMGs grouped with this one (an item's name, summary and " +
        "description), as the Text Editor does with grouped entries on.";

    [McpServerTool(Name = "delete_text", Title = "Delete a text entry", Destructive = true, Idempotent = true, OpenWorld = false)]
    [Description("Deletes an FMG entry, and by default the entries of its group, as one undoable edit.")]
    public static Task<string> DeleteText(
        [Description("Text file path from list_text_files.")] string file,
        [Description("FMG ID or name from list_fmgs.")] string fmg,
        [Description("Entry ID.")] int id,
        [Description(GroupDescription)] bool group = true,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var (view, container, path, targets) = Targets(file, fmg, id, group);

            // As the editor's Delete: a deleted entry that is shown gives way to the one near it
            var shown = view.Selection._selectedFmgEntry;
            var shownIndex = targets.Any(t => t.Entry == shown) ? shown.Parent?.Entries.IndexOf(shown) ?? -1 : -1;

            var actions = targets.Select(t => (EditorAction)new DeleteFmgEntry(view, container, t.Wrapper.File, t.Entry)).ToList();
            actions.Reverse();
            view.ActionManager.ExecuteAction(new FmgGroupedAction(actions));

            if (shownIndex >= 0)
                view.Selection.SelectEntryNearIndex(shownIndex);

            return ToJson(new { path, id, deleted = targets.Select(t => t.Wrapper.Name) });
        }, cancellationToken);
    }

    [McpServerTool(Name = "change_text_id", Title = "Change a text entry's ID", Destructive = true, Idempotent = true, OpenWorld = false)]
    [Description("Changes an FMG entry's ID, and by default its group's, as one undoable edit. The new ID must be free " +
                 "in each FMG changed. Params that point at the old ID are not changed.")]
    public static Task<string> ChangeTextId(
        [Description("Text file path from list_text_files.")] string file,
        [Description("FMG ID or name from list_fmgs.")] string fmg,
        [Description("Entry ID.")] int id,
        [Description("The new ID.")] int newId,
        [Description(GroupDescription)] bool group = true,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var (view, container, path, targets) = Targets(file, fmg, id, group);

            if (newId == id)
                return ToJson(new { changed = false, message = "The entry already has this ID." });

            RequireFree(targets, newId);

            var actions = targets.Select(t => (EditorAction)new ChangeFmgEntryID(view, container, t.Entry, newId)).ToList();
            view.ActionManager.ExecuteAction(new FmgGroupedAction(actions));

            return ToJson(new { changed = true, path, fromId = id, id = newId, fmgs = targets.Select(t => t.Wrapper.Name) });
        }, cancellationToken);
    }

    [McpServerTool(Name = "duplicate_text", Title = "Duplicate a text entry", Destructive = false, OpenWorld = false)]
    [Description("Copies an FMG entry to a new ID, and by default its group's entries, as one undoable edit. The new ID " +
                 "must be free in each FMG. Use set_text afterwards to change the copies.")]
    public static Task<string> DuplicateText(
        [Description("Text file path from list_text_files.")] string file,
        [Description("FMG ID or name from list_fmgs.")] string fmg,
        [Description("Entry ID to copy.")] int id,
        [Description("ID for the copy.")] int newId,
        [Description(GroupDescription)] bool group = true,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var (view, container, path, targets) = Targets(file, fmg, id, group);

            if (newId == id)
                throw Error("The copy needs a different ID.");

            RequireFree(targets, newId);

            var actions = targets.Select(t => (EditorAction)new DuplicateFmgEntry(view, container, t.Wrapper.File, t.Entry, newId)).ToList();
            actions.Reverse();
            view.ActionManager.ExecuteAction(new FmgGroupedAction(actions));

            return ToJson(new { path, copiedFrom = id, id = newId, fmgs = targets.Select(t => t.Wrapper.Name) });
        }, cancellationToken);
    }

    /// <summary>
    /// The entry, and with <paramref name="group"/> the entries with its ID in its group's FMGs. The group is built
    /// from the given file, not the Text Editor's selection, so the UI isn't changed.
    /// </summary>
    private static (TextEditorView View, TextContainerWrapper Container, string Path, List<(TextFmgWrapper Wrapper, FMG.Entry Entry)> Targets)
        Targets(string file, string fmg, int id, bool group)
    {
        var project = RequireProject();
        var editor = RequireTextEditor(project);
        var view = editor.ViewHandler.ActiveView;
        var (entry, container) = RequireTextFile(GetTextBank(project), file);
        var wrapper = RequireFmg(container, fmg);

        var target = wrapper.File.Entries.FirstOrDefault(e => e.ID == id)
            ?? throw Error($"{wrapper.Name} has no entry {id}.");

        var targets = new List<(TextFmgWrapper, FMG.Entry)>();

        if (group)
        {
            var entryGroup = new FmgEntryGroup(view.EntryGroupManager, container, wrapper, target);

            if (entryGroup.SupportsGrouping)
                targets.AddRange(entryGroup.Slots.Where(s => s.Entry != null).Select(s => (s.Wrapper, s.Entry)));
        }

        if (targets.Count == 0)
            targets.Add((wrapper, target));

        return (view, container, entry.Path, targets);
    }

    private static void RequireFree(List<(TextFmgWrapper Wrapper, FMG.Entry Entry)> targets, int newId)
    {
        var taken = targets
            .Where(t => t.Wrapper.File.Entries.Any(e => e.ID == newId && !targets.Any(x => x.Entry == e)))
            .Select(t => t.Wrapper.Name)
            .ToList();

        if (taken.Count > 0)
            throw Error($"ID {newId} is already used in {string.Join(", ", taken)}.");
    }
}

/// <summary>Graphics param values: add, delete, change ID and time of day</summary>
[McpServerToolType]
public static class McpGparamStructureTools
{
    [McpServerTool(Name = "add_gparam_value", Title = "Add a graphics param value", Destructive = false, OpenWorld = false)]
    [Description("Adds a value to a field of a graphics param file, as one undoable edit. A field has one value per ID " +
                 "(and time of day, in games that have it). Without a value, the field type's default is used; set it " +
                 "afterwards with set_gparam_values and 'Group.Field#ID'.")]
    public static Task<string> AddGparamValue(
        [Description("File name from list_gparams.")] string file,
        [Description("'Group.Field', using keys or names from get_gparam.")] string field,
        [Description("Optional: the value's ID. Default: the lowest ID the group's other fields use, else 0.")] int? id = null,
        [Description("Optional: time of day in hours (games with timed values only). Default 0.")] float? timeOfDay = null,
        [Description("Optional: the value, in set_gparam_values' text form.")] string value = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var project = RequireProject();
            var (_, bank, view) = McpGparamTools.RequireGparamEditor(project);
            var (entry, gparam) = McpGparamTools.RequireFile(bank, file);
            var (group, f) = RequireGroupField(gparam, field);

            // As the editor's Add: the ID the group's other fields start at
            var newId = id ?? group.Fields.Where(x => x != null && x != f).SelectMany(x => x.Values).Select(v => v.ID)
                .DefaultIfEmpty(0).Min();

            var newValue = f.CreateDefaultValue(newId);

            if (timeOfDay != null)
            {
                RequireTimed(gparam);
                newValue.TimeOfDay = timeOfDay.Value;
            }

            if (value != null)
                newValue.Value = McpGparamTools.ParseGparamValue(McpGparamTools.ValueType(f), value, field);

            if (GparamUtils.IsSlotTaken(f, newValue.ID, newValue.TimeOfDay))
                throw Error($"{group.Key}.{f.Key} already has a value with ID {newValue.ID}" +
                            (timeOfDay != null ? $" at {newValue.TimeOfDay}." : ".") + " Change it with set_gparam_values.");

            if (!f.AcceptsValue(newValue))
                throw Error($"{group.Key}.{f.Key} can't hold that value.");

            view.ActionManager.ExecuteAction(new AddValueAction(project, gparam, group, f, new List<GPARAM.IFieldValue> { newValue }));

            return ToJson(new
            {
                file = entry.Filename,
                field = $"{group.Key}.{f.Key}",
                id = newValue.ID,
                timeOfDay = gparam.Version >= GPARAM.GparamVersion.V5 ? newValue.TimeOfDay : (float?)null,
                value = McpGparamTools.FormatGparamValue(newValue.Value)
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "delete_gparam_values", Title = "Delete graphics param values", Destructive = true, Idempotent = true, OpenWorld = false)]
    [Description("Deletes values of a graphics param field, as one undoable edit: 'Group.Field#ID' deletes the values " +
                 "with that ID, 'Group.Field' every value of the field.")]
    public static Task<string> DeleteGparamValues(
        [Description("File name from list_gparams.")] string file,
        [Description("'Group.Field#ID' or 'Group.Field'.")] string target,
        [Description("Optional: only the value at this time of day.")] float? timeOfDay = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var project = RequireProject();
            var (_, bank, view) = McpGparamTools.RequireGparamEditor(project);
            var (entry, gparam) = McpGparamTools.RequireFile(bank, file);
            var (group, field, values) = ResolveValues(gparam, target, timeOfDay);

            view.ActionManager.ExecuteAction(new DeleteValueAction(project, gparam, group, field, values));

            return ToJson(new
            {
                file = entry.Filename,
                field = $"{group.Key}.{field.Key}",
                deleted = values.Select(v => new { id = v.ID, timeOfDay = v.TimeOfDay }),
                left = field.Values.Count
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "set_gparam_value_id", Title = "Change a graphics param value's ID", Destructive = true, Idempotent = true, OpenWorld = false)]
    [Description("Changes the ID and/or time of day of one value of a graphics param field, as one undoable edit. The " +
                 "new ID and time must not be used by another value of the field.")]
    public static Task<string> SetGparamValueId(
        [Description("File name from list_gparams.")] string file,
        [Description("'Group.Field#ID'.")] string target,
        [Description("Optional: the value's time of day, when the ID has several.")] float? timeOfDay = null,
        [Description("Optional: the new ID.")] int? newId = null,
        [Description("Optional: the new time of day in hours (games with timed values only).")] float? newTimeOfDay = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var project = RequireProject();
            var (_, bank, view) = McpGparamTools.RequireGparamEditor(project);
            var (entry, gparam) = McpGparamTools.RequireFile(bank, file);

            if (!(target ?? "").Contains('#'))
                throw Error("Give the value as 'Group.Field#ID'.");

            if (newId == null && newTimeOfDay == null)
                throw Error("Nothing to change: pass newId and/or newTimeOfDay.");

            var (group, field, values) = ResolveValues(gparam, target, timeOfDay);

            if (values.Count > 1)
                throw Error($"ID {values[0].ID} has {values.Count} values (times {string.Join(", ", values.Select(v => v.TimeOfDay.ToString(CultureInfo.InvariantCulture)))}). Pass timeOfDay.");

            if (newTimeOfDay != null)
                RequireTimed(gparam);

            var v = values[0];
            var (oldId, oldTime) = (v.ID, v.TimeOfDay);
            var id = newId ?? oldId;
            var time = newTimeOfDay ?? oldTime;

            if (id == oldId && time == oldTime)
                return ToJson(new { changed = false, message = "The value already has this ID and time." });

            if (GparamUtils.IsSlotTaken(field, id, time, except: v))
                throw Error($"{group.Key}.{field.Key} already has a value with ID {id} at {time.ToString(CultureInfo.InvariantCulture)}.");

            var list = new List<GPARAM.IFieldValue> { v };
            var actions = new List<EditorAction>();

            if (id != oldId)
                actions.Add(new EditValueIdAction(project, gparam, group, field, list, id));

            if (time != oldTime)
                actions.Add(new EditValueTimeOfDayAction(project, gparam, group, field, list, time));

            view.ActionManager.ExecuteAction(actions.Count == 1 ? actions[0] : new CompoundAction(actions));

            return ToJson(new
            {
                changed = true,
                file = entry.Filename,
                field = $"{group.Key}.{field.Key}",
                id,
                fromId = id != oldId ? oldId : (int?)null,
                timeOfDay = gparam.Version >= GPARAM.GparamVersion.V5 ? time : (float?)null,
                fromTimeOfDay = time != oldTime ? oldTime : (float?)null
            });
        }, cancellationToken);
    }

    private static (GPARAM.Param Group, GPARAM.IField Field) RequireGroupField(GPARAM gparam, string target)
    {
        var t = (target ?? "").Trim();
        var dot = t.IndexOf('.');

        if (dot <= 0 || dot == t.Length - 1 || t.Contains('#'))
            throw Error($"'{target}' must be 'Group.Field'.");

        var group = McpGparamTools.RequireGroup(gparam, t[..dot]);
        return (group, McpGparamTools.RequireField(group, t[(dot + 1)..]));
    }

    private static (GPARAM.Param Group, GPARAM.IField Field, List<GPARAM.IFieldValue> Values) ResolveValues(GPARAM gparam, string target, float? timeOfDay)
    {
        var (group, field, values) = McpGparamTools.ResolveTarget(gparam, target);

        if (timeOfDay != null)
        {
            values = values.Where(v => v.TimeOfDay == timeOfDay.Value).ToList();

            if (values.Count == 0)
                throw Error($"{target.Trim()} has no value at time {timeOfDay.Value.ToString(CultureInfo.InvariantCulture)}.");
        }

        return (group, field, values);
    }

    private static void RequireTimed(GPARAM gparam)
    {
        if (gparam.Version < GPARAM.GparamVersion.V5)
            throw Error("This game's graphics params have no time of day.");
    }
}

/// <summary>Material params and samplers (MATBIN) or textures (MTD): add from the shader's template, remove</summary>
[McpServerToolType]
public static class McpMaterialStructureTools
{
    private static readonly TimeSpan TemplateTimeout = TimeSpan.FromSeconds(60);

    [McpServerTool(Name = "add_material_entries", Title = "Add material params or textures", Destructive = false, OpenWorld = false)]
    [Description("Adds params and/or samplers (textures, in MTD) to a material, as one undoable edit, as the Material " +
                 "Editor's Add Missing does: each must be one that other materials of its shader have, and it gets the " +
                 "type and value most of them use. Without entries, adds every entry all the shader's other materials " +
                 "have. Change the values afterwards with set_material_values.")]
    public static Task<string> AddMaterialEntries(
        [Description("Material short name from list_materials.")] string name,
        [Description("Optional: param names and sampler/texture types, e.g. [\"g_DiffuseColor\", \"g_NormalTexture\"].")] string[] entries = null,
        [Description("Optional: 'mtd' or 'matbin', when both exist.")] string type = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.RunUntil<string>(() =>
        {
            RequireEditsAllowed();
            var (_, bank, view) = McpMaterialTools.RequireMaterialEditor(RequireProject());
            var reference = McpMaterialTools.RequireMaterial(bank, name, type);
            var file = reference.File;
            var material = McpMaterialTools.MaterialOf(file);
            var shader = ShaderPath(material);

            // The shader census is built in the background on first use
            bank.Templates.Get(reference.SourceType, shader);

            return () =>
            {
                if (!bank.Templates.IsReady)
                    return McpPoll<string>.Wait("Reading the materials of each shader");

                var template = bank.Templates.Get(reference.SourceType, shader);
                if (template == null || template.MaterialCount < 2)
                    throw Error($"No other material uses {shader}, so there is nothing to take entries from.");

                var (existingParams, existingSamplers) = Names(material);
                List<TemplateParam> parms;
                List<TemplateSampler> samplers;

                if (entries == null || entries.Length == 0)
                {
                    (parms, samplers) = bank.Templates.Missing(reference.SourceType, material);
                }
                else
                {
                    parms = new();
                    samplers = new();

                    foreach (var raw in entries.Select(e => e?.Trim()).Where(e => !string.IsNullOrEmpty(e)).Distinct(StringComparer.OrdinalIgnoreCase))
                    {
                        if (existingParams.Contains(raw) || existingSamplers.Contains(raw))
                            throw Error($"The material already has {raw}.");

                        var p = template.Params.FirstOrDefault(x => string.Equals(x.Name, raw, StringComparison.OrdinalIgnoreCase));
                        var s = template.Samplers.FirstOrDefault(x => string.Equals(x.Type, raw, StringComparison.OrdinalIgnoreCase));

                        if (p != null)
                            parms.Add(p);
                        else if (s != null)
                            samplers.Add(s);
                        else
                            throw Error($"No material of {shader} has '{raw}'. It can have: " +
                                        string.Join(", ", template.Params.Select(x => x.Name).Concat(template.Samplers.Select(x => x.Type))
                                            .Where(n => !existingParams.Contains(n) && !existingSamplers.Contains(n)).Take(60)) + ".");
                    }
                }

                if (parms.Count + samplers.Count == 0)
                    return McpPoll<string>.Done(ToJson(new { added = 0, message = "The material has every entry the shader's other materials all have." }));

                var actions = MaterialShaderPanel.AddEntryActions(file, material, parms, samplers);
                view.ActionManager.ExecuteAction(new CompoundAction(actions));

                return McpPoll<string>.Done(ToJson(new
                {
                    material = name.Trim(),
                    shader,
                    @params = parms.Select(p => p.Name),
                    samplers = samplers.Select(s => s.Type)
                }));
            };
        }, TemplateTimeout, "The shader census is still being built. Try again in a moment.", cancellationToken: cancellationToken);
    }

    [McpServerTool(Name = "remove_material_entries", Title = "Remove material params or textures", Destructive = true, Idempotent = true, OpenWorld = false)]
    [Description("Removes params and/or samplers (textures, in MTD) from a material by name or type, as one undoable edit.")]
    public static Task<string> RemoveMaterialEntries(
        [Description("Material short name from list_materials.")] string name,
        [Description("Param names and sampler/texture types to remove.")] string[] entries,
        [Description("Optional: 'mtd' or 'matbin', when both exist.")] string type = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var (_, bank, view) = McpMaterialTools.RequireMaterialEditor(RequireProject());
            var reference = McpMaterialTools.RequireMaterial(bank, name, type);
            var file = reference.File;
            var material = McpMaterialTools.MaterialOf(file);

            if (entries == null || entries.Length == 0)
                throw Error("No entries given.");

            var (paramNames, samplerNames, paramsProp, samplersProp) = material switch
            {
                MTD m => (m.Params.Select(p => p.Name).ToList(), m.Textures.Select(t => t.Type).ToList(),
                    typeof(MTD).GetProperty(nameof(MTD.Params)), typeof(MTD).GetProperty(nameof(MTD.Textures))),
                MATBIN m => (m.Params.Select(p => p.Name).ToList(), m.Samplers.Select(s => s.Type).ToList(),
                    typeof(MATBIN).GetProperty(nameof(MATBIN.Params)), typeof(MATBIN).GetProperty(nameof(MATBIN.Samplers))),
                _ => throw Error("That material can't be edited.")
            };

            var paramIndices = new List<int>();
            var samplerIndices = new List<int>();

            foreach (var raw in entries.Select(e => e?.Trim()).Where(e => !string.IsNullOrEmpty(e)).Distinct(StringComparer.OrdinalIgnoreCase))
            {
                var pi = paramNames.FindIndex(n => string.Equals(n, raw, StringComparison.OrdinalIgnoreCase));
                var si = samplerNames.FindIndex(n => string.Equals(n, raw, StringComparison.OrdinalIgnoreCase));

                if (pi >= 0)
                    paramIndices.Add(pi);
                else if (si >= 0)
                    samplerIndices.Add(si);
                else
                    throw Error($"The material has no param or sampler '{raw}'. Use get_material to see them.");
            }

            // Highest index first, so each removal leaves the next one's index where it was
            var actions = paramIndices.OrderByDescending(i => i)
                .Select(i => (EditorAction)new MatRemoveListEntry(file, paramsProp, material, i))
                .Concat(samplerIndices.OrderByDescending(i => i)
                    .Select(i => (EditorAction)new MatRemoveListEntry(file, samplersProp, material, i)))
                .ToList();

            view.ActionManager.ExecuteAction(new CompoundAction(actions));

            return ToJson(new
            {
                material = name.Trim(),
                @params = paramIndices.Select(i => paramNames[i]),
                samplers = samplerIndices.Select(i => samplerNames[i])
            });
        }, cancellationToken);
    }

    private static string ShaderPath(object material) => material switch
    {
        MTD m => m.ShaderPath,
        MATBIN m => m.ShaderPath,
        _ => null
    };

    private static (HashSet<string> Params, HashSet<string> Samplers) Names(object material) => material switch
    {
        MTD m => (m.Params.Select(p => p.Name).ToHashSet(StringComparer.OrdinalIgnoreCase),
            m.Textures.Select(t => t.Type).ToHashSet(StringComparer.OrdinalIgnoreCase)),
        MATBIN m => (m.Params.Select(p => p.Name).ToHashSet(StringComparer.OrdinalIgnoreCase),
            m.Samplers.Select(s => s.Type).ToHashSet(StringComparer.OrdinalIgnoreCase)),
        _ => (new(), new())
    };
}
