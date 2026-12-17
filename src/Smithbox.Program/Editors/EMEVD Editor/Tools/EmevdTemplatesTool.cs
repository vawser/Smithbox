using Hexa.NET.ImGui;
using SoulsFormats;
using StudioCore.Editors.Common;
using System.Globalization;
using System.Numerics;

namespace StudioCore.Editors.EmevdEditor;

/// <summary>
/// Templates (P6): ready-made event patterns with fill-in fields. Built-ins are FromSoftware's own copy-paste
/// patterns, generated from vanilla events (the args that differ between the copies are the fields); the project's
/// templates are saved from a selection or a whole event. A template goes in after the selected block (like a paste),
/// or as a new event in the selected file.
/// </summary>
public class EmevdTemplatesTool
{
    private readonly EmevdEditorView View;

    private string Filter = "";
    private bool ExactFilter = false;

    private EmevdTemplate Selected;

    /// <summary>The selected template's fills, one per field (mode and raw texts)</summary>
    private List<EmevdFieldFill> Fills = new();

    /// <summary>Fills kept for the session, so re-selecting a template restores them (EMEVD and ESD.md §1.4)</summary>
    private readonly Dictionary<string, List<EmevdFieldFill>> SessionFills = new();

    /// <summary>The last fill worked out, reused while nothing changes (a fill can make thousands of lines)</summary>
    private string FilledKey;
    private List<List<double>> FilledCopies;
    private List<EmevdClipLine> FilledLines;
    private string FilledProblem;
    /// <summary>Copies the entity filter dropped</summary>
    private int FilledSkipped;

    /// <summary>Insert as New Event with several copies: one event each (D2: off by default, forced on for a hazard)</summary>
    private bool OneEventPerCopy;

    // The selected template's repeat hazard, worked out once per template
    private EmevdTemplate HazardOf;
    private EmevdRepeatHazard HazardValue;

    /// <summary>Entity filter (EMEVD and ESD.md §1.4): keep only copies whose entity is in the event file's map; on by default (D4)</summary>
    private bool OnlyMapEntities = true;
    /// <summary>Kind kept: null all, EnemiesKind enemies, else an EmevdMapEntity.Kind</summary>
    private string EntityKind;
    private const string EnemiesKind = "\u0001enemies";

    // The map's entities, re-read at most once a second so Map Editor edits and unloads show up
    private string EntitiesMap;
    private long EntitiesReadAt;
    private List<EmevdMapEntity> Entities;
    private Dictionary<long, EmevdMapEntity> EntityById = new();
    private int EntitiesSignature;

    private string NewEventIdText = "";
    private string SaveName = "";

    public EmevdTemplatesTool(EmevdEditorView view)
    {
        View = view;
    }

    private EmevdTemplateLibrary Library => View.Templates;

    public void OnToolWindow()
    {
        if (!ToolSections.Header($"{LOC.Get("EMEVD_TemplatesTool_Header")}##emevdTemplatesToolHeader"))
            return;

        ImGui.BeginChild("EmevdTemplatesToolSection", ImGuiChildFlags.Borders);

        Display();

        ImGui.EndChild();
    }

    private void Display()
    {
        GUI.WrappedText(LOC.Get("EMEVD_TemplatesTool_Hint"));

        if (View.Project.Handler.EmevdData?.Catalog == null)
        {
            GUI.WrappedText(LOC.Get("EMEVD_PaletteTool_No_Layouts"));
            return;
        }

        var all = Library.All;

        // Templates
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("EMEVD_TemplatesTool_List_Header"), LOC.Get("EMEVD_TemplatesTool_List_Header_TT"));

        EditorFilters.DisplayFramedListFilter("emevdTemplatesFilter", ref Filter, ref ExactFilter);

        ImGui.BeginChild("emevdTemplatesList", new Vector2(0, 220f * DPI.UIScale()), ImGuiChildFlags.Borders | ImGuiChildFlags.ResizeY);

        if (all.Count == 0)
            GUI.WrappedText(LOC.Get("EMEVD_TemplatesTool_None"));

        var groups = all
            .Where(t => Filter.Length == 0 || EditorFilters.IsMatch(Filter, t.Name, ExactFilter, t.Category ?? "", rawSecondaryText: t.Description ?? ""))
            .GroupBy(t => t.BuiltIn ? t.Category ?? "Other" : LOC.Get("EMEVD_TemplatesTool_Project_Category"));

        var index = 0;
        foreach (var group in groups)
        {
            if (Filter.Length > 0)
                ImGui.SetNextItemOpen(true, ImGuiCond.Always);

            if (!ImGui.TreeNodeEx($"{group.Key} ({group.Count()})##emevdTemplateGroup{group.Key}", ImGuiTreeNodeFlags.SpanAvailWidth))
                continue;

            foreach (var t in group)
            {
                if (ImGui.Selectable($"{t.Name}##emevdTemplate{index++}", ReferenceEquals(t, Selected)))
                    Select(t);
                GUI.Tooltip(t.Description ?? t.Name);
            }

            ImGui.TreePop();
        }

        ImGui.EndChild();

        if (Selected != null && !all.Contains(Selected))
            Select(null);

        if (Selected != null)
        {
            DisplaySelected();
            DisplayFields();
            DisplayInsert();
        }

        DisplaySave();
    }

    private void Select(EmevdTemplate t, bool reset = false)
    {
        Selected = t;
        NewEventIdText = "";
        FilledKey = null;

        if (t == null)
        {
            Fills = new();
            return;
        }

        var key = SessionKey(t);
        if (reset || !SessionFills.TryGetValue(key, out var fills) || fills.Count != t.Fields.Count)
        {
            fills = t.Fields.Select(EmevdFieldFill.Of).ToList();
            SessionFills[key] = fills;
        }
        Fills = fills;
    }

    private static string SessionKey(EmevdTemplate t) => $"{t.BuiltIn}|{t.Category}|{t.Name}|{t.Source}";

    private void DisplaySelected()
    {
        var t = Selected;

        // Template
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("EMEVD_TemplatesTool_Selected_Header"), LOC.Get("EMEVD_TemplatesTool_Selected_Header_TT"));

        GUI.WrappedText(t.Name);
        if (!string.IsNullOrEmpty(t.Description))
            GUI.WrappedText(t.Description);
        GUI.WrappedText(LOC.Get("EMEVD_TemplatesTool_Size", t.Lines.Count, t.Fields.Count, t.Parameters.Count));

        if (!string.IsNullOrEmpty(t.Source))
        {
            GUI.WrappedText(LOC.Get(t.BuiltIn ? "EMEVD_TemplatesTool_Source_BuiltIn" : "EMEVD_TemplatesTool_Source_Project", t.Source));

            if (SourceFile(t, out var file, out var id))
            {
                GUI.MultiButtonInput("emevdTemplateSourceActions",
                    "emevdTemplateGoSource", LOC.Get("EMEVD_TemplatesTool_Go_Source"), LOC.Get("EMEVD_TemplatesTool_Go_Source_TT"),
                    () =>
                    {
                        // Read on demand, as the file list does
                        if (file.EnsureLoaded() && file.FindEvent(id) is { } ev)
                            View.Selection.JumpTo(file, ev);
                    });
            }
        }

        if (!t.BuiltIn)
        {
            GUI.MultiButtonInput("emevdTemplateArchiveActions",
                "emevdTemplateArchive", LOC.Get("EMEVD_TemplatesTool_Archive"), LOC.Get("EMEVD_TemplatesTool_Archive_TT"),
                () => { if (Library.Archive(t)) Select(null); });
        }
    }

    private void DisplayFields()
    {
        var t = Selected;
        if (t == null)
            return;

        // Fields
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("EMEVD_TemplatesTool_Fields_Header"), LOC.Get("EMEVD_TemplatesTool_Fields_Header_TT"));

        if (t.Fields.Count == 0)
            GUI.WrappedText(LOC.Get("EMEVD_TemplatesTool_No_Fields"));

        for (var f = 0; f < t.Fields.Count; f++)
        {
            var field = t.Fields[f];
            var fill = Fills[f];

            ImGui.TextDisabled(field.Name);
            if (field.Role != EmevdArgRole.None)
            {
                ImGui.SameLine();
                ImGui.TextDisabled($"({LOC.Get($"EMEVD_MassEditTool_Role_{field.Role}")}{(string.IsNullOrEmpty(field.RoleType) ? "" : $": {field.RoleType}")})");
            }

            // Mode, then its inputs on the same line; nothing applies here, only the Insert buttons act
            ImGui.SetNextItemWidth(90f * DPI.UIScale());
            if (ImGui.BeginCombo($"##emevdTemplateFieldMode{f}", LOC.Get($"EMEVD_TemplatesTool_Fill_Mode_{fill.Mode}")))
            {
                foreach (var mode in Enum.GetValues<EmevdFillMode>())
                {
                    if (ImGui.Selectable($"{LOC.Get($"EMEVD_TemplatesTool_Fill_Mode_{mode}")}##emevdTemplateFieldMode{f}{mode}", mode == fill.Mode))
                        fill.Mode = mode;
                    GUI.Tooltip(LOC.Get($"EMEVD_TemplatesTool_Fill_Mode_{mode}_TT"));
                }
                ImGui.EndCombo();
            }
            GUI.Tooltip(LOC.Get("EMEVD_TemplatesTool_Fill_Mode_TT"));

            ImGui.SameLine();
            var fieldTooltip = LOC.Get("EMEVD_TemplatesTool_Field_TT", Format(field, field.Default), field.Uses.Count,
                string.Join(", ", field.Uses.Select(u => u.Line).Distinct()));

            switch (fill.Mode)
            {
                case EmevdFillMode.Value:
                {
                    var text = fill.Value;
                    ImGui.SetNextItemWidth(-1);
                    ImGui.InputText($"##emevdTemplateField{f}", ref text, 32);
                    fill.Value = text;
                    GUI.Tooltip(fieldTooltip);
                    break;
                }

                case EmevdFillMode.Range:
                {
                    var width = PartWidth(3);
                    var from = fill.From;
                    var to = fill.To;
                    var step = fill.Step;

                    ImGui.SetNextItemWidth(width);
                    ImGui.InputTextWithHint($"##emevdTemplateFieldFrom{f}", LOC.Get("EMEVD_TemplatesTool_Fill_From"), ref from, 32);
                    GUI.Tooltip(LOC.Get("EMEVD_TemplatesTool_Fill_From_TT"));
                    ImGui.SameLine();
                    ImGui.SetNextItemWidth(width);
                    ImGui.InputTextWithHint($"##emevdTemplateFieldTo{f}", LOC.Get("EMEVD_TemplatesTool_Fill_To"), ref to, 32);
                    GUI.Tooltip(LOC.Get("EMEVD_TemplatesTool_Fill_To_TT"));
                    ImGui.SameLine();
                    ImGui.SetNextItemWidth(-1);
                    ImGui.InputTextWithHint($"##emevdTemplateFieldStep{f}", LOC.Get("EMEVD_TemplatesTool_Fill_Step"), ref step, 32);
                    GUI.Tooltip(LOC.Get("EMEVD_TemplatesTool_Fill_Step_TT"));

                    fill.From = from;
                    fill.To = to;
                    fill.Step = step;
                    break;
                }

                case EmevdFillMode.List:
                {
                    var list = fill.List;
                    ImGui.SetNextItemWidth(-1);
                    ImGui.InputTextWithHint($"##emevdTemplateFieldList{f}", LOC.Get("EMEVD_TemplatesTool_Fill_List_Hint"), ref list, 4096);
                    fill.List = list;
                    GUI.Tooltip(LOC.Get("EMEVD_TemplatesTool_Fill_List_TT"));
                    break;
                }

                case EmevdFillMode.Counter:
                {
                    var width = PartWidth(2);
                    var start = fill.From;
                    var step = fill.Step;

                    ImGui.SetNextItemWidth(width);
                    ImGui.InputTextWithHint($"##emevdTemplateFieldStart{f}", LOC.Get("EMEVD_TemplatesTool_Fill_Start"), ref start, 32);
                    GUI.Tooltip(LOC.Get("EMEVD_TemplatesTool_Fill_Start_TT"));
                    ImGui.SameLine();
                    ImGui.SetNextItemWidth(-1);
                    ImGui.InputTextWithHint($"##emevdTemplateFieldCounterStep{f}", LOC.Get("EMEVD_TemplatesTool_Fill_Step"), ref step, 32);
                    GUI.Tooltip(LOC.Get("EMEVD_TemplatesTool_Fill_Counter_Step_TT"));

                    fill.From = start;
                    fill.Step = step;
                    break;
                }
            }
        }

        if (t.Fields.Count > 0)
        {
            DisplayEntityFilter(t);
            DisplayPreview(t);

            GUI.MultiButtonInput("emevdTemplateFieldActions",
                "emevdTemplateDefaults", LOC.Get("EMEVD_TemplatesTool_Defaults"), LOC.Get("EMEVD_TemplatesTool_Defaults_TT"),
                () => Select(t, reset: true));
        }
    }

    /// <summary>
    /// The entity filter, under the fields when an entity field has a range or list and the event file belongs to a
    /// map: keep only IDs the loaded map has, optionally of one kind
    /// </summary>
    private void DisplayEntityFilter(EmevdTemplate t)
    {
        var ef = EntityField(t);
        var map = EmevdRoleLinks.MapOf(View.Selection.SelectedFile);
        if (ef < 0 || map == null)
            return;

        var entities = MapEntities(map);
        if (entities == null)
        {
            GUI.WrappedText(LOC.Get("EMEVD_TemplatesTool_Fill_Map_Not_Loaded", map));

            if (View.Project.Handler.MapEditor != null)
            {
                GUI.MultiButtonInput("emevdTemplateLoadMapActions",
                    "emevdTemplateLoadMap", LOC.Get("EMEVD_Picker_Load_Map", map), LOC.Get("EMEVD_Picker_Load_Map_TT"),
                    () => EditorCommandQueue.AddCommand($"map/load/{map}"));
            }
            return;
        }

        ImGui.Checkbox($"{LOC.Get("EMEVD_TemplatesTool_Fill_Only_Entities", map)}##emevdTemplateOnlyEntities", ref OnlyMapEntities);
        GUI.Tooltip(LOC.Get("EMEVD_TemplatesTool_Fill_Only_Entities_TT", t.Fields[ef].Name));

        if (!OnlyMapEntities)
            return;

        var kinds = entities.Select(e => e.Kind).Distinct().OrderBy(k => k, StringComparer.OrdinalIgnoreCase).ToList();
        if (EntityKind != null && EntityKind != EnemiesKind && !kinds.Contains(EntityKind))
            EntityKind = null;

        ImGui.SetNextItemWidth(-1);
        if (ImGui.BeginCombo("##emevdTemplateEntityKind", KindLabel(EntityKind)))
        {
            foreach (var kind in new[] { null, EnemiesKind }.Concat(kinds))
            {
                if (ImGui.Selectable($"{KindLabel(kind)}##emevdTemplateEntityKind{kind}", kind == EntityKind))
                    EntityKind = kind;
            }
            ImGui.EndCombo();
        }
        GUI.Tooltip(LOC.Get("EMEVD_TemplatesTool_Fill_Kind_TT"));
    }

    private static string KindLabel(string kind) => kind switch
    {
        null => LOC.Get("EMEVD_TemplatesTool_Fill_Kind_All"),
        EnemiesKind => LOC.Get("EMEVD_TemplatesTool_Fill_Kind_Enemies"),
        _ => kind,
    };

    /// <summary>The first integer Entity field with a range or list, or -1</summary>
    private int EntityField(EmevdTemplate t)
    {
        for (var f = 0; f < t.Fields.Count && f < Fills.Count; f++)
        {
            if (t.Fields[f].Role == EmevdArgRole.Entity && !t.Fields[f].IsFloat && Fills[f].Mode is EmevdFillMode.Range or EmevdFillMode.List)
                return f;
        }
        return -1;
    }

    /// <summary>The filter applies: an entity range or list, a map file, its map loaded, and the box ticked</summary>
    private bool FilterActive(EmevdTemplate t, out int field, out string map)
    {
        field = EntityField(t);
        map = EmevdRoleLinks.MapOf(View.Selection.SelectedFile);
        return field >= 0 && map != null && OnlyMapEntities && MapEntities(map) != null;
    }

    /// <summary>The map's entities (null while it isn't loaded), re-read at most once a second</summary>
    private List<EmevdMapEntity> MapEntities(string map)
    {
        var now = Environment.TickCount64;
        if (map == EntitiesMap && now - EntitiesReadAt < 1000)
            return Entities;

        EntitiesMap = map;
        EntitiesReadAt = now;
        Entities = EmevdMapEntities.Read(View.Project, map);

        EntityById = new();
        var hash = new HashCode();
        hash.Add(map);
        hash.Add(Entities == null);
        foreach (var e in Entities ?? new())
        {
            EntityById.TryAdd(e.Id, e);
            hash.Add(e.Id);
            hash.Add(e.Type);
        }
        EntitiesSignature = hash.ToHashCode();

        return Entities;
    }

    /// <summary>The width of one of n inputs sharing the rest of the line</summary>
    private static float PartWidth(int n)
    {
        var spacing = ImGui.GetStyle().ItemSpacing.X;
        return Math.Max(20f, (ImGui.GetContentRegionAvail().X - spacing * (n - 1)) / n);
    }

    /// <summary>How many copies the fill makes, and the values of each field that changes between them</summary>
    private void DisplayPreview(EmevdTemplate t)
    {
        Fill(t);
        var copies = FilledCopies;
        if (copies == null || Fills.All(f => f.Mode == EmevdFillMode.Value))
            return;

        GUI.WrappedText(LOC.Get("EMEVD_TemplatesTool_Fill_Preview", copies.Count, FilledLines?.Count ?? copies.Count * t.Lines.Count));
        if (FilledSkipped > 0)
            ImGui.TextDisabled(LOC.Get("EMEVD_TemplatesTool_Fill_Skipped", FilledSkipped, EntitiesMap));

        var entityField = FilterActive(t, out _, out _) ? EntityField(t) : -1;

        const int shown = 4;
        for (var f = 0; f < t.Fields.Count; f++)
        {
            if (Fills[f].Mode == EmevdFillMode.Value)
                continue;

            var field = t.Fields[f];
            var values = copies.Select(c => f == entityField && EntityById.TryGetValue((long)c[f], out var e)
                ? $"{Format(field, c[f])} ({e.Name})"
                : Format(field, c[f])).ToList();
            var text = values.Count <= shown + 1
                ? string.Join(", ", values)
                : $"{string.Join(", ", values.Take(shown))} … {values[^1]}";

            ImGui.TextDisabled(LOC.Get("EMEVD_TemplatesTool_Fill_Values", field.Name, text));
        }
    }

    private void DisplayInsert()
    {
        var t = Selected;
        var selection = View.Selection;

        // Insert
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("EMEVD_TemplatesTool_Insert_Header"), LOC.Get("EMEVD_TemplatesTool_Insert_Header_TT"));

        Fill(t);
        var lines = FilledLines;
        var copies = FilledCopies?.Count ?? 0;
        var problem = FilledProblem;

        if (problem != null)
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, problem);

        // New event ID: the next free one after the selected event
        var file = selection.SelectedFile;
        if (file?.Emevd != null)
        {
            if (NewEventIdText.Length == 0)
                NewEventIdText = EmevdEventOps.NextFreeId(file.Emevd.Events, selection.SelectedEvent != null ? selection.SelectedEvent.ID + 1 : 0).ToString(CultureInfo.InvariantCulture);

            ImGui.SetNextItemWidth(-1);
            ImGui.InputTextWithHint("##emevdTemplateNewId", LOC.Get("EMEVD_TemplatesTool_New_Id_Hint"), ref NewEventIdText, 16);
            GUI.Tooltip(LOC.Get("EMEVD_TemplatesTool_New_Id_TT"));
        }

        var idOk = long.TryParse(NewEventIdText, NumberStyles.Integer, CultureInfo.InvariantCulture, out var newId) && newId >= 0 && newId <= uint.MaxValue;
        var idFree = idOk && file?.Emevd != null && !file.HasEvent(newId);

        if (file?.Emevd != null && !idOk)
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("EMEVD_Event_Id_Invalid"));
        else if (file?.Emevd != null && !idFree)
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("EMEVD_Event_Id_Taken", newId));

        // Several copies: warn when they don't repeat safely in one event, and offer an event per copy (forced then)
        var perCopy = false;
        List<long> ids = null;
        if (copies > 1)
        {
            var hazard = Hazard(t);
            if (hazard != EmevdRepeatHazard.None)
            {
                var reasons = Enum.GetValues<EmevdRepeatHazard>()
                    .Where(h => h != EmevdRepeatHazard.None && hazard.HasFlag(h))
                    .Select(h => LOC.Get($"EMEVD_TemplatesTool_Hazard_{h}"));
                GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("EMEVD_TemplatesTool_Hazard", string.Join(" ", reasons)));
            }

            var forced = hazard != EmevdRepeatHazard.None;
            var tick = forced || OneEventPerCopy;
            if (forced)
                ImGui.BeginDisabled();
            if (ImGui.Checkbox($"{LOC.Get("EMEVD_TemplatesTool_Per_Copy", copies)}##emevdTemplatePerCopy", ref tick) && !forced)
                OneEventPerCopy = tick;
            if (forced)
                ImGui.EndDisabled();

            // Shown on the disabled box too, to say why it can't be unticked
            if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
            {
                ImGui.BeginTooltip();
                ImGui.PushTextWrapPos(400f * DPI.UIScale());
                ImGui.TextUnformatted(LOC.Get(forced ? "EMEVD_TemplatesTool_Per_Copy_Forced_TT" : "EMEVD_TemplatesTool_Per_Copy_TT"));
                ImGui.PopTextWrapPos();
                ImGui.EndTooltip();
            }

            perCopy = tick;
            if (perCopy && idFree)
            {
                ids = EventIds(file, newId, copies);
                ImGui.TextDisabled(LOC.Get("EMEVD_TemplatesTool_Per_Copy_Ids", ids[0], ids[^1]));
            }
        }

        GUI.ConditionalMultiButtonInput("emevdTemplateInsertActions",
            "emevdTemplateInsertLines", LOC.Get("EMEVD_TemplatesTool_Insert_Lines"), LOC.Get("EMEVD_TemplatesTool_Insert_Lines_TT"),
            () => InsertLines(t, lines, copies), lines != null && selection.SelectedEvent != null,

            "emevdTemplateInsertEvent", LOC.Get(perCopy ? "EMEVD_TemplatesTool_Insert_Events" : "EMEVD_TemplatesTool_Insert_Event"), LOC.Get("EMEVD_TemplatesTool_Insert_Event_TT"),
            () =>
            {
                if (perCopy)
                    InsertEvents(t, FilledCopies, file, ids);
                else
                    InsertEvent(t, lines, file, newId);
            }, lines != null && idFree && (!perCopy || ids != null));

        if (selection.SelectedEvent == null)
            GUI.WrappedText(LOC.Get("EMEVD_TemplatesTool_Need_Event"));
    }

    private void DisplaySave()
    {
        var selection = View.Selection;
        var script = View.BlockView.CurrentScript;

        // Save as Template
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("EMEVD_TemplatesTool_Save_Header"), LOC.Get("EMEVD_TemplatesTool_Save_Header_TT"));

        if (script == null)
        {
            GUI.WrappedText(LOC.Get("EMEVD_TemplatesTool_Save_Need_Event"));
            return;
        }

        ImGui.SetNextItemWidth(-1);
        ImGui.InputTextWithHint("##emevdTemplateSaveName", LOC.Get("EMEVD_TemplatesTool_Save_Name_Hint"), ref SaveName, 128);
        GUI.Tooltip(LOC.Get("EMEVD_TemplatesTool_Save_Name_TT"));

        var nameOk = EmevdTemplateLibrary.Clean(SaveName) != null;
        var exists = nameOk && Library.Exists(SaveName);
        if (exists)
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("EMEVD_TemplatesTool_Save_Exists", SaveName));

        var lines = selection.Lines.Where(l => l < script.Lines.Count).OrderBy(l => l).ToList();

        GUI.ConditionalMultiButtonInput("emevdTemplateSaveActions",
            "emevdTemplateSaveSelection", LOC.Get("EMEVD_TemplatesTool_Save_Selection", lines.Count), LOC.Get("EMEVD_TemplatesTool_Save_Selection_TT"),
            () => Save(script, lines), nameOk && !exists && lines.Count > 0,

            "emevdTemplateSaveEvent", LOC.Get("EMEVD_TemplatesTool_Save_Event"), LOC.Get("EMEVD_TemplatesTool_Save_Event_TT"),
            () => Save(script, Enumerable.Range(0, script.Lines.Count).ToList()), nameOk && !exists && script.Lines.Count > 0);
    }

    // ---------------------------------------------------------------- actions

    /// <summary>All copies after the selection as one paste: one guarded commit, one undo</summary>
    private void InsertLines(EmevdTemplate t, List<EmevdClipLine> lines, int copies)
    {
        if (lines == null)
            return;

        var what = copies > 1
            ? LOC.Get("EMEVD_TemplatesTool_Insert_What_Copies", t.Name, copies)
            : LOC.Get("EMEVD_TemplatesTool_Insert_What", t.Name);

        // Each insert gets its own lines: the structure editor keeps the ones it is given
        View.Structure.InsertLines(lines.Select(Copy).ToList(), what);
    }

    private EmevdRepeatHazard Hazard(EmevdTemplate t)
    {
        if (!ReferenceEquals(t, HazardOf))
        {
            HazardOf = t;
            HazardValue = EmevdTemplateFill.RepeatHazard(View.Project.Handler.EmevdData?.Catalog, t);
        }
        return HazardValue;
    }

    /// <summary>Free event IDs for n new events: the first, then the next free one after each</summary>
    private static List<long> EventIds(EmevdFileWrapper file, long first, int n)
    {
        var ids = new List<long> { first };
        while (ids.Count < n)
            ids.Add(EmevdEventOps.NextFreeId(file.Emevd.Events, ids[^1] + 1));
        return ids.Any(id => id > uint.MaxValue) ? null : ids;
    }

    /// <summary>One new event per copy, after the selected event in copy order, as one undo step</summary>
    private void InsertEvents(EmevdTemplate t, List<List<double>> copies, EmevdFileWrapper file, List<long> ids)
    {
        if (copies == null || ids == null || file?.Emevd == null || ids.Count != copies.Count)
            return;

        var events = new List<EMEVD.Event>();
        for (var i = 0; i < copies.Count; i++)
        {
            var ev = EmevdTemplates.MakeEvent(t, ids[i], copies[i], out _);
            if (ev == null)
                return;
            events.Add(ev);
        }

        var selected = View.Selection.SelectedEvent;
        var at = selected != null ? file.Emevd.Events.IndexOf(selected) + 1 : file.Emevd.Events.Count;

        View.ActionManager.ExecuteAction(new CompoundAction(events.Select((ev, i) => (EditorAction)EmevdEventListChange.Insert(file, ev, at + i)).ToList()));
        View.Selection.SelectEvent(events[0]);
        View.Selection.ScrollToEvent = true;
        NewEventIdText = "";
    }

    /// <summary>All copies in one new event</summary>
    private void InsertEvent(EmevdTemplate t, List<EmevdClipLine> lines, EmevdFileWrapper file, long id)
    {
        if (lines == null || file?.Emevd == null)
            return;

        var ev = EmevdTemplates.MakeEvent(t, id, lines);

        var selected = View.Selection.SelectedEvent;
        var at = selected != null ? file.Emevd.Events.IndexOf(selected) + 1 : file.Emevd.Events.Count;

        View.Edit(EmevdEventListChange.Insert(file, ev, at));
        View.Selection.SelectEvent(ev);
        View.Selection.ScrollToEvent = true;
        NewEventIdText = "";
    }

    private void Save(EmevdScript script, List<int> lines)
    {
        var catalog = View.Project.Handler.EmevdData?.Catalog;
        var file = View.Selection.SelectedFile;

        var t = EmevdTemplates.FromLines(catalog, script, lines, SaveName.Trim());
        t.Source = $"{file?.Name} {script.Event.ID}";
        t.Description = LOC.Get("EMEVD_TemplatesTool_Saved_Description", file?.Name, script.Event.ID, EmevdTemplates.Outline(script));

        if (Library.Save(t))
        {
            SaveName = "";
            Select(Library.All.FirstOrDefault(x => !x.BuiltIn && x.Name == t.Name));
        }
    }

    // ---------------------------------------------------------------- values

    /// <summary>
    /// Works out the fill (copies and their lines) when a field's mode or text changed since the last frame; the
    /// result, or the problem, stays in Filled*
    /// </summary>
    private void Fill(EmevdTemplate t)
    {
        var filter = FilterActive(t, out var entityField, out var map);
        var key = $"{SessionKey(t)}|{string.Join("|", Fills.Select(f => $"{f.Mode}\u0001{f.Value}\u0001{f.From}\u0001{f.To}\u0001{f.Step}\u0001{f.List}"))}"
                  + (filter ? $"|filter|{entityField}|{map}|{EntityKind}|{EntitiesSignature}" : "");
        if (key == FilledKey)
            return;

        FilledKey = key;
        FilledLines = null;
        FilledSkipped = 0;
        FilledCopies = EmevdTemplateFill.Expand(t, Fills, out FilledProblem);

        if (FilledCopies != null && filter)
        {
            var kept = Entities
                .Where(e => EntityKind == null || (EntityKind == EnemiesKind ? e.IsEnemy : e.Kind == EntityKind))
                .Select(e => e.Id)
                .ToHashSet();

            var before = FilledCopies.Count;
            FilledCopies = EmevdTemplateFill.Filter(t, Fills, FilledCopies, entityField, v => kept.Contains((long)v));
            FilledSkipped = before - FilledCopies.Count;

            if (FilledCopies.Count == 0)
            {
                FilledProblem = LOC.Get("EMEVD_TemplatesTool_Fill_No_Entities", t.Fields[entityField].Name, map);
                FilledCopies = null;
                return;
            }
        }

        if (FilledCopies != null)
        {
            if (FilledCopies.Count == 0)
                FilledProblem = LOC.Get("EMEVD_TemplatesTool_Fill_No_Copies");
            else
                FilledLines = EmevdTemplateFill.BuildAll(t, FilledCopies, out FilledProblem);
        }
    }

    private static EmevdClipLine Copy(EmevdClipLine l) => new()
    {
        Bank = l.Bank,
        ID = l.ID,
        Args = (byte[])l.Args.Clone(),
        Layer = l.Layer,
        Params = l.Params.ToList(),
    };

    private static string Format(EmevdTemplateField field, double value) => EmevdTemplateFill.Format(field, value);

    /// <summary>The file and event ID a template's Source names ("file id"), if that file is in the project</summary>
    private bool SourceFile(EmevdTemplate t, out EmevdFileWrapper file, out long id)
    {
        file = null;
        id = -1;

        var parts = t.Source?.Split(' ');
        if (parts == null || parts.Length != 2 || !long.TryParse(parts[1], out id))
            return false;

        file = View.Project.Handler.EmevdData?.PrimaryBank?.FindFile(parts[0]);
        return file != null;
    }
}
