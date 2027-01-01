using Havok.hk2019.hkLog.Kw;
using Hexa.NET.ImGui;
using Microsoft.Extensions.Logging;
using SoulsFormats;
using StudioCore.Editors.Common;
using StudioCore.Editors.Viewport;
using StudioCore.Keybinds;
using StudioCore.Logger;
using StudioCore.Renderer;
using StudioCore.Utilities;
using System.Numerics;
using Veldrid;
using Veldrid.Sdl2;

namespace StudioCore.Editors.MapEditor;

/// <summary>
/// Main interface for the MSB Editor.
/// </summary>
public class MapEditorScreen : EditorScreen
{
    public ProjectEntry Project;

    public MapViewHandler ViewHandler;

    public MapCommandQueue CommandQueue;
    public MapShortcuts Shortcuts;

    public ResourceListTool ResourceList;

    /// <summary>
    /// The copied map objects, shared by every view so a copy in one can be pasted in another
    /// </summary>
    public List<MsbEntity> Clipboard = new();

    /// <summary>
    /// The world matrix of each copied object's parents when it was copied, for Keep World Position on paste
    /// </summary>
    public Dictionary<MsbEntity, Matrix4x4> ClipboardParentWorlds = new();

    /// <summary>
    /// The map each copied object was copied from, for Paste into Source Map
    /// </summary>
    public Dictionary<MsbEntity, string> ClipboardSourceMaps = new();

    /// <summary>
    /// The problems that stopped the last save, for the user to fix or save past
    /// </summary>
    public MapSaveCheckWindow SaveCheckWindow;

    public MapEditorScreen(ProjectEntry project)
    {
        Project = project;

        ViewHandler = new(this, project);

        ResourceList = new();

        CommandQueue = new MapCommandQueue(this, project);
        Shortcuts = new MapShortcuts(this, project);

        SaveCheckWindow = new MapSaveCheckWindow(this, project);
        VanillaCompare = new MapVanillaCompare(project);
    }

    /// <summary>
    /// The loaded maps compared with their vanilla MSBs, for the Map Contents highlighting, Properties and the
    /// Vanilla Compare tool
    /// </summary>
    public MapVanillaCompare VanillaCompare;

    public string EditorName => "Map Editor";
    public string CommandEndpoint => "map";
    public string SaveType => "Maps";
    public string WindowName => "";
    public bool HasDocked { get; set; }

    public void OnGUI(string[] commands)
    {
        var scale = DPI.UIScale();

        var activeView = ViewHandler.ActiveView;

        Shortcuts.Monitor();
        CommandQueue.Parse(commands);

        if (ImGui.BeginMenuBar())
        {
            FileMenu();
            EditMenu();
            ViewMenu();

            if(activeView != null)
            {
                activeView.ToolView.DisplayDropdown();
            }

            if(Smithbox.Instance.CurrentBackend is RenderingBackend.OpenGL)
            {
                ImGui.Separator();

                ImGui.Text(LOC.Get("SYS_OpenGL_Viewport_Blocked"));
            }

            ImGui.EndMenuBar();
        }

        var dsid = ImGui.GetID("DockSpace_MapEdit");
        GUI.KeepDockRatios(dsid);
        ViewHandler.Docking.Apply(dsid, ViewHandler.Views.Where(e => e != null).Select(e => e.ViewIndex));
        ImGui.DockSpace(dsid, new Vector2(0, 0), ref GUI.DockGroup_MapEditor);

        ViewHandler.HandleViews(dsid);

        SaveCheckWindow.Display();
    }

    public void FileMenu()
    {
        var activeView = ViewHandler.ActiveView;

        // File
        if (ImGui.BeginMenu($"{LOC.Get("EDITOR_Menubar_Header_File")}##fileMenuHeader"))
        {
            // Save
            if (ImGui.MenuItem($"{LOC.Get("EDITOR_Menubar_Action_Save")}##saveAction", $"{InputManager.GetHint(KeybindID.Save)}"))
            {
                Save();
            }
            GUI.Tooltip(LOC.Get("EDITOR_Menubar_Action_SaveAll_TT"));

            ImGui.Separator();

            // Allow Unmodified Save
            if (ImGui.MenuItem($"{LOC.Get("EDITOR_Menubar_Allow_Unmodified_Save")}##allowUnmodifiedSave"))
            {
                CFG.Current.MapEditor.MapEditor_Allow_Unmodified_Save = !CFG.Current.MapEditor.MapEditor_Allow_Unmodified_Save;
            }
            GUI.Tooltip(LOC.Get("EDITOR_Menubar_Allow_Unmodified_Save_TT"));
            GUI.ShowActiveStatus(CFG.Current.MapEditor.MapEditor_Allow_Unmodified_Save);

            // Allow Automatic Save
            if (ImGui.MenuItem($"{LOC.Get("EDITOR_Menubar_Allow_Automatic_Save")}##allowAutomaticSave"))
            {
                CFG.Current.MapEditor.MapEditor_Allow_Automatic_Save = !CFG.Current.MapEditor.MapEditor_Allow_Automatic_Save;
            }
            GUI.Tooltip(LOC.Get("EDITOR_Menubar_Allow_Automatic_Save_TT"));
            GUI.ShowActiveStatus(CFG.Current.MapEditor.MapEditor_Allow_Automatic_Save);

            ImGui.Separator();

            // Check Maps Before Saving
            if (ImGui.MenuItem($"{LOC.Get("MAP_SaveCheck_Menu_Enabled")}##saveCheckEnabled"))
            {
                CFG.Current.MapEditor.MapEditor_SaveCheck_Enabled = !CFG.Current.MapEditor.MapEditor_SaveCheck_Enabled;
            }
            GUI.Tooltip(LOC.Get("MAP_SaveCheck_Menu_Enabled_TT"));
            GUI.ShowActiveStatus(CFG.Current.MapEditor.MapEditor_SaveCheck_Enabled);

            // Stop on Warnings
            if (ImGui.MenuItem($"{LOC.Get("MAP_SaveCheck_Menu_Stop_On_Warnings")}##saveCheckWarnings", "", false,
                CFG.Current.MapEditor.MapEditor_SaveCheck_Enabled))
            {
                CFG.Current.MapEditor.MapEditor_SaveCheck_Stop_On_Warnings = !CFG.Current.MapEditor.MapEditor_SaveCheck_Stop_On_Warnings;
            }
            GUI.Tooltip(LOC.Get("MAP_SaveCheck_Menu_Stop_On_Warnings_TT"));
            GUI.ShowActiveStatus(CFG.Current.MapEditor.MapEditor_SaveCheck_Stop_On_Warnings);

            // Show the last report
            if (ImGui.MenuItem($"{LOC.Get("MAP_SaveCheck_Menu_Check_Now")}##saveCheckNow"))
            {
                var maps = Project.Handler.MapData.PrimaryBank.Maps.Values
                    .Select(w => w.MapContainer)
                    .Where(m => m != null)
                    .ToList();

                SaveCheckWindow.Open(MapCheck.Run(Project, maps), maps);
            }
            GUI.Tooltip(LOC.Get("MAP_SaveCheck_Menu_Check_Now_TT"));

            ImGui.EndMenu();
        }
    }

    public void EditMenu()
    {
        var activeView = ViewHandler.ActiveView;

        // Edit
        if (ImGui.BeginMenu($"{LOC.Get("EDITOR_Menubar_Header_Edit")}##editMenuHeader"))
        {
            if (activeView != null)
            {
                var canUndo = activeView.ViewportActionManager.CanUndo();
                var canRedo = activeView.ViewportActionManager.CanRedo();

                // Undo (greyed out when there is nothing to undo)
                if (ImGui.MenuItem($"{LOC.Get("EDITOR_Menubar_Action_Undo")}##undoAction", $"{InputManager.GetHint(KeybindID.Undo)} / {InputManager.GetHint(KeybindID.Undo_Repeat)}", false, canUndo))
                {
                    if (activeView.ViewportActionManager.CanUndo())
                    {
                        activeView.ViewportActionManager.UndoAction();
                    }
                }

                // Named only on hover, as naming a large step looks through all of it
                if (canUndo && ImGui.IsItemHovered())
                {
                    GUI.Tooltip(LOC.Get("MAP_History_Menu_Undo_TT", MapHistory.Describe(activeView.ViewportActionManager.PeekUndoAction())));
                }

                // Undo All
                if (ImGui.MenuItem($"{LOC.Get("EDITOR_Menubar_Action_Undo_All")}##undoAllAction", "", false, canUndo))
                {
                    if (activeView.ViewportActionManager.CanUndo())
                    {
                        activeView.ViewportActionManager.UndoAllAction();
                    }
                }

                // Redo
                if (ImGui.MenuItem($"{LOC.Get("EDITOR_Menubar_Action_Redo")}##redoAction", $"{InputManager.GetHint(KeybindID.Redo)} / {InputManager.GetHint(KeybindID.Redo_Repeat)}", false, canRedo))
                {
                    if (activeView.ViewportActionManager.CanRedo())
                    {
                        activeView.ViewportActionManager.RedoAction();
                    }
                }

                if (canRedo && ImGui.IsItemHovered())
                {
                    GUI.Tooltip(LOC.Get("MAP_History_Menu_Redo_TT", MapHistory.Describe(activeView.ViewportActionManager.PeekRedoAction())));
                }

                // History: opens the tool that lists the steps
                if (ImGui.MenuItem($"{LOC.Get("MAP_History_Menu_History")}##historyAction"))
                {
                    CFG.Current.Interface.Interface_MapEditor_ToolWindow = true;

                    activeView.HistoryTool.FocusOnNextDraw = true;
                }
                GUI.Tooltip(LOC.Get("MAP_History_Menu_History_TT"));

                ImGui.Separator();

                // Copy, Paste (N objects) and Paste Into
                activeView.DuplicateToMapAction.OnClipboardMenu();

                ImGui.Separator();

                activeView.DuplicateAction.OnMenu();
                activeView.DeleteAction.OnMenu();
                activeView.TranslateAction.OnMenu();
                activeView.RotateAction.OnMenu();
                activeView.ScrambleAction.OnMenu();
                activeView.ReplicateAction.OnMenu();

                ImGui.Separator();

                activeView.CreateAction.OnMenu();
                activeView.DuplicateToMapAction.OnMenu();
                activeView.MoveToMapAction.OnMenu();

                ImGui.Separator();

                activeView.GotoAction.OnMenu();
                activeView.FrameAction.OnMenu();
                activeView.PullToCameraAction.OnMenu();
                activeView.SnapToFloorAction.OnMenu();

                ImGui.Separator();

                activeView.ReorderAction.OnMenu();

                ImGui.Separator();

                activeView.EditorVisibilityAction.OnMenu();
                activeView.GameVisibilityAction.OnMenu();
            }

            ImGui.EndMenu();
        }
    }

    public void ViewMenu()
    {
        // View
        if (ImGui.BeginMenu($"{LOC.Get("EDITOR_Menubar_Header_View")}##viewMenuHeader"))
        {
            DockLayout.ResetLayoutMenuItem();

            // Individual Windows
            if (ImGui.MenuItem($"{LOC.Get("EDITOR_Options_EditorDisplay_Action_Windows")}##windows"))
            {
                CFG.Current.Interface.Interface_MapEditor_EditorDisplayType = EditorDisplayType.Windows;
            }
            GUI.Tooltip(LOC.Get("EDITOR_Options_EditorDisplay_Action_Windows_TT"));
            GUI.ShowActiveStatus(CFG.Current.Interface.Interface_MapEditor_EditorDisplayType == EditorDisplayType.Windows);

            // Tabbed Panels
            if (ImGui.MenuItem($"{LOC.Get("EDITOR_Options_EditorDisplay_Action_TabbedPanels")}##tabbedPanels"))
            {
                CFG.Current.Interface.Interface_MapEditor_EditorDisplayType = EditorDisplayType.TabbedPanels;
            }
            GUI.Tooltip(LOC.Get("EDITOR_Options_EditorDisplay_Action_TabbedPanels_TT"));
            GUI.ShowActiveStatus(CFG.Current.Interface.Interface_MapEditor_EditorDisplayType == EditorDisplayType.TabbedPanels);

            ImGui.Separator();

            // Tools
            if (ImGui.MenuItem($"{LOC.Get("MAP_View_Toggle_Tools")}##toolsToggle"))
            {
                CFG.Current.Interface.Interface_MapEditor_ToolWindow = !CFG.Current.Interface.Interface_MapEditor_ToolWindow;
            }
            GUI.ShowActiveStatus(CFG.Current.Interface.Interface_MapEditor_ToolWindow);

            // Map Information
            if (Project.Descriptor.ProjectType is ProjectType.ER or ProjectType.NR)
            {
                if (ImGui.MenuItem($"{LOC.Get("MAP_MapInfo_Window_Title")}##mapInformationToggle"))
                {
                    CFG.Current.Interface.Interface_MapEditor_MapInformation = !CFG.Current.Interface.Interface_MapEditor_MapInformation;
                }
                GUI.Tooltip(LOC.Get("MAP_MapInfo_Open_TT", InputManager.GetHint(KeybindID.MapEditor_Toggle_World_Map_Menu)));
                GUI.ShowActiveStatus(CFG.Current.Interface.Interface_MapEditor_MapInformation);
            }

            ImGui.Separator();

            ViewHandler.DisplayMenu();

            ImGui.Separator();

            var activeView = ViewHandler.ActiveView;

            if(activeView != null)
            {
                activeView.ViewportHandler.DisplayMenu();
            }

            ImGui.EndMenu();
        }
    }

    public void QuickActionBar()
    {
        var activeView = ViewHandler.ActiveView;

        if (activeView == null)
            return;

        activeView?.BasicFilters.QuickActionBar();
    }

    public void FilterMenu()
    {
        var activeView = ViewHandler.ActiveView;

        if (activeView == null)
            return;

        var validViewportState = activeView.ViewportHandler.ActiveViewport.RenderScene != null &&
             activeView.ViewportHandler.ActiveViewport.Viewport is VulkanViewport;

        // General Filters
        if (ImGui.BeginMenu($"{LOC.Get("MAP_Filter_Header")}##filtersMenuHeader", validViewportState))
        {
            activeView.BasicFilters.Display();

            ImGui.Separator();

            // Region Filters
            if (ImGui.BeginMenu($"{LOC.Get("MAP_Filter_Header_Region_Visibility")}##regionVisibilityHeader", validViewportState))
            {
                activeView.RegionFilters.DisplayOptions();

                ImGui.EndMenu();
            }

            ImGui.EndMenu();
        }

        // Filter Presets
        if (ImGui.BeginMenu($"{LOC.Get("MAP_Filter_Header_FilterPresets")}##filterPresetsMenuHeader"))
        {
            if (ImGui.MenuItem(CFG.Current.Viewport.Viewport_Filter_Preset_1.Name))
            {
                activeView.ViewportHandler.ActiveViewport.RenderScene.DrawFilter = CFG.Current.Viewport.Viewport_Filter_Preset_1.Filters;

                activeView.BasicFilters.StoreFilterState();
                activeView.DelayPicking();
            }

            if (ImGui.MenuItem(CFG.Current.Viewport.Viewport_Filter_Preset_2.Name))
            {
                activeView.ViewportHandler.ActiveViewport.RenderScene.DrawFilter = CFG.Current.Viewport.Viewport_Filter_Preset_2.Filters;

                activeView.BasicFilters.StoreFilterState();
                activeView.DelayPicking();
            }

            if (ImGui.MenuItem(CFG.Current.Viewport.Viewport_Filter_Preset_3.Name))
            {
                activeView.ViewportHandler.ActiveViewport.RenderScene.DrawFilter = CFG.Current.Viewport.Viewport_Filter_Preset_3.Filters;

                activeView.BasicFilters.StoreFilterState();
                activeView.DelayPicking();
            }

            if (ImGui.MenuItem(CFG.Current.Viewport.Viewport_Filter_Preset_4.Name))
            {
                activeView.ViewportHandler.ActiveViewport.RenderScene.DrawFilter = CFG.Current.Viewport.Viewport_Filter_Preset_4.Filters;

                activeView.BasicFilters.StoreFilterState();
                activeView.DelayPicking();
            }

            if (ImGui.MenuItem(CFG.Current.Viewport.Viewport_Filter_Preset_5.Name))
            {
                activeView.ViewportHandler.ActiveViewport.RenderScene.DrawFilter = CFG.Current.Viewport.Viewport_Filter_Preset_5.Filters;

                activeView.BasicFilters.StoreFilterState();
                activeView.DelayPicking();
            }

            if (ImGui.MenuItem(CFG.Current.Viewport.Viewport_Filter_Preset_6.Name))
            {
                activeView.ViewportHandler.ActiveViewport.RenderScene.DrawFilter = CFG.Current.Viewport.Viewport_Filter_Preset_6.Filters;

                activeView.BasicFilters.StoreFilterState();
                activeView.DelayPicking();
            }

            ImGui.EndMenu();
        }

        // Collision Filters
        if (ImGui.BeginMenu($"{LOC.Get("MAP_Filter_Header_Collision_Visibility")}##collisionVisibilityHeader", validViewportState))
        {
            CollisionMenu();

            ImGui.EndMenu();
        }

        // Patrol Routes
        if (activeView.PatrolDrawManager.IsSupported())
        {
            if (ImGui.BeginMenu($"{LOC.Get("MAP_Filter_Header_Patrol_Route_Visibility")}##patrolRouteVisibilityHeader", validViewportState))
            {
                ImGui.Checkbox($"{LOC.Get("MAP_Filter_Header_Patrol_Route_Visibility_Action_Display")}##displayPatrolRoutes", ref activeView.PatrolDrawManager.DisplayRoutes);

                if (ImGui.IsItemDeactivatedAfterEdit())
                {
                    if (activeView.PatrolDrawManager.DisplayRoutes)
                    {
                        activeView.PatrolDrawManager.Generate();
                    }
                    else
                    {
                        activeView.PatrolDrawManager.Clear();
                    }
                }
                GUI.Tooltip(LOC.Get("MAP_Filter_Header_Patrol_Route_Visibility_Action_Display_TT"));

                ImGui.EndMenu();
            }
        }
    }

    public void CollisionMenu()
    {
        var activeView = ViewHandler.ActiveView;

        if (activeView == null)
            return;

        var validViewportState = activeView.ViewportHandler.ActiveViewport.RenderScene != null &&
            activeView.ViewportHandler.ActiveViewport.Viewport is VulkanViewport;

        var bank = activeView.HavokCollisionBank;

        // Low Collision
        ImGui.Checkbox($"{LOC.Get("MAP_Collision_Header_Low")}##lowCollisionToggle", ref CFG.Current.MapEditor.MapEditor_Display_Low_Collision);
        if(ImGui.IsItemDeactivatedAfterEdit())
        {
            bank.ToggleCollisionType(HavokCollisionType.Low);
        }
        GUI.Tooltip(LOC.Get($"MAP_Collision_Header_Low_TT"));


        // High Collision
        ImGui.Checkbox($"{LOC.Get("MAP_Collision_Header_High")}##highCollisionToggle", ref CFG.Current.MapEditor.MapEditor_Display_High_Collision);
        if (ImGui.IsItemDeactivatedAfterEdit())
        {
            bank.ToggleCollisionType(HavokCollisionType.High);
        }
        GUI.Tooltip(LOC.Get($"MAP_Collision_Header_High_TT"));

        // Fall Collision
        ImGui.Checkbox($"{LOC.Get("MAP_Collision_Header_Fall_Protection")}##fallCollisionToggle", ref CFG.Current.MapEditor.MapEditor_Display_FallProtection_Collision);
        if (ImGui.IsItemDeactivatedAfterEdit())
        {
            bank.ToggleCollisionType(HavokCollisionType.FallProtection);
        }
        GUI.Tooltip(LOC.Get($"MAP_Collision_Header_Fall_Protection_TT"));
    }

    public void Draw(GraphicsDevice device, CommandList cl)
    {
        if (ViewHandler.ViewToClose == null)
        {
            foreach (var view in ViewHandler.Views)
            {
                // A viewport behind another tab of its dock node (Map Data) isn't Visible, so isn't drawn
                if (view == null)
                    continue;

                foreach(var viewport in view.ViewportHandler.Viewports)
                {
                    if (viewport == null)
                        continue;

                    if (viewport.Viewport is VulkanViewport vulkanViewport)
                    {
                        if (vulkanViewport.Visible)
                        {
                            vulkanViewport.Draw(device, cl);
                        }
                    }
                }
            }
        }

        // Done here so we don't mutate the list during drawing
        if(ViewHandler.ViewToClose != null)
        {
            ViewHandler.RemoveView(ViewHandler.ViewToClose);

            ViewHandler.ViewToClose = null;
        }
    }

    /// <summary>
    /// Starts each view's queued map loads and applies the selections finished loads asked for. Called every frame on
    /// the UI thread by the project, whichever editor is shown, so a load batch carries on while the user works in
    /// another editor.
    /// </summary>
    public void ProcessLoadQueues()
    {
        if (ViewHandler?.Views == null)
            return;

        foreach (var view in ViewHandler.Views)
        {
            view?.Universe?.ProcessLoadQueue();
        }
    }

    public void Update(float dt)
    {
        var activeView = ViewHandler.ActiveView;

        if (activeView == null)
            return;

        activeView.ViewportWindow.Update(dt);

        // The irradiance volumes of every loaded map, shared by all views, with the bakes of the menu or of the
        // map lighting's time of day
        var loadedMaps = activeView.Project.Handler.MapData.PrimaryBank.Maps.Values
            .Select(w => w.MapContainer)
            .Where(m => m != null && m.LoadState == MapListType.Loaded)
            .ToList();

        // Editor mode draws fullbright and reads no volumes (SceneRenderPipeline), so the table is only rebuilt in Game
        // mode; its first frame back rebuilds it before anything is drawn. Nor with Game mode reduced to the map's
        // lights (GparamProfile.MapLightsOnly), which reads none either.
        var mapLightsOnly = RenderMode.MapLightsOnly;

        if (RenderMode.IsGame && !mapLightsOnly)
        {
            var (bake, blendBake, blendRatio) = activeView.IrradianceVolumeBank.ResolveBakes(loadedMaps);

            activeView.IrradianceVolumeBank.UpdateGpuTable(loadedMaps, bake, blendBake, blendRatio);
        }

        // The sun and exposure of the loaded maps' GPARAMs, shared by all views; for Demon's Souls, of their DrawParam
        SceneRenderer.MapLighting = activeView.DrawParamLightingBank.CanUse()
            ? activeView.DrawParamLightingBank.ResolveForViewport(loadedMaps)
            : activeView.GparamLightingBank.ResolveForViewport(loadedMaps);

        // Demon's Souls' parts lit by the LightBank rows of their own LightIDs, as lighting sets 1 onwards of each view
        // (SceneRenderPipeline.SceneLightingBuffer), named by each part's instance (InstanceData.LightingSet)
        SceneRenderer.MapLightSets = activeView.DrawParamLightingBank.CanUse()
            ? activeView.DrawParamLightingBank.UpdatePartLighting(loadedMaps, SceneRenderer.MapLighting)
            : Array.Empty<GparamLighting>();

        // DS3's lightmaps of the map pieces, with the lighting's Dominant Light Map values. The shader reads a piece's
        // lightmap whatever the lighting, so with Game mode reduced to the map's lights the pieces let theirs go.
        activeView.Project.Handler.MapData.DolLightmapBank?.Update(
            mapLightsOnly ? Array.Empty<MapContainer>() : loadedMaps, SceneRenderer.MapLighting);

        // The fog volumes follow the same GPARAM file, weather and time of day
        activeView.FogVolumeBank.Update(loadedMaps);

        // Throw any exceptions that ocurred during async map loading, in any view.
        // Cleared before throwing so a handled exception is not rethrown every frame.
        foreach (var view in ViewHandler.Views)
        {
            var loadException = view?.Universe.LoadMapExceptions;

            if (loadException != null)
            {
                view.Universe.LoadMapExceptions = null;
                loadException.Throw();
            }

            view?.HavokCollisionBank.UpdateObjectCollision(view.ViewportHandler.ActiveViewport.RenderScene.DrawFilter);
            view?.PrefabTool.Update();
            view?.CreateAction.MassCreate.Update();
            view?.CreateAction.Update();
        }

        // The bank is shared by all views, so grass stays built while any of them displays it
        var showGrass = ViewHandler.Views.Any(view => view != null &&
            view.ViewportHandler.ActiveViewport.RenderScene.DrawFilter.HasFlag(RenderFilter.Grass));

        ViewHandler.ActiveView?.GrassBank.Update(showGrass);

        // Same as the above
        var showEdgePoints = ViewHandler.Views.Any(view => view != null &&
            view.ViewportHandler.ActiveViewport.RenderScene.DrawFilter.HasFlag(RenderFilter.EdgePoint));

        ViewHandler.ActiveView?.EdgeBank.Update(showEdgePoints);

        // Same as the above
        var showWalls = ViewHandler.Views.Any(view => view != null &&
            view.ViewportHandler.ActiveViewport.RenderScene.DrawFilter.HasFlag(RenderFilter.Wall));

        ViewHandler.ActiveView?.WallBank.Update(showWalls);
    }

    public void EditorResized(Sdl2Window window, GraphicsDevice device)
    {
        var activeView = ViewHandler.ActiveView;

        if (activeView == null)
            return;

        activeView.ViewportWindow.EditorResized(window, device);
    }

    public bool InputCaptured()
    {
        var activeView = ViewHandler.ActiveView;

        if (activeView == null)
            return false;

        return activeView.ViewportWindow.InputCaptured();
    }

    /// <summary>Compresses and writes the saved MSBs in the background (polled by ProjectEntry)</summary>
    public BackgroundSave Saves { get; } = new();

    /// <param name="autoSave">An autosave: skipped unless allowed, and it opens no windows</param>
    /// <param name="skipCheck">Save without the save check, as Save Anyway does</param>
    /// <param name="wait">Return once the files are written, rather than writing the MSBs in the background</param>
    public void Save(bool autoSave = false, bool skipCheck = false, bool wait = false)
    {
        // An autosave can wait for the next one
        if (autoSave && Saves.IsWriting)
            return;

        var activeView = ViewHandler.ActiveView;

        if (activeView == null)
            return;

        // The save check: problems in the maps about to be written are listed in the Save Check window, and
        // nothing is saved if any of them stops the save. Autosaves keep their old behaviour (U10).
        if (!autoSave && !skipCheck && CFG.Current.MapEditor.MapEditor_SaveCheck_Enabled)
        {
            var maps = GetMapsToSave();
            var issues = MapCheck.Run(Project, maps);

            if (MapCheck.StopsSave(issues, CFG.Current.MapEditor.MapEditor_SaveCheck_Stop_On_Warnings))
            {
                SaveCheckWindow.Open(issues, maps);
                Smithbox.Log(this, LOC.Get("MAP_SaveCheck_Log_Stopped", issues.Count(i => i.Severity is MapCheckSeverity.Error),
                    issues.Count(i => i.Severity is MapCheckSeverity.Warning)), LogLevel.Warning);
                return;
            }

            // Nothing stops this save, so an open report is out of date
            SaveCheckWindow.Close();
        }

        try
        {
            // Saves the modified files of all loaded maps, including their collision and navmesh binders
            if (autoSave && CFG.Current.MapEditor.MapEditor_Allow_Automatic_Save || !autoSave)
            {
                activeView.Universe.SaveAllMaps(autoSave);

                // Load list, entry file list, parts token ID list and AI thread info edits are kept per view, so each view's are saved
                foreach (var view in ViewHandler.Views)
                {
                    view.LoadListTool.SaveModified();
                    view.EntryFileListTool.SaveModified();
                    view.PartsTokenIdListTool.SaveModified();
                    view.AiThreadInfoTool.SaveModified();
                    view.WorldMapTool.MapInfo.Bank.SaveModified();
                }
            }
        }
        catch (SavingFailedException e)
        {
            if (autoSave || CrashRecovery.Active)
            {
                // No dialog for an autosave: it would reappear every interval until the problem is fixed.
                // The map is marked in the Map List instead (MapContainer.SaveError).
                Smithbox.Log(this, LOC.Get("MAP_Autosave_Failed", e.Message), LogLevel.Error, LogPriority.Normal, e.Wrapped);
            }
            else
            {
                HandleSaveException(e);
            }
        }

        if (wait)
            Saves.Finish();

        // Save the configuration JSONs
        Smithbox.Instance.SaveConfiguration();
    }


    public List<string> GetUnsavedFiles()
    {
        // A save that has just been written still lists its maps until it is completed
        Saves.Poll();

        var files = new List<string>();

        var bank = Project.Handler.MapData?.PrimaryBank;

        if (bank != null)
        {
            files.AddRange(bank.Maps.Values
                .Select(w => w.MapContainer)
                .Where(m => m != null && m.HasUnsavedChanges)
                .Select(m => m.Name));
        }

        // Kept per view, like the save that writes them
        foreach (var view in ViewHandler.Views)
        {
            if (view == null)
                continue;

            if (view.LoadListTool?.HasModifiedFiles == true)
                files.Add(LOC.Get("UNSAVED_Map_Load_List"));

            if (view.EntryFileListTool?.HasModifiedFiles == true)
                files.Add(LOC.Get("UNSAVED_Map_Entry_File_List"));

            if (view.PartsTokenIdListTool?.HasModifiedFiles == true)
                files.Add(LOC.Get("UNSAVED_Map_Parts_Token_ID_List"));

            if (view.AiThreadInfoTool?.HasModifiedFiles == true)
                files.Add(LOC.Get("UNSAVED_Map_AI_Thread_Info"));
        }

        return files.Distinct().ToList();
    }

    public void SaveUnsaved()
    {
        // From the unsaved changes prompt when exiting or closing the project, which can't wait for the Save
        // Check window; a failure still shows the save-failure dialog. Finished on return: after a crash, no later
        // frame would complete it.
        Save(skipCheck: true, wait: true);
    }

    /// <summary>
    /// The loaded maps whose MSB a save will write: those with MSB edits, or all of them when unmodified saves
    /// are allowed. Shared by every view, like the save.
    /// </summary>
    public List<MapContainer> GetMapsToSave()
    {
        return Project.Handler.MapData.PrimaryBank.Maps.Values
            .Select(w => w.MapContainer)
            .Where(m => m != null && m.LoadState is MapListType.Loaded &&
                (CFG.Current.MapEditor.MapEditor_Allow_Unmodified_Save || m.IsDirty(MapFileType.MSB)))
            .ToList();
    }

    public void HandleSaveException(SavingFailedException e)
    {
        var activeView = ViewHandler.ActiveView;

        if (activeView == null)
            return;

        if (e.Wrapped is MSB.MissingReferenceException eRef)
        {
            Smithbox.Log(this, e.Message,
                LogLevel.Error, LogPriority.Normal, e.Wrapped);

            // The object holding the reference, and the fields that hold the missing name
            Entity referrer = Project.Handler.MapData.PrimaryBank.Maps.Values
                .Select(w => w.MapContainer)
                .Where(m => m != null)
                .SelectMany(m => m.Objects)
                .FirstOrDefault(o => o.WrappedObject == eRef.Referrer);

            if (referrer == null)
            {
                Smithbox.LogError(this, LOC.Get("MAP_SaveException_Error_MapEntity", eRef.Referrer.Name));
                return;
            }

            var slots = MsbReferences.GetSlots(referrer).Where(s => s.Value == eRef.ReferreeName).ToList();
            var fields = slots.Count > 0 ? string.Join(", ", slots.Select(s => s.FieldName)) : "?";

            DialogResult result = PlatformUtils.Instance.MessageBox(
                LOC.Get("MAP_SaveException_Missing_Reference", referrer.Name, fields, eRef.ReferreeName),
                LOC.Get("MAP_SaveException_Error_Log_Title"),
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Error);

            // The object's undo history and selection belong to the view that loaded its map
            var ownerView = (referrer.Container as MapContainer)?.OwnerView ?? activeView;

            if (result == DialogResult.Yes && slots.Count > 0)
            {
                ownerView.ViewportActionManager.ExecuteAction(new ClearReferencesAction(slots));
                Smithbox.Log(this, LOC.Get("MAP_SaveException_Reference_Cleared", referrer.Name, fields));
            }
            else if (result == DialogResult.No || (result == DialogResult.Yes && slots.Count == 0))
            {
                ownerView.ViewportSelection.ClearSelection();
                ownerView.ViewportSelection.AddSelection(referrer);

                ownerView.FrameAction.ApplyViewportFrame();
            }
        }
        else
        {
            Smithbox.Log(this, e.Message,
                LogLevel.Error, LogPriority.High, e.Wrapped);
        }
    }

    /// <summary>
    /// Back / Forward: the one part, region or event selected in the active view (map/select/{map}/{name}/{type}),
    /// else the loaded map shown in the content tree (map/load/{map}, which selects its root)
    /// </summary>
    public EditorLocation CurrentLocation()
    {
        var view = ViewHandler?.ActiveView;
        if (view == null)
            return null;

        var selection = view.ViewportSelection?.GetSelection();

        if (selection is { Count: 1 } && selection.First() is MsbEntity ent &&
            ent.Container is MapContainer container && !string.IsNullOrEmpty(container.Name))
        {
            if (ent.Type is MsbEntityType.Part or MsbEntityType.Region or MsbEntityType.Event &&
                !string.IsNullOrEmpty(ent.Name))
            {
                return new EditorLocation(["map", "select", container.Name, ent.Name, ent.Type.ToString()],
                    $"{container.Name} · {ent.Name}");
            }

            return new EditorLocation(["map", "load", container.Name], container.Name);
        }

        // Only a loaded map: Back shouldn't start loading one that was merely picked in the list
        var mapID = view.Selection?.SelectedMapContainer?.Name;
        if (string.IsNullOrEmpty(mapID))
            return null;

        return new EditorLocation(["map", "load", mapID], mapID);
    }
}
