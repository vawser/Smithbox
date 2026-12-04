using Hexa.NET.ImGui;
using StudioCore.Editors.Common;

namespace StudioCore.Editors.FxEditor;

/// <summary>The FX Editor's Tools window: the viewport preview, plus the shared grid and rendering tools.</summary>
public class FxToolWindow
{
    private readonly FxEditorView Editor;

    private readonly ToolSections Sections = new();

    public FxToolWindow(FxEditorView editor)
    {
        Editor = editor;
    }

    public void Display()
    {
        Sections.Begin();

        // Search & Edit
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Search"));

        Editor.SearchTool.OnToolWindow();

        // Browse: what uses the effect, and what it uses
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Browse"));

        Editor.ReferencesTool.OnToolWindow();

        Editor.ResourcesTool.OnToolWindow();

        // Preview
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Preview"));

        Editor.PreviewTool.OnToolWindow();

        // Data: FX Merge (FX Merge Plan D2)
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Data"));

        Editor.MergeTool.OnToolWindow();

        // Game Memory
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Game_Memory"));

        Editor.ReloaderTool.OnToolWindow();

        // Viewport
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Viewport"));

        Editor.GridTool.OnToolWindow();

        // Rendering: sets its own category, so it comes last
        Editor.RenderingTool.OnToolWindow();

        Sections.End();
    }
}
