using Hexa.NET.ImGui;
using StudioCore.Editors.Common;
using System.Numerics;

namespace StudioCore.Editors.SoundEditor;

/// <summary>
/// The Wwise events of the selected bank: name (table / rule / guessed), alias, actions and how many of the bank's
/// sounds each can play. Double-click or Enter plays the event's first playable sound.
/// </summary>
public class SoundEventList
{
    private readonly SoundEditorView View;

    private string Filter = "";
    private bool ExactFilter = false;
    private bool PlayOnly = true;

    private List<SoundEvent> Visible = new();
    private List<SoundEvent> VisibleSource;
    private string VisibleFilter;
    private bool VisibleExact, VisiblePlayOnly;
    private int VisibleNamesVersion = -1;

    public bool ScrollToSelection;

    public SoundEventList(SoundEditorView view)
    {
        View = view;
    }

    public void Draw(SoundContainer c)
    {
        EditorQuickBar.BeginHeader("soundEventListHeader");

        CogMenu(c);

        ImGui.SameLine();
        EditorFilters.DisplaySearchbar("soundEditor_EventList", ref Filter, ref ExactFilter);

        ImGui.SameLine();
        EditorQuickBar.ClearSearch("soundEventSearchClear", ref Filter);

        QuickActionBar(c);

        EditorQuickBar.EndHeader();

        ImGui.BeginChild("soundEventList", Vector2.Zero, ImGuiChildFlags.Borders);

        if (c.Events.Count == 0)
        {
            ImGui.TextDisabled(LOC.Get("SOUND_Events_None"));
            ImGui.EndChild();
            return;
        }

        BuildVisible(c.Events);
        DrawTable();
        HandleKeys();

        ImGui.EndChild();
    }

    private void DrawTable()
    {
        var flags = ImGuiTableFlags.RowBg | ImGuiTableFlags.BordersInnerV | ImGuiTableFlags.ScrollY | ImGuiTableFlags.SizingFixedFit | ImGuiTableFlags.Resizable;
        if (!ImGui.BeginTable("soundEventTable", 5, flags, Vector2.Zero))
            return;

        ImGui.TableSetupScrollFreeze(0, 1);
        ImGui.TableSetupColumn(LOC.Get("SOUND_Column_Index"));
        ImGui.TableSetupColumn(LOC.Get("SOUND_Column_Event"), ImGuiTableColumnFlags.WidthStretch);
        ImGui.TableSetupColumn(LOC.Get("SOUND_Column_Alias"), ImGuiTableColumnFlags.WidthStretch);
        ImGui.TableSetupColumn(LOC.Get("SOUND_Column_Actions"));
        ImGui.TableSetupColumn(LOC.Get("SOUND_Column_Sounds"));
        ImGui.TableHeadersRow();

        if (ScrollToSelection && View.SelectedEvent != null)
        {
            int row = Visible.IndexOf(View.SelectedEvent);
            if (row >= 0)
                ImGui.SetScrollY(row * ImGui.GetTextLineHeightWithSpacing());
            ScrollToSelection = false;
        }

        var clipper = new ImGuiListClipper();
        clipper.Begin(Visible.Count);
        while (clipper.Step())
        {
            for (int i = clipper.DisplayStart; i < clipper.DisplayEnd; i++)
                DrawRow(Visible[i]);
        }
        clipper.End();

        ImGui.EndTable();
    }

    private void DrawRow(SoundEvent ev)
    {
        ImGui.TableNextRow();

        // Index (+ playing marker)
        ImGui.TableNextColumn();
        bool current = ev.Entries.Any(View.IsCurrent);
        var label = current ? $"> {ev.Index}" : ev.Index.ToString();
        if (ImGui.Selectable($"{label}##soundEvent_{ev.Id}", View.SelectedEvent == ev, ImGuiSelectableFlags.SpanAllColumns | ImGuiSelectableFlags.AllowDoubleClick))
            View.SelectEvent(ev, ImGui.IsMouseDoubleClicked(ImGuiMouseButton.Left));

        if (ImGui.BeginPopupContextItem($"soundEventContext_{ev.Id}"))
        {
            ContextMenu(ev);
            ImGui.EndPopup();
        }

        // Event name: guessed names muted, unnamed events by ID
        ImGui.TableNextColumn();
        switch (ev.NameSource)
        {
            case SoundEventNameSource.Guess:
                ImGui.TextDisabled($"{ev.DisplayName} ?");
                GUI.Tooltip(LOC.Get("SOUND_Event_Name_Guess_TT"));
                break;
            case SoundEventNameSource.None:
                ImGui.TextDisabled(ev.DisplayName);
                break;
            default:
                ImGui.Text(ev.DisplayName);
                break;
        }

        // Alias
        ImGui.TableNextColumn();
        GUI.DisplaySectionAlias(ev.Alias,
            CFG.Current.SoundEditor.SoundEditor_Event_List_Display_Aliases,
            CFG.Current.SoundEditor.SoundEditor_Event_List_Truncate_Aliases,
            sameLine: false);

        // Actions
        ImGui.TableNextColumn();
        ImGui.TextDisabled(ev.ActionSummary);

        // Sounds it can play
        ImGui.TableNextColumn();
        if (ev.Entries.Count > 0)
            ImGui.Text(ev.Entries.Count.ToString());
        else if (ev.LayersUnread)
        {
            ImGui.TextDisabled("?");
            GUI.Tooltip(LOC.Get("SOUND_Events_Layers_Unread_TT"));
        }
        else if (ev.ExternalTargets > 0)
        {
            ImGui.TextDisabled(LOC.Get("SOUND_Events_External"));
            GUI.Tooltip(LOC.Get(ev.FromFev ? "SOUND_Events_External_Fev_TT" : "SOUND_Events_External_TT", ev.ExternalTargets));
        }
    }

    private void ContextMenu(SoundEvent ev)
    {
        var first = ev.Entries.FirstOrDefault(e => e.CanPlay);
        if (ImGui.MenuItem($"{LOC.Get("SOUND_Action_Play")}##play", "", false, first != null))
            View.SelectEvent(ev, true);

        if (ImGui.MenuItem($"{LOC.Get("SOUND_Action_Copy_Event_Name")}##copyName"))
            ImGui.SetClipboardText(ev.DisplayName);

        if (!ev.FromFev && ImGui.MenuItem($"{LOC.Get("SOUND_Action_Copy_Event_Id")}##copyId"))
            ImGui.SetClipboardText(ev.Id.ToString());

        if (ev.SoundId != null && ImGui.MenuItem($"{LOC.Get("SOUND_Action_Copy_Sound_Id")}##copySoundId"))
            ImGui.SetClipboardText(ev.SoundId);

        // Where the sound ID is used: params, time acts, maps and the other systems that hold sound IDs
        if (ev.SoundId != null && long.TryParse(ev.SoundId, System.Globalization.NumberStyles.Integer,
                System.Globalization.CultureInfo.InvariantCulture, out var soundId))
        {
            var type = string.IsNullOrEmpty(ev.SoundType) ? null : ev.SoundType;
            RefFindUsagesMenu.Item(View.Project, RefTarget.Sound(soundId, type), $"soundEvent_{ev.Id}", separatorBefore: true);
        }

        ImGui.Separator();
        var count = ev.Entries.Count(e => SoundExportJob.CanExport(e, SoundExportFormat.Wav));
        if (ImGui.MenuItem($"{LOC.Get("SOUND_Export_Event_Wav", count)}##exportEvent", "", false, View.CanStartExport && count > 0))
            View.ExportEvent(ev);
        GUI.Tooltip(LOC.Get("SOUND_Export_Event_Wav_TT"));
    }

    /// <summary>The selected event (selecting a bank clears it, so it is always this bank's)</summary>
    private SoundEvent Selected(SoundContainer c) => View.SelectedEvent;

    private static bool CanPlay(SoundEvent ev) => ev != null && ev.Entries.Any(e => e.CanPlay);

    private bool CanExport(SoundEvent ev)
        => ev != null && View.CanStartExport && ev.Entries.Any(e => SoundExportJob.CanExport(e, SoundExportFormat.Wav));

    private void CogMenu(SoundContainer c)
    {
        if (!EditorQuickBar.CogMenu("soundEventCogMenu"))
            return;

        var ev = Selected(c);

        if (EditorQuickBar.MenuItem("SOUND_Cog_Play_Event", "soundEventCogPlay",
            LOC.Get("SOUND_Cog_Play_Event_TT"), CanPlay(ev)))
        {
            View.SelectEvent(ev, true);
        }

        if (EditorQuickBar.MenuItem("SOUND_Cog_Export_Event_Wav", "soundEventCogExportWav",
            LOC.Get("SOUND_Export_Event_Wav_TT"), CanExport(ev)))
        {
            View.ExportEvent(ev);
        }

        if (EditorQuickBar.MenuItem("SOUND_Cog_Copy_Event_Name", "soundEventCogCopyName",
            LOC.Get("SOUND_Cog_Copy_Event_Name_TT"), ev != null))
        {
            ImGui.SetClipboardText(ev.DisplayName);
        }

        ImGui.Separator();

        EditorQuickBar.Checkbox("SOUND_View_Toggle_Play_On_Select", "soundEventCogPlayOnSelect",
            ref CFG.Current.SoundEditor.SoundEditor_Play_On_Select, "SOUND_View_Toggle_Play_On_Select_TT");

        EditorQuickBar.Checkbox("SOUND_Events_Play_Only", "soundEventCogPlayOnly",
            ref PlayOnly, "SOUND_Events_Play_Only_TT");

        EditorQuickBar.AliasToggles("soundEventList",
            ref CFG.Current.SoundEditor.SoundEditor_Event_List_Display_Aliases,
            ref CFG.Current.SoundEditor.SoundEditor_Event_List_Truncate_Aliases);

        ImGui.EndPopup();
    }

    private void QuickActionBar(SoundContainer c)
    {
        var ev = Selected(c);

        ImGui.SameLine();
        if (EditorQuickBar.Button(Icons.Play, "soundEventPlayQuick",
            LOC.Get("SOUND_Cog_Play_Event_TT"), CanPlay(ev)))
        {
            View.SelectEvent(ev, true);
        }

        ImGui.SameLine();
        if (EditorQuickBar.Button(Icons.Upload, "soundEventExportWavQuick",
            LOC.Get("SOUND_Export_Event_Wav_TT"), CanExport(ev)))
        {
            View.ExportEvent(ev);
        }
    }

    private void HandleKeys()
    {
        if (!ImGui.IsWindowFocused(ImGuiFocusedFlags.RootAndChildWindows) || ImGui.IsAnyItemActive())
            return;

        var sel = View.SelectedEvent;

        if (sel != null && (ImGui.IsKeyPressed(ImGuiKey.Enter) || ImGui.IsKeyPressed(ImGuiKey.KeypadEnter)))
            View.SelectEvent(sel, true);

        if (ImGui.IsKeyPressed(ImGuiKey.Space))
            View.Player.TogglePause();

        int dir = ImGui.IsKeyPressed(ImGuiKey.DownArrow) ? 1 : ImGui.IsKeyPressed(ImGuiKey.UpArrow) ? -1 : 0;
        if (dir != 0 && Visible.Count > 0)
        {
            int i = sel == null ? -1 : Visible.IndexOf(sel);
            i = Math.Clamp(i + dir, 0, Visible.Count - 1);
            View.SelectEvent(Visible[i]);
            ScrollToSelection = true;
        }
    }

    private void BuildVisible(List<SoundEvent> events)
    {
        var namesVersion = View.Data?.Names?.Version ?? 0;
        if (VisibleSource == events && VisibleFilter == Filter && VisibleExact == ExactFilter && VisiblePlayOnly == PlayOnly && VisibleNamesVersion == namesVersion)
            return;

        VisibleSource = events;
        VisibleFilter = Filter;
        VisibleExact = ExactFilter;
        VisiblePlayOnly = PlayOnly;
        VisibleNamesVersion = namesVersion;

        IEnumerable<SoundEvent> q = events;
        if (PlayOnly)
            q = q.Where(e => e.PlayActions > 0);
        if (!string.IsNullOrWhiteSpace(Filter))
            q = q.Where(e => EditorFilters.IsMatch(Filter, e.DisplayName, ExactFilter, e.Alias ?? "") ||
                             (e.SoundId != null && EditorFilters.IsMatch(Filter, e.SoundId, ExactFilter)) ||
                             EditorFilters.IsMatch(Filter, e.Id.ToString(), ExactFilter));
        Visible = q.ToList();
    }
}
