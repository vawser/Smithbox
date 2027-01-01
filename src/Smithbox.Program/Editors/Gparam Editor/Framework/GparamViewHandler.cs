using Hexa.NET.ImGui;
using StudioCore.Application;
using StudioCore.Editors.ParamEditor;
using StudioCore.Editors.TextEditor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace StudioCore.Editors.GparamEditor;

public class GparamViewHandler
{
    public GparamEditorScreen Editor;
    public ProjectEntry Project;

    public List<GparamEditorView> TexViews = new();
    public GparamEditorView ActiveView;

    public bool AddNewView = false;

    // Docks the view windows into the editor's dockspace
    public readonly ViewDocking Docking = new("GparamEditorView");

    public GparamEditorView ViewToClose = null;

    public GparamViewHandler(GparamEditorScreen editor, ProjectEntry project)
    {
        Editor = editor;
        Project = project;

        var initialView = new GparamEditorView(Editor, Project, 0);

        TexViews = [initialView];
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

    public GparamEditorView AddView()
    {
        var index = 0;
        while (index < TexViews.Count)
        {
            if (TexViews[index] == null)
            {
                break;
            }

            index++;
        }

        GparamEditorView view = new(Editor, Project, index);

        if (index < TexViews.Count)
        {
            TexViews[index] = view;
        }
        else
        {
            TexViews.Add(view);
        }

        Docking.ViewAdded(index, ActiveView?.ViewIndex);
        ActiveView = view;

        return view;
    }

    public bool RemoveView(GparamEditorView view)
    {
        if (!TexViews.Contains(view))
        {
            return false;
        }

        // The map the view's viewport shows is its own, so it goes with it
        view.Universe.UnloadMap();
        view.Universe.Environment.Dispose();

        TexViews[view.ViewIndex] = null;

        // Its render pipeline's queues would otherwise keep running every frame, and its GPU targets stay allocated
        view.Dispose();

        if (view == ActiveView || ActiveView == null)
        {
            ActiveView = TexViews.FindLast(e => e != null);
        }

        return true;
    }

    /// <summary>
    /// Releases every view's viewport, for the project closing
    /// </summary>
    public void DisposeViews()
    {
        foreach (var view in TexViews)
        {
            view?.Dispose();
        }
    }

    public int CountViews()
    {
        return TexViews.Where(e => e != null).Count();
    }

    public void HandleViews(uint editorDockspaceId)
    {
        var activeView = ActiveView;

        foreach (var view in TexViews)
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
            Docking.SetNextWindowClass(GUI.DockGroup_GparamEditor, view.ViewIndex);
            // No background, as the viewport is drawn behind the windows
            if (ImGui.Begin($@"{displayTitle}###GparamEditorView##{view.ViewIndex}", GUI.GetDisplayViewWindowFlags() | Docking.WindowFlags(view.ViewIndex)))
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

                    ImGui.EndMenu();
                }
            }

            Docking.ViewShown(view.ViewIndex);

            var dsid = ImGui.GetID($"DockSpace_GparamEditor_View{view.ViewIndex}");
            view.BuildDefaultLayout(dsid, view.ViewIndex);
            GUI.KeepDockRatios(dsid);
            ImGui.DockSpace(dsid, new Vector2(0, 0), ref GUI.DockGroup_GparamEditorView);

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
