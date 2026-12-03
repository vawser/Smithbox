using Hexa.NET.ImGui;
using StudioCore.Editors.AnimationEditor;
using StudioCore.Editors.Common;
using StudioCore.Editors.ModelEditor;
using StudioCore.Keybinds;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace StudioCore.Editors.TimeActEditor;

public class TimeActSourceWindow
{
    public TimeActEditorView View;
    public ProjectEntry Project;

    private string SourceListFilter = "";
    private bool ExactSourceListFilter = false;

    private bool _arrowKeyPressed = false;

    // Rebuilt only when the filter or the sources change, as the aliases are matched as well
    private Dictionary<TimeActSourceListType, List<TimeActContainerWrapper>> CachedSources = new();
    private Dictionary<TimeActSourceListType, int> CachedSourceCounts = new();
    private string CachedFilter = "";
    private bool CachedExactFilter = false;

    // The source to bring into view the next time the list is drawn, such as one jumped to from a search
    private TimeActContainerWrapper ScrollTarget;
    private TimeActSourceListType ScrollTargetList;

    public TimeActSourceWindow(TimeActEditorView view, ProjectEntry project)
    {
        View = view;
        Project = project;
    }

    public void Display(float width, float height)
    {
        GUI.TitleHeader(
            LOC.Get("TAE_SourceWindow_List_Header"),
            LOC.Get("TAE_SourceWindow_List_Header_TT"));

        DisplayHeader();

        var bank = Project.Handler.TimeActData.PrimaryBank;

        if (bank.IsScanning)
        {
            ImGui.TextDisabled(LOC.Get("TAE_SourceWindow_Scanning", bank.ScanProgress, bank.ScanTotal));
        }

        ImGui.BeginChild($"SourceListSection", new Vector2(0, 0), ImGuiChildFlags.Borders);

        DisplaySourceList();

        ImGui.EndChild();
    }

    /// <summary>
    /// The cog menu, the search and the quick action bar, as the Map Editor's lists have them
    /// </summary>
    private void DisplayHeader()
    {
        const string id = "timeActEditor_SourceList_Filter";

        AnimationQuickBar.BeginHeader(id);

        CogMenu();
        ImGui.SameLine();

        EditorFilters.DisplaySearchbar(id, ref SourceListFilter, ref ExactSourceListFilter);

        ImGui.SameLine();
        AnimationQuickBar.ClearSearch("timeActSourceSearchClear", ref SourceListFilter);

        ImGui.SameLine();
        QuickActionBar();

        AnimationQuickBar.EndHeader();
    }

    private void CogMenu()
    {
        if (!AnimationQuickBar.CogMenu("timeActSourceCogMenu"))
            return;

        var selected = View.Selection.SelectedTimeActContainerWrapper;

        // Scroll to Selected
        if (ImGui.MenuItem($"{LOC.Get("TAE_Header_Scroll_To_Selected")}##timeActSourceScrollMenu", "", false, selected != null))
        {
            ScrollToSelected();
        }
        GUI.Tooltip(LOC.Get("TAE_SourceWindow_Scroll_To_Selected_TT"));

        ImGui.Separator();

        // Aliases: shown, cut short at the window's edge, else wrapped (the setting the Model Editor's source list
        // uses too)
        EditorQuickBar.AliasToggles("timeActSourceList",
            ref CFG.Current.TimeActEditor.TimeActEditor_Source_List_Display_Aliases,
            ref CFG.Current.TimeActEditor.TimeActEditor_Source_List_Truncate_Aliases);

        ImGui.BeginDisabled(!CFG.Current.TimeActEditor.TimeActEditor_Source_List_Display_Aliases
            || CFG.Current.TimeActEditor.TimeActEditor_Source_List_Truncate_Aliases);
        AnimationQuickBar.Checkbox("TAE_SourceWindow_Wrap_Aliases", "timeActSourceWrapAliases",
            ref CFG.Current.Interface.Interface_Alias_Wordwrap_Model_Editor, "TAE_SourceWindow_Wrap_Aliases_TT");
        ImGui.EndDisabled();

        ImGui.EndPopup();
    }

    private void QuickActionBar()
    {
        if (AnimationQuickBar.Button(Icons.Crosshairs, "timeActSourceScroll", LOC.Get("TAE_SourceWindow_Scroll_To_Selected_TT"),
                View.Selection.SelectedTimeActContainerWrapper != null))
        {
            ScrollToSelected();
        }
    }

    private void ScrollToSelected()
    {
        if (View.Selection.SelectedTimeActContainerWrapper is { } source)
        {
            ScrollTo(source, source.ListType);
        }
    }

    public void DisplaySourceList()
    {
        var bank = Project.Handler.TimeActData.PrimaryBank;

        ImGui.BeginTabBar("sourceTabs");

        // Characters
        if (ImGui.BeginTabItem($"{LOC.Get("TAE_SourceWindow_Tab_Characters")}##characterTab", GetTabFlags(TimeActSourceListType.Character)))
        {
            ImGui.BeginChild($"characterSourceList", new Vector2(0, 0), ImGuiChildFlags.Borders);

            DisplaySources(TimeActSourceListType.Character, bank.GetCharacters());

            ImGui.EndChild();
            ImGui.EndTabItem();
        }

        // Objects / Assets
        var name = LOC.Get("TAE_SourceWindow_Tab_Objects");
        if (Project.Descriptor.ProjectType is ProjectType.ER
            or ProjectType.AC6
            or ProjectType.NR
            or ProjectType.DB_NT
            or ProjectType.DB)
        {
            name = LOC.Get("TAE_SourceWindow_Tab_Assets");
        }

        if (ImGui.BeginTabItem($"{name}##objectTab", GetTabFlags(TimeActSourceListType.Asset)))
        {
            ImGui.BeginChild($"assetSourceList", new Vector2(0, 0), ImGuiChildFlags.Borders);

            DisplaySources(TimeActSourceListType.Asset, bank.GetAssets());

            ImGui.EndChild();
            ImGui.EndTabItem();
        }

        // Behavior: the action time acts of the behbnds, where they hold BHV state machines (AC6)
        if (EditorConditions.UsesBhvBehaviors(Project.Descriptor.ProjectType))
        {
            if (ImGui.BeginTabItem($"{LOC.Get("TAE_SourceWindow_Tab_Behavior")}##behaviorTab", GetTabFlags(TimeActSourceListType.Behavior)))
            {
                ImGui.BeginChild($"behaviorSourceList", new Vector2(0, 0), ImGuiChildFlags.Borders);

                DisplaySources(TimeActSourceListType.Behavior, bank.GetBehaviors());

                ImGui.EndChild();
                ImGui.EndTabItem();
            }
            GUI.Tooltip(LOC.Get("TAE_SourceWindow_Tab_Behavior_TT"));
        }

        ImGui.EndTabBar();
    }

    private List<TimeActContainerWrapper> GetFilteredSources(TimeActSourceListType listType, List<TimeActContainerWrapper> sources)
    {
        if (CachedFilter != SourceListFilter || CachedExactFilter != ExactSourceListFilter)
        {
            CachedFilter = SourceListFilter;
            CachedExactFilter = ExactSourceListFilter;

            CachedSources.Clear();
        }

        if (CachedSources.TryGetValue(listType, out var filtered) &&
            CachedSourceCounts[listType] == sources.Count)
        {
            return filtered;
        }

        filtered = sources
            .Where(e => EditorFilters.IsMatch(SourceListFilter, e.Name, ExactSourceListFilter,
                GetAlias(e, listType), true, true))
            .OrderBy(e => e.Name)
            .ToList();

        CachedSources[listType] = filtered;
        CachedSourceCounts[listType] = sources.Count;

        return filtered;
    }

    private void DisplaySources(TimeActSourceListType listType, List<TimeActContainerWrapper> sources)
    {
        var filteredSources = GetFilteredSources(listType, sources);

        if (InputManager.HasArrowSelection())
        {
            _arrowKeyPressed = true;
        }

        var clipper = new ImGuiListClipper();
        clipper.Begin(filteredSources.Count);

        var scrollIndex = ScrollTarget != null && ScrollTargetList == listType ? filteredSources.IndexOf(ScrollTarget) : -1;

        if (scrollIndex >= 0)
        {
            clipper.IncludeItemByIndex(scrollIndex);
        }
        else if (ScrollTargetList == listType)
        {
            // A hidden source can't be brought into view
            ScrollTarget = null;
        }

        while (clipper.Step())
        {
            for (int i = clipper.DisplayStart; i < clipper.DisplayEnd; i++)
            {
                var source = filteredSources[i];

                var selected = View.Selection.SelectedTimeActContainerWrapper == source;

                var alias = GetAlias(source, listType);

                var labelName = source.HasUnsavedTimeActs ? $"{source.Name}*" : source.Name;

                // Open in another view, which selecting it brings forward
                var otherView = selected ? null : View.Editor.ViewHandler.FindViewWithSource(source, View);

                if (otherView != null)
                {
                    labelName = $"{labelName} [{otherView.ViewIndex}]";
                }

                if (ImGui.Selectable($"{labelName}##timeActSourceEntry{listType}{i}", selected))
                {
                    SelectSource(source);
                }

                if (otherView != null)
                {
                    GUI.Tooltip(LOC.Get("TAE_SourceWindow_Open_In_Other_View_TT", otherView.ViewIndex));
                }

                if (source == ScrollTarget)
                {
                    ImGui.SetScrollHereY();
                    ScrollTarget = null;
                }

                if (_arrowKeyPressed && ImGui.IsItemFocused() && !selected)
                {
                    SelectSource(source);

                    _arrowKeyPressed = false;
                }

                GUI.DisplaySectionAlias(alias,
                    CFG.Current.TimeActEditor.TimeActEditor_Source_List_Display_Aliases,
                    CFG.Current.TimeActEditor.TimeActEditor_Source_List_Truncate_Aliases,
                    CFG.Current.Interface.Interface_Alias_Wordwrap_Model_Editor);
            }
        }

        clipper.End();
    }

    /// <summary>
    /// Lists the time acts of the source, and displays its model in the viewport.
    /// </summary>
    /// <summary>
    /// Brings a source into view in the list once it is next drawn, switching to the tab it is listed in
    /// </summary>
    public void ScrollTo(TimeActContainerWrapper source, TimeActSourceListType listType)
    {
        ScrollTarget = source;
        ScrollTargetList = listType;
    }

    /// <summary>
    /// The alias of a source: a behbnd is a character's, so it takes the character's alias
    /// </summary>
    private string GetAlias(TimeActContainerWrapper source, TimeActSourceListType listType)
    {
        var modelListType = listType is TimeActSourceListType.Asset ? ModelListType.Asset : ModelListType.Character;

        return ModelEditorUtils.GetAliasForSourceListEntry(Project, source.Name, modelListType);
    }

    private ImGuiTabItemFlags GetTabFlags(TimeActSourceListType listType)
    {
        return ScrollTarget != null && ScrollTargetList == listType ? ImGuiTabItemFlags.SetSelected : ImGuiTabItemFlags.None;
    }

    /// <summary>
    /// Opens the source in this view, and returns the view it is now open in. A source open in another view is
    /// left there and that view is brought forward instead, as the views share its time acts and model:
    /// opening it twice would have each view unload what the other is showing.
    /// </summary>
    public TimeActEditorView SelectSource(TimeActContainerWrapper source)
    {
        var selection = View.Selection;

        if (selection.SelectedTimeActContainerWrapper == source)
            return View;

        var viewHandler = View.Editor.ViewHandler;

        if (viewHandler.FindViewWithSource(source, View) is { } other)
        {
            viewHandler.FocusView(other);

            Smithbox.Log(this, LOC.Get("TAE_SourceWindow_Open_In_Other_View", source.Name, other.ViewIndex));

            return other;
        }

        ReleaseSource();

        selection.SelectedTimeActContainerWrapper = source;

        try
        {
            source.PopulateTimeActList();
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, LOC.Get("TAE_Data_Failed_To_Read_Source", source.SourcePath), e);
        }

        source.PopulateModelList();

        var model = source.GetPrimaryModel();

        if (model != null)
        {
            selection.SelectedTimeActModelWrapper = model;

            model.Load(View);
        }

        return View;
    }

    /// <summary>
    /// Lets go of the source open in this view: its model is unloaded, and its time acts are dropped unless
    /// they have changes or undo history that has to stay with them
    /// </summary>
    public void ReleaseSource()
    {
        var selection = View.Selection;

        View.Playback.Clear();

        // Unsaved changes only exist in the time acts, so those have to stay around, as do edited time acts
        // the undo history can still change
        if (selection.SelectedTimeActContainerWrapper is { HasUnsavedTimeActs: false, HasEditHistory: false } previous)
        {
            previous.TimeActs.Clear();
        }

        selection.SelectedTimeActModelWrapper?.Unload(View);
        selection.SelectedTimeActModelWrapper = null;

        selection.SelectedTimeActContainerWrapper = null;
        selection.SelectedTimeAct = null;
        selection.SelectedAnimation = null;
        selection.SelectedEvent = null;
    }
}
