using Hexa.NET.ImGui;
using StudioCore.Editors.Common;

namespace StudioCore.Editors.HavokEditor;

public class HavokToolView
{
    public HavokEditorView View;
    public ProjectEntry Project;

    public CharacterReloaderTool CharacterReloader;

    // Behavior Editor only
    public HavokBehaviorSearchTool BehaviorSearch;
    public HavokMassEditTool BehaviorMassEdit;
    public HavokBehaviorProblemsTool BehaviorProblems;
    public HavokBehaviorChangesTool BehaviorChanges;
    public HavokBehaviorMergeTool BehaviorMerge;
    public HavokBehaviorBookmarksTool BehaviorBookmarks;
    public HavokBehaviorTemplatesTool BehaviorTemplates;
    public HavokVariableAssignmentTool VariableAssignment;

    private ToolSections Sections = new();

    public HavokToolView(HavokEditorView view, ProjectEntry project)
    {
        View = view;
        Project = project;

        CharacterReloader = new(project);
        BehaviorSearch = new(view, project);
        BehaviorMassEdit = new(view, project);
        BehaviorProblems = new(view, project);
        BehaviorChanges = new(view, project);
        BehaviorMerge = new(view, project);
        BehaviorBookmarks = new(view, project);
        BehaviorTemplates = new(view, project);
        VariableAssignment = new(view, project);
    }

    public void Draw()
    {
        Sections.Begin();

        if (View.Editor.BehaviorMode)
        {
            // Search & Edit
            ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Search"));

            // Search
            BehaviorSearch.OnToolWindow();

            // Mass Edit
            BehaviorMassEdit.OnToolWindow();

            // Browse
            ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Browse"));

            // Changes
            BehaviorChanges.OnToolWindow();

            // Bookmarks
            BehaviorBookmarks.OnToolWindow();

            // Authoring
            ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Authoring"));

            // Templates
            BehaviorTemplates.OnToolWindow();

            // Variable Assignment
            VariableAssignment.OnToolWindow();

            // Preview
            if (View.Editor.Viewer != null)
            {
                ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Preview"));

                // Character Selector
                View.Editor.Viewer.DisplayCharacterSelector();

                // Character Preview
                View.Editor.Viewer.DisplayCharacterPreview();
            }

            // Data
            ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Data"));

            // Merge
            BehaviorMerge.OnToolWindow();

            // Validation
            ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Validation"));

            // Problems
            BehaviorProblems.OnToolWindow();
        }

        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Game_Memory"));

        CharacterReloader.Display();

        Sections.End();
    }

    public void Shortcuts()
    {

    }
}
