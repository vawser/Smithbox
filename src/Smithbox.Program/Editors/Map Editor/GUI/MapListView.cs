using Hexa.NET.ImGui;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Keybinds;
using StudioCore.Utilities;
using System.Collections.Generic;
using System.Numerics;
using System.Text.RegularExpressions;

namespace StudioCore.Editors.MapEditor;

public class MapListView : IActionEventHandler
{
    public MapEditorView View;
    public ProjectEntry Project;

    public string SearchBarText = "";

    public MapListView(MapEditorView view, ProjectEntry project)
    {
        View = view;
        Project = project;
    }

    public void Display(float width, float height)
    {
        GUI.TitleHeader("Map List", "");

        DisplaySearchbar();

        DisplayLoadStatus();

        UpdateListSelection();

        ImGui.BeginChild("MapListSection", new Vector2(0, 0), ImGuiChildFlags.Borders);

        DisplayMapList(MapListType.Loaded);
        DisplayMapList(MapListType.Pinned);
        DisplayMapList(MapListType.Unloaded);

        ImGui.EndChild();
    }

    private HashSet<string> _cachedSearchMatches = new HashSet<string>();
    private Dictionary<string, string> _cachedMapNameAliases = new Dictionary<string, string>();
    private bool _updateMapList = true;

    private string FileListFilter = "";
    private bool ExactFileListFilter = false;
    private bool _lastExactFileListFilter = false;

    // The World Map pre-filter, as a set for the per-map lookup
    private HashSet<string> FilteredMapList = new();

    // The filtered entries of each list, rebuilt only when one of their inputs changes rather than every frame
    private readonly Dictionary<MapListType, List<MapWrapper>> _filteredEntries = new();
    private readonly Dictionary<MapListType, int> _filteredEntriesKey = new();
    private int _listVersion;

    public void ClearMapList()
    {
        FilteredMapList.Clear();
        _listVersion++;
    }

    public void UpdateMapList(List<string> mapList)
    {
        FilteredMapList = new HashSet<string>(mapList ?? new List<string>());
        _listVersion++;
    }

    /// <summary>
    /// Handles the display of the searchbar
    /// </summary>
    public void DisplaySearchbar()
    {
        ImGui.BeginChild($"framedListFilter_mapEditor_ListView", EditorFilters.GetHeaderSize(), ImGuiChildFlags.Borders);

        CogMenu();
        ImGui.SameLine();

        EditorFilters.DisplaySearchbar("mapEditor_ListView", ref FileListFilter, ref ExactFileListFilter, "MAP_List_Filter_Exact_Match_TT");

        // Filters as you type, like the other lists. The match pass only runs on a change, so a keystroke costs
        // one pass over the map IDs.
        if (ImGui.IsItemEdited())
        {
            _updateMapList = true;
        }

        // The exact-match checkbox is drawn before the text input, so its change is caught by value
        if (ExactFileListFilter != _lastExactFileListFilter)
        {
            _lastExactFileListFilter = ExactFileListFilter;
            _updateMapList = true;
        }
        GUI.Tooltip("Filter the map list entries.");

        // Clear the search. Always drawn (disabled while empty), so the buttons after it don't shift as you type.
        ImGui.SameLine();
        ImGui.BeginDisabled(FileListFilter == "");
        if (ImGui.Button($"{Icons.Times}##mapListSearchClear", DPI.IconButtonSize))
        {
            FileListFilter = "";
            _updateMapList = true;
        }
        ImGui.EndDisabled();
        GUI.Tooltip(LOC.Get("MAP_List_Search_Clear_TT"));

        ImGui.SameLine();

        QuickActionBar();

        // A vanilla-state search is redone every frame: file statuses arrive from background compares
        if (_updateMapList || EditorFilters.HasStatusTerm(FileListFilter))
        {
            _updateMapList = false;
            _listVersion++;

            _cachedSearchMatches.Clear();
            _cachedMapNameAliases.Clear();

            foreach (var entry in Project.Locator.MapFiles.Entries)
            {
                var mapID = entry.Filename;

                var nameAlias = AliasHelper.GetMapNameAlias(View.Project, mapID);

                _cachedMapNameAliases[mapID] = nameAlias;

                var mapPath = entry.Path;
                // Each term also matches in its grouped form (5255 → 52_55), so the underscores can be left out. Per
                // term rather than as a second search, so !5255 hides 52_55 maps too.
                var isMatch = EditorFilters.IsMatch(FileListFilter, mapID, ExactFileListFilter, () => Project.VFS.FileStatus(mapPath), nameAlias, true, true,
                    alternateTerm: GroupMapIdDigits);

                if (isMatch)
                {
                    _cachedSearchMatches.Add(mapID);
                }
            }
        }

        ImGui.EndChild();
    }

    private void CogMenu()
    {
        if (ImGui.Button($"{Icons.Cogs}", DPI.IconButtonSize))
        {
            ImGui.OpenPopup("mapListCogMenu");
        }

        if (ImGui.BeginPopupContextItem($@"mapListCogMenu"))
        {
            // Display Map Information
            if (ImGui.MenuItem($"{LOC.Get("MAP_MapList_GearMenu_MapInformation_Toggle")}##mapInformationToggle"))
            {
                View.WorldMapTool.ToggleWindow();
            }
            GUI.Tooltip(LOC.Get("MAP_MapInfo_Open_TT", InputManager.GetHint(KeybindID.MapEditor_Toggle_World_Map_Menu)));

            // Display Map Data Tables
            if (ImGui.MenuItem($"{LOC.Get("MAP_MapList_GearMenu_MapDataView_Toggle")}##mapDataToggle"))
            {
                View.ToggleMapData();
            }
            GUI.Tooltip(View.ShowMapData
                ? LOC.Get("MAP_MapList_GearMenu_MapDataView_Toggle_TT_OFF")
                : LOC.Get("MAP_MapList_GearMenu_MapDataView_Toggle_TT_ON"));

            ImGui.Separator();

            // Aliases
            EditorQuickBar.AliasToggles("mapList",
                ref CFG.Current.MapEditor.MapEditor_Map_List_Display_Map_Aliases,
                ref CFG.Current.MapEditor.MapEditor_Map_List_Truncate_Aliases);

            ImGui.Separator();

            // Map List Filters
            View.MapListFilterTool.DisplayMenuList();

            // Variant Filters
            if (View.Project.Descriptor.ProjectType is ProjectType.NR)
            {
                DisplayVariationFilters();
            }

            ImGui.EndPopup();
        }
    }

    private void QuickActionBar()
    {
        // Map Information
        if (ImGui.Button($"{Icons.Map}", DPI.IconButtonSize))
        {
            View.WorldMapTool.ToggleWindow();
        }
        GUI.Tooltip(LOC.Get("MAP_MapInfo_Open_TT", InputManager.GetHint(KeybindID.MapEditor_Toggle_World_Map_Menu)));

        ImGui.SameLine();

        // Map Data
        if (ImGui.Button($"{Icons.Table}", DPI.IconButtonSize))
        {
            View.ToggleMapData();
        }
        GUI.Tooltip(View.ShowMapData
            ? LOC.Get("MAP_MapList_GearMenu_MapDataView_Toggle_TT_OFF")
            : LOC.Get("MAP_MapList_GearMenu_MapDataView_Toggle_TT_ON"));

        ImGui.SameLine();
    }

    private static readonly Regex MapIdDigitRun = new(@"(?<![0-9_])(m?)((?:[0-9]{2}){2,})(?![0-9_])", RegexOptions.IgnoreCase);

    /// <summary>
    /// A search term with each bare run of digits split into the map ID's two-digit groups
    /// (5255 → 52_55, m60525500 → m60_52_55_00), so a map can be found without typing the underscores.
    /// Only even runs of 4+ digits are grouped: an odd run has no single grouping. The groups keep their
    /// underscores, so 5255 never matches across a boundary (m60_45_25_50). Null when nothing was grouped.
    /// </summary>
    private static string GroupMapIdDigits(string filter)
    {
        if (string.IsNullOrEmpty(filter))
            return null;

        var grouped = MapIdDigitRun.Replace(filter, m =>
            m.Groups[1].Value + Regex.Replace(m.Groups[2].Value, "(?<=^(?:[0-9]{2})+)(?!$)", "_"));

        return grouped == filter ? null : grouped;
    }

    // NR Shifting Earth variations: the tens digit of an m60 map ID's last segment (the ones digit is the tile
    // size), as (digit, localization key)
    private static readonly (int Digit, string Key)[] MapVariations =
    {
        (0, "MAP_List_Variation_Base"),
        (1, "MAP_List_Variation_Mountaintop"),
        (2, "MAP_List_Variation_Crater"),
        (3, "MAP_List_Variation_Rotted_Woods"),
        (4, "MAP_List_Variation_Forsaken_Hollows"),
        (5, "MAP_List_Variation_Noklateo"),
    };

    // The variation digits hidden from the map list
    private readonly HashSet<int> _hiddenVariations = new();

    // Whether maps that aren't variation tiles (dungeons, special _99 maps) are hidden too
    private bool _variationMapsOnly;

    /// <summary>
    /// The variation filter: a popup of checkboxes, one per variation. Highlighted while any is hidden.
    /// </summary>
    private void DisplayVariationFilters()
    {
        var filtering = _hiddenVariations.Count > 0 || _variationMapsOnly;

        if (ImGui.BeginMenu($"{LOC.Get("MAP_List_Variation_Filter")}##mapListVariationFilter"))
        {
            if (ImGui.Checkbox($"{LOC.Get("MAP_List_Variation_Only")}##mapVariationOnly", ref _variationMapsOnly))
            {
                _listVersion++;
            }
            GUI.Tooltip(LOC.Get("MAP_List_Variation_Only_TT"));

            ImGui.Separator();

            foreach (var (digit, key) in MapVariations)
            {
                var shown = !_hiddenVariations.Contains(digit);

                if (ImGui.Checkbox($"{LOC.Get(key)}##mapVariation{digit}", ref shown))
                {
                    if (shown)
                        _hiddenVariations.Remove(digit);
                    else
                        _hiddenVariations.Add(digit);

                    _listVersion++;
                }
            }

            ImGui.Separator();

            if (ImGui.Button($"{LOC.Get("MAP_List_Variation_Show_All")}##mapVariationAll"))
            {
                _hiddenVariations.Clear();
                _listVersion++;
            }

            ImGui.SameLine();

            if (ImGui.Button($"{LOC.Get("MAP_List_Variation_Hide_All")}##mapVariationNone"))
            {
                foreach (var (digit, _) in MapVariations)
                    _hiddenVariations.Add(digit);

                _listVersion++;
            }

            ImGui.EndMenu();
        }
        GUI.Tooltip(LOC.Get(filtering ? "MAP_List_Variation_Filter_Active_TT" : "MAP_List_Variation_Filter_TT"));
    }

    /// <summary>
    /// Whether the variation filter hides this map. Maps that aren't variation tiles (dungeons, special maps with a
    /// last segment of 99) show unless Variation Maps Only is on; a variation not listed always shows.
    /// </summary>
    private bool IsHiddenVariation(string mapID)
    {
        if (_hiddenVariations.Count == 0 && !_variationMapsOnly)
            return false;

        if (!TryGetVariation(mapID, out var variation))
            return _variationMapsOnly;

        return _hiddenVariations.Contains(variation);
    }

    /// <summary>
    /// The variation digit of an m60_XX_ZZ_VS tile; false for any other map, and for the special _99 maps
    /// </summary>
    private static bool TryGetVariation(string mapID, out int variation)
    {
        variation = -1;

        if (mapID.Length != 12 || !mapID.StartsWith("m60_"))
            return false;

        if (!int.TryParse(mapID.AsSpan(10, 2), out var lastSegment) || lastSegment == 99)
            return false;

        variation = lastSegment / 10;
        return true;
    }

    /// <summary>
    /// Handles the two types of map ID list
    /// </summary>
    private void DisplayMapList(MapListType loadType)
    {
        var filteredEntries = GetFilteredEntries(loadType);

        var clipper = new ImGuiListClipper();
        clipper.Begin(filteredEntries.Count);

        while (clipper.Step())
        {
            for (int i = clipper.DisplayStart; i < clipper.DisplayEnd; i++)
            {
                var curWrapper = filteredEntries[i];

                if (ImGui.Selectable($"##mapListEntry{curWrapper.Name}", _selectedMaps.Contains(curWrapper.Name), ImGuiSelectableFlags.AllowDoubleClick))
                {
                    if (ImGui.IsMouseDoubleClicked(ImGuiMouseButton.Left))
                    {
                        // The first click of the pair has already set the selection (and left a multi-selection
                        // standing), so the double-click acts on all of it
                        _pendingCollapse = null;
                        _selectedMaps.Add(curWrapper.Name);

                        if (CFG.Current.MapEditor.MapEditor_Map_List_Enable_Load_on_Double_Click)
                        {
                            OnDoubleClick(curWrapper, loadType);
                        }
                    }
                    else
                    {
                        OnClick(curWrapper, loadType);
                    }
                }

                var mapId = curWrapper.Name;
                var displayedName = $"{mapId}";

                if (CFG.Current.MapEditor.MapEditor_Map_List_Display_Map_Aliases)
                {
                    var mapName = _cachedMapNameAliases.TryGetValue(mapId, out var cachedName) ? cachedName : "";
                    displayedName = $"{mapId}: {mapName}";
                }

                // Mark maps with unsaved changes
                if (curWrapper.MapContainer != null && curWrapper.MapContainer.HasUnsavedChanges)
                {
                    displayedName = $"{displayedName}*";
                }

                // Mark maps that are loading, or waiting for their turn to load
                var loadMarker = GetLoadMarker(mapId);
                if (loadMarker != null)
                {
                    displayedName = $"{displayedName} {loadMarker}";
                }

                var saveError = curWrapper.MapContainer?.SaveError;

                // The saved MSB against the game's: unloaded maps take the shared modified / added colour. Loaded maps
                // keep the loaded colour, so their vanilla state isn't shown here
                var vanillaStatus = VanillaMarkers.Enabled(CFG.Current.MapEditor.MapEditor_Vanilla_Highlight)
                    ? Project.VFS.FileStatus(curWrapper.Path)
                    : VanillaStatus.None;

                if (saveError != null)
                {
                    // A failed save (an autosave, which shows no dialog) stays marked until the map saves
                    GUI.DisplaySectionAlias(displayedName, true, CFG.Current.MapEditor.MapEditor_Map_List_Truncate_Aliases,
                        CFG.Current.Interface.Interface_Alias_Wordwrap_Map_Editor, UI.Current.ImGui_Invalid_Text_Color);
                    GUI.Tooltip(LOC.Get("MAP_List_Save_Failed_TT", saveError));
                }
                else if (loadType == MapListType.Loaded)
                {
                    GUI.DisplaySectionAlias(displayedName, true, CFG.Current.MapEditor.MapEditor_Map_List_Truncate_Aliases,
                        CFG.Current.Interface.Interface_Alias_Wordwrap_Map_Editor, UI.Current.ImGui_AliasName_Text);
                }
                else
                {
                    GUI.DisplaySectionAlias(displayedName, true, CFG.Current.MapEditor.MapEditor_Map_List_Truncate_Aliases,
                        CFG.Current.Interface.Interface_Alias_Wordwrap_Map_Editor,
                        VanillaMarkers.Colour(vanillaStatus) ?? UI.Current.ImGui_Default_Text_Color);
                    VanillaMarkers.Tooltip(vanillaStatus);
                }

                // Context Menu
                DisplayContextMenu(curWrapper);
            }
        }

        clipper.End();

        if (loadType == MapListType.Loaded)
            ImGui.Separator();

        if (loadType == MapListType.Pinned && filteredEntries.Count > 0)
            ImGui.Separator();
    }

    private PinnedMapStore Pins => PinnedMapStore.For(Project);

    // The maps selected in the list, by ID. The active map (View.Selection.SelectedMapID) is separate: it is one
    // loaded map, and follows the last loaded map clicked here.
    private readonly HashSet<string> _selectedMaps = new();

    // Where a Shift+click range starts
    private string _selectionAnchor;

    // The active map last seen, so a change made elsewhere (a viewport click, a load) can be followed
    private string _lastActiveMap;

    // A plain click on one map of a multi-selection collapses the selection to it only once the double-click time
    // has passed, so that a double-click acts on the whole selection
    private string _pendingCollapse;
    private double _pendingCollapseTime;

    /// <summary>
    /// Runs once a frame, before the lists are drawn
    /// </summary>
    private void UpdateListSelection()
    {
        if (_pendingCollapse != null &&
            ImGui.GetTime() - _pendingCollapseTime > ImGui.GetIO().MouseDoubleClickTime)
        {
            _selectedMaps.Clear();
            _selectedMaps.Add(_pendingCollapse);
            _pendingCollapse = null;
        }

        // The active map was changed elsewhere: the selection follows it, unless it is already part of it
        // (as when one of several selected maps finishes loading)
        var active = View.Selection.SelectedMapID;

        if (active != _lastActiveMap)
        {
            _lastActiveMap = active;

            if (!string.IsNullOrEmpty(active) && !_selectedMaps.Contains(active))
            {
                _selectedMaps.Clear();
                _selectedMaps.Add(active);
                _selectionAnchor = active;
                _pendingCollapse = null;
            }
        }
    }

    /// <summary>
    /// Click: select only this map. Ctrl+click: add or remove it. Shift+click: select the range from the last
    /// clicked map (added to the selection with Ctrl held).
    /// </summary>
    private void OnClick(MapWrapper wrapper, MapListType loadType)
    {
        var io = ImGui.GetIO();
        var name = wrapper.Name;

        _pendingCollapse = null;

        if (io.KeyShift && _selectionAnchor != null && SelectRange(_selectionAnchor, name, io.KeyCtrl))
        {
            // The anchor stays, so the range can be changed with another Shift+click
        }
        else if (io.KeyCtrl)
        {
            if (!_selectedMaps.Remove(name))
                _selectedMaps.Add(name);

            _selectionAnchor = name;
        }
        else
        {
            if (_selectedMaps.Count > 1 && _selectedMaps.Contains(name))
            {
                _pendingCollapse = name;
                _pendingCollapseTime = ImGui.GetTime();
            }
            else
            {
                _selectedMaps.Clear();
                _selectedMaps.Add(name);
            }

            _selectionAnchor = name;
        }

        // A loaded map clicked becomes the active map, as before (not when Ctrl+click took it out of the selection)
        if (loadType == MapListType.Loaded && _selectedMaps.Contains(name))
        {
            View.Selection.SelectedMapID = name;
            View.Selection.SelectedMapContainer = wrapper.MapContainer;
            _lastActiveMap = name;
        }
    }

    /// <summary>
    /// Selects the maps from one to the other, in the order shown (loaded, pinned, then unloaded maps). False if
    /// either is no longer in the list.
    /// </summary>
    private bool SelectRange(string from, string to, bool add)
    {
        var visible = GetVisibleMaps();

        var start = visible.FindIndex(e => e.Name == from);
        var end = visible.FindIndex(e => e.Name == to);

        if (start < 0 || end < 0)
            return false;

        if (!add)
            _selectedMaps.Clear();

        for (int i = Math.Min(start, end); i <= Math.Max(start, end); i++)
        {
            _selectedMaps.Add(visible[i].Name);
        }

        return true;
    }

    /// <summary>
    /// Every unloaded selected map is loaded, the clicked one made active once loaded (or the first, if the
    /// clicked map is already loaded, in which case it is framed). Unloading a loaded map drops its collision,
    /// navmesh and models, which are slow to load again, so that is left to the context menu.
    /// </summary>
    private void OnDoubleClick(MapWrapper wrapper, MapListType loadType)
    {
        LoadMaps(GetSelectedMaps(wrapper), wrapper.Name);

        if (loadType == MapListType.Loaded && wrapper.MapContainer != null)
        {
            View.ViewportWindow.FrameMap(wrapper.MapContainer);
        }
    }

    /// <summary>
    /// The maps shown, in the order shown
    /// </summary>
    private List<MapWrapper> GetVisibleMaps()
    {
        var visible = new List<MapWrapper>(GetFilteredEntries(MapListType.Loaded));
        visible.AddRange(GetFilteredEntries(MapListType.Pinned));
        visible.AddRange(GetFilteredEntries(MapListType.Unloaded));
        return visible;
    }

    /// <summary>
    /// The selected maps the list shows (a map hidden by the search or a filter is left out, so an action never
    /// reaches a map the user can't see), in the order shown. Always includes the clicked map.
    /// </summary>
    private List<MapWrapper> GetSelectedMaps(MapWrapper clicked)
    {
        var selected = GetVisibleMaps().Where(e => _selectedMaps.Contains(e.Name)).ToList();

        if (!selected.Contains(clicked))
            selected.Insert(0, clicked);

        return selected;
    }

    private static bool IsLoaded(MapWrapper wrapper)
    {
        return wrapper.MapContainer != null && wrapper.MapContainer.LoadState is MapListType.Loaded;
    }

    /// <summary>
    /// Loads the unloaded maps. One is made the active map once loaded: the preferred map if it is among them,
    /// otherwise the first. That one starts first; the rest queue behind it.
    /// </summary>
    private void LoadMaps(List<MapWrapper> maps, string preferred)
    {
        var toLoad = maps.Where(e => !IsLoaded(e)).Select(e => e.Name).ToList();

        if (toLoad.Count == 0)
            return;

        var selectTarget = toLoad.Contains(preferred) ? preferred : toLoad[0];

        View.Universe.LoadMap(selectTarget, true);

        foreach (var mapID in toLoad)
        {
            if (mapID != selectTarget)
                View.Universe.LoadMap(mapID, false);
        }
    }

    /// <summary>
    /// "Loading m10_00_00_00 (2 queued)" while this view is loading maps
    /// </summary>
    private void DisplayLoadStatus()
    {
        var loading = View.Universe.LoadingMaps;
        var queued = View.Universe.QueuedLoadCount;

        if (loading.Count == 0 && queued == 0)
            return;

        // Several maps (Load Related Maps, or loads queued behind each other): one line with the count, and the
        // names on hover, rather than a list of every map
        var (done, total) = View.Universe.LoadProgress;

        if (total > 1)
        {
            var fraction = Math.Clamp(done / (float)total, 0f, 1f);

            ImGui.ProgressBar(fraction, new Vector2(-1, 0), LOC.Get("MAP_List_Loading_Batch", total, done));

            if (ImGui.IsItemHovered())
            {
                var loadingNames = loading.Count > 0 ? string.Join(", ", loading.OrderBy(e => e)) : "-";

                GUI.Tooltip(LOC.Get("MAP_List_Loading_Batch_TT", loadingNames, queued));
            }

            return;
        }

        var names = loading.Count > 0 ? string.Join(", ", loading.OrderBy(e => e)) : "";
        var text = queued > 0
            ? LOC.Get("MAP_List_Loading_Status_Queued", names, queued)
            : LOC.Get("MAP_List_Loading_Status", names);

        ImGui.TextColored(UI.Current.ImGui_AliasName_Text, text);
    }

    /// <summary>
    /// "(Loading…)" or "(Queued)" for a map being loaded by, or waiting in the load queue of, any view
    /// </summary>
    private string GetLoadMarker(string mapID)
    {
        foreach (var view in View.Editor.ViewHandler.Views)
        {
            if (view == null)
                continue;

            if (view.Universe.IsMapLoading(mapID))
                return LOC.Get("MAP_List_Loading_Marker");

            if (view.Universe.IsMapQueued(mapID))
                return LOC.Get("MAP_List_Queued_Marker");
        }

        return null;
    }

    /// <summary>
    /// The entries of the list, rebuilt only when the search, the filters, the toggles, the pins or the set of
    /// loaded maps change. Running every filter pattern over every map was otherwise done twice a frame.
    /// </summary>
    private List<MapWrapper> GetFilteredEntries(MapListType loadType)
    {
        var key = HashCode.Combine(_listVersion, View.MapListFilterTool.FilterVersion, GetLoadedMapsSignature(), Pins.Version);

        if (_filteredEntries.TryGetValue(loadType, out var cached) &&
            _filteredEntriesKey.TryGetValue(loadType, out var cachedKey) && cachedKey == key)
        {
            return cached;
        }

        var entries = BuildFilteredEntries(loadType);

        _filteredEntries[loadType] = entries;
        _filteredEntriesKey[loadType] = key;

        return entries;
    }

    /// <summary>
    /// Changes whenever a map is loaded or unloaded
    /// </summary>
    private int GetLoadedMapsSignature()
    {
        var hash = 0;
        var count = 0;

        foreach (var wrapper in Project.Handler.MapData.PrimaryBank.Maps.Values)
        {
            if (wrapper.MapContainer != null && wrapper.MapContainer.LoadState is MapListType.Loaded)
            {
                // Order-independent, so the dictionary's order doesn't matter
                hash ^= wrapper.Name.GetHashCode();
                count++;
            }
        }

        return HashCode.Combine(hash, count);
    }

    // The unloaded maps before the search and filters, for the "N of M" line
    private int _unloadedTotal;

    private List<MapWrapper> BuildFilteredEntries(MapListType loadType)
    {
        var filteredEntries = new List<MapWrapper>();
        var unloadedTotal = 0;

        // NOTE: this currently displays loaded maps across multiple views, perhaps it should be view-specific
        foreach (var entry in Project.Handler.MapData.PrimaryBank.Maps)
        {
            var wrapper = entry.Value;

            var isLoaded = wrapper.MapContainer != null && wrapper.MapContainer.LoadState is MapListType.Loaded;
            var isUnloaded = wrapper.MapContainer == null || wrapper.MapContainer.LoadState is MapListType.Unloaded;

            if (loadType is MapListType.Loaded)
            {
                // A loaded map is never hidden by the search or a filter, so it can't drop out of sight while open
                if (isLoaded)
                    filteredEntries.Add(wrapper);

                continue;
            }

            if (!isUnloaded)
                continue;

            // A pinned map that isn't loaded is listed under Pinned instead of Unloaded. Like a loaded map, it is
            // never hidden by the search or a filter, so a pin is always within reach.
            var isPinned = Pins.IsPinned(wrapper.Name);

            if (loadType is MapListType.Pinned)
            {
                if (isPinned)
                    filteredEntries.Add(wrapper);

                continue;
            }

            if (isPinned)
                continue;

            unloadedTotal++;

            if (!IsShownUnloaded(wrapper.Name))
                continue;

            filteredEntries.Add(wrapper);
        }

        if (loadType is MapListType.Unloaded)
            _unloadedTotal = unloadedTotal;

        // In ID order, whatever order the files were found in
        filteredEntries.Sort((a, b) => string.CompareOrdinal(a.Name, b.Name));

        return filteredEntries;
    }

    /// <summary>
    /// Whether an unloaded map passes the World Map pre-filter, the search, the Chalice / asset toggles, the
    /// variation filter and the applied Map List Filter
    /// </summary>
    private bool IsShownUnloaded(string mapName)
    {
        if (FilteredMapList.Count > 0 && !FilteredMapList.Contains(mapName))
            return false;

        if (!_cachedSearchMatches.Contains(mapName))
            return false;

        if (!CFG.Current.MapEditor.MapEditor_Map_List_Display_Chalice_Dungeons && mapName.Contains("m29_"))
            return false;

        if (!CFG.Current.MapEditor.MapEditor_Map_List_Display_Asset_Prefabs && mapName.Contains("aep"))
            return false;

        if (Project.Descriptor.ProjectType is ProjectType.NR && IsHiddenVariation(mapName))
            return false;

        var filter = View.MapListFilterTool.CurrentFilter;

        if (filter != null)
        {
            if (filter.Type == FilterType.AND)
                return filter.Entries.All(f => IsFilterMatch(f, mapName));

            if (filter.Type == FilterType.OR)
                return filter.Entries.Any(f => f != "" && IsFilterMatch(f, mapName));
        }

        return true;
    }

    /// <summary>
    /// Whether anything narrows the unloaded list, so the list can say how many maps are shown
    /// </summary>
    private bool IsListNarrowed()
    {
        return !string.IsNullOrWhiteSpace(FileListFilter)
            || FilteredMapList.Count > 0
            || !CFG.Current.MapEditor.MapEditor_Map_List_Display_Chalice_Dungeons
            || !CFG.Current.MapEditor.MapEditor_Map_List_Display_Asset_Prefabs
            || _hiddenVariations.Count > 0
            || _variationMapsOnly
            || View.MapListFilterTool.CurrentFilter != null;
    }

    // The map list filter patterns, compiled once each; null for a pattern that is not a valid regex
    private readonly Dictionary<string, Regex> _filterRegexCache = new();

    /// <summary>
    /// Whether the map ID matches a map list filter pattern. The patterns are user-written and run for every
    /// map every frame, so an invalid one is reported once and treated as matching nothing, rather than
    /// throwing each frame.
    /// </summary>
    private bool IsFilterMatch(string pattern, string mapName)
    {
        if (pattern == null)
            return false;

        if (!_filterRegexCache.TryGetValue(pattern, out var regex))
        {
            try
            {
                // Ignoring case, like the search beside it
                // With a timeout: the pattern is typed by the user and runs every frame, so one that backtracks
                // badly would freeze Smithbox
                regex = new Regex(pattern, RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(50));
            }
            catch (ArgumentException e)
            {
                regex = null;
                Smithbox.LogError<MapListView>($"The map list filter pattern \"{pattern}\" is not a valid regular expression: {e.Message}");
            }

            _filterRegexCache[pattern] = regex;
        }

        try
        {
            return regex != null && regex.IsMatch(mapName);
        }
        catch (RegexMatchTimeoutException)
        {
            // Dropped from the cache as unusable, so it is reported once rather than timing out every frame
            _filterRegexCache[pattern] = null;
            Smithbox.LogError<MapListView>($"The map list filter pattern \"{pattern}\" took too long to match and was ignored.");
            return false;
        }
    }

    /// <summary>
    /// Handles the context menu for a map ID list entry
    /// </summary>
    private void DisplayContextMenu(MapWrapper mapWrapper)
    {
        if (ImGui.BeginPopupContextItem($@"mapListEntryContext_{mapWrapper.Name}"))
        {
            // Right-clicking a map outside the selection selects just it, so the menu never acts on maps the
            // user didn't mean
            if (ImGui.IsWindowAppearing() && !_selectedMaps.Contains(mapWrapper.Name))
            {
                _selectedMaps.Clear();
                _selectedMaps.Add(mapWrapper.Name);
                _selectionAnchor = mapWrapper.Name;
                _pendingCollapse = null;
            }

            var targets = GetSelectedMaps(mapWrapper);
            var unloaded = targets.Where(e => !IsLoaded(e)).ToList();
            var loaded = targets.Where(IsLoaded).ToList();

            // Unloaded maps
            if (unloaded.Count > 0)
            {
                // Load Map
                if (ImGui.Selectable(unloaded.Count == 1 ? LOC.Get("MAP_List_Load_Map") : LOC.Get("MAP_List_Load_Maps", unloaded.Count)))
                {
                    LoadMaps(unloaded, mapWrapper.Name);
                }
            }

            // Loaded maps
            // A map is listed as loaded while its models still load; it can't be saved or unloaded until that ends
            var targetsLoading = loaded.Any(e => View.Universe.IsMapLoadingInAnyView(e.Name));
            var anyLoading = targetsLoading || View.Editor.ViewHandler.Views.Any(v => v != null && v.Universe.IsLoading);

            if (loaded.Count > 0)
            {
                ImGui.BeginDisabled(targetsLoading);

                // Save Map
                if (ImGui.Selectable(loaded.Count == 1 ? "Save Map" : LOC.Get("MAP_List_Save_Maps", loaded.Count)))
                {
                    foreach (var map in loaded)
                    {
                        try
                        {
                            View.Universe.SaveMap(map.MapContainer);
                        }
                        catch (SavingFailedException e)
                        {
                            // The save error dialog is shown once, and the maps after it are left unsaved
                            View.Editor.HandleSaveException(e);
                            break;
                        }
                    }
                }

                // Unload Map
                if (ImGui.Selectable(loaded.Count == 1 ? "Unload Map" : LOC.Get("MAP_List_Unload_Maps", loaded.Count)))
                {
                    View.Universe.RequestUnloadMaps(loaded.Select(e => e.Name).ToList());
                }

                ImGui.EndDisabled();

                if (targetsLoading && ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
                {
                    ImGui.SetTooltip(LOC.Get("MAP_List_Wait_For_Load_TT"));
                }

                // Unload All
                if (ImGui.MenuItem($"{LOC.Get("MAP_Options_Action_Unload_All")}##unloadAllAction", "", false, !anyLoading))
                {
                    View?.Universe.RequestUnloadAllMaps();
                }

                if (anyLoading)
                {
                    if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
                    {
                        ImGui.SetTooltip(LOC.Get("MAP_List_Wait_For_Load_TT"));
                    }
                }
                else
                {
                    GUI.Tooltip(LOC.Get("MAP_Options_Action_Unload_All_TT"));
                }

                // How much undo history goes with them: the history is held by the view that loaded each map.
                // Clicking Unload above unloads them in this same frame, leaving no container, so skip those.
                if (ImGui.IsItemHovered())
                {
                    var dropped = 0;

                    foreach (var map in loaded)
                    {
                        if (map.MapContainer is { } hoveredMap)
                        {
                            var manager = (hoveredMap.OwnerView ?? View).ViewportActionManager;
                            dropped += manager.CountActionsTouching(map.Name);
                        }
                    }

                    GUI.Tooltip(dropped > 0
                        ? LOC.Get("MAP_History_Unload_Map_TT", dropped)
                        : LOC.Get("MAP_History_Unload_Map_None_TT"));
                }
            }

            // Paste into the right-clicked map, when something is copied (and the map is still loaded after the
            // items above). It targets one map, so it stays with the map clicked.
            if (IsLoaded(mapWrapper))
            {
                View.DuplicateToMapAction.OnPasteIntoMapContext(mapWrapper.MapContainer);
            }

            // ER: Load Related Maps
            if (View.Project.Descriptor.ProjectType is ProjectType.ER)
            {
                var overworld = targets.Where(e => e.Name.StartsWith("m60") || e.Name.StartsWith("m61")).ToList();

                if (overworld.Count > 0)
                {
                    if (ImGui.Selectable(LOC.Get("MAP_List_Load_Related_Maps")))
                    {
                        LoadMaps(overworld, mapWrapper.Name);

                        foreach (var map in overworld)
                        {
                            View.Universe.LoadRelatedMapsER(map.Name);
                        }
                    }
                }
            }

            // Tile maps (ER, NR): Load Adjacent
            if (View.TileOutlineTool.IsSupported)
            {
                DisplayLoadAdjacentMenu(targets);
            }

            ImGui.Separator();

            // Pins: a pinned map that isn't loaded is listed under Pinned, above the unloaded maps
            var toPin = targets.Where(e => !Pins.IsPinned(e.Name)).ToList();
            var toUnpin = targets.Where(e => Pins.IsPinned(e.Name)).ToList();

            if (toPin.Count > 0)
            {
                if (ImGui.Selectable(toPin.Count == 1 ? LOC.Get("MAP_List_Pin") : LOC.Get("MAP_List_Pin_Maps", toPin.Count)))
                {
                    Pins.Pin(toPin.Select(e => e.Name));
                }
                GUI.Tooltip(LOC.Get("MAP_List_Pin_TT"));
            }

            if (toUnpin.Count > 0)
            {
                if (ImGui.Selectable(toUnpin.Count == 1 ? LOC.Get("MAP_List_Unpin") : LOC.Get("MAP_List_Unpin_Maps", toUnpin.Count)))
                {
                    Pins.Unpin(toUnpin.Select(e => e.Name));
                }
            }

            if (ImGui.MenuItem(LOC.Get("MAP_List_Clear_Pins"), "", false, Pins.Count > 0))
            {
                Pins.Clear();
            }
            GUI.Tooltip(LOC.Get("MAP_List_Clear_Pins_TT"));

            ImGui.Separator();

            // Utils: with several maps, one per line
            if (ImGui.Selectable(targets.Count == 1 ? LOC.Get("MAP_List_Copy_Map_ID") : LOC.Get("MAP_List_Copy_Map_IDs", targets.Count)))
            {
                PlatformUtils.Instance.SetClipboardText(string.Join("\n", targets.Select(e => e.Name)));
            }
            if (ImGui.Selectable(targets.Count == 1 ? LOC.Get("MAP_List_Copy_Map_Name") : LOC.Get("MAP_List_Copy_Map_Names", targets.Count)))
            {
                var mapNames = targets.Select(e => AliasHelper.GetMapNameAlias(View.Project, e.Name));
                PlatformUtils.Instance.SetClipboardText(string.Join("\n", mapNames));
            }
            if (ImGui.Selectable(LOC.Get("MAP_List_Add_To_Map_Filter")))
            {
                foreach (var map in targets)
                {
                    View.GlobalSearchTool.TargetMap(map.Name);
                }
            }

            ImGui.EndPopup();
        }
    }

    // The eight neighbours of a tile, as (localization key, X step, Z step). +X is east and +Z is north: the tile
    // grid indices in the map ID grow that way, as MapConnections_ER/NR place them.
    private static readonly (string Key, int DX, int DZ)[] AdjacentDirections =
    {
        ("MAP_List_Load_Adjacent_North", 0, 1),
        ("MAP_List_Load_Adjacent_North_East", 1, 1),
        ("MAP_List_Load_Adjacent_East", 1, 0),
        ("MAP_List_Load_Adjacent_South_East", 1, -1),
        ("MAP_List_Load_Adjacent_South", 0, -1),
        ("MAP_List_Load_Adjacent_South_West", -1, -1),
        ("MAP_List_Load_Adjacent_West", -1, 0),
        ("MAP_List_Load_Adjacent_North_West", -1, 1),
    };

    /// <summary>
    /// Load Adjacent: the neighbouring tiles of the same size and variant, in one direction or all eight, for every
    /// selected tile map. A direction is disabled when none of its tiles exist or all are loaded. The active map is
    /// left as it is.
    /// </summary>
    private void DisplayLoadAdjacentMenu(List<MapWrapper> targets)
    {
        var tiles = targets.Where(e => MapTileOutlineTool.GetTileScale(e.Name) >= 0).ToList();

        if (tiles.Count == 0)
            return;

        if (!ImGui.BeginMenu(LOC.Get("MAP_List_Load_Adjacent")))
            return;

        var all = new List<string>();

        foreach (var (key, dx, dz) in AdjacentDirections)
        {
            var toLoad = GetAdjacentToLoad(tiles, dx, dz);
            all.AddRange(toLoad);

            if (ImGui.MenuItem(LOC.Get(key), "", false, toLoad.Count > 0))
            {
                LoadAdjacent(toLoad);
            }
            GUI.Tooltip(toLoad.Count > 0
                ? LOC.Get("MAP_List_Load_Adjacent_TT", string.Join("\n", toLoad))
                : LOC.Get("MAP_List_Load_Adjacent_None_TT"));
        }

        ImGui.Separator();

        all = all.Distinct().ToList();

        if (ImGui.MenuItem(LOC.Get("MAP_List_Load_Adjacent_All"), "", false, all.Count > 0))
        {
            LoadAdjacent(all);
        }
        GUI.Tooltip(all.Count > 0
            ? LOC.Get("MAP_List_Load_Adjacent_TT", string.Join("\n", all))
            : LOC.Get("MAP_List_Load_Adjacent_None_TT"));

        ImGui.EndMenu();
    }

    /// <summary>
    /// The neighbours one step along (dx, dz) of each tile that exist in the project and aren't loaded or loading
    /// </summary>
    private List<string> GetAdjacentToLoad(List<MapWrapper> tiles, int dx, int dz)
    {
        var result = new List<string>();

        foreach (var tile in tiles)
        {
            if (!MapConnectionsUtil.TryParseMap(tile.Name, out var parts))
                continue;

            var x = parts[1] + dx;
            var z = parts[2] + dz;

            if (x <= 0 || z <= 0 || x > 99 || z > 99)
                continue;

            var neighbour = MapConnectionsUtil.FormatMap(new[] { parts[0], (byte)x, (byte)z, parts[3] });

            if (result.Contains(neighbour))
                continue;

            var wrapper = Project.Handler.MapData.PrimaryBank.Maps.Values.FirstOrDefault(e => e.Name == neighbour);

            if (wrapper == null || IsLoaded(wrapper) || View.Universe.IsMapLoading(neighbour) || View.Universe.IsMapQueued(neighbour))
                continue;

            result.Add(neighbour);
        }

        return result;
    }

    private void LoadAdjacent(List<string> mapIDs)
    {
        foreach (var mapID in mapIDs)
        {
            View.Universe.LoadMap(mapID, false);
        }
    }

    public void OnActionEvent(ActionEvent evt)
    {
        if (evt.HasFlag(ActionEvent.ObjectAddedRemoved))
        {
            View.EntityTypeCache.InvalidateCache();
            View.MapDataView.EntryView.Invalidate();
        }
    }
}
