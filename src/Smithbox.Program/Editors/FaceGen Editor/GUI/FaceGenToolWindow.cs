#nullable enable
using StudioCore.Application;
using StudioCore.Editors.Common;

namespace StudioCore.Editors.FaceGenEditor;

/// <summary>
/// The FaceGen Editor's Tools window (see Claude/Documentation/UI.md (Tools window conventions)):
/// General → Viewport Filters; Authoring → Randomise; Preview → Character Preview, Animation Browser;
/// Data → Face Library; Validation → Problems.
/// </summary>
public class FaceGenToolWindow
{
    public FaceGenEditorView View;
    public FaceGenViewportFiltersTool ViewportFiltersTool;
    public FaceGenRandomiseTool RandomiseTool;
    public FaceGenCheckTool CheckTool;
    public FaceGenLibraryTool LibraryTool;

    private readonly ToolSections Sections = new();

    public FaceGenToolWindow(FaceGenEditorView view)
    {
        View = view;
        ViewportFiltersTool = new FaceGenViewportFiltersTool(view);
        RandomiseTool = new FaceGenRandomiseTool(view);
        CheckTool = new FaceGenCheckTool(view);
        LibraryTool = new FaceGenLibraryTool(view);
    }

    public void Display()
    {
        Sections.Begin();

        // General
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_General"));

        ViewportFiltersTool.OnToolWindow();

        // Authoring
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Authoring"));

        RandomiseTool.OnToolWindow();

        // Preview
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Preview"));

        View.CharacterPreview.OnToolWindow();

        View.AnimationTool.OnToolWindow();

        // Data
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Data"));

        LibraryTool.OnToolWindow();

        // Validation
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Validation"));

        CheckTool.OnToolWindow();

        Sections.End();
    }
}
