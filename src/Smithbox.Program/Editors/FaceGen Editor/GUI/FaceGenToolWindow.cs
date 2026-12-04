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

        if (CFG.Current.Interface.Interface_FaceGenEditor_Tool_ViewportFilters)
            ViewportFiltersTool.OnToolWindow();

        // Authoring
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Authoring"));

        if (CFG.Current.Interface.Interface_FaceGenEditor_Tool_Randomise)
            RandomiseTool.OnToolWindow();

        // Preview
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Preview"));

        if (CFG.Current.Interface.Interface_FaceGenEditor_Tool_CharacterPreview)
            View.CharacterPreview.OnToolWindow();

        if (CFG.Current.Interface.Interface_FaceGenEditor_Tool_AnimationBrowser)
            View.AnimationTool.OnToolWindow();

        // Data
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Data"));

        if (CFG.Current.Interface.Interface_FaceGenEditor_Tool_FaceLibrary)
            LibraryTool.OnToolWindow();

        // Validation
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Validation"));

        if (CFG.Current.Interface.Interface_FaceGenEditor_Tool_FaceCheck)
            CheckTool.OnToolWindow();

        Sections.End();
    }
}
