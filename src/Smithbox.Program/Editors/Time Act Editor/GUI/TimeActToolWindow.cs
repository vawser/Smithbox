using Hexa.NET.ImGui;
using StudioCore.Editors.Common;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace StudioCore.Editors.TimeActEditor;

public class TimeActToolWindow
{
    public TimeActEditorView View;
    public ProjectEntry Project;

    private ToolSections Sections = new();

    public TimeActToolWindow(TimeActEditorView view, ProjectEntry project)
    {
        View = view;
        Project = project;
    }

    public void Display(float width, float height)
    {
        Sections.Begin();

        // General

        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_General"));


        View.FiltersTool.OnToolWindow();

        View.HistoryTool.OnToolWindow();

        // Search & Edit

        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Search"));


        // Search: Local (what is open) and Global (the whole project) as tabs
        ToolSections.TabbedTool(LOC.Get("EDITOR_Tool_Search"), "timeActSearchTool",
            new ToolTab(LOC.Get("EDITOR_Search_Tab_Local"), View.LocalSearchTool.Display),
            new ToolTab(LOC.Get("EDITOR_Search_Tab_Global"), View.GlobalSearchTool.Display));

        View.MassEditTool.OnToolWindow();

        // Animation

        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Animation"));


        View.ComboBuilderTool.OnToolWindow();

        View.SimulationTool.OnToolWindow();

        // Preview

        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Preview"));


        // Character Preview: what a player character wears, and which model masks show. Player characters have no
        // Masks page, as their masks come from what they wear
        ToolSections.TabbedTool(LOC.Get("MODEL_CharacterPreview_Header"), "timeActCharacterPreviewTool",
            new ToolTab(LOC.Get("MODEL_CharacterPreview_Tab_Equipment"), View.CharacterPreview.DisplayContent),
            new ToolTab(LOC.Get("MODEL_MaskToggler_Header"), View.MaskToggler.DisplayContent,
                !CharacterComposition.IsComposite(View.Selection.SelectedTimeActModelWrapper?.Name)));

        // Data

        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Data"));

        View.MergeTool.OnToolWindow();

        // Game Memory

        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Game_Memory"));


        View.CharacterReloader.Display();

        // Viewport

        ToolSections.Category(LOC.Get("EDITOR_ToolCategory_Viewport"));


        View.GridTool.OnToolWindow();

        // Resource Monitor: a developer tool, for the renderer's loaded resources
        if (CFG.Current.Developer.Developer_Enable_Tools)
            View.ResourceListTool.Display("timeActEditor", View.Universe);

        // Rendering: sets its own category, so it comes last
        View.RenderingTool.OnToolWindow();

        Sections.End();
    }
}
