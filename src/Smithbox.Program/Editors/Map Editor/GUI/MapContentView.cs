using Hexa.NET.ImGui;
using SoulsFormats;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Keybinds;
using StudioCore.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text.RegularExpressions;

namespace StudioCore.Editors.MapEditor;

public class MapContentView
{
    public MapEditorView View;
    public ProjectEntry Project;

    public string ImguiID = "MapContentView";
    private int treeImGuiId = 0;

    public MapContentViewType ContentViewType = MapContentViewType.ObjectType;

    private bool _setNextFocus;
    private ISelectable _pendingClick;
    private HashSet<Entity> _treeOpenEntities = new();
    private Entity _pendingGoto;

    // Create or Delete All from a group's context menu: applied at the start of the next frame, as adding or
    // deleting while the tree is drawn would change the lists it is iterating
    private Action _pendingGroupAction;

    public MapContentView(MapEditorView view, ProjectEntry project)
    {
        View = view;
        Project = project;
    }

    public void OnMapUnloaded()
    {
        _treeOpenEntities.Clear();
        _pendingClick = null;
    }

    /// <summary>
    /// Select an entity and jump to it in the list on the next frame.
    /// For use by windows drawn after this one, as the goto target is cleared at the end of each frame.
    /// </summary>
    public void GotoEntity(Entity ent)
    {
        _pendingGoto = ent;
    }

    // Go To (Properties header): the entity to show, waiting for the Contents window to be drawn
    private Entity _pendingReveal;

    // The entity being shown, whose tree nodes are opened until the tree has scrolled to it
    private Entity _revealTarget;

    // Frames left to open the nodes, so a target the tree can't show (hidden by the search) doesn't hold them open
    private int _revealFrames;

    /// <summary>
    /// Brings the Map Contents window forward, makes the entity's map the active map, opens the tree nodes holding
    /// the entity and scrolls to it. The selection is left as it is.
    /// </summary>
    public void RevealEntity(Entity ent)
    {
        if (ent == null)
            return;

        _pendingReveal = ent;
        View.FocusMapContents = true;
    }

    private void StartReveal()
    {
        var ent = _pendingReveal;
        _pendingReveal = null;

        // The tree shows the active map only
        if (ent.Container is MapContainer map && map.LoadState is MapListType.Loaded &&
            map != View.Selection.SelectedMapContainer)
        {
            View.Selection.SelectedMapID = map.Name;
            View.Selection.SelectedMapContainer = map;
        }

        View.ViewportSelection.GotoTreeTarget = ent;

        _revealTarget = ent;
        _revealFrames = 3;
    }

    private void EndRevealFrame()
    {
        if (_revealTarget == null)
            return;

        // Scrolled to (the goto target is cleared then), replaced by another goto, or given up on
        if (View.ViewportSelection.GotoTreeTarget != _revealTarget || --_revealFrames <= 0)
        {
            _revealTarget = null;
        }
    }

    /// <summary>
    /// Opens the next tree node if it holds the Go To target
    /// </summary>
    private void OpenIfRevealing(bool holdsTarget)
    {
        if (_revealTarget != null && holdsTarget)
        {
            ImGui.SetNextItemOpen(true);
        }
    }

    /// <summary>
    /// Opens the next tree node on the frame the search changed. Only called for nodes that hold a match, so the
    /// results are in view without expanding every node; the user can close them again until the next change.
    /// </summary>
    private void OpenForSearch()
    {
        if (View.MapContentFilter.IsActive && View.MapContentFilter.SearchChanged)
        {
            ImGui.SetNextItemOpen(true);
        }
    }

    /// <summary>
    /// How many of these objects the search lists (all of them without a search)
    /// </summary>
    private int CountForSearch(MapContainer map, IEnumerable<Entity> objects)
    {
        var count = 0;

        foreach (var e in objects)
        {
            if (View.MapContentFilter.ContentFilter(map, e))
                count++;
        }

        return count;
    }

    /// <summary>
    /// Whether a node holding these objects is drawn: always without a search, otherwise only if one matches
    /// </summary>
    private bool ShowForSearch(MapContainer map, IEnumerable<Entity> objects)
    {
        if (!View.MapContentFilter.IsActive)
            return true;

        foreach (var e in objects)
        {
            if (View.MapContentFilter.ContentFilter(map, e))
                return true;
        }

        return false;
    }

    /// <summary>
    /// A node's label, with its match count while searching ("Enemy (3)"). The ID after ### stays the label
    /// alone, so the node keeps its open state as the count changes.
    /// </summary>
    private string SearchLabel(string label, int count)
    {
        return View.MapContentFilter.IsActive ? $"{label} ({count})###{label}" : $"{label}###{label}";
    }

    /// <summary>
    /// The parent files a category's objects are listed under (lights, light atlas entries, light probes); null
    /// for the categories listed by type
    /// </summary>
    private static List<Entity> CategoryParents(MapContainer map, MsbEntityType category)
    {
        return category switch
        {
            MsbEntityType.Light => map.BTLParents,
            MsbEntityType.LightAtlas => map.LightAtlasParents,
            MsbEntityType.LightProbeVolume => map.LightProbeParents,
            _ => null
        };
    }

    /// <summary>
    /// How many of a category's objects the search lists, counting those under parent files as well as by type.
    /// Only needed while searching.
    /// </summary>
    private int CategoryCountForSearch(MapContainer map, MsbEntityType category, List<(Type Key, List<MsbEntity> Value)> types)
    {
        var parents = CategoryParents(map, category);

        if (parents != null)
            return parents.Sum(p => CountForSearch(map, p.Children));

        return types.Sum(t => CountForSearch(map, t.Value));
    }

    private bool CategoryHoldsReveal(MapContainer map, MsbEntityType category, List<(Type Key, List<MsbEntity> Value)> types)
    {
        var target = _revealTarget;

        if (target == null)
            return false;

        if (types.Any(t => t.Value.Any(e => e == target)))
            return true;

        // Lights, light atlas entries and light probes are listed under their parent files rather than by type
        return category switch
        {
            MsbEntityType.Light => target.Parent != null && map.BTLParents.Contains(target.Parent),
            MsbEntityType.LightAtlas => target.Parent != null && map.LightAtlasParents.Contains(target.Parent),
            MsbEntityType.LightProbeVolume => target.Parent != null && map.LightProbeParents.Contains(target.Parent),
            _ => false
        };
    }

    /// <summary>
    /// Handles the update for each frame
    /// </summary>
    public void Display(float width, float height)
    {
        if (_pendingGoto != null)
        {
            View.ViewportSelection.ClearSelection();
            View.ViewportSelection.AddSelection(_pendingGoto);
            View.ViewportSelection.GotoTreeTarget = _pendingGoto;

            _pendingGoto = null;
        }

        if (_pendingGroupAction != null)
        {
            var action = _pendingGroupAction;
            _pendingGroupAction = null;

            action();
            View.DelayPicking();
        }

        if (_pendingReveal != null)
        {
            StartReveal();
        }

        GUI.TitleHeader("Contents", "");

        DisplaySearchbar();

        View.MapContentFilter.BeginFrame(View.Selection.SelectedMapContainer);

        ImGui.BeginChild("MapContents", new Vector2(0, 0), ImGuiChildFlags.Borders);

        if (View.Selection.SelectedMapContainer != null)
        {
            var map = View.Selection.SelectedMapContainer;

            // Reset this every frame, otherwise the map object selectables won't work correctly
            treeImGuiId = 0;

            DisplayContentTree(map);
        }

        ImGui.EndChild();

        EndRevealFrame();
    }

    public void DisplaySearchbar()
    {
        var map = View.Selection.SelectedMapContainer;

        ImGui.BeginChild($"framedListFilter_mapContentTree", EditorFilters.GetHeaderSize(), ImGuiChildFlags.Borders);

        CogMenu();
        ImGui.SameLine();

        View.MapContentFilter.DisplaySearch(map);

        ImGui.SameLine();

        QuickActionBar();

        ImGui.EndChild();
    }

    private void CogMenu()
    {
        var map = View.Selection.SelectedMapContainer;

        if (ImGui.Button($"{Icons.Cogs}", DPI.IconButtonSize))
        {
            ImGui.OpenPopup("mapContentCogMenu");
        }

        if (ImGui.BeginPopupContextItem($@"mapContentCogMenu"))
        {
            // Show All
            if (ImGui.MenuItem($"{LOC.Get("MAP_Contents_Show_All_Action")}##showAllVisAction"))
            {
                ToggleEntityVisibility(true);
            }
            GUI.Tooltip(LOC.Get("MAP_Contents_Show_All_Action_TT"));

            // Hide All
            if (ImGui.MenuItem($"{LOC.Get("MAP_Contents_Hide_All_Action")}##hideAllVisAction"))
            {
                ToggleEntityVisibility(false);
            }
            GUI.Tooltip(LOC.Get("MAP_Contents_Hide_All_Action_TT"));

            ImGui.Separator();

            // Contents List
            if (ImGui.BeginMenu($"{LOC.Get("MAP_Contents_Contents_List")}##contentsListMenu"))
            {
                var treeListType_Flat = false;
                var treeListType_Tree = false;

                if(View.MapContentView.ContentViewType is MapContentViewType.Flat)
                {
                    treeListType_Flat = true;
                }
                if (View.MapContentView.ContentViewType is MapContentViewType.ObjectType)
                {
                    treeListType_Tree = true;
                }

                ImGui.Checkbox($"{LOC.Get("MAP_Options_ContentDisplay_Action_Flat")}", ref treeListType_Flat);
                if(ImGui.IsItemDeactivatedAfterEdit())
                {
                    View.MapContentView.ContentViewType = MapContentViewType.Flat;
                }
                GUI.Tooltip($"{LOC.Get("MAP_Options_ContentDisplay_Action_Flat_TT")}");

                ImGui.Checkbox($"{LOC.Get("MAP_Options_ContentDisplay_Action_Tree")}", ref treeListType_Tree);
                if (ImGui.IsItemDeactivatedAfterEdit())
                {
                    View.MapContentView.ContentViewType = MapContentViewType.ObjectType;
                }
                GUI.Tooltip($"{LOC.Get("MAP_Options_ContentDisplay_Action_Tree_TT")}");

                ImGui.Separator();

                // Tree Open Behavior
                ImGui.Checkbox($"{LOC.Get("MAP_Contents_Tree_Open_Behavior")}", ref CFG.Current.MapEditor.MapEditor_MapContentList_Auto_Open_Tree);
                GUI.Tooltip($"{LOC.Get("MAP_Contents_TreeState_TT")}");

                // Highlight Changes from Vanilla
                ImGui.Checkbox($"{LOC.Get("MAP_Vanilla_Highlight")}", ref CFG.Current.MapEditor.MapEditor_Vanilla_Highlight);
                GUI.Tooltip($"{LOC.Get("MAP_Vanilla_Highlight_TT")}");

                // Show Hidden Selection
                if (ImGui.Checkbox($"{LOC.Get("MAP_Contents_Show_Hidden_Selection")}##showHiddenSelection",
                    ref CFG.Current.MapEditor.MapEditor_MapContentList_Show_Hidden_Selection))
                {
                    foreach (var sel in View.ViewportSelection.GetFilteredSelection<Entity>())
                    {
                        sel.RefreshVisibility();
                    }
                }
                GUI.Tooltip($"{LOC.Get("MAP_Contents_Show_Hidden_Selection_TT")}");

                ImGui.EndMenu();
            }

            // Name Display Type
            if (ImGui.BeginMenu($"{LOC.Get("MAP_Contents_Name_Display_Menu")}##nameDisplayMenu"))
            {
                DisplayNameOptions();

                // Aliases are shown by the name display types above; Internal alone hides them
                ImGui.Separator();

                EditorQuickBar.AliasTruncateToggle("mapContents",
                    ref CFG.Current.MapEditor.MapEditor_Map_Contents_Truncate_Aliases);

                ImGui.EndMenu();
            }

            // Light Maps
            if (View.LightAtlasBank.CanUse())
            {
                // Light Atlases
                if (ImGui.BeginMenu($"{LOC.Get("MAP_Options_LightAtlas_Header")}##lightAtlasesHeader"))
                {
                    // Automatic Adjust
                    ImGui.Checkbox($"{LOC.Get("MAP_Options_LightAtlas_Automatic_Adjust_Toggle")}", ref CFG.Current.MapEditor.MapEditor_LightAtlas_AutomaticAdjust);
                    GUI.Tooltip($"{LOC.Get("MAP_Options_LightAtlas_Automatic_Adjust_Toggle_TT")}");

                    // Automatic Add
                    ImGui.Checkbox($"{LOC.Get("MAP_Options_LightAtlas_Automatic_Add_Toggle")}", ref CFG.Current.MapEditor.MapEditor_LightAtlas_AutomaticAdd);
                    GUI.Tooltip($"{LOC.Get("MAP_Options_LightAtlas_Automatic_Add_Toggle_TT")}");

                    // Automatic Delete
                    ImGui.Checkbox($"{LOC.Get("MAP_Options_LightAtlas_Automatic_Delete_Toggle")}", ref CFG.Current.MapEditor.MapEditor_LightAtlas_AutomaticDelete);
                    GUI.Tooltip($"{LOC.Get("MAP_Options_LightAtlas_Automatic_Delete_Toggle_TT")}");

                    ImGui.EndMenu();
                }
            }

            if (View.Project.Descriptor.ProjectType is ProjectType.ER or ProjectType.NR)
            {
                // Toggle: Tile Outlines
                View.TileOutlineTool.DisplayHeaderButton();

                // Toggle: MFR Regions
                View.ForbiddenRegionTool.DisplayHeaderButton();
            }

            ImGui.EndPopup();
        }
    }

    private void QuickActionBar()
    {
        // Show All
        if (ImGui.Button($"{Icons.Eye}", DPI.IconButtonSize))
        {
            ToggleEntityVisibility(true);
        }
        GUI.Tooltip(LOC.Get("MAP_Contents_Show_All_Action_TT"));

        ImGui.SameLine();

        // Hide All
        if (ImGui.Button($"{Icons.EyeSlash}", DPI.IconButtonSize))
        {
            ToggleEntityVisibility(false);
        }
        GUI.Tooltip(LOC.Get("MAP_Contents_Hide_All_Action_TT"));
    }

    private void ToggleEntityVisibility(bool state)
    {
        var map = View.Selection.SelectedMapContainer;

        if (map != null)
        {
            foreach (var entry in map.Objects)
            {
                entry.EditorVisible = state;
            }
        }
    }

    /// <summary>A map object's alias after its name, cut short at the window's edge if the Name Display menu says so</summary>
    private static void EntityAlias(string alias)
    {
        GUI.DisplaySectionAlias(alias, true, CFG.Current.MapEditor.MapEditor_Map_Contents_Truncate_Aliases,
            CFG.Current.Interface.Interface_Alias_Wordwrap_General);
    }

    private void DisplayNameOptions()
    {
        var namingInternal = false;
        var namingCommunity = false;
        var namingInternalCommunity = false;
        var namingInternalFmg = false;
        var namingCommunityFmg = false;
        var namingInternalCommunityFmg = false;

        // Toggle: Name Display Type
        var curNameDisplayType = CFG.Current.MapEditor.MapEditor_MapObjectName_DisplayType;

        if (curNameDisplayType is MapObjectNameDisplayType.Internal)
        {
            namingInternal = true;
        }
        else if (curNameDisplayType is MapObjectNameDisplayType.Community)
        {
            namingCommunity = true;
        }
        else if (curNameDisplayType is MapObjectNameDisplayType.Internal_Community)
        {
            namingInternalCommunity = true;
        }
        else if (curNameDisplayType is MapObjectNameDisplayType.Internal_FMG)
        {
            namingInternalFmg = true;
        }
        else if (curNameDisplayType is MapObjectNameDisplayType.Community_FMG)
        {
            namingCommunityFmg = true;
        }
        else if (curNameDisplayType is MapObjectNameDisplayType.Internal_Community_FMG)
        {
            namingInternalCommunityFmg = true;
        }

        // Internal
        ImGui.Checkbox($"{LOC.Get("MAP_Contents_Name_Display_Type_Raw")}##nameInternal", ref namingInternal);
        if(ImGui.IsItemDeactivatedAfterEdit())
        {
            CFG.Current.MapEditor.MapEditor_MapObjectName_DisplayType = MapObjectNameDisplayType.Internal;
        }

        // Community
        ImGui.Checkbox($"{LOC.Get("MAP_Contents_Name_Display_Type_Community")}##nameCommunity", ref namingCommunity);
        if (ImGui.IsItemDeactivatedAfterEdit())
        {
            CFG.Current.MapEditor.MapEditor_MapObjectName_DisplayType = MapObjectNameDisplayType.Community;
        }

        // Internal, Community
        ImGui.Checkbox($"{LOC.Get("MAP_Contents_Name_Display_Type_Raw_Community")}##nameInternalCommunity", ref namingInternalCommunity);
        if (ImGui.IsItemDeactivatedAfterEdit())
        {
            CFG.Current.MapEditor.MapEditor_MapObjectName_DisplayType = MapObjectNameDisplayType.Internal_Community;
        }

        // Internal, FMG
        ImGui.Checkbox($"{LOC.Get("MAP_Contents_Name_Display_Type_Raw_FMG")}##nameInternalFmg", ref namingInternalFmg);
        if (ImGui.IsItemDeactivatedAfterEdit())
        {
            CFG.Current.MapEditor.MapEditor_MapObjectName_DisplayType = MapObjectNameDisplayType.Internal_FMG;
        }

        // Community, FMG
        ImGui.Checkbox($"{LOC.Get("MAP_Contents_Name_Display_Type_Community_FMG")}##nameCommunityFmg", ref namingCommunityFmg);
        if (ImGui.IsItemDeactivatedAfterEdit())
        {
            CFG.Current.MapEditor.MapEditor_MapObjectName_DisplayType = MapObjectNameDisplayType.Community_FMG;
        }

        // Internal, Community, FMG
        ImGui.Checkbox($"{LOC.Get("MAP_Contents_Name_Display_Type_Internal_Community_FMG")}##internalCommunityFmg", ref namingInternalCommunityFmg);
        if (ImGui.IsItemDeactivatedAfterEdit())
        {
            CFG.Current.MapEditor.MapEditor_MapObjectName_DisplayType = MapObjectNameDisplayType.Internal_Community_FMG;
        }
    }

    /// <summary>
    /// Handles the display of the MSB contents
    /// </summary>
    public void DisplayContentTree(MapContainer map)
    {
        ImGui.BeginChild($"mapContentsTree_{ImguiID}");

        Entity mapRoot = map?.RootObject;

        ObjectContainerReference mapRef = new(map.Name);

        ISelectable selectTarget = (ISelectable)mapRoot ?? mapRef;

        ImGuiTreeNodeFlags treeflags = ImGuiTreeNodeFlags.OpenOnArrow | ImGuiTreeNodeFlags.SpanAvailWidth;

        if(CFG.Current.MapEditor.MapEditor_MapContentList_Auto_Open_Tree)
        {
            treeflags = treeflags | ImGuiTreeNodeFlags.DefaultOpen;
        }

        var selected = View.ViewportSelection.GetSelection().Contains(mapRoot) || View.ViewportSelection.GetSelection().Contains(mapRef);

        if (selected)
        {
            treeflags |= ImGuiTreeNodeFlags.Selected;
        }

        var nodeopen = false;
        var unsaved = map != null && map.HasUnsavedChanges ? "*" : "";

        ImGui.BeginGroup();

        string treeNodeName = $@"{Icons.Cube} {map.Name}";
        string treeNodeNameFormat = $@"{Icons.Cube} {map.Name}{unsaved}";

        if (map != null)
        {
            OpenForSearch();
            OpenIfRevealing(_revealTarget != null && _revealTarget != mapRoot);

            nodeopen = ImGui.TreeNodeEx(treeNodeName, treeflags, treeNodeNameFormat);

            var mapName = AliasHelper.GetMapNameAlias(View.Project, map.Name);
            GUI.DisplaySectionAlias(mapName, true, CFG.Current.MapEditor.MapEditor_Map_Contents_Truncate_Aliases,
                CFG.Current.Interface.Interface_Alias_Wordwrap_Map_Editor);
        }

        ImGui.EndGroup();

        if (View.ViewportSelection.ShouldGoto(mapRoot) || View.ViewportSelection.ShouldGoto(mapRef))
        {
            ImGui.SetScrollHereY();
            View.ViewportSelection.ClearGotoTarget();
        }

        if (nodeopen)
        {
            ImGui.Indent(); //TreeNodeEx fails to indent as it is inside a group / indentation is reset
        }

        DisplayTopContextMenu(map, selected);
        HandleSelectionClick(selectTarget, mapRoot, mapRef, nodeopen);

        if (nodeopen)
        {
            var scale = DPI.UIScale();
            ImGui.PushStyleVar(ImGuiStyleVar.ItemSpacing, new Vector2(8.0f, 3.0f) * scale);

            if (ContentViewType is MapContentViewType.ObjectType)
            {
                TypeView(map);
            }
            else if (ContentViewType is MapContentViewType.Flat)
            {
                FlatView(map);
            }

            ImGui.PopStyleVar();
            ImGui.TreePop();
        }

        ImGui.EndChild();
    }

    /// <summary>
    /// Handle the pending click stuff
    /// </summary>
    /// <summary>
    /// Colours the next label if the object differs from, or isn't in, the vanilla map (Highlight Changes from
    /// Vanilla). True if a colour was pushed, to pop after the item.
    /// </summary>
    public bool PushVanillaColour(Entity e)
    {
        if (!CFG.Current.MapEditor.MapEditor_Vanilla_Highlight)
            return false;

        var status = View.Editor.VanillaCompare.GetStatus(e);

        switch (status)
        {
            case VanillaStatus.Modified:
                ImGui.PushStyleColor(ImGuiCol.Text, UI.Current.ImGui_Vanilla_Modified_Text);
                return true;

            case VanillaStatus.Added:
                ImGui.PushStyleColor(ImGuiCol.Text, UI.Current.ImGui_Vanilla_Added_Text);
                return true;

            default:
                return false;
        }
    }

    private void HandleSelectionClick(ISelectable selectTarget, Entity mapRoot, ObjectContainerReference mapRef, bool nodeopen)
    {
        if (ImGui.IsItemClicked())
        {
            _pendingClick = selectTarget;
        }

        if (ImGui.IsMouseDoubleClicked(0) && _pendingClick != null && mapRoot == _pendingClick)
        {
            View.ViewportHandler.ActiveViewport.Viewport.FramePosition(mapRoot.GetLocalTransform().Position, 10f);
        }

        if ((_pendingClick == mapRoot || mapRef.Equals(_pendingClick)) && ImGui.IsMouseReleased(ImGuiMouseButton.Left))
        {
            if (ImGui.IsItemHovered())
            {
                // Only select if a node is not currently being opened/closed
                if (mapRoot == null || nodeopen && _treeOpenEntities.Contains(mapRoot) || !nodeopen && !_treeOpenEntities.Contains(mapRoot))
                {
                    if (InputManager.HasCtrlDown())
                    {
                        // Toggle Selection
                        if (View.ViewportSelection.GetSelection().Contains(selectTarget))
                        {
                            View.ViewportSelection.RemoveSelection(selectTarget);
                        }
                        else
                        {
                            View.ViewportSelection.AddSelection(selectTarget);
                        }
                    }
                    else
                    {
                        View.ViewportSelection.ClearSelection();
                        View.ViewportSelection.AddSelection(selectTarget);
                    }
                }

                // Update the open/closed state
                if (mapRoot != null)
                {
                    if (nodeopen && !_treeOpenEntities.Contains(mapRoot))
                    {
                        _treeOpenEntities.Add(mapRoot);
                    }
                    else if (!nodeopen && _treeOpenEntities.Contains(mapRoot))
                    {
                        _treeOpenEntities.Remove(mapRoot);
                    }
                }
            }

            _pendingClick = null;
        }
    }

    /// <summary>
    /// Handles the right-click context menu for map root
    /// </summary>
    private void DisplayTopContextMenu(MapContainer map, bool selected)
    {
        if (ImGui.BeginPopupContextItem($@"mapcontext_{map.Name}"))
        {
            if (ImGui.Selectable("Copy Map ID"))
            {
                PlatformUtils.Instance.SetClipboardText(map.Name);
            }
            if (ImGui.Selectable("Copy Map Name"))
            {
                var mapName = AliasHelper.GetMapNameAlias(View.Project, map.Name);
                PlatformUtils.Instance.SetClipboardText(mapName);
            }
            if (ImGui.Selectable("Add to Map Filter"))
            {
                View.GlobalSearchTool.TargetMap(map.Name);
            }

            // Paste into this map, when something is copied
            if (View.DuplicateToMapAction.HasCopiedObjects)
            {
                ImGui.Separator();

                View.DuplicateToMapAction.OnPasteIntoMapContext(map);
            }

            ImGui.EndPopup();
        }
    }


    /// <summary>
    /// Handles the right-click context menu for map object
    /// </summary>
    private void DisplayMapObjectContextMenu(MapContainer map, Entity ent, int imguiID)
    {
        if (ImGui.BeginPopupContextItem($@"mapobjectcontext_{map.Name}_{imguiID}"))
        {
            // An MSLD area holds its edges, so new ones are made from it
            var edgeTarget = View.CreateAction.GetEdgeTarget(ent);

            if (edgeTarget != null)
            {
                DrawCreateTarget(map, edgeTarget, "Create Edge");

                ImGui.Separator();
            }

            DisplayMapObjectContextActions(ent);

            ImGui.EndPopup();
        }
    }

    /// <summary>
    /// The context actions for a map object. They apply to the selection, so the object must be selected first.
    /// Shared with the Map Data window, so its entries offer the same actions.
    /// </summary>
    public void DisplayMapObjectContextActions(Entity ent)
    {
        View.ReorderAction.OnContext(ent);

        // Copy, Paste (N objects), Paste into Source Map
        View.DuplicateToMapAction.OnClipboardContext(canCopy: true);

        ImGui.Separator();

        View.DuplicateAction.OnContext();
        View.DeleteAction.OnContext();
        View.DuplicateToMapAction.OnContext();
        View.TranslateAction.OnContext();
        View.RotateAction.OnContext();
        View.ScrambleAction.OnContext(ent);
        View.ReplicateAction.OnContext(ent);
        View.AssetVariantTool.OnContext(ent);

        ImGui.Separator();

        View.FrameAction.OnContext(ent);
        View.PullToCameraAction.OnContext(ent);
        View.SnapToFloorAction.OnContext(ent);

        ImGui.Separator();

        View.EditorVisibilityAction.OnContext();
        View.GameVisibilityAction.OnContext();

        ImGui.Separator();

        View.SelectAllAction.OnContext(ent);
        View.SelectCollisionRefAction.OnContext(ent);
        View.AssignCollisionBelowAction.OnContext(ent);

        ImGui.Separator();

        View.AdjustToGridAction.OnContext();

        ImGui.Separator();

        View.EntityInfoAction.OnContext(ent);

        ImGui.Separator();

        View.SelectionGroupsTool.ContentsContextMenu(ent);

        // What the object refers to: its entity ID (event scripts, usages), model, params, text, talk script
        var refs = MapEntityRefs.For(View.Project, ent);
        if (refs.Count > 0)
        {
            ImGui.Separator();
            RefUi.GoToMenu(View.Project, refs, "mapObjectGoTo");
        }
    }

    /// <summary>
    /// Context menu for a group node in the tree (a category such as Parts, or a type such as Enemy).
    /// Acts on the group's objects that are listed, so while searching only the matches.
    /// </summary>
    private void DisplayGroupContextMenu(MapContainer map, string id, IEnumerable<Entity> objects, Func<bool> drawCreate = null)
    {
        if (!ImGui.BeginPopupContextItem($@"mapgroupcontext_{id}"))
            return;

        var listed = objects
            .OfType<MsbEntity>()
            .Where(e => View.MapContentFilter.ContentFilter(map, e))
            .ToList();

        // Models and the map's structural nodes can't be deleted on their own
        var deletable = listed
            .Where(e => e.Type is not (MsbEntityType.Models or MsbEntityType.MapRoot or MsbEntityType.Editor)
                && e.WrappedObject is not NVA)
            .ToList();

        if (drawCreate != null && drawCreate())
        {
            ImGui.Separator();
        }

        if (listed.Count == 0)
            ImGui.BeginDisabled();

        if (ImGui.Selectable("Select All"))
        {
            View.ViewportSelection.ClearSelection();

            foreach (var ent in listed)
            {
                View.ViewportSelection.AddSelection(ent);
            }

            View.DelayPicking();
        }
        GUI.Tooltip($"Select the {listed.Count} map objects in this group.");

        if (listed.Count == 0)
            ImGui.EndDisabled();

        if (deletable.Count == 0)
            ImGui.BeginDisabled();

        if (ImGui.Selectable("Delete All"))
        {
            _pendingGroupAction = () => View.DeleteAction.DeleteObjects(deletable);
        }
        GUI.Tooltip($"Delete the {deletable.Count} map objects in this group.");

        if (deletable.Count == 0)
            ImGui.EndDisabled();

        ImGui.EndPopup();
    }

    /// <summary>
    /// Create, for a node of one type (e.g. Enemy), or of one file (a BTL under Lights): a new blank entry of that
    /// type, in that file. A type kept in several files (FVB volumes) gets a submenu of the files.
    /// Drawn while the menu is open; false if nothing of the kind can be created (navmeshes, a missing file).
    /// </summary>
    private Func<bool> CreateTypeItem(MapContainer map, MsbEntityType category, Type type, Entity parent = null)
    {
        return () =>
        {
            var targets = View.CreateAction.GetCreateTargets(map, category)
                .Where(t => t.Type == type && (parent == null || t.Parent == parent))
                .ToList();

            DrawCreateTargets(map, targets, "Create");

            return targets.Count > 0;
        };
    }

    /// <summary>
    /// Create, for a category node (Part, Region, Fog Volume…): a submenu of the types the map has no entries of
    /// yet, each making a new entry, which adds the type's node to the tree.
    /// Drawn while the menu is open; false if the category can't be created in (navmeshes, a missing file).
    /// </summary>
    private Func<bool> CreateCategoryMenu(MapContainer map, MsbEntityType category, List<(Type Key, List<MsbEntity> Value)> types)
    {
        return () =>
        {
            var targets = View.CreateAction.GetCreateTargets(map, category);

            if (targets.Count == 0)
                return false;

            var present = types.Where(t => t.Value.Count > 0).Select(t => t.Key).ToHashSet();

            var missing = targets
                .Where(t => !present.Contains(t.Type))
                .OrderBy(t => t.Label)
                .ToList();

            if (missing.Count == 0)
            {
                ImGui.BeginDisabled();
                ImGui.Selectable("Create");
                ImGui.EndDisabled();
                GUI.Tooltip("Every type of this category already has entries in this map. Use Create on a type to add another.");
                return true;
            }

            if (ImGui.BeginMenu("Create"))
            {
                foreach (var target in missing)
                {
                    DrawCreateTarget(map, target, target.Label);
                }

                ImGui.EndMenu();
            }
            GUI.Tooltip("Add a type this map has no entries of, with a new entry.");

            return true;
        };
    }

    /// <summary>
    /// One Create item for a single target, or a submenu of the targets' files when there are several
    /// </summary>
    private void DrawCreateTargets(MapContainer map, List<CreateTarget> targets, string label)
    {
        if (targets.Count == 1)
        {
            DrawCreateTarget(map, targets[0], label);
        }
        else if (targets.Count > 1)
        {
            if (ImGui.BeginMenu(label))
            {
                foreach (var target in targets)
                {
                    DrawCreateTarget(map, target, $"{target.Parent?.WrappedObject}");
                }

                ImGui.EndMenu();
            }
            GUI.Tooltip("Pick the file to create the new entry in.");
        }
    }

    private void DrawCreateTarget(MapContainer map, CreateTarget target, string label)
    {
        if (ImGui.Selectable(label))
        {
            _pendingGroupAction = () => View.CreateAction.Create(map, target);
        }

        var where = target.Parent is { WrappedObject: string file } ? $" in {file}" : " in this map";
        GUI.Tooltip($"Create a new {target.Type.Name}{where}, at the placement orb where it has a position.");
    }

    /// <summary>
    /// Handles the setup for the object type content selectables
    /// </summary>
    private void TypeView(MapContainer map)
    {
        foreach (var cats in View.EntityTypeCache.GetSortedTypeView(map)
                     .Select(c => new KeyValuePair<MsbEntityType, List<(Type Key, List<MsbEntity> Value)>>(c.Category, c.Types)))
        {
            // While searching, a category with no match isn't drawn at all, rather than as an empty node
            var categoryCount = View.MapContentFilter.IsActive ? CategoryCountForSearch(map, cats.Key, cats.Value) : 0;

            if (View.MapContentFilter.IsActive && categoryCount == 0)
                continue;

            if (cats.Value.Count > 0)
            {
                ImGuiTreeNodeFlags treeflags = ImGuiTreeNodeFlags.OpenOnArrow;

                if(CFG.Current.MapEditor.MapEditor_MapContentList_Auto_Open_Tree)
                {
                    treeflags = treeflags | ImGuiTreeNodeFlags.DefaultOpen;
                }

                // Goto doesn't normally open tree nodes, but light atlas entries are reached from the part
                var gotoTarget = View.ViewportSelection.GotoTreeTarget as Entity;

                if (cats.Key == MsbEntityType.LightAtlas && gotoTarget?.WrappedObject is BTAB.Entry)
                {
                    ImGui.SetNextItemOpen(true);
                }

                OpenForSearch();
                OpenIfRevealing(CategoryHoldsReveal(map, cats.Key, cats.Value));

                var categoryOpen = ImGui.TreeNodeEx(SearchLabel(cats.Key.ToString(), categoryCount), treeflags);

                DisplayGroupContextMenu(map, $"cat_{cats.Key}", cats.Value.SelectMany(t => t.Value),
                    CreateCategoryMenu(map, cats.Key, cats.Value));

                if (categoryOpen)
                {
                    var searching = View.MapContentFilter.IsActive;

                    foreach (var typ in cats.Value)
                    {
                        // Lights, light atlas entries and light probes are filtered per parent file below
                        var listedByParent = cats.Key is MsbEntityType.Light or MsbEntityType.LightAtlas or MsbEntityType.LightProbeVolume;

                        if (searching && !listedByParent && !ShowForSearch(map, typ.Value))
                            continue;

                        if (typ.Value.Count > 0)
                        {
                            // Regions don't have multiple types in certain games
                            if (cats.Key == MsbEntityType.Region &&
                                View.Project.Descriptor.ProjectType is ProjectType.DES
                                    or ProjectType.DS1
                                    or ProjectType.DS1R
                                    or ProjectType.BB)
                            {
                                foreach (MsbEntity obj in typ.Value)
                                {
                                    AliasHelper.UpdateEntityAliasName(View.Project, obj);

                                    if (View.MapContentFilter.ContentFilter(map, obj))
                                    {
                                        MapObjectSelectable(map, obj, true, group: typ.Value);
                                    }
                                }
                            }
                            else if (cats.Key == MsbEntityType.Light)
                            {
                                foreach (Entity parent in map.BTLParents)
                                {
                                    if (!ShowForSearch(map, parent.Children))
                                        continue;

                                    var parentName = parent.WrappedObject;

                                    OpenForSearch();
                                    OpenIfRevealing(_revealTarget?.Parent == parent);

                                    var parentOpen = ImGui.TreeNodeEx(SearchLabel($"{typ.Key.Name} {parentName}", searching ? CountForSearch(map, parent.Children) : 0),
                                            treeflags);

                                    DisplayGroupContextMenu(map, $"light_{typ.Key.Name}_{parentName}", parent.Children,
                                        CreateTypeItem(map, cats.Key, typ.Key, parent));

                                    if (parentOpen)
                                    {
                                        for (int i = 0; i < parent.Children.Count; i++)
                                        {
                                            var curObj = parent.Children[i];

                                            AliasHelper.UpdateEntityAliasName(View.Project, curObj);

                                            if (View.MapContentFilter.ContentFilter(map, curObj))
                                            {
                                                MapObjectSelectable(map, curObj, true, i, group: parent.Children);
                                            }
                                        }

                                        ImGui.TreePop();
                                    }
                                }
                            }
                            else if (cats.Key == MsbEntityType.LightAtlas)
                            {
                                foreach (Entity parent in map.LightAtlasParents)
                                {
                                    if (!ShowForSearch(map, parent.Children))
                                        continue;

                                    var parentName = parent.WrappedObject;

                                    OpenForSearch();

                                    if (gotoTarget?.Parent == parent)
                                    {
                                        ImGui.SetNextItemOpen(true);
                                    }
                                    else
                                    {
                                        OpenIfRevealing(_revealTarget?.Parent == parent);
                                    }

                                    var parentOpen = ImGui.TreeNodeEx(SearchLabel($"{typ.Key.Name} {parentName}", searching ? CountForSearch(map, parent.Children) : 0),
                                            treeflags);

                                    DisplayGroupContextMenu(map, $"atlas_{typ.Key.Name}_{parentName}", parent.Children,
                                        CreateTypeItem(map, cats.Key, typ.Key, parent));

                                    if (parentOpen)
                                    {
                                        for (int i = 0; i < parent.Children.Count; i++)
                                        {
                                            var curObj = parent.Children[i];

                                            AliasHelper.UpdateEntityAliasName(View.Project, curObj);

                                            if (View.MapContentFilter.ContentFilter(map, curObj))
                                            {
                                                MapObjectSelectable(map, curObj, true, i, group: parent.Children);
                                            }
                                        }

                                        ImGui.TreePop();
                                    }
                                }
                            }
                            else if (cats.Key == MsbEntityType.MapLimitArea)
                            {
                                // Each area is a node holding its edges
                                OpenForSearch();
                                OpenIfRevealing(typ.Value.Any(e => e == _revealTarget));

                                var areaOpen = ImGui.TreeNodeEx(SearchLabel(typ.Key.Name, searching ? CountForSearch(map, typ.Value) : 0), treeflags);

                                DisplayGroupContextMenu(map, $"type_{typ.Key.Name}", typ.Value,
                                    CreateTypeItem(map, cats.Key, typ.Key));

                                if (areaOpen)
                                {
                                    int index = 0;
                                    foreach (MsbEntity obj in typ.Value)
                                    {
                                        if (View.MapContentFilter.ContentFilter(map, obj))
                                        {
                                            MapObjectSelectable(map, obj, true, index, true, typ.Value);
                                        }

                                        index++;
                                    }

                                    ImGui.TreePop();
                                }
                            }
                            else if (cats.Key == MsbEntityType.LightProbeVolume)
                            {
                                foreach (Entity parent in map.LightProbeParents)
                                {
                                    if (!ShowForSearch(map, parent.Children))
                                        continue;

                                    var parentName = parent.WrappedObject;

                                    OpenForSearch();
                                    OpenIfRevealing(_revealTarget?.Parent == parent);

                                    var parentOpen = ImGui.TreeNodeEx(SearchLabel($"{typ.Key.Name} {parentName}", searching ? CountForSearch(map, parent.Children) : 0),
                                            treeflags);

                                    DisplayGroupContextMenu(map, $"probe_{typ.Key.Name}_{parentName}", parent.Children,
                                        CreateTypeItem(map, cats.Key, typ.Key, parent));

                                    if (parentOpen)
                                    {
                                        for (int i = 0; i < parent.Children.Count; i++)
                                        {
                                            var curObj = parent.Children[i];

                                            AliasHelper.UpdateEntityAliasName(View.Project, curObj);

                                            if (View.MapContentFilter.ContentFilter(map, curObj))
                                            {
                                                MapObjectSelectable(map, curObj, true, i, group: parent.Children);
                                            }
                                        }

                                        ImGui.TreePop();
                                    }
                                }
                            }
                            else
                            {
                                OpenForSearch();

                                var typeOpen = OpenTypeNode(typ.Value, SearchLabel(typ.Key.Name, searching ? CountForSearch(map, typ.Value) : 0), treeflags);

                                DisplayGroupContextMenu(map, $"type_{typ.Key.Name}", typ.Value,
                                    CreateTypeItem(map, cats.Key, typ.Key));

                                if (typeOpen)
                                {
                                    DisplayTypeList(map, typ.Value);

                                    ImGui.TreePop();
                                }
                            }
                        }
                        else if (!searching)
                        {
                            ImGui.Text($@"   {typ.Key}");

                            // Empty, but still a type a new entry can be made of
                            DisplayGroupContextMenu(map, $"type_{typ.Key.Name}", typ.Value,
                                CreateTypeItem(map, cats.Key, typ.Key));
                        }
                    }

                    ImGui.TreePop();
                }
            }
            else if (!View.MapContentFilter.IsActive)
            {
                ImGui.Text($@"   {cats.Key.ToString()}");

                // An empty category (an MPW file with no panels…) can be given its first entry
                DisplayGroupContextMenu(map, $"cat_{cats.Key}", Enumerable.Empty<Entity>(),
                    CreateCategoryMenu(map, cats.Key, cats.Value));
            }
        }
    }

    /// <summary>
    /// A type's node, opened if it holds the Go To target
    /// </summary>
    private bool OpenTypeNode(List<MsbEntity> objects, string label, ImGuiTreeNodeFlags treeflags)
    {
        OpenIfRevealing(_revealTarget != null && objects.Any(e => e == _revealTarget));

        return ImGui.TreeNodeEx(label, treeflags);
    }

    // Lists shorter than this are drawn in full; clipping only pays off for long ones
    private const int ClipThreshold = 100;

    /// <summary>
    /// The objects of one type. Long lists are clipped, so only the visible rows are drawn (and only those
    /// update their alias names), with the goto target kept in range so the tree can scroll to it.
    /// </summary>
    private void DisplayTypeList(MapContainer map, List<MsbEntity> objects)
    {
        // The index is the object's position among all objects of its type, as used for unnamed objects' labels
        var visible = new List<(MsbEntity Entity, int Index)>(objects.Count);

        for (var i = 0; i < objects.Count; i++)
        {
            if (View.MapContentFilter.ContentFilter(map, objects[i]))
            {
                visible.Add((objects[i], i));
            }
        }

        if (visible.Count < ClipThreshold)
        {
            foreach (var (obj, index) in visible)
            {
                AliasHelper.UpdateEntityAliasName(View.Project, obj);
                MapObjectSelectable(map, obj, true, index, group: objects);
            }

            return;
        }

        var clipper = new ImGuiListClipper();
        clipper.Begin(visible.Count);

        var gotoTarget = View.ViewportSelection.GotoTreeTarget;

        if (gotoTarget != null)
        {
            var gotoIndex = visible.FindIndex(v => v.Entity == gotoTarget);

            if (gotoIndex >= 0)
            {
                clipper.IncludeItemByIndex(gotoIndex);
            }
        }

        while (clipper.Step())
        {
            for (var i = clipper.DisplayStart; i < clipper.DisplayEnd; i++)
            {
                var (obj, index) = visible[i];

                AliasHelper.UpdateEntityAliasName(View.Project, obj);
                MapObjectSelectable(map, obj, true, index, group: objects);
            }
        }

        clipper.End();
    }

    /// <summary>
    /// Handles the basic selectable entry
    /// </summary>
    private unsafe void MapObjectSelectable(MapContainer map, Entity e, bool visicon, int index = -1, bool hierarchial = false,
        IReadOnlyList<Entity> group = null)
    {
        var scale = DPI.UIScale();

        var key = $"Entry {index}";

        if (e.SupportsName)
        {
            if (e.Name != null && e.Name != "null")
            {
                key = e.Name;
            }
        }
        else if (e.WrappedObject is BTAB.Entry atlasEntry && !string.IsNullOrEmpty(atlasEntry.PartName))
        {
            key = atlasEntry.PartName;
        }
        else if (e.WrappedObject is MSLD.Area)
        {
            key = e.PrettyName;
        }
        else if (e.WrappedObject is MSLD.Edge && e.Parent != null)
        {
            key = $"Edge {e.Parent.ChildIndex(e)}";
        }
        // The entity that holds a whole navmesh file goes by the file
        else if (e.WrappedObject is NVA)
        {
            key = e == map.NavVolumeParent ? $"{map.Name}.nvva" : $"{map.Name}.nva";
        }

        // Main selectable
        if (e is MsbEntity me)
        {
            ImGui.PushID(me.Type + key);
        }
        else
        {
            ImGui.PushID(key);
        }

        var doSelect = false;
        if (_setNextFocus)
        {
            ImGui.SetItemDefaultFocus();
            _setNextFocus = false;
            doSelect = true;
        }

        var nodeopen = false;
        var padding = hierarchial ? "   " : "    ";

        var arrowKeySelect = false;

        // Visibility icon
        if (visicon)
        {
            var icon = e.EditorVisible ? Icons.Eye : Icons.EyeSlash;

            // Not placed in the Session Preview: the eye is greyed (the entry's text colour is the vanilla state's)
            var notPlaced = e.PlacementPreview != PlacementPreviewState.Placed;

            if (notPlaced)
                ImGui.PushStyleColor(ImGuiCol.Text, ImGui.GetStyle().Colors[(int)ImGuiCol.TextDisabled]);

            ImGui.PushItemFlag(ImGuiItemFlags.NoNav, true);
            ImGui.PushStyleColor(ImGuiCol.Button, Vector4.Zero);
            ImGui.PushStyleColor(ImGuiCol.ButtonHovered, Vector4.Zero);
            ImGui.PushStyleColor(ImGuiCol.ButtonActive, Vector4.Zero);
            ImGui.PushStyleColor(ImGuiCol.Border, Vector4.Zero);
            if (ImGui.Button($"{icon}##mapObject{key}{index}", DPI.InlineIconButtonSize))
            {
                // Shift+click: every object of this type in the map takes the clicked object's new state. Held,
                // not pressed, so it doesn't have to land on the frame the key went down; and over the map's whole
                // object list, as lights and some navmesh objects sit under other nodes than the root.
                if (ImGui.GetIO().KeyShift && e.WrappedObject != null)
                {
                    var newState = !e.EditorVisible;
                    var type = e.WrappedObject.GetType();
                    var targetContainer = View.Selection.GetMapContainerFromMapID(map.Name);

                    if (targetContainer != null)
                    {
                        foreach (var entry in targetContainer.Objects)
                        {
                            if (entry.WrappedObject?.GetType() == type)
                            {
                                entry.EditorVisible = newState;
                            }
                        }
                    }

                    e.EditorVisible = newState;
                }
                else
                {
                    e.EditorVisible = !e.EditorVisible;
                }

                doSelect = false;
            }
            ImGui.PopStyleColor(notPlaced ? 5 : 4);
            ImGui.PopItemFlag();
            ImGui.SameLine();

            GUI.Tooltip("Toggle visibility state of this map object.\n\nShift+click: set every object of this type in the map to the same state." +
                (notPlaced ? $"\n\n{LOC.Get("MAP_SessionPreview_Not_Placed_TT")}" : ""));
        }

        if (hierarchial && e.Children.Count > 0)
        {
            ImGuiTreeNodeFlags treeflags = ImGuiTreeNodeFlags.OpenOnArrow | ImGuiTreeNodeFlags.SpanAvailWidth;

            if(CFG.Current.MapEditor.MapEditor_MapContentList_Auto_Open_Tree)
            {
                treeflags = treeflags | ImGuiTreeNodeFlags.DefaultOpen;
            }

            if (View.ViewportSelection.GetSelection().Contains(e))
            {
                treeflags |= ImGuiTreeNodeFlags.Selected;
            }

            var vanillaColour = PushVanillaColour(e);
            nodeopen = ImGui.TreeNodeEx(e.PrettyName, treeflags);
            if (vanillaColour)
                ImGui.PopStyleColor();

            if (ImGui.IsItemHovered() && ImGui.IsMouseDoubleClicked(0))
            {
                if (e.RenderSceneMesh != null)
                {
                    View.ViewportHandler.ActiveViewport.Viewport.FrameBox(e.RenderSceneMesh.GetBounds(), new Vector3());
                }
            }
            if (ImGui.IsItemFocused())
            {
                if (InputManager.HasArrowSelection())
                {
                    doSelect = true;
                    arrowKeySelect = true;
                }
            }
        }
        else
        {
            treeImGuiId++;
            var selectableFlags = ImGuiSelectableFlags.AllowDoubleClick | ImGuiSelectableFlags.AllowOverlap;

            var displayName = key;
            var displayType = CFG.Current.MapEditor.MapEditor_MapObjectName_DisplayType;

            if (e.SupportsName && e.PrettyName != null && e.PrettyName != "null" && e.PrettyName != "")
            {
                switch (displayType)
                {
                    case MapObjectNameDisplayType.Internal:
                    case MapObjectNameDisplayType.Internal_FMG:
                    case MapObjectNameDisplayType.Internal_Community:
                    case MapObjectNameDisplayType.Internal_Community_FMG:
                        displayName = e.PrettyName;
                        break;

                    case MapObjectNameDisplayType.Community:
                    case MapObjectNameDisplayType.Community_FMG:
                        // The object's own map, as the active map can be another (X7)
                        displayName = Project.Handler.MapData.GetMapObjectName((e as MsbEntity)?.MapID ?? View.Selection.SelectedMapID, key);
                        break;
                }
            }

            var vanillaColour = PushVanillaColour(e);
            var clicked = ImGui.Selectable($"{displayName}##{treeImGuiId}", View.ViewportSelection.GetSelection().Contains(e), selectableFlags);
            if (vanillaColour)
                ImGui.PopStyleColor();

            if (clicked)
            {
                doSelect = true;

                // If double clicked frame the selection in the viewport
                if (ImGui.IsMouseDoubleClicked(ImGuiMouseButton.Left))
                {
                    if (e.RenderSceneMesh != null)
                    {
                        View.ViewportHandler.ActiveViewport.Viewport.FrameBox(e.RenderSceneMesh.GetBounds(), new Vector3());
                    }
                }
            }

            if (ImGui.IsItemFocused())
            {
                if (InputManager.HasArrowSelection())
                {
                    doSelect = true;
                    arrowKeySelect = true;
                }
            }

            switch (displayType)
            {
                case MapObjectNameDisplayType.Internal_FMG:
                case MapObjectNameDisplayType.Community_FMG:
                    var fmgName = AliasHelper.GetEntityAliasName(View.Project, e);

                    if (ImGui.IsItemVisible())
                    {
                        EntityAlias(fmgName);
                    }
                    break;

                case MapObjectNameDisplayType.Internal_Community:
                    var communityName = Project.Handler.MapData.GetMapObjectName(View.Selection.SelectedMapID, key);

                    if (ImGui.IsItemVisible())
                    {
                        EntityAlias(communityName);
                    }
                    break;

                case MapObjectNameDisplayType.Internal_Community_FMG:
                    fmgName = AliasHelper.GetEntityAliasName(View.Project, e);
                    communityName = Project.Handler.MapData.GetMapObjectName(View.Selection.SelectedMapID, key);

                    if (ImGui.IsItemVisible())
                    {
                        if (fmgName != "")
                        {
                            EntityAlias($"{communityName} [{fmgName}]");
                        }
                        else
                        {
                            EntityAlias($"{communityName}");
                        }
                    }
                    break;
            }

            DisplayMapObjectContextMenu(map, e, treeImGuiId);

        }

        if (ImGui.IsItemClicked(ImGuiMouseButton.Left))
        {
            _pendingClick = e;
        }

        if (_pendingClick == e && ImGui.IsMouseReleased(ImGuiMouseButton.Left))
        {
            if (ImGui.IsItemHovered())
            {
                doSelect = true;
            }

            _pendingClick = null;
        }

        if (hierarchial && doSelect)
        {
            if (nodeopen && !_treeOpenEntities.Contains(e) ||
                !nodeopen && _treeOpenEntities.Contains(e))
            {
                doSelect = false;
            }

            if (nodeopen && !_treeOpenEntities.Contains(e))
            {
                _treeOpenEntities.Add(e);

            }
            else if (!nodeopen && _treeOpenEntities.Contains(e))
            {
                _treeOpenEntities.Remove(e);
            }
        }

        if (View.ViewportSelection.ShouldGoto(e))
        {
            // By default, this places the item at 50% in the frame. Use 0 to place it on top.
            ImGui.SetScrollHereY();
            View.ViewportSelection.ClearGotoTarget();
        }

        // If the visibility icon wasn't clicked, perform the selection
        MsbUtils.EntitySelectionHandler(View, View.ViewportSelection, e, doSelect, arrowKeySelect, group,
            isListed: ent => View.MapContentFilter.ContentFilter(map, ent));

        // If there's children then draw them
        if (nodeopen)
        {
            HierarchyView(map, e);
            ImGui.TreePop();
        }

        ImGui.PopID();
    }

    /// <summary>
    /// Handles the setup for the heiarchical content selectables
    /// </summary>
    private void HierarchyView(MapContainer map, Entity entity)
    {
        foreach (Entity obj in entity.Children)
        {
            if (obj is Entity e)
            {
                MapObjectSelectable(map, e, true, -1, true, entity.Children);
            }
        }
    }

    private void FlatView(MapContainer map)
    {
        foreach (Entity obj in map.Objects)
        {
            if (obj is MsbEntity e)
            {
                if (View.MapContentFilter.ContentFilter(map, obj))
                {
                    MapObjectSelectable(map, e, true, group: map.Objects);
                }
            }
        }
    }
}
