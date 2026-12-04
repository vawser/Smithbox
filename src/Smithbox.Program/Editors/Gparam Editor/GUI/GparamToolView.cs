using Hexa.NET.ImGui;
using StudioCore.Application;
using StudioCore.Editors.Common;
using System.Numerics;

namespace StudioCore.Editors.GparamEditor;

public class GparamToolView
{
    private GparamEditorView View;
    private ProjectEntry Project;

    public GparamSearchTool LocalSearchTool;
    public GparamSearchTool GlobalSearchTool;
    public GparamMassEditTool MassEditTool;
    public GparamDataTransferTool DataTransferTool;
    public GparamMergeTool MergeTool;
    public GparamReloaderTool ReloaderTool;

    private ToolSections Sections = new();

    public GparamToolView(GparamEditorView view, ProjectEntry project)
    {
        View = view;
        Project = project;

        LocalSearchTool = new(view, project, GparamSearchMode.Local);
        GlobalSearchTool = new(view, project, GparamSearchMode.Global);
        MassEditTool = new(view, project);
        DataTransferTool = new(view, project);
        MergeTool = new(view, project);
        ReloaderTool = new(view, project);
    }

    public void Display()
    {
        Sections.Begin();

        // Search & Edit
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Search"));

        // Search: Local (what is open) and Global (the whole project) as tabs
        ToolSections.TabbedTool(LOC.Get("EDITOR_Tool_Search"), "gparamSearchTool",
            new ToolTab(LOC.Get("EDITOR_Search_Tab_Local"), LocalSearchTool.Display),
            new ToolTab(LOC.Get("EDITOR_Search_Tab_Global"), GlobalSearchTool.Display));

        // Mass Edit
        MassEditTool.OnToolWindow();

        // Preview
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Preview"));

        // Preview: the map the gparam is shown on
        View.ViewportPreviewTool.OnToolWindow();

        // Data
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Data"));

        // Data Transfer
        DataTransferTool.OnToolWindow();

        // Merge
        MergeTool.OnToolWindow();

        // Game Memory
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Game_Memory"));

        // Reloader
        ReloaderTool.OnToolWindow();

        // Viewport
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Viewport"));

        // Grid Configuration
        View.GridTool.OnToolWindow();

        // Rendering: sets its own category, so it comes last
        View.RenderingTool.OnToolWindow();

        Sections.End();
    }
}
