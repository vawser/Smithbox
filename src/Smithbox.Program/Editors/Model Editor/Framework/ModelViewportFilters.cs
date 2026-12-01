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

    private void ViewportFilterEntry(string name, string desc, RenderFilter type)
    {
        var ticked = View.RenderScene.DrawFilter.HasFlag(type);

        ImGui.Checkbox(LOC.Get(name), ref ticked);
        if (ImGui.IsItemDeactivatedAfterEdit())
        {
            View.RenderScene.ToggleDrawFilter(type);
        }

        GUI.Tooltip(LOC.Get(desc));
    }

    public void Display()
    {
        if (ImGui.BeginMenu($"{LOC.Get("MODEL_Framework_Filters_Header")}##filtersMenuHeader"))
        {
            // Meshes
            ViewportFilterEntry($"MODEL_Framework_Filter_Mesh", "MODEL_Framework_Filter_Mesh_TT", RenderFilter.Meshes);

            // Dummies
            ImGui.Checkbox(LOC.Get("MODEL_Framework_Filter_DummyPoly"), ref CFG.Current.ModelEditor.ModelEditor_DisplayDummies);
            GUI.Tooltip(LOC.Get("MODEL_Framework_Filter_DummyPoly_TT"));

            // Dummy Labels
            ImGui.Checkbox(LOC.Get("MODEL_Framework_Filter_DummyPoly_Labels"), ref CFG.Current.ModelEditor.ModelEditor_DisplayDummyLabels);
            GUI.Tooltip(LOC.Get("MODEL_Framework_Filter_DummyPoly_Labels_TT"));

            // Nodes
            ImGui.Checkbox(LOC.Get("MODEL_Framework_Filter_Bone"), ref CFG.Current.ModelEditor.ModelEditor_DisplayNodes);
            GUI.Tooltip(LOC.Get("MODEL_Framework_Filter_Bone_TT"));

            // Bone Labels
            ImGui.Checkbox(LOC.Get("MODEL_Framework_Filter_Bone_Labels"), ref CFG.Current.ModelEditor.ModelEditor_DisplayNodeLabels);
            GUI.Tooltip(LOC.Get("MODEL_Framework_Filter_Bone_Labels_TT"));

            // Collision
            ViewportFilterEntry($"MODEL_Framework_Filter_Collision", "MODEL_Framework_Filter_Collision_TT", RenderFilter.Collision);

            // EDGE Points (Sekiro)
            if (Project.Descriptor.ProjectType is ProjectType.SDT)
            {
                ImGui.Checkbox(LOC.Get("MODEL_Framework_Filter_EdgePoints"), ref CFG.Current.ModelEditor.ModelEditor_DisplayEdgePoints);
                GUI.Tooltip(LOC.Get("MODEL_Framework_Filter_EdgePoints_TT"));
            }

            ImGui.Separator();

            // Labels on the selection only
            ImGui.Checkbox(LOC.Get("MODEL_Framework_Filter_Labels_Selected_Only"), ref CFG.Current.ModelEditor.ModelEditor_Labels_Selected_Only);
            GUI.Tooltip(LOC.Get("MODEL_Framework_Filter_Labels_Selected_Only_TT"));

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
        // Meshes
        ViewportFilterButton($"{Icons.Cube}", "MODEL_Framework_Filter_Mesh_TT", RenderFilter.Meshes);

        // Dummies
        if (CFG.Current.ModelEditor.ModelEditor_DisplayDummies)
        {
            ImGui.PushStyleColor(ImGuiCol.Text, UI.Current.ImGui_Default_Text_Color);
        }
        else
        {
            ImGui.PushStyleColor(ImGuiCol.Text, UI.Current.ImGui_Viewport_Filter_OFF_Text_Color);
        }

        if (ImGui.Button($"{Icons.Star}", DPI.IconButtonSize))
        {
            CFG.Current.ModelEditor.ModelEditor_DisplayDummies = !CFG.Current.ModelEditor.ModelEditor_DisplayDummies;
        }
        ImGui.PopStyleColor();

        GUI.Tooltip(LOC.Get("MODEL_Framework_Filter_DummyPoly_TT"));

        // Nodes
        if (CFG.Current.ModelEditor.ModelEditor_DisplayNodes)
        {
            ImGui.PushStyleColor(ImGuiCol.Text, UI.Current.ImGui_Default_Text_Color);
        }
        else
        {
            ImGui.PushStyleColor(ImGuiCol.Text, UI.Current.ImGui_Viewport_Filter_OFF_Text_Color);
        }

        if (ImGui.Button($"{Icons.Sun}", DPI.IconButtonSize))
        {
            CFG.Current.ModelEditor.ModelEditor_DisplayNodes = !CFG.Current.ModelEditor.ModelEditor_DisplayNodes;
        }
        ImGui.PopStyleColor();

        GUI.Tooltip(LOC.Get("MODEL_Framework_Filter_Bone_Labels_TT"));

        // Collision
        ViewportFilterButton($"{Icons.SocialHome}", "MODEL_Framework_Filter_Collision_TT", RenderFilter.Collision);

        // EDGE Points (Sekiro)
        if (Project.Descriptor.ProjectType is ProjectType.SDT)
        {
            if (CFG.Current.ModelEditor.ModelEditor_DisplayEdgePoints)
            {
                ImGui.PushStyleColor(ImGuiCol.Text, UI.Current.ImGui_Default_Text_Color);
            }
            else
            {
                ImGui.PushStyleColor(ImGuiCol.Text, UI.Current.ImGui_Viewport_Filter_OFF_Text_Color);
            }

            if (ImGui.Button($"{Icons.Hubzilla}", DPI.IconButtonSize))
            {
                CFG.Current.ModelEditor.ModelEditor_DisplayEdgePoints = !CFG.Current.ModelEditor.ModelEditor_DisplayEdgePoints;
            }
            ImGui.PopStyleColor();

            GUI.Tooltip(LOC.Get("MODEL_Framework_Filter_EdgePoints_TT"));
        }
    }
}
