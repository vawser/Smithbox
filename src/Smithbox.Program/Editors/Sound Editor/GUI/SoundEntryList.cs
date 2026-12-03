using Hexa.NET.ImGui;
using StudioCore.Editors.Common;
using System.Numerics;

namespace StudioCore.Editors.SoundEditor;

/// <summary>
/// The sounds of the selected bank: FSB samples, or the wems a Wwise bank holds or streams. Double-click or Enter
/// plays; the row being played is marked.
/// </summary>
public class SoundEntryList
{
    private readonly SoundEditorView View;

    private string Filter = "";
    private bool ExactFilter = false;

    private List<SoundEntry> Visible = new();
    private List<SoundEntry> VisibleSource;
    private string VisibleFilter;
    private bool VisibleExact;
    private int VisibleNamesVersion = -1;

    private bool ResetScrollPending;
    public bool ScrollToSelection;

    public SoundEntryList(SoundEditorView view)
    {
        View = view;
    }

    public void ResetScroll() => ResetScrollPending = true;

    public void Draw()
    {
        var c = View.SelectedContainer;
        GUI.TitleHeader(LOC.Get("SOUND_Sounds_Header"), LOC.Get("SOUND_Sounds_Header_TT"));

        if (c == null || c.State != SoundLoadState.Loaded)
        {
            ImGui.BeginChild("soundEntryList", Vector2.Zero, ImGuiChildFlags.Borders);
            if (c == null)
                ImGui.TextDisabled(LOC.Get("SOUND_Sounds_Select_Bank"));
            else if (c.State == SoundLoadState.Failed)
                ImGui.TextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("SOUND_Sounds_Failed", c.Name, c.Error));
            else
                ImGui.TextDisabled(LOC.Get("SOUND_Sounds_Loading", c.Name));
            ImGui.EndChild();
            return;
        }

        // Sounds | Events: Wwise banks, and FMOD banks whose .fev project was read
        if ((c.Kind == SoundContainerKind.WwiseBank || c.Events.Count > 0) && ImGui.BeginTabBar("soundListTabs"))
        {
            if (ImGui.BeginTabItem($"{LOC.Get("SOUND_Tab_Sounds")} ({c.Entries.Count})###soundTabSounds",
                    View.RequestedTab == SoundListTab.Sounds ? ImGuiTabItemFlags.SetSelected : ImGuiTabItemFlags.None))
            {
                View.ActiveTab = SoundListTab.Sounds;
                DrawSounds(c);
                ImGui.EndTabItem();
            }
            if (ImGui.BeginTabItem($"{LOC.Get("SOUND_Tab_Events")} ({c.Events.Count})###soundTabEvents",
                    View.RequestedTab == SoundListTab.Events ? ImGuiTabItemFlags.SetSelected : ImGuiTabItemFlags.None))
            {
                View.ActiveTab = SoundListTab.Events;
                View.EventList.Draw(c);
                ImGui.EndTabItem();
            }
            View.RequestedTab = null;
            ImGui.EndTabBar();
            return;
        }

        View.ActiveTab = SoundListTab.Sounds;
        DrawSounds(c);
    }

    private void DrawSounds(SoundContainer c)
    {
        // the header's export of the listed sounds needs this bank's list
        BuildVisible(c.Entries);

        EditorQuickBar.BeginHeader("soundEntryListHeader");

        CogMenu(c);

        ImGui.SameLine();
        EditorFilters.DisplaySearchbar("soundEditor_EntryList", ref Filter, ref ExactFilter);

        ImGui.SameLine();
        EditorQuickBar.ClearSearch("soundEntrySearchClear", ref Filter);

        QuickActionBar(c);

        EditorQuickBar.EndHeader();

        ImGui.BeginChild("soundEntryList", Vector2.Zero, ImGuiChildFlags.Borders);

        if (c.Entries.Count == 0)
        {
            ImGui.TextDisabled(LOC.Get("SOUND_Sounds_None"));
            ImGui.EndChild();
            return;
        }

        BuildVisible(c.Entries);
        DrawTable();
        HandleKeys();

        ImGui.EndChild();
    }

    private void DrawTable()
    {
        var flags = ImGuiTableFlags.RowBg | ImGuiTableFlags.BordersInnerV | ImGuiTableFlags.ScrollY | ImGuiTableFlags.SizingFixedFit | ImGuiTableFlags.Resizable;
        if (!ImGui.BeginTable("soundEntryTable", 6, flags, Vector2.Zero))
            return;

        ImGui.TableSetupScrollFreeze(0, 1);
        ImGui.TableSetupColumn(LOC.Get("SOUND_Column_Index"));
        ImGui.TableSetupColumn(LOC.Get("SOUND_Column_Name"), ImGuiTableColumnFlags.WidthStretch);
        ImGui.TableSetupColumn(LOC.Get("SOUND_Column_Alias"), ImGuiTableColumnFlags.WidthStretch);
        ImGui.TableSetupColumn(LOC.Get("SOUND_Column_Length"));
        ImGui.TableSetupColumn(LOC.Get("SOUND_Column_Format"));
        ImGui.TableSetupColumn(LOC.Get("SOUND_Column_Source"));
        ImGui.TableHeadersRow();

        if (ResetScrollPending)
        {
            ImGui.SetScrollY(0);
            ResetScrollPending = false;
        }

        if (ScrollToSelection && View.SelectedEntry != null)
        {
            int row = Visible.IndexOf(View.SelectedEntry);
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

    private void DrawRow(SoundEntry e)
    {
        ImGui.TableNextRow();

        // Index (+ playing marker)
        ImGui.TableNextColumn();
        var current = View.IsCurrent(e);
        var label = current ? $"> {e.Index}" : e.Index.ToString();
        if (ImGui.Selectable($"{label}##soundEntry_{e.Index}", View.SelectedEntry == e, ImGuiSelectableFlags.SpanAllColumns | ImGuiSelectableFlags.AllowDoubleClick))
        {
            View.SelectEntry(e, ImGui.IsMouseDoubleClicked(ImGuiMouseButton.Left));
        }

        if (ImGui.BeginPopupContextItem($"soundEntryContext_{e.Index}"))
        {
            ContextMenu(e);
            ImGui.EndPopup();
        }

        // Name (* = replaced, not saved yet)
        ImGui.TableNextColumn();
        var edit = View.Data?.Edits.Get(e);
        if (edit != null)
        {
            ImGui.TextColored(UI.Current.ImGui_Benefit_Text_Color, "*");
            GUI.Tooltip(LOC.Get(edit.IsVanilla ? "SOUND_Edit_Mark_Vanilla_TT" : "SOUND_Edit_Mark_TT", edit.Label));
            ImGui.SameLine();
        }
        // The name takes the vanilla colour (modified / added against the game's sound)
        var status = View.CanEdit ? e.Container.EntryStatus(e) : VanillaStatus.None;
        var coloured = false;

        if (e.IsEmpty || e.IsNotAudio)
        {
            ImGui.TextDisabled($"{e.DisplayName} {LOC.Get(e.IsNotAudio ? "SOUND_Label_Not_Audio" : "SOUND_Label_Empty")}");
        }
        else
        {
            coloured = VanillaMarkers.PushColour(status);
            ImGui.Text(e.DisplayName);
            VanillaMarkers.PopColour(coloured);
        }

        var statusText = coloured ? VanillaMarkers.TooltipText(status) : null;
        if (e.SourceFile != null || statusText != null)
            GUI.Tooltip(string.Join("\n", new[] { e.SourceFile, statusText }.Where(s => s != null)));

        // Alias (the project's Sounds alias for the sound ID in the name)
        ImGui.TableNextColumn();
        GUI.DisplaySectionAlias(e.Alias,
            CFG.Current.SoundEditor.SoundEditor_Entry_List_Display_Aliases,
            CFG.Current.SoundEditor.SoundEditor_Entry_List_Truncate_Aliases,
            sameLine: false);

        // Length
        ImGui.TableNextColumn();
        var secs = e.BestSeconds;
        ImGui.Text(secs > 0 ? (e.Info == null && e.SecondsApprox ? $"~{SoundEditorView.FormatTime(secs)}" : SoundEditorView.FormatTime(secs)) : "");

        // Format
        ImGui.TableNextColumn();
        ImGui.Text(FormatText(e));

        // Source
        ImGui.TableNextColumn();
        ImGui.TextDisabled(e.Container.Kind == SoundContainerKind.WwiseBank
            ? LOC.Get(e.IsStreamed ? "SOUND_Source_Streamed" : "SOUND_Source_InBank")
            : e.InnerFile ?? "");
    }

    public static string FormatText(SoundEntry e)
    {
        var rate = e.Info?.SampleRate > 0 ? e.Info.SampleRate : e.SampleRate;
        var ch = e.Info?.Channels > 0 ? e.Info.Channels : e.Channels;
        var codec = e.Codec;
        if (rate <= 0) return codec;
        return $"{codec} {rate / 1000.0:0.#} kHz {ch} ch";
    }

    private void ContextMenu(SoundEntry e)
    {
        if (ImGui.MenuItem($"{LOC.Get("SOUND_Action_Play")}##play", "", false, e.CanPlay))
            View.SelectEntry(e, true);

        if (ImGui.MenuItem($"{LOC.Get("SOUND_Action_Copy_Name")}##copyName"))
            ImGui.SetClipboardText(e.DisplayName);

        if (e.SoundId != null && ImGui.MenuItem($"{LOC.Get("SOUND_Action_Copy_Sound_Id")}##copySoundId"))
            ImGui.SetClipboardText(e.SoundId);

        if (e.MediaId != 0 && ImGui.MenuItem($"{LOC.Get("SOUND_Action_Copy_Id")}##copyId"))
            ImGui.SetClipboardText(e.MediaId.ToString());

        if (e.StreamPath != null && ImGui.MenuItem($"{LOC.Get("SOUND_Action_Copy_Path")}##copyPath"))
            ImGui.SetClipboardText(e.StreamPath);

        // Replace (write plan W2)
        if (View.CanEdit)
        {
            ImGui.Separator();
            var canReplace = !e.IsNotAudio && !View.Data.Edits.IsSaving;
            if (SoundEditorView.ReplaceSoundEnabled)
            {
                if (ImGui.MenuItem($"{LOC.Get("SOUND_Replace")}##replace", "", false, canReplace))
                    View.ReplaceEntry(e);
                GUI.Tooltip(LOC.Get("SOUND_Replace_TT"));
            }

            if (View.Data.Edits.Get(e) != null && ImGui.MenuItem($"{LOC.Get("SOUND_Replace_Discard")}##discardReplace"))
                View.DiscardReplacement(e);

            if (View.HasProjectVersion(e))
            {
                if (ImGui.MenuItem($"{LOC.Get("SOUND_Revert_Vanilla")}##revertVanilla", "", false, canReplace))
                    View.RevertToVanilla(e);
                GUI.Tooltip(LOC.Get("SOUND_Revert_Vanilla_TT"));
            }
        }

        ImGui.Separator();
        var canStart = View.CanStartExport;

        if (ImGui.MenuItem($"{LOC.Get("SOUND_Export_Wav")}##exportWav", "", false, canStart && SoundExportJob.CanExport(e, SoundExportFormat.Wav)))
            View.ExportEntry(e, SoundExportFormat.Wav);
        GUI.Tooltip(LOC.Get("SOUND_Export_Wav_TT"));

        if (e.Container.Kind == SoundContainerKind.WwiseBank)
        {
            if (ImGui.MenuItem($"{LOC.Get("SOUND_Export_Wem")}##exportWem", "", false, canStart && SoundExportJob.CanExport(e, SoundExportFormat.Wem)))
                View.ExportEntry(e, SoundExportFormat.Wem);
            GUI.Tooltip(LOC.Get("SOUND_Export_Wem_TT"));
        }

        ExportVisibleMenuItem(e.Container, "exportVisible");
    }

    /// <summary>The list as filtered: a whole bank when there is no filter</summary>
    private void ExportVisibleMenuItem(SoundContainer c, string id)
    {
        var label = !string.IsNullOrWhiteSpace(Filter)
            ? LOC.Get("SOUND_Export_Visible_Wav", Visible.Count)
            : LOC.Get("SOUND_Export_Bank_Wav", Visible.Count);

        if (ImGui.MenuItem($"{label}##{id}", "", false, CanExportVisible))
            ExportVisible(c);
        GUI.Tooltip(LOC.Get("SOUND_Export_Visible_Wav_TT"));
    }

    private bool CanExportVisible => View.CanStartExport && Visible.Count > 0;

    private void ExportVisible(SoundContainer c)
    {
        var filtered = !string.IsNullOrWhiteSpace(Filter);
        var name = string.IsNullOrEmpty(c.Language) ? c.Name : $"{c.Name}_{c.Language}";
        var list = Visible.ToList();
        View.Export(filtered ? $"{name}_filtered" : name, SoundExportFormat.Wav, () => list);
    }

    /// <summary>The selected sound, when it is in this bank</summary>
    private SoundEntry Selected(SoundContainer c)
        => View.SelectedEntry is { } e && e.Container == c ? e : null;

    private bool CanExport(SoundEntry e, SoundExportFormat format)
        => e != null && View.CanStartExport && SoundExportJob.CanExport(e, format);

    private void CogMenu(SoundContainer c)
    {
        if (!EditorQuickBar.CogMenu("soundEntryCogMenu"))
            return;

        var e = Selected(c);

        if (EditorQuickBar.MenuItem("SOUND_Cog_Play_Sound", "soundEntryCogPlay",
            LOC.Get("SOUND_Cog_Play_Sound_TT"), e?.CanPlay == true))
        {
            View.SelectEntry(e, true);
        }

        if (EditorQuickBar.MenuItem("SOUND_Cog_Export_Sound_Wav", "soundEntryCogExportWav",
            LOC.Get("SOUND_Export_Wav_TT"), CanExport(e, SoundExportFormat.Wav)))
        {
            View.ExportEntry(e, SoundExportFormat.Wav);
        }

        if (c.Kind == SoundContainerKind.WwiseBank &&
            EditorQuickBar.MenuItem("SOUND_Cog_Export_Sound_Wem", "soundEntryCogExportWem",
            LOC.Get("SOUND_Export_Wem_TT"), CanExport(e, SoundExportFormat.Wem)))
        {
            View.ExportEntry(e, SoundExportFormat.Wem);
        }

        ExportVisibleMenuItem(c, "soundEntryCogExportVisible");

        ImGui.Separator();

        EditorQuickBar.Checkbox("SOUND_View_Toggle_Play_On_Select", "soundEntryCogPlayOnSelect",
            ref CFG.Current.SoundEditor.SoundEditor_Play_On_Select, "SOUND_View_Toggle_Play_On_Select_TT");

        EditorQuickBar.AliasToggles("soundEntryList",
            ref CFG.Current.SoundEditor.SoundEditor_Entry_List_Display_Aliases,
            ref CFG.Current.SoundEditor.SoundEditor_Entry_List_Truncate_Aliases);

        ImGui.EndPopup();
    }

    private void QuickActionBar(SoundContainer c)
    {
        var e = Selected(c);

        ImGui.SameLine();
        if (EditorQuickBar.Button(Icons.Play, "soundEntryPlayQuick",
            LOC.Get("SOUND_Cog_Play_Sound_TT"), e?.CanPlay == true))
        {
            View.SelectEntry(e, true);
        }

        ImGui.SameLine();
        if (EditorQuickBar.Button(Icons.Upload, "soundEntryExportWavQuick",
            LOC.Get("SOUND_Export_Wav_TT"), CanExport(e, SoundExportFormat.Wav)))
        {
            View.ExportEntry(e, SoundExportFormat.Wav);
        }

        ImGui.SameLine();
        if (EditorQuickBar.Button(Icons.AngleDoubleUp, "soundEntryExportVisibleQuick",
            LOC.Get("SOUND_Export_Visible_Wav_TT"), CanExportVisible))
        {
            ExportVisible(c);
        }
    }

    private void HandleKeys()
    {
        if (!ImGui.IsWindowFocused(ImGuiFocusedFlags.RootAndChildWindows) || ImGui.IsAnyItemActive())
            return;

        var sel = View.SelectedEntry;

        if (sel != null && (ImGui.IsKeyPressed(ImGuiKey.Enter) || ImGui.IsKeyPressed(ImGuiKey.KeypadEnter)))
            View.SelectEntry(sel, true);

        if (ImGui.IsKeyPressed(ImGuiKey.Space))
            View.Player.TogglePause();

        // Up / Down step through the visible rows
        int dir = ImGui.IsKeyPressed(ImGuiKey.DownArrow) ? 1 : ImGui.IsKeyPressed(ImGuiKey.UpArrow) ? -1 : 0;
        if (dir != 0 && Visible.Count > 0)
        {
            int i = sel == null ? -1 : Visible.IndexOf(sel);
            i = Math.Clamp(i + dir, 0, Visible.Count - 1);
            View.SelectEntry(Visible[i]);
            ScrollToSelection = true;
        }
    }

    private void BuildVisible(List<SoundEntry> entries)
    {
        // alias edits change what a filter matches
        var namesVersion = View.Data?.Names?.Version ?? 0;
        // A vanilla-state search is rebuilt every frame: statuses arrive from background compares
        if (VisibleSource == entries && VisibleFilter == Filter && VisibleExact == ExactFilter && VisibleNamesVersion == namesVersion
            && !EditorFilters.HasStatusTerm(Filter))
            return;

        VisibleSource = entries;
        VisibleFilter = Filter;
        VisibleExact = ExactFilter;
        VisibleNamesVersion = namesVersion;

        // name, alias, sound ID and media ID all match
        Visible = string.IsNullOrWhiteSpace(Filter)
            ? entries
            : entries.Where(e => EditorFilters.IsMatch(Filter, e.DisplayName, ExactFilter, () => View.CanEdit ? e.Container.EntryStatus(e) : VanillaStatus.None, e.Alias ?? "") ||
                                 (e.SoundId != null && EditorFilters.IsMatch(Filter, e.SoundId, ExactFilter)) ||
                                 (e.MediaId != 0 && EditorFilters.IsMatch(Filter, e.MediaId.ToString(), ExactFilter))).ToList();
    }
}
