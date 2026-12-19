using Andre.Formats;
using ModelContextProtocol;
using SoulsFormats;
using StudioCore.Application;
using StudioCore.Editors.ParamEditor;
using StudioCore.Editors.TextEditor;
using StudioCore.Utilities.MCP.Tools;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace StudioCore.Utilities.MCP;

/// <summary>
/// Shared pieces of the MCP tools: the tool list, the instructions sent to clients, lookups that fail with a plain
/// message, and value formatting and parsing. Every helper here expects to run on the UI thread (McpMainThread).
/// </summary>
/// <remarks>
/// Tool messages are English on purpose: they are read by the AI model, not shown in Smithbox's UI.
/// </remarks>
public static class McpTools
{
    /// <summary>
    /// Every tool type. The server offers them by group (McpToolGroups); this is the full list, for checks.
    /// </summary>
    public static IEnumerable<Type> ToolTypes => McpToolGroups.AllTypes;

    public const string ServerInstructions =
        "Smithbox is an editor for FromSoftware game data (Demon's Souls to Elden Ring and Armored Core VI). " +
        "These tools work on the project open in Smithbox: its params (game data tables: rows with an ID and named fields), " +
        "its text (FMG files: entries with an ID and a string), its maps (MSB files: parts such as enemies and assets, " +
        "regions and events, each with a unique name in its map), graphics params (lighting and fog), time acts (the " +
        "timed events of each animation), event scripts (EMEVD), state machines (ESD: talk, menu and character scripts), " +
        "Lua AI scripts, materials (MTD/MATBIN), Havok behavior graphs and other Havok files (skeletons, animations, " +
        "collision, navmeshes), cutscenes (MQB), effects (FXR/FFX), projectiles (bullet and spell params, with " +
        "simulate_projectile to see them fly), models (FLVER dummies, nodes, materials and meshes) and textures (export, and replace from an image file). " +
        "Read-only tools cover sounds (banks, search, export), animations (clips, root motion, skeletons), faces (who " +
        "wears a face, its parts, the face check), the game and project files (list_files, get_file_info, read_file, " +
        "inside binders too) and the project setup and aliases. " +
        "Start with get_status, which also lists the editors this project has. Each editor's tools follow the same " +
        "pattern: list_* to find things, get_* to read them, set_* to change them, add_* / create_* / duplicate_* and " +
        "delete_* to add and remove entries (rows, text entries, map objects, events, states, values), select_* to show " +
        "them to the user. " +
        "Before reading or editing a param, call describe_param to learn its fields, types, enums and references. A map " +
        "must be loaded (load_map) before its objects can be read or edited. Values are passed and returned as strings. " +
        "A new behavior flow is built with new_behavior_action (state + selector + clips + event + wildcard, copied from " +
        "a similar state), then add_behavior_clip, add_behavior_transition, add_behavior_variable / bind_behavior_variable " +
        "as needed, and edit_behavior_script so the action script raises the event. " +
        "Reference material is also offered as resources, to attach rather than call: smithbox://params/{param} (a " +
        "param's fields), smithbox://reference/mass-edit, smithbox://emevd/instructions, smithbox://esd/{kind} and " +
        "smithbox://timeacts/events. " +
        "Edits show in Smithbox as normal unsaved changes and can be undone (the undo tool with the editor's name, or " +
        "Ctrl+Z in Smithbox). " +
        "Nothing reaches the project files until save is called. get_recent_logs shows Smithbox's log, including the " +
        "warnings an edit or save produced. Only the tools of the editors this project uses are offered; get_status " +
        "lists the tool groups. For changes to many rows, prefer run_mass_edit " +
        "(see get_mass_edit_help) over many set_fields calls. After editing, run_checks runs an editor's own problem " +
        "checks, and compare_vanilla shows what differs from the game's files (revert_to_vanilla takes it back). " +
        "find_row_references lists what uses a param row; query_maps searches every map without loading it. " +
        "render_texture, render_icon, render_model_thumbnail, render_map, render_model and the other render_ tools (one per editor " +
        "with a viewport: gparam, time_act, behavior, lua, fx, cutscene, animation, facegen, projectile) return images, to check visual work. " +
        "Give one a name before and after an edit, then compare_captures shows what changed.";

    public static readonly JsonSerializerOptions Json = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public static string ToJson(object value) => JsonSerializer.Serialize(value, Json);

    public static McpException Error(string message) => new(message);

    #region Project
    public static ProjectEntry RequireProject()
    {
        var project = Smithbox.Orchestrator?.SelectedProject;

        if (project == null)
            throw Error("No project is open in Smithbox. Ask the user to open or create a project.");

        if (project.IsInitializing || project.IsLoadingData || project.IsCreatingEditors || !project.Initialized)
            throw Error("The project is still loading in Smithbox. Try again in a moment.");

        return project;
    }

    // The headless capture mode (McpCaptureMode) always allows edits, never saving, and file access only when
    // started with --mcp-allow-file-access
    public static bool AllowEdits => McpCaptureMode.Active || CFG.Current.Program.Mcp_Allow_Edits;
    public static bool AllowSaving => !McpCaptureMode.Active && CFG.Current.Program.Mcp_Allow_Saving;
    public static bool AllowFileAccess => McpCaptureMode.Active ? McpCaptureMode.AllowFileAccess : CFG.Current.Program.Mcp_Allow_File_Access;

    public static void RequireEditsAllowed()
    {
        if (!AllowEdits)
            throw Error("Edits are turned off in Smithbox (Settings > System > MCP Server > Allow edits). " +
                        "Ask the user to turn them on.");
    }

    public static void RequireSavingAllowed()
    {
        if (McpCaptureMode.Active)
            throw Error("This is Smithbox's headless capture mode: saving is never allowed in it.");

        if (!AllowSaving)
            throw Error("Saving is turned off in Smithbox (Settings > System > MCP Server > Allow saving). " +
                        "Ask the user to save in Smithbox, or to turn saving on.");
    }

    /// <summary>
    /// For tools that read or write a path on disk outside the project's own files (import from a file, export,
    /// save an image to a path). Off by default: any local program can reach the server.
    /// </summary>
    public static void RequireFileAccessAllowed()
    {
        if (McpCaptureMode.Active && !AllowFileAccess)
            throw Error("File access is off in this headless capture mode (start it with --mcp-allow-file-access).");

        if (!AllowFileAccess)
            throw Error("File access is turned off in Smithbox (Settings > System > MCP Server > Allow file access). " +
                        "Ask the user to turn it on, or leave out the file path.");
    }
    #endregion

    #region Params
    public static ParamEditorScreen RequireParamEditor(ProjectEntry project)
    {
        var editor = project.Handler?.ParamEditor;

        if (editor == null)
            throw Error("The Param Editor is not enabled for this project.");

        if (project.Handler.ParamData?.PrimaryBank?.Params == null || project.Handler.ParamData.PrimaryBank.Params.Count == 0)
            throw Error("The params are not loaded yet. Try again in a moment.");

        if (editor.ViewHandler?.ActiveView == null)
            throw Error("The Param Editor has no open view.");

        return editor;
    }

    public static ParamBank Bank(ParamEditorScreen editor) => editor.Project.Handler.ParamData.PrimaryBank;

    /// <summary>
    /// The param by name: exact first, then ignoring case. A miss lists similar names.
    /// </summary>
    public static Param RequireParam(ParamBank bank, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw Error("A param name is required.");

        name = name.Trim();

        if (bank.Params.TryGetValue(name, out var param))
            return param;

        var match = bank.Params.Keys.FirstOrDefault(k => string.Equals(k, name, StringComparison.OrdinalIgnoreCase));
        if (match != null)
            return bank.Params[match];

        var similar = bank.Params.Keys
            .Where(k => k.Contains(name, StringComparison.OrdinalIgnoreCase) || name.Contains(k, StringComparison.OrdinalIgnoreCase))
            .OrderBy(k => k)
            .Take(10)
            .ToList();

        throw Error(similar.Count > 0
            ? $"Param '{name}' not found. Similar: {string.Join(", ", similar)}."
            : $"Param '{name}' not found. Use list_params to see the names.");
    }

    /// <summary>
    /// The row with this ID. Some params hold several rows with one ID: occurrence picks which (0 = the first).
    /// </summary>
    public static Param.Row RequireRow(Param param, int id, int occurrence = 0)
    {
        var rows = param.Rows.Where(r => r.ID == id).ToList();

        if (rows.Count == 0)
            throw Error($"{param.ParamType ?? "The param"} has no row with ID {id}.");

        if (occurrence < 0 || occurrence >= rows.Count)
            throw Error($"Row ID {id} appears {rows.Count} time(s); occurrence must be 0 to {rows.Count - 1}.");

        return rows[occurrence];
    }

    public static ParamMeta GetParamMeta(ParamEditorScreen editor, Param param)
    {
        return param.AppliedParamdef == null ? null : editor.Project.Handler.ParamData.GetParamMeta(param.AppliedParamdef);
    }

    public static ParamFieldMeta GetFieldMeta(ParamEditorScreen editor, ParamMeta meta, PARAMDEF.Field def)
    {
        return meta == null ? null : editor.Project.Handler.ParamData.GetParamFieldMeta(meta, def);
    }

    /// <summary>
    /// The column by internal name (exact, then ignoring case), or by Smithbox's display name.
    /// </summary>
    public static Param.Column RequireColumn(ParamEditorScreen editor, Param param, string field)
    {
        if (string.IsNullOrWhiteSpace(field))
            throw Error("A field name is required.");

        field = field.Trim();

        var col = param.Columns.FirstOrDefault(c => c.Def.InternalName == field)
            ?? param.Columns.FirstOrDefault(c => string.Equals(c.Def.InternalName, field, StringComparison.OrdinalIgnoreCase));

        if (col != null)
            return col;

        var meta = GetParamMeta(editor, param);
        col = param.Columns.FirstOrDefault(c =>
            string.Equals(GetFieldMeta(editor, meta, c.Def)?.AltName, field, StringComparison.OrdinalIgnoreCase)
            || string.Equals(c.Def.DisplayName, field, StringComparison.OrdinalIgnoreCase));

        if (col != null)
            return col;

        throw Error($"{param.ParamType} has no field '{field}'. Use describe_param to see the fields.");
    }

    /// <summary>
    /// A cell value as text: invariant numbers, round-trip floats, byte arrays as hex.
    /// </summary>
    public static string FormatValue(object value)
    {
        return value switch
        {
            null => "",
            float f => f.ToString("R", CultureInfo.InvariantCulture),
            double d => d.ToString("R", CultureInfo.InvariantCulture),
            byte[] bytes => Convert.ToHexString(bytes),
            IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
            _ => value.ToString()
        };
    }

    /// <summary>
    /// Enum value name for a cell, when the field has an enum in Smithbox's metadata.
    /// </summary>
    public static string EnumName(ParamFieldMeta meta, object value)
    {
        if (meta?.EnumType?.Values == null)
            return null;

        return meta.EnumType.Values.TryGetValue(FormatValue(value), out var name) ? name : null;
    }

    /// <summary>
    /// Parses text into the field's type. Accepts an enum value name, and true/false for bool fields.
    /// </summary>
    public static object ParseValue(PARAMDEF.Field def, ParamFieldMeta meta, string text)
    {
        if (text == null)
            throw Error($"No value given for {def.InternalName}.");

        var s = text.Trim();

        // Enum by name ("Dagger" rather than its number)
        if (meta?.EnumType?.Values != null)
        {
            var byName = meta.EnumType.Values.FirstOrDefault(e => string.Equals(e.Value, s, StringComparison.OrdinalIgnoreCase));
            if (byName.Key != null)
                s = byName.Key;
        }

        if (meta?.IsBool == true || def.BitSize == 1)
        {
            if (string.Equals(s, "true", StringComparison.OrdinalIgnoreCase))
                s = "1";
            else if (string.Equals(s, "false", StringComparison.OrdinalIgnoreCase))
                s = "0";
        }

        var inv = CultureInfo.InvariantCulture;

        try
        {
            return def.DisplayType switch
            {
                PARAMDEF.DefType.s8 => sbyte.Parse(s, inv),
                PARAMDEF.DefType.u8 => byte.Parse(s, inv),
                PARAMDEF.DefType.s16 => short.Parse(s, inv),
                PARAMDEF.DefType.u16 => ushort.Parse(s, inv),
                PARAMDEF.DefType.s32 or PARAMDEF.DefType.b32 => int.Parse(s, inv),
                PARAMDEF.DefType.u32 => uint.Parse(s, inv),
                PARAMDEF.DefType.f32 or PARAMDEF.DefType.angle32 => float.Parse(s, NumberStyles.Float, inv),
                PARAMDEF.DefType.f64 => double.Parse(s, NumberStyles.Float, inv),
                PARAMDEF.DefType.fixstr or PARAMDEF.DefType.fixstrW => text,
                PARAMDEF.DefType.dummy8 => Convert.FromHexString(s.Replace(" ", "")),
                _ => throw Error($"{def.InternalName} has a type ({def.DisplayType}) that can't be set.")
            };
        }
        catch (Exception e) when (e is FormatException or OverflowException)
        {
            throw Error($"'{text}' is not a valid {def.DisplayType} value for {def.InternalName}.");
        }
    }
    #endregion

    #region Text
    public static TextEditorScreen RequireTextEditor(ProjectEntry project)
    {
        var editor = project.Handler?.TextEditor;

        if (editor == null || project.Handler.TextData?.PrimaryBank == null)
            throw Error("The Text Editor is not enabled for this project.");

        if (editor.ViewHandler?.ActiveView == null)
            throw Error("The Text Editor has no open view.");

        return editor;
    }

    public static TextBank GetTextBank(ProjectEntry project) => project.Handler.TextData.PrimaryBank;

    /// <summary>
    /// A text file by its path (e.g. msg/engus/item_dlc02.msgbnd.dcx) or, when unique, by file name.
    /// </summary>
    public static KeyValuePair<FileDictionaryEntry, TextContainerWrapper> RequireTextFile(TextBank bank, string file)
    {
        if (string.IsNullOrWhiteSpace(file))
            throw Error("A text file is required. Use list_text_files to see them.");

        file = file.Trim().Replace('\\', '/');

        var entries = bank.Containers.Where(e => e.Value != null).ToList();

        var exact = entries.Where(e => string.Equals(e.Key.Path?.Replace('\\', '/').TrimStart('/'), file.TrimStart('/'),
            StringComparison.OrdinalIgnoreCase)).ToList();

        if (exact.Count == 1)
            return exact[0];

        var byName = entries.Where(e => string.Equals(e.Key.Filename, file, StringComparison.OrdinalIgnoreCase)
            || string.Equals(System.IO.Path.GetFileName(e.Key.Path ?? ""), file, StringComparison.OrdinalIgnoreCase)).ToList();

        if (byName.Count == 1)
            return byName[0];

        if (byName.Count > 1)
            throw Error($"'{file}' matches {byName.Count} files (one per language). Use the full path: " +
                        string.Join(", ", byName.Select(e => e.Key.Path).OrderBy(p => p).Take(12)));

        throw Error($"Text file '{file}' not found. Use list_text_files to see the paths.");
    }

    /// <summary>
    /// An FMG in a text file, by its ID or its name.
    /// </summary>
    public static TextFmgWrapper RequireFmg(TextContainerWrapper container, string fmg)
    {
        if (string.IsNullOrWhiteSpace(fmg))
            throw Error("An FMG is required (its ID or name). Use list_fmgs to see them.");

        fmg = fmg.Trim();
        var wrappers = container.FmgWrappers ?? new List<TextFmgWrapper>();

        var found = int.TryParse(fmg, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id)
            ? wrappers.FirstOrDefault(w => w.ID == id)
            : wrappers.FirstOrDefault(w => string.Equals(w.Name, fmg, StringComparison.OrdinalIgnoreCase));

        found ??= wrappers.FirstOrDefault(w => string.Equals(w.Name, fmg, StringComparison.OrdinalIgnoreCase));

        if (found?.File == null)
            throw Error($"FMG '{fmg}' not found in {container.FileEntry?.Path}. Use list_fmgs to see them.");

        return found;
    }

    public static string Language(TextContainerWrapper container) => container.ContainerDisplayCategory.ToString();
    #endregion
}
