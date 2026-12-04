using Hexa.NET.ImGui;
using StudioCore.Application;
using StudioCore.Editors.Common;
using System.Numerics;

namespace StudioCore.Editors.TextEditor;

public class TextToolView
{
    private TextEditorView View;
    private ProjectEntry Project;

    public GlobalTextSearch TextSearch;
    public GlobalTextReplacement TextReplace;
    public TextMerge TextMerge;

    public TextLanguageSyncTool LanguageSyncTool;
    public TextDataTransferTool DataTransferTool;

    public FmgReloaderTool FmgReloader;

    public TextCoverageReport CoverageReport;
    public TextUndoHistory UndoHistory;

    private ToolSections Sections = new();

    public TextToolView(TextEditorView view, ProjectEntry project)
    {
        View = view;
        Project = project;

        TextSearch = new(view, project);
        TextReplace = new(view, project);
        TextMerge = new(view, project);

        LanguageSyncTool = new(view, project);
        DataTransferTool = new(view, project);

        FmgReloader = new(view, project);

        CoverageReport = new(view, project);
        UndoHistory = new(view, project);
    }

    public void Display()
    {
        LanguageSyncTool.OnGui();

        Sections.Begin();

        // General
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_General"));

        // Edit History
        if (ToolSections.Header($"{LOC.Get("TEXT_Tools_Undo_History")}##undoHistorySection"))
        {
            UndoHistory.Display();
        }

        // Search & Edit
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Search"));

        // Global Search
        if (ToolSections.Header($"{LOC.Get("TEXT_Tools_Text_Search")}##globalTextSearchSection"))
        {
            TextSearch.Display();
        }

        // Mass Edit (global text replacement)
        if (ToolSections.Header($"{LOC.Get("TEXT_Tools_Text_Replacement")}##globalTextReplacementSection"))
        {
            TextReplace.Display();
        }

        // Authoring
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Authoring"));

        // Entry Creator
        if (ToolSections.Header($"{LOC.Get("TEXT_Tools_Header_Text_Entry_Creator")}##textEntryCreatorSection"))
        {
            View.TextEntryCreator.DisplayTool();
        }

        // Language Sync
        if (ToolSections.Header($"{LOC.Get("TEXT_Tools_Language_Sync")}##languageSyncSection"))
        {
            LanguageSyncTool.Display();
        }

        // Data
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Data"));

        // Data Transfer
        if (ToolSections.Header($"{LOC.Get("TEXT_Tools_Header_Data_Transfer")}##dataTransferSection"))
        {
            DataTransferTool.Display();
        }

        // Merge
        if (ToolSections.Header($"{LOC.Get("TEXT_Tools_Text_Merge")}##textMergeSection"))
        {
            TextMerge.Display();
        }

        // Validation
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Validation"));

        // Translation Coverage
        if (ToolSections.Header($"{LOC.Get("TEXT_Tools_Translation_Coverage")}##translationCoverageSection"))
        {
            CoverageReport.Display();
        }

        // Game Memory
        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Game_Memory"));

        // Reloader
        FmgReloader.OnToolWindow();

        Sections.End();
    }

    public void DisplayDropdown()
    {
        // Tools
        if (ImGui.BeginMenu($"{LOC.Get("EDITOR_Menubar_Header_Tools")}##toolsMenuHeader"))
        {
            DataTransferTool.DisplayDropdown();
            View.FmgDumper.DumperDropdownOptions();

            ImGui.EndMenu();
        }
    }
}
