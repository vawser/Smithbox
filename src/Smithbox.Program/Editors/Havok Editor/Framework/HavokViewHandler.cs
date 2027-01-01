using StudioCore.Application;
using Hexa.NET.ImGui;
using System.Numerics;

namespace StudioCore.Editors.HavokEditor;

public class HavokViewHandler
{
    public HavokEditorScreen Editor;
    public ProjectEntry Project;

    public List<HavokEditorView> Views = new();
    public HavokEditorView ActiveView;

    public bool AddNewView = false;

    // Docks the view windows into the editor's dockspace; the window ID follows the editor's mode
    public readonly ViewDocking Docking;

    public HavokEditorView ViewToClose = null;

    public HavokViewHandler(HavokEditorScreen editor, ProjectEntry project)
    {
        Editor = editor;
        Project = project;

        Docking = new(() => Editor.BehaviorMode ? "BehaviorHavokView" : "HavokEditorView");

        var initialView = new HavokEditorView(Editor, Project, 0);

        Views = [initialView];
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

    public HavokEditorView AddView()
    {
        var index = 0;
        while (index < Views.Count)
        {
            if (Views[index] == null)
            {
                break;
            }

            index++;
        }

        HavokEditorView view = new(Editor, Project, index);

        if (index < Views.Count)
        {
            Views[index] = view;
        }
        else
        {
            Views.Add(view);
        }

        Docking.ViewAdded(index, ActiveView?.ViewIndex);
        ActiveView = view;

        return view;
    }

    public bool RemoveView(HavokEditorView view)
    {
        if (!Views.Contains(view))
        {
            return false;
        }

        Views[view.ViewIndex] = null;

        // Stop the closed view's script file watchers
        view.Tools.CharacterReloader.Dispose();

        if (view == ActiveView || ActiveView == null)
        {
            ActiveView = Views.FindLast(e => e != null);
        }

        return true;
    }

    public int CountViews()
    {
        return Views.Where(e => e != null).Count();
    }

    public void HandleViews(uint editorDockspaceId)
    {
        var activeView = ActiveView;

        foreach (var view in Views)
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
            Docking.SetNextWindowClass(Editor.EditorDockGroup, view.ViewIndex);
            if (ImGui.Begin($@"{displayTitle}###{(Editor.BehaviorMode ? "BehaviorHavokView" : "HavokEditorView")}##{view.ViewIndex}", GUI.GetDisplayViewWindowFlags() | Docking.WindowFlags(view.ViewIndex)))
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

            var dsid = ImGui.GetID($"DockSpace_HavokEdit_View{view.ViewIndex}");
            view.BuildDefaultLayout(dsid, view.ViewIndex);
            GUI.KeepDockRatios(dsid);
            ImGui.DockSpace(dsid, new Vector2(0, 0), ref Editor.ViewDockGroup);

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
