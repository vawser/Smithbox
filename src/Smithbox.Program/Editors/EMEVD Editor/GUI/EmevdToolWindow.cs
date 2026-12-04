using Hexa.NET.ImGui;
using StudioCore.Editors.Common;

namespace StudioCore.Editors.EmevdEditor;

/// <summary>
/// The EMEVD Editor's Tools window: Search, Mass Edit, Used By, Palette, Templates, Merge, Problems and Event Flags (see Claude/Documentation/UI.md (Tools window conventions))
/// </summary>
public class EmevdToolWindow
{
    private readonly EmevdEditorView View;

    public EmevdPaletteTool PaletteTool;
    public EmevdProblemsTool ProblemsTool;
    public EmevdCalledByTool CalledByTool;
    public EmevdSearchTool SearchTool;
    public EmevdMassEditTool MassEditTool;
    public EmevdTemplatesTool TemplatesTool;
    public EventFlagTool EventFlagTool;
    public EmevdMergeTool MergeTool;

    private readonly ToolSections Sections = new();

    public EmevdToolWindow(EmevdEditorView view)
    {
        View = view;

        PaletteTool = new(view);
        ProblemsTool = new(view);
        CalledByTool = new(view);
        SearchTool = new(view);
        MassEditTool = new(view);
        TemplatesTool = new(view);
        MergeTool = new(view);
        EventFlagTool = new(view.Project, "emevd",
            new EventFlagSearch("EVENTFLAG_Tool_Find_Emevd", flag => SearchTool.SearchValue(flag)));
    }

    public void Draw()
    {
        Sections.Begin();

        // Search & Edit
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Search"));

        // Search
        SearchTool.OnToolWindow();

        // Mass Edit
        MassEditTool.OnToolWindow();

        // Browse
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Browse"));

        // Used By
        CalledByTool.OnToolWindow();

        // Authoring
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Authoring"));

        // Palette
        PaletteTool.OnToolWindow();

        // Templates
        TemplatesTool.OnToolWindow();

        // Data
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Data"));

        // Merge
        MergeTool.OnToolWindow();

        // Validation
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Validation"));

        // Problems
        ProblemsTool.OnToolWindow();

        // Game Memory
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Game_Memory"));

        // Event Flags
        EventFlagTool.OnToolWindow();

        Sections.End();
    }
}
