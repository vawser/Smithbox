using Hexa.NET.ImGui;
using StudioCore.Application;
using StudioCore.Editors.TextEditor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace StudioCore.Editors.FileBrowser;

public class FileViewHandler
{
    public FileBrowserScreen Editor;
    public ProjectEntry Project;

    public List<FileEditorView> FileViews = new();
    public FileEditorView ActiveView;

    public bool AddNewView = false;

    // Docks the view windows into the editor's dockspace
    public readonly ViewDocking Docking = new("FileBrowserView");

    public FileEditorView ViewToClose = null;

    public FileViewHandler(FileBrowserScreen editor, ProjectEntry project)
    {
        Editor = editor;
        Project = project;

        var initialView = new FileEditorView(Editor, Project, 0);

        FileViews = [initialView];
        ActiveView = initialView;
    }

    public void DisplayMenu()
    {
        if (ImGui.MenuItem($"{LOC.Get("EDITOR_Add_New_View")}##addNewView", false))
        {
            AddView();
        }

        var canClose = CountViews() > 1;
        if (ImGui.MenuItem($"{LOC.Get("EDITOR_Close_Current_View")}##closeCurrentView", false, canClose))
        {
            if (CountViews() > 1)
            {
                RemoveView(ActiveView);
            }
        }
    }

    public FileEditorView AddView()
    {
        var index = 0;
        while (index < FileViews.Count)
        {
            if (FileViews[index] == null)
            {
                break;
            }

            index++;
        }

        FileEditorView view = new(Editor, Project, index);

        if (index < FileViews.Count)
        {
            FileViews[index] = view;
        }
        else
        {
            FileViews.Add(view);
        }

        Docking.ViewAdded(index, ActiveView?.ViewIndex);
        ActiveView = view;

        return view;
    }

    public bool RemoveView(FileEditorView view)
    {
        if (!FileViews.Contains(view))
        {
            return false;
        }

        FileViews[view.ViewIndex] = null;

        if (view == ActiveView || ActiveView == null)
        {
            ActiveView = FileViews.FindLast(e => e != null);
        }

        return true;
    }

    public int CountViews()
    {
        return FileViews.Where(e => e != null).Count();
    }

    public void HandleViews(uint editorDockspaceId)
    {
        var activeView = ActiveView;

        foreach (var view in FileViews)
        {
            if (view == null)
            {
                continue;
            }

            var displayTitle = LOC.Get("EDITOR_Active_View");

            if (view != activeView)
            {
                displayTitle = LOC.Get("EDITOR_Inactive_View");
            }

            displayTitle = $"{displayTitle} [{view.ViewIndex}]";

            ImGui.SetNextWindowSize(new Vector2(300.0f, 200.0f) * DPI.UIScale(), ImGuiCond.FirstUseEver);

            if (CountViews() == 1)
            {
                displayTitle = LOC.Get("EDITOR_Active_View");
            }

            Docking.SetNextWindowDock(editorDockspaceId, view.ViewIndex);
            Docking.SetNextWindowClass(GUI.DockGroup_FileBrowser, view.ViewIndex);
            if (ImGui.Begin($@"{displayTitle}###FileBrowserView##{view.ViewIndex}", GUI.GetInnerWindowFlags() | Docking.WindowFlags(view.ViewIndex)))
            {
                if (ImGui.IsItemClicked(ImGuiMouseButton.Left))
                {
                    ActiveView = view;
                }

                if (ImGui.BeginPopupContextItem())
                {
                    if (ImGui.MenuItem($"{LOC.Get("EDITOR_Add_View")}##addView"))
                    {
                        AddNewView = true;
                    }

                    // Don't let the user close if their is only 1 view
                    if (CountViews() > 1)
                    {
                        if (ImGui.MenuItem($"{LOC.Get("EDITOR_Close_View")}##closeView"))
                        {
                            ViewToClose = view;
                        }
                    }

                    ImGui.EndPopup();
                }
            }

            Docking.ViewShown(view.ViewIndex);

            var dsid = ImGui.GetID($"DockSpace_fileBrowser_View{view.ViewIndex}");
            view.BuildDefaultLayout(dsid, view.ViewIndex);
            GUI.KeepDockRatios(dsid);
            ImGui.DockSpace(dsid, new Vector2(0, 0), ref GUI.DockGroup_FileBrowserView);

            view.Display(dsid, view.ViewIndex, Editor.CommandQueue.DoFocus && view == activeView, view == activeView);

            ImGui.End();
        }

        if (AddNewView)
        {
            AddView();

            AddNewView = false;
        }

        if (ViewToClose != null)
        {
            RemoveView(ViewToClose);

            ViewToClose = null;
        }
    }
}
