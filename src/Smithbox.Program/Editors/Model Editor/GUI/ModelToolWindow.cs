using Hexa.NET.ImGui;
using StudioCore.Application;
using StudioCore.Editors.Common;
using System.Numerics;

namespace StudioCore.Editors.ModelEditor;

public class ModelToolWindow
{
    public ModelEditorView View;
    public ProjectEntry Project;

    public ModelDataTransferTool DataTransferTool;

    private ToolSections Sections = new();

    public ModelToolWindow(ModelEditorView view, ProjectEntry project)
    {
        View = view;
        Project = project;

        DataTransferTool = new(view, project);
    }

    public void DisplayDropdown()
    {
        // Tools
        //if (ImGui.BeginMenu($"{LOC.Get("MODEL_ToolWindow_Tools_Header")}##toolsMenuHeader"))
        //{
        //    DataTransferTool.DisplayDropdown();

        //    ImGui.EndMenu();
        //}
    }

    public void Display()
    {
        Sections.Begin();

        //********************************
        // General
        //********************************
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_General"));

        View.HistoryTool.OnToolWindow();

        //********************************
        // Search & Edit
        //********************************
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Search"));

        // Search: Local (what is open) and Global (the whole project) as tabs
        ToolSections.TabbedTool(LOC.Get("EDITOR_Tool_Search"), "modelSearchTool",
            new ToolTab(LOC.Get("EDITOR_Search_Tab_Local"), View.LocalSearchTool.Display),
            new ToolTab(LOC.Get("EDITOR_Search_Tab_Global"), View.GlobalSearchTool.Display));

        View.MassEditTool.OnToolWindow();

        //********************************
        // Browse
        //********************************
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Browse"));

        // Used By: the map parts that use the model
        View.ModelInstanceFinder.OnToolWindow();

        //********************************
        // Authoring
        //********************************
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Authoring"));

        View.DummyTool.OnToolWindow();

        if (View.GrassBuilderTool.CanUse())
        {
            View.GrassBuilderTool.OnToolWindow();
        }

        if (View.EdgeEditorTool.CanUse())
        {
            View.EdgeEditorTool.OnToolWindow();
        }

        View.CollisionTool.OnToolWindow();

        View.VariantTool.OnToolWindow();

        //********************************
        // Preview
        //********************************
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Preview"));

        View.ModelDisplayRotationTool.OnToolWindow();

        View.ModelAnimationTool.OnToolWindow();

        if (ToolSections.Header($"{LOC.Get("MODEL_AssetBrowser_Header")}##modelAssetBrowserHeader"))
        {
            View.AssetBrowserTool.Display();
        }

        // Character Preview: what a player character wears, and which model masks show
        ToolSections.TabbedTool(LOC.Get("MODEL_CharacterPreview_Header"), "modelCharacterPreviewTool",
            new ToolTab(LOC.Get("MODEL_CharacterPreview_Tab_Equipment"), View.ModelCharacterPreview.DisplayContent),
            new ToolTab(LOC.Get("MODEL_MaskToggler_Header"), View.ModelMaskToggler.DisplayContent));

        //********************************
        // Data
        //********************************
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Data"));

        // Data Transfer, with the OBJ export as its last tab
        DataTransferTool.OnToolWindow();

        //********************************
        // Validation
        //********************************
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Validation"));

        View.VanillaCompareTool.OnToolWindow();

        // Render Snapshots: a developer tool, for checking renderer changes against a baseline
        if (CFG.Current.Developer.Developer_Enable_Tools)
        {
            View.RenderSnapshotTool.OnToolWindow();
        }

        //********************************
        // Viewport
        //********************************
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Viewport"));

        View.GridTool.OnToolWindow();

        // Resource Monitor: a developer tool, for the renderer's loaded resources
        if (CFG.Current.Developer.Developer_Enable_Tools)
            View.ResourceListTool.Display("modelEditor", View.Universe);

        //********************************
        // Rendering
        //********************************
        View.RenderingTool.OnToolWindow();

        Sections.End();
    }
}


