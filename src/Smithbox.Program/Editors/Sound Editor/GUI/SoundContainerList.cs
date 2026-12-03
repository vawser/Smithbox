using Hexa.NET.ImGui;
using StudioCore.Editors.Common;
using System.Numerics;

namespace StudioCore.Editors.SoundEditor;

/// <summary>
/// The sound banks, grouped by name prefix (cs, aeg, s, vc / c, m, rm …). Drawn as one flat, clipped list of group
/// and bank rows, so a thousand banks never become one huge draw list.
/// </summary>
public class SoundContainerList
{
    private readonly SoundEditorView View;

    private string Filter = "";
    private bool ExactFilter = false;

    private readonly HashSet<string> Collapsed = new(StringComparer.OrdinalIgnoreCase);

    // rebuilt when the filter, the collapsed groups or the container list change
    private readonly List<(string Group, SoundContainer Container, int Count)> Rows = new();
    private string RowsFilter;
    private bool RowsExact;
    private int RowsCollapseVersion = -1, CollapseVersion;
    private List<SoundContainer> RowsSource;

    public bool ScrollToSelection;

    public SoundContainerList(SoundEditorView view)
    {
        View = view;
    }

    public void Draw()
    {
        var data = View.Data;
        GUI.TitleHeader(LOC.Get("SOUND_Banks_Header"), LOC.Get(data?.Middleware == SoundMiddleware.Wwise ? "SOUND_Banks_Header_Wwise_TT" : "SOUND_Banks_Header_Fmod_TT"));

        EditorQuickBar.BeginHeader("soundBankListHeader");

        CogMenu();

        ImGui.SameLine();
        EditorFilters.DisplaySearchbar("soundEditor_BankList", ref Filter, ref ExactFilter);

        ImGui.SameLine();
        EditorQuickBar.ClearSearch("soundBankSearchClear", ref Filter);

        QuickActionBar();

        EditorQuickBar.EndHeader();

        ImGui.BeginChild("soundBankList", Vector2.Zero, ImGuiChildFlags.Borders);

        if (data == null || data.Containers.Count == 0)
        {
            ImGui.TextDisabled(LOC.Get("SOUND_Banks_None"));
            ImGui.EndChild();
            return;
        }

        BuildRows(data.Containers);

        HandleKeys();

        // Scrolls before the rows are drawn, so the clipper draws the rows now in view
        if (ScrollToSelection)
        {
            int row = Rows.FindIndex(r => r.Container == View.SelectedContainer);
            if (row >= 0)
                GUI.ScrollClippedRowIntoView(ImGui.GetCursorPosY(), row);
            ScrollToSelection = false;
        }

        var clipper = new ImGuiListClipper();
        clipper.Begin(Rows.Count);
        while (clipper.Step())
        {
            for (int i = clipper.DisplayStart; i < clipper.DisplayEnd; i++)
            {
                var (group, container, count) = Rows[i];
                if (container == null)
                    DrawGroupRow(group, count);
                else
                    DrawContainerRow(container);
            }
        }
        clipper.End();

        ImGui.EndChild();
    }

    /// <summary>The selected bank, when it can be exported (not one that failed to load)</summary>
    private bool CanExportSelected(out SoundContainer c)
    {
        c = View.SelectedContainer;
        return c != null && c.State != SoundLoadState.Failed && View.CanStartExport;
    }

    private void CogMenu()
    {
        if (!EditorQuickBar.CogMenu("soundBankCogMenu"))
            return;

        var c = View.SelectedContainer;
        var canExport = CanExportSelected(out _);

        if (EditorQuickBar.MenuItem("SOUND_Cog_Export_Bank_Wav", "soundBankCogExportWav",
            LOC.Get("SOUND_Export_Bank_All_Wav_TT"), canExport))
        {
            View.ExportContainer(c, SoundExportFormat.Wav);
        }

        if (View.Data?.Middleware == SoundMiddleware.Wwise &&
            EditorQuickBar.MenuItem("SOUND_Cog_Export_Bank_Wem", "soundBankCogExportWem",
            LOC.Get("SOUND_Cog_Export_Bank_Wem_TT"), canExport && c.Kind == SoundContainerKind.WwiseBank))
        {
            View.ExportContainer(c, SoundExportFormat.Wem);
        }

        if (EditorQuickBar.MenuItem("SOUND_Cog_Copy_Bank_Path", "soundBankCogCopyPath",
            LOC.Get("SOUND_Cog_Copy_Bank_Path_TT"), c != null))
        {
            ImGui.SetClipboardText(c.Path);
        }

        if (EditorQuickBar.MenuItem("SOUND_Cog_Expand_All", "soundBankCogExpandAll",
            LOC.Get("SOUND_Cog_Expand_All_TT"), Collapsed.Count > 0))
        {
            ExpandAll();
        }

        if (EditorQuickBar.MenuItem("SOUND_Cog_Collapse_All", "soundBankCogCollapseAll",
            LOC.Get("SOUND_Cog_Collapse_All_TT"), View.Data?.Containers.Count > 0))
        {
            CollapseAll();
        }

        ImGui.Separator();

        EditorQuickBar.AliasToggles("soundBankList",
            ref CFG.Current.SoundEditor.SoundEditor_Bank_List_Display_Aliases,
            ref CFG.Current.SoundEditor.SoundEditor_Bank_List_Truncate_Aliases);

        ImGui.EndPopup();
    }

    private void QuickActionBar()
    {
        var canExport = CanExportSelected(out var c);

        ImGui.SameLine();
        if (EditorQuickBar.Button(Icons.Upload, "soundBankExportWavQuick",
            LOC.Get("SOUND_Export_Bank_All_Wav_TT"), canExport))
        {
            View.ExportContainer(c, SoundExportFormat.Wav);
        }

        if (View.Data?.Middleware == SoundMiddleware.Wwise)
        {
            ImGui.SameLine();
            if (EditorQuickBar.Button(Icons.FileAudioO, "soundBankExportWemQuick",
                LOC.Get("SOUND_Cog_Export_Bank_Wem_TT"), canExport && c.Kind == SoundContainerKind.WwiseBank))
            {
                View.ExportContainer(c, SoundExportFormat.Wem);
            }
        }

        ImGui.SameLine();
        if (EditorQuickBar.Button(Icons.Expand, "soundBankExpandAllQuick",
            LOC.Get("SOUND_Cog_Expand_All_TT"), Collapsed.Count > 0))
        {
            ExpandAll();
        }

        ImGui.SameLine();
        if (EditorQuickBar.Button(Icons.Compress, "soundBankCollapseAllQuick",
            LOC.Get("SOUND_Cog_Collapse_All_TT"), View.Data?.Containers.Count > 0))
        {
            CollapseAll();
        }
    }

    private void ExpandAll()
    {
        Collapsed.Clear();
        CollapseVersion++;
    }

    private void CollapseAll()
    {
        foreach (var container in View.Data.Containers)
            Collapsed.Add(container.Group);
        CollapseVersion++;
    }

    /// <summary>Up / Down step through the banks shown (group rows are skipped) while the list has focus</summary>
    private void HandleKeys()
    {
        if (!ImGui.IsWindowFocused() || ImGui.IsAnyItemActive())
            return;

        var dir = GUI.ListStepKey();
        if (dir == 0)
            return;

        int at = View.SelectedContainer == null ? -1 : Rows.FindIndex(r => r.Container == View.SelectedContainer);

        // From nothing selected, either key picks the first bank
        if (at < 0)
        {
            at = -1;
            dir = 1;
        }

        for (int i = at + dir; i >= 0 && i < Rows.Count; i += dir)
        {
            if (Rows[i].Container == null)
                continue;

            View.SelectContainer(Rows[i].Container);
            ScrollToSelection = true;
            return;
        }
    }

    private void DrawGroupRow(string group, int count)
    {
        // a plain selectable, so every row has the same height (the clipper needs that)
        var sign = Collapsed.Contains(group) && string.IsNullOrWhiteSpace(Filter) ? "+" : "-";
        if (ImGui.Selectable($"{sign} {group} ({count})##soundGroup_{group}", false))
            ToggleGroup(group);
    }

    private void ToggleGroup(string group)
    {
        if (!Collapsed.Remove(group))
            Collapsed.Add(group);
        CollapseVersion++;
    }

    private void DrawContainerRow(SoundContainer c)
    {
        var selected = View.SelectedContainer == c;
        var label = string.IsNullOrEmpty(c.Language) ? c.Name : $"{c.Name} [{c.Language}]";

        ImGui.Indent();
        var status = View.CanEdit ? c.VanillaStatus : VanillaStatus.None;
        var coloured = VanillaMarkers.PushColour(status);
        var clicked = ImGui.Selectable($"{label}##soundBank_{c.Path}", selected);
        VanillaMarkers.PopColour(coloured);

        if (clicked)
            View.SelectContainer(c);
        // The bank's path; for a coloured bank, its status and where the project's copy is
        GUI.Tooltip(coloured && VanillaMarkers.TooltipText(status) is { } statusText
            ? $"{c.Path}\n{statusText}\n{LOC.Get("SOUND_Banks_Project_TT", View.Data.ProjectPath(c.Path))}"
            : c.Path);

        if (ImGui.BeginPopupContextItem($"soundBankContext_{c.Path}"))
        {
            if (ImGui.MenuItem($"{LOC.Get("SOUND_Action_Copy_Path_Bank")}##copyBankPath"))
                ImGui.SetClipboardText(c.Path);

            ImGui.Separator();
            if (ImGui.MenuItem($"{LOC.Get("SOUND_Export_Bank_All_Wav")}##exportBankWav", "", false, View.CanStartExport && c.State != SoundLoadState.Failed))
                View.ExportContainer(c, SoundExportFormat.Wav);
            GUI.Tooltip(LOC.Get("SOUND_Export_Bank_All_Wav_TT"));

            if (c.Kind == SoundContainerKind.WwiseBank &&
                ImGui.MenuItem($"{LOC.Get("SOUND_Export_Bank_All_Wem")}##exportBankWem", "", false, View.CanStartExport && c.State != SoundLoadState.Failed))
                View.ExportContainer(c, SoundExportFormat.Wem);

            ImGui.EndPopup();
        }

        // File alias: the character / asset / map the bank is for
        // A truncated alias leaves room for the markers after it
        var failed = c.State == SoundLoadState.Failed;
        var affected = View.CanEdit && View.Data.Edits.Affects(c);

        GUI.DisplaySectionAlias(c.FileAlias,
            CFG.Current.SoundEditor.SoundEditor_Bank_List_Display_Aliases,
            CFG.Current.SoundEditor.SoundEditor_Bank_List_Truncate_Aliases,
            reserve: GUI.TrailingTextWidth(failed ? LOC.Get("SOUND_Banks_Failed") : null)
                + GUI.TrailingTextWidth(affected ? "*" : null));

        if (failed)
        {
            ImGui.SameLine();
            ImGui.TextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("SOUND_Banks_Failed"));
        }

        // * = a save will rewrite it (whether the project's copy differs from the game's is the label's colour)
        if (affected)
        {
            ImGui.SameLine();
            ImGui.TextColored(UI.Current.ImGui_Benefit_Text_Color, "*");
            GUI.Tooltip(LOC.Get("SOUND_Banks_Modified_TT"));
        }
        ImGui.Unindent();
    }

    private void BuildRows(List<SoundContainer> containers)
    {
        // A vanilla-state search is rebuilt every frame: statuses arrive from background compares
        if (RowsSource == containers && RowsFilter == Filter && RowsExact == ExactFilter && RowsCollapseVersion == CollapseVersion && !EditorFilters.HasStatusTerm(Filter))
            return;

        RowsSource = containers;
        RowsFilter = Filter;
        RowsExact = ExactFilter;
        RowsCollapseVersion = CollapseVersion;
        Rows.Clear();

        bool filtering = !string.IsNullOrWhiteSpace(Filter);
        foreach (var group in containers.GroupBy(c => c.Group))
        {
            var matches = filtering
                ? group.Where(c => EditorFilters.IsMatch(Filter, c.Name, ExactFilter, () => View.CanEdit ? c.VanillaStatus : VanillaStatus.None, c.FileAlias ?? "") || EditorFilters.IsMatch(Filter, c.Path, ExactFilter)).ToList()
                : group.ToList();
            if (matches.Count == 0)
                continue;

            Rows.Add((group.Key, null, matches.Count));

            // a filter shows its matches even in collapsed groups
            if (Collapsed.Contains(group.Key) && !filtering)
                continue;

            foreach (var c in matches)
                Rows.Add((group.Key, c, 0));
        }
    }
}
