using Hexa.NET.ImGui;
using StudioCore.Application;
using StudioCore.Renderer;

namespace StudioCore.Editors.ModelEditor;

public class ModelViewportFilters
{
    public ModelEditorView View;
    public ProjectEntry Project;

    public ModelViewportFilters(ModelEditorView view, ProjectEntry project)
    {
        View = view;
        Project = project;
    }

    /// <summary>
    /// Keeps the scene in line with the saved toggles, which all the views of the editor share
    /// </summary>
    public void Update()
    {
        View.RenderScene.SetDrawFilter(RenderFilter.Dummies, CFG.Current.ModelEditor.ModelEditor_DisplayDummies);
        View.RenderScene.SetDrawFilter(RenderFilter.Nodes, CFG.Current.ModelEditor.ModelEditor_DisplayNodes);
    }

    public void Display()
    {
        bool ticked;

        if (ImGui.BeginMenu($"{LOC.Get("MODEL_Framework_Filters_Header")}##filtersMenuHeader"))
        {
            // Meshes
            if (ImGui.MenuItem($"{LOC.Get("MODEL_Framework_Filter_Mesh")}##meshToggle"))
            {
                View.RenderScene.ToggleDrawFilter(RenderFilter.Meshes);
            }
            ticked = View.RenderScene.DrawFilter.HasFlag(RenderFilter.Meshes);
            GUI.Tooltip(LOC.Get("MODEL_Framework_Filter_Mesh_TT"));
            GUI.ShowActiveStatus(ticked);

            // Dummies
            if (ImGui.MenuItem($"{LOC.Get("MODEL_Framework_Filter_DummyPoly")}##dummyPolyToggle"))
            {
                CFG.Current.ModelEditor.ModelEditor_DisplayDummies = !CFG.Current.ModelEditor.ModelEditor_DisplayDummies;
            }
            ticked = CFG.Current.ModelEditor.ModelEditor_DisplayDummies;
            GUI.Tooltip(LOC.Get("MODEL_Framework_Filter_DummyPoly_TT"));
            GUI.ShowActiveStatus(ticked);

            // Dummy Labels
            if (ImGui.MenuItem($"{LOC.Get("MODEL_Framework_Filter_DummyPoly_Labels")}##dummyPolyLabelsToggle"))
            {
                CFG.Current.ModelEditor.ModelEditor_DisplayDummyLabels = !CFG.Current.ModelEditor.ModelEditor_DisplayDummyLabels;
            }
            ticked = CFG.Current.ModelEditor.ModelEditor_DisplayDummyLabels;
            GUI.Tooltip(LOC.Get("MODEL_Framework_Filter_DummyPoly_Labels_TT"));
            GUI.ShowActiveStatus(ticked);

            // Nodes
            if (ImGui.MenuItem($"{LOC.Get("MODEL_Framework_Filter_Bone")}##boneToggle"))
            {
                CFG.Current.ModelEditor.ModelEditor_DisplayNodes = !CFG.Current.ModelEditor.ModelEditor_DisplayNodes;
            }
            ticked = CFG.Current.ModelEditor.ModelEditor_DisplayNodes;
            GUI.Tooltip(LOC.Get("MODEL_Framework_Filter_Bone_TT"));
            GUI.ShowActiveStatus(ticked);

            // Bone Labels
            if (ImGui.MenuItem($"{LOC.Get("MODEL_Framework_Filter_Bone_Labels")}##boneLabelsToggle"))
            {
                CFG.Current.ModelEditor.ModelEditor_DisplayNodeLabels = !CFG.Current.ModelEditor.ModelEditor_DisplayNodeLabels;
            }
            ticked = CFG.Current.ModelEditor.ModelEditor_DisplayNodeLabels;
            GUI.Tooltip(LOC.Get("MODEL_Framework_Filter_Bone_Labels_TT"));
            GUI.ShowActiveStatus(ticked);

            // Labels on the selection only
            if (ImGui.MenuItem($"{LOC.Get("MODEL_Framework_Filter_Labels_Selected_Only")}##labelsSelectedOnlyToggle"))
            {
                CFG.Current.ModelEditor.ModelEditor_Labels_Selected_Only = !CFG.Current.ModelEditor.ModelEditor_Labels_Selected_Only;
            }
            GUI.Tooltip(LOC.Get("MODEL_Framework_Filter_Labels_Selected_Only_TT"));
            GUI.ShowActiveStatus(CFG.Current.ModelEditor.ModelEditor_Labels_Selected_Only);

            // Collision
            if (ImGui.MenuItem($"{LOC.Get("MODEL_Framework_Filter_Collision")}##collisionToggle"))
            {
                View.RenderScene.ToggleDrawFilter(RenderFilter.Collision);
            }
            ticked = View.RenderScene.DrawFilter.HasFlag(RenderFilter.Collision);
            GUI.Tooltip(LOC.Get("MODEL_Framework_Filter_Collision_TT"));
            GUI.ShowActiveStatus(ticked);

            // EDGE Points (Sekiro)
            if (Project.Descriptor.ProjectType is ProjectType.SDT)
            {
                if (ImGui.MenuItem($"{LOC.Get("MODEL_Framework_Filter_EdgePoints")}##edgePointsToggle"))
                {
                    CFG.Current.ModelEditor.ModelEditor_DisplayEdgePoints = !CFG.Current.ModelEditor.ModelEditor_DisplayEdgePoints;
                }
                GUI.Tooltip(LOC.Get("MODEL_Framework_Filter_EdgePoints_TT"));
                GUI.ShowActiveStatus(CFG.Current.ModelEditor.ModelEditor_DisplayEdgePoints);
            }

            ImGui.EndMenu();
        }
    }

    private void ViewportFilterButton(string icon, string desc, RenderFilter type)
    {
        bool ticked = View.RenderScene.DrawFilter.HasFlag(type);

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
            View.RenderScene.ToggleDrawFilter(type);
        }
        ImGui.PopStyleColor();

        GUI.Tooltip(LOC.Get(desc));
    }

    public void DisplayButtonBar()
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
