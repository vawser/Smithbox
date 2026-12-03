using Hexa.NET.ImGui;
using SoulsFormats;
using StudioCore.Application;
using StudioCore.Renderer;

namespace StudioCore.Editors.MapEditor;

public class BasicFilters
{
    private MapEditorView View;

    public BasicFilters(MapEditorView view)
    {
        View = view;

        // On setup, set the filters from the CFG vars so we can persist these filters between sessions.
        // Each is set outright rather than toggled, as the stored filter may not agree with the CFG vars.
        var scene = View.ViewportHandler.ActiveViewport.RenderScene;

        scene.SetDrawFilter(RenderFilter.MapPiece, CFG.Current.MapEditor.MapEditor_BasicFilter_MapPiece);
        scene.SetDrawFilter(RenderFilter.Object, CFG.Current.MapEditor.MapEditor_BasicFilter_Object);
        scene.SetDrawFilter(RenderFilter.Character, CFG.Current.MapEditor.MapEditor_BasicFilter_Character);
        scene.SetDrawFilter(RenderFilter.DummyEnemy, CFG.Current.MapEditor.MapEditor_BasicFilter_DummyEnemy);
        scene.SetDrawFilter(RenderFilter.DummyAsset, CFG.Current.MapEditor.MapEditor_BasicFilter_DummyAsset);
        scene.SetDrawFilter(RenderFilter.Region, CFG.Current.MapEditor.MapEditor_BasicFilter_Region);
        scene.SetDrawFilter(RenderFilter.Light, CFG.Current.MapEditor.MapEditor_BasicFilter_Light);
        scene.SetDrawFilter(RenderFilter.Collision, CFG.Current.MapEditor.MapEditor_BasicFilter_Collision);
        scene.SetDrawFilter(RenderFilter.ConnectCollision, CFG.Current.MapEditor.MapEditor_BasicFilter_ConnectCollision);
        scene.SetDrawFilter(RenderFilter.ObjectCollision, CFG.Current.MapEditor.MapEditor_BasicFilter_ObjectCollision);
        scene.SetDrawFilter(RenderFilter.Grass, CFG.Current.MapEditor.MapEditor_BasicFilter_Grass);
        scene.SetDrawFilter(RenderFilter.EdgePoint, CFG.Current.MapEditor.MapEditor_BasicFilter_EdgePoint);
        scene.SetDrawFilter(RenderFilter.Wall, CFG.Current.MapEditor.MapEditor_BasicFilter_Wall);
        // The old navmesh drawing is always hidden at startup: the Navmeshes filter shows the Navigation tool's overlay instead
        scene.SetDrawFilter(RenderFilter.Navmesh, false);
        scene.SetDrawFilter(RenderFilter.NavVolume, CFG.Current.MapEditor.MapEditor_BasicFilter_NavVolume);
        scene.SetDrawFilter(RenderFilter.SpeedTree, CFG.Current.MapEditor.MapEditor_BasicFilter_SpeedTree);
        scene.SetDrawFilter(RenderFilter.AutoInvade, CFG.Current.MapEditor.MapEditor_BasicFilter_InvasionPoint);
        scene.SetDrawFilter(RenderFilter.MultiPlayerWall, CFG.Current.MapEditor.MapEditor_BasicFilter_MultiPlayerWall);
        scene.SetDrawFilter(RenderFilter.MapLimit, CFG.Current.MapEditor.MapEditor_BasicFilter_MapLimit);
        scene.SetDrawFilter(RenderFilter.FogVolume, CFG.Current.MapEditor.MapEditor_BasicFilter_FogVolume);
    }

    /// <summary>
    /// Store the current filters in the CFG vars. Call this after any change to the draw filter, from any UI,
    /// so the stored state is always the shown state.
    /// </summary>
    public void StoreFilterState()
    {
        var filter = View.ViewportHandler.ActiveViewport.RenderScene.DrawFilter;

        CFG.Current.MapEditor.MapEditor_BasicFilter_MapPiece = filter.HasFlag(RenderFilter.MapPiece);
        CFG.Current.MapEditor.MapEditor_BasicFilter_Object = filter.HasFlag(RenderFilter.Object);
        CFG.Current.MapEditor.MapEditor_BasicFilter_Character = filter.HasFlag(RenderFilter.Character);
        CFG.Current.MapEditor.MapEditor_BasicFilter_DummyEnemy = filter.HasFlag(RenderFilter.DummyEnemy);
        CFG.Current.MapEditor.MapEditor_BasicFilter_DummyAsset = filter.HasFlag(RenderFilter.DummyAsset);
        CFG.Current.MapEditor.MapEditor_BasicFilter_Region = filter.HasFlag(RenderFilter.Region);
        CFG.Current.MapEditor.MapEditor_BasicFilter_Light = filter.HasFlag(RenderFilter.Light);
        CFG.Current.MapEditor.MapEditor_BasicFilter_Collision = filter.HasFlag(RenderFilter.Collision);
        CFG.Current.MapEditor.MapEditor_BasicFilter_ConnectCollision = filter.HasFlag(RenderFilter.ConnectCollision);
        CFG.Current.MapEditor.MapEditor_BasicFilter_ObjectCollision = filter.HasFlag(RenderFilter.ObjectCollision);
        CFG.Current.MapEditor.MapEditor_BasicFilter_Grass = filter.HasFlag(RenderFilter.Grass);
        CFG.Current.MapEditor.MapEditor_BasicFilter_EdgePoint = filter.HasFlag(RenderFilter.EdgePoint);
        CFG.Current.MapEditor.MapEditor_BasicFilter_Wall = filter.HasFlag(RenderFilter.Wall);
        CFG.Current.MapEditor.MapEditor_BasicFilter_NavVolume = filter.HasFlag(RenderFilter.NavVolume);
        CFG.Current.MapEditor.MapEditor_BasicFilter_SpeedTree = filter.HasFlag(RenderFilter.SpeedTree);
        CFG.Current.MapEditor.MapEditor_BasicFilter_InvasionPoint = filter.HasFlag(RenderFilter.AutoInvade);
        CFG.Current.MapEditor.MapEditor_BasicFilter_MultiPlayerWall = filter.HasFlag(RenderFilter.MultiPlayerWall);
        CFG.Current.MapEditor.MapEditor_BasicFilter_MapLimit = filter.HasFlag(RenderFilter.MapLimit);
        CFG.Current.MapEditor.MapEditor_BasicFilter_FogVolume = filter.HasFlag(RenderFilter.FogVolume);

        CFG.Current.MapEditor.LastSceneFilter = filter;
    }

    private void ViewportFilterEntry(string name, string desc, RenderFilter type)
    {
        var ticked = View.ViewportHandler.ActiveViewport.RenderScene.DrawFilter.HasFlag(type);

        ImGui.Checkbox(LOC.Get(name), ref ticked);
        if(ImGui.IsItemDeactivatedAfterEdit())
        {
            View.ViewportHandler.ActiveViewport.RenderScene.ToggleDrawFilter(type);
            StoreFilterState();
        }

        GUI.Tooltip(LOC.Get(desc));
    }

    private void NavmeshFilterEntry(string name, string desc)
    {
        var ticked = View.NavigationTool.IsOverlayShown;

        ImGui.Checkbox(LOC.Get(name), ref ticked);
        if (ImGui.IsItemDeactivatedAfterEdit())
        {
            View.NavigationTool.SetOverlayShown(!View.NavigationTool.IsOverlayShown);
        }

        GUI.Tooltip(LOC.Get(desc));
    }

    public void Display()
    {
        // Map Pieces
        ViewportFilterEntry($"MAP_Filters_Map_Pieces_Title", "MAP_Filters_Map_Pieces_TT", RenderFilter.MapPiece);

        // Assets/Objects
        if (View.Project.Descriptor.ProjectType is ProjectType.ER
            or ProjectType.AC6
            or ProjectType.NR
            or ProjectType.DB_NT
            or ProjectType.DB)
        {
            ViewportFilterEntry($"MAP_Filters_Assets_Title", "MAP_Filters_Assets_TT", RenderFilter.Object);
        }
        else
        {
            ViewportFilterEntry($"MAP_Filters_Objects_Title", "MAP_Filters_Objects_TT", RenderFilter.Object);
        }

        // Character
        ViewportFilterEntry($"MAP_Filters_Characters_Title", "MAP_Filters_Characters_TT", RenderFilter.Character);

        if (View.Project.Descriptor.ProjectType is not (ProjectType.DS2 or ProjectType.DS2S))
        {
            // Dummy Enemy
            ViewportFilterEntry($"MAP_Filters_Dummy_Enemies_Title", "MAP_Filters_Dummy_Enemies_TT", RenderFilter.DummyEnemy);

            // Dummy Assets/Objects
            if (View.Project.Descriptor.ProjectType is ProjectType.ER
                or ProjectType.AC6
                or ProjectType.NR
                or ProjectType.DB_NT
                or ProjectType.DB)
            {
                ViewportFilterEntry($"MAP_Filters_Dummy_Assets_Title", "MAP_Filters_Dummy_Assets_TT", RenderFilter.DummyAsset);
            }
            else
            {
                ViewportFilterEntry($"MAP_Filters_Dummy_Objects_Title", "MAP_Filters_Dummy_Objects_TT", RenderFilter.DummyAsset);
            }
        }

        // Region
        ViewportFilterEntry($"MAP_Filters_Regions_Title", "MAP_Filters_Regions_TT", RenderFilter.Region);

        // Light
        ViewportFilterEntry($"MAP_Filters_Lights_Title", "MAP_Filters_Lights_TT", RenderFilter.Light);

        // Collision
        ViewportFilterEntry($"MAP_Filters_Collisions_Title", "MAP_Filters_Collisions_TT", RenderFilter.Collision);

        // Connect Collision
        ViewportFilterEntry($"MAP_Filters_Connect_Collisions_Title", "MAP_Filters_Connect_Collisions_TT", RenderFilter.ConnectCollision);

        // Object / Asset Collision
        if (View.Project.Descriptor.ProjectType is ProjectType.ER
            or ProjectType.AC6
            or ProjectType.NR
            or ProjectType.DB_NT
            or ProjectType.DB)
        {
            ViewportFilterEntry($"MAP_Filters_Asset_Collisions_Title", "MAP_Filters_Asset_Collisions_TT", RenderFilter.ObjectCollision);
        }
        else
        {
            ViewportFilterEntry($"MAP_Filters_Object_Collisions_Title", "MAP_Filters_Object_Collisions_TT", RenderFilter.ObjectCollision);
        }

        // Grass
        ViewportFilterEntry($"MAP_Filters_Grass_Title", "MAP_Filters_Grass_TT", RenderFilter.Grass);

        if (View.Project.Descriptor.ProjectType is ProjectType.SDT)
        {
            // Edge Points
            ViewportFilterEntry($"MAP_Filters_Edge_Points_Title", "MAP_Filters_Edge_Points_TT", RenderFilter.EdgePoint);

            // Wall
            ViewportFilterEntry($"MAP_Filters_Walls_Title", "MAP_Filters_Walls_TT", RenderFilter.Wall);
        }

        // Navmesh
        if (View.NavigationTool.CanUse())
        {
            NavmeshFilterEntry($"MAP_Filters_Navmeshes_Title", "MAP_Filters_Navmeshes_TT");
        }

        // Speed Trees
        ViewportFilterEntry($"MAP_Filters_Speed_Trees_Title", "MAP_Filters_Speed_Trees_TT", RenderFilter.SpeedTree);

        if (View.Project.Descriptor.ProjectType is ProjectType.ER)
        {
            // Invasion Points
            ViewportFilterEntry($"MAP_Filters_Invasion_Points_Title", "MAP_Filters_Invasion_Points_TT", RenderFilter.AutoInvade);

            // Multi Player Walls
            ViewportFilterEntry($"MAP_Filters_Multiplayer_Walls_Title", "MAP_Filters_Multiplayer_Walls_TT", RenderFilter.MultiPlayerWall);
        }

        if (View.Project.Descriptor.ProjectType is ProjectType.AC6)
        {
            // Mission Area Limits
            ViewportFilterEntry($"MAP_Filters_Map_Limits_Title", "MAP_Filters_Map_Limits_TT", RenderFilter.MapLimit);
        }

        if (View.FogVolumeBank.CanUse())
        {
            // Fog Volumes
            ViewportFilterEntry($"MAP_Filters_Fog_Volumes_Title", "MAP_Filters_Fog_Volumes_TT", RenderFilter.FogVolume);
        }
    }

    private void ViewportFilterButton(string icon, string desc, RenderFilter type)
    {
        bool ticked = View.ViewportHandler.ActiveViewport.RenderScene.DrawFilter.HasFlag(type);

        if (ticked)
        {
            ImGui.PushStyleColor(ImGuiCol.Text, UI.Current.ImGui_Default_Text_Color);
        }
        else
        {
            ImGui.PushStyleColor(ImGuiCol.Text, UI.Current.ImGui_Viewport_Filter_OFF_Text_Color);
        }

        if (ImGui.Button(icon, DPI.IconButtonSize))
        {
            View.ViewportHandler.ActiveViewport.RenderScene.ToggleDrawFilter(type);
            StoreFilterState();
        }
        ImGui.PopStyleColor();

        GUI.Tooltip(LOC.Get(desc));
    }

    private void NavmeshFilterButton(string icon, string desc)
    {
        bool ticked = View.NavigationTool.IsOverlayShown;

        if (ticked)
        {
            ImGui.PushStyleColor(ImGuiCol.Text, UI.Current.ImGui_Viewport_Filter_ON_Text_Color);
        }
        else
        {
            ImGui.PushStyleColor(ImGuiCol.Text, UI.Current.ImGui_Viewport_Filter_OFF_Text_Color);
        }

        if (ImGui.Button(icon, DPI.IconButtonSize))
        {
            View.NavigationTool.SetOverlayShown(!View.NavigationTool.IsOverlayShown);
        }
        ImGui.PopStyleColor();

        GUI.Tooltip(LOC.Get(desc));
    }

    public void QuickActionBar()
    {
        // Map Pieces
        ViewportFilterButton($"{Icons.University}##mapPieceFilter", "MAP_Filters_Map_Pieces_TT", RenderFilter.MapPiece);

        // Assets/Objects
        if (View.Project.Descriptor.ProjectType is ProjectType.ER
            or ProjectType.AC6
            or ProjectType.NR
            or ProjectType.DB_NT
            or ProjectType.DB)
        {
            ViewportFilterButton($"{Icons.Cubes}##assetFilter", "MAP_Filters_Assets_TT", RenderFilter.Object);
        }
        else
        {
            ViewportFilterButton($"{Icons.Cubes}##objectFilter", "MAP_Filters_Objects_TT", RenderFilter.Object);
        }

        // Character
        ViewportFilterButton($"{Icons.Users}##characterFilter", "MAP_Filters_Characters_TT", RenderFilter.Character);

        if (View.Project.Descriptor.ProjectType is not (ProjectType.DS2 or ProjectType.DS2S))
        {
            // Dummy Enemy
            ViewportFilterButton($"{Icons.Child}##dummyCharacterFilter", "MAP_Filters_Dummy_Enemies_TT", RenderFilter.DummyEnemy);

            // Dummy Assets/Objects
            if (View.Project.Descriptor.ProjectType is ProjectType.ER
                or ProjectType.AC6
                or ProjectType.NR
                or ProjectType.DB_NT
                or ProjectType.DB)
            {
                ViewportFilterButton($"{Icons.Cube}##dummyAssetFilter", "MAP_Filters_Dummy_Assets_TT", RenderFilter.DummyAsset);
            }
            else
            {
                ViewportFilterButton($"{Icons.Cube}##dummyObjectFilter", "MAP_Filters_Dummy_Objects_TT", RenderFilter.DummyAsset);
            }
        }

        // Region
        ViewportFilterButton($"{Icons.Diaspora}##regionFilter", "MAP_Filters_Regions_TT", RenderFilter.Region);

        // Light
        ViewportFilterButton($"{Icons.LightbulbO}##lightFilter", "MAP_Filters_Lights_TT", RenderFilter.Light);

        // Collision
        ViewportFilterButton($"{Icons.Map}##collisionFilter", "MAP_Filters_Collisions_TT", RenderFilter.Collision);

        // Connect Collision
        ViewportFilterButton($"{Icons.MapO}##connectCollisionFilter", "MAP_Filters_Connect_Collisions_TT", RenderFilter.ConnectCollision);

        // Object / Asset Collision
        if (View.Project.Descriptor.ProjectType is ProjectType.ER
            or ProjectType.AC6
            or ProjectType.NR
            or ProjectType.DB_NT
            or ProjectType.DB)
        {
            ViewportFilterButton($"{Icons.SocialHome}##assetCollisionFilter", "MAP_Filters_Asset_Collisions_TT", RenderFilter.ObjectCollision);
        }
        else
        {
            ViewportFilterButton($"{Icons.SocialHome}##objectCollisionFilter", "MAP_Filters_Object_Collisions_TT", RenderFilter.ObjectCollision);
        }

        // Grass
        ViewportFilterButton($"{Icons.GoogleWallet}##grassFilter", "MAP_Filters_Grass_TT", RenderFilter.Grass);

        if (View.Project.Descriptor.ProjectType is ProjectType.SDT)
        {
            // Edge Points
            ViewportFilterButton($"{Icons.Hubzilla}##edgeFilter", "MAP_Filters_Edge_Points_TT", RenderFilter.EdgePoint);

            // Wall
            ViewportFilterButton($"{Icons.Building}##wallFilter", "MAP_Filters_Walls_TT", RenderFilter.Wall);
        }

        // Navmesh
        if (View.NavigationTool.CanUse())
        {
            NavmeshFilterButton($"{Icons.Blind}##navFilter", "MAP_Filters_Navmeshes_TT");
        }

        // Speed Trees
        ViewportFilterButton($"{Icons.Tree}##speedTreeFilter", "MAP_Filters_Speed_Trees_TT", RenderFilter.SpeedTree);

        if (View.Project.Descriptor.ProjectType is ProjectType.ER)
        {
            // Invasion Points
            ViewportFilterButton($"{Icons.Globe}##invasionPointFilter", "MAP_Filters_Invasion_Points_TT", RenderFilter.AutoInvade);

            // Multi Player Walls
            ViewportFilterButton($"{Icons.MapMarker}##mfrFilter", "MAP_Filters_Multiplayer_Walls_TT", RenderFilter.MultiPlayerWall);
        }

        if (View.Project.Descriptor.ProjectType is ProjectType.AC6)
        {
            // Mission Area Limits
            ViewportFilterButton($"{Icons.MapMarker}##missionAreaFilter", "MAP_Filters_Map_Limits_TT", RenderFilter.MapLimit);
        }

        if (View.FogVolumeBank.CanUse())
        {
            // Fog Volumes
            ViewportFilterButton($"{Icons.Cloud}##fogVolumeFilter", "MAP_Filters_Fog_Volumes_TT", RenderFilter.FogVolume);
        }
    }
}
