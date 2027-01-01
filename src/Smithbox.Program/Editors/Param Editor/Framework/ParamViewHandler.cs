using Hexa.NET.ImGui;
using StudioCore.Application;
using StudioCore.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace StudioCore.Editors.ParamEditor;

public class ParamViewHandler
{
    public ParamEditorScreen Editor;
    public ProjectEntry Project;

    public List<ParamEditorView> ParamEditorViews;
    public ParamEditorView ActiveView;

    public bool AddNewView = false;

    // Docks the view windows into the editor's dockspace
    public readonly ViewDocking Docking = new("ParamEditorView");

    public ParamEditorView ViewToClose = null;

    /// <summary>
    /// After an action added or removed rows of <paramref name="param"/>: rebuild the table group list of every
    /// view showing that param (not just the active view, with whatever param it happens to show).
    /// With <paramref name="refreshGroupRows"/>, also refresh the current group's rows and chances.
    /// </summary>
    public void RefreshTableGroupsFor(Andre.Formats.Param param, bool refreshGroupRows = false)
    {
        var paramKey = Project.Handler.ParamData.PrimaryBank.GetKeyForParam(param);

        if (paramKey == null)
            return;

        foreach (var view in ParamEditorViews)
        {
            if (view == null || view.Selection.GetActiveParam() != paramKey)
                continue;

            if (refreshGroupRows && view.ParamTableWindow.IsInTableGroupMode(paramKey))
            {
                view.ParamTableWindow.UpdateTableGroupSelection(view.ParamTableWindow.CurrentTableGroupID);
            }

            view.ParamTableWindow.UpdateTableSelection(paramKey);
        }
    }

    public ParamViewHandler(ParamEditorScreen editor, ProjectEntry project)
    {
        Editor = editor;
        Project = project;

        var initialView = new ParamEditorView(Editor, Project, 0);

        ParamEditorViews = [initialView];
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

    public ParamEditorView AddView()
    {
        var index = 0;
        while (index < ParamEditorViews.Count)
        {
            if (ParamEditorViews[index] == null)
            {
                break;
            }

            index++;
        }

        ParamEditorView view = new(Editor, Project, index);

        if (index < ParamEditorViews.Count)
        {
            ParamEditorViews[index] = view;
        }
        else
        {
            ParamEditorViews.Add(view);
        }

        Docking.ViewAdded(index, ActiveView?.ViewIndex);
        ActiveView = view;

        return view;
    }

    public bool RemoveView(ParamEditorView view)
    {
        if (!ParamEditorViews.Contains(view))
        {
            return false;
        }

        ParamEditorViews[view.ViewIndex] = null;

        if (view == ActiveView || ActiveView == null)
        {
            ActiveView = ParamEditorViews.FindLast(e => e != null);
        }

        return true;
    }

    public int CountViews()
    {
        return ParamEditorViews.Where(e => e != null).Count();
    }

    public void HandleViews(uint editorDockspaceId)
    {
        var activeView = ActiveView;

        foreach (var view in ParamEditorViews)
        {
            if (view == null)
            {
                continue;
            }

            var name = view.Selection.GetActiveRow() != null ? view.Selection.GetActiveRow().Name : null;

            var displayTitle = LOC.Get("EDITOR_Active_View");

            if (view != activeView)
            {
                displayTitle = LOC.Get("EDITOR_Inactive_View");
            }

            var rowName = Utils.ImGuiEscape(name, "null");

            if(view.Selection.ActiveParamExists())
            {
                rowName = $"{view.Selection.GetActiveParam()}";
            }

            displayTitle = $"{displayTitle} [{rowName}]";

            ImGui.SetNextWindowSize(new Vector2(300.0f, 200.0f) * DPI.UIScale(), ImGuiCond.FirstUseEver);

            if (CountViews() == 1)
            {
                displayTitle = LOC.Get("EDITOR_Active_View");
            }

            Docking.SetNextWindowDock(editorDockspaceId, view.ViewIndex);
            Docking.SetNextWindowClass(GUI.DockGroup_ParamEditor, view.ViewIndex);
            if (ImGui.Begin($@"{displayTitle}###ParamEditorView##{view.ViewIndex}", GUI.GetInnerWindowFlags() | Docking.WindowFlags(view.ViewIndex)))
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

            var dsid = ImGui.GetID($"DockSpace_ParamEditor_View{view.ViewIndex}");
            view.BuildDefaultLayout(dsid, view.ViewIndex);
            GUI.KeepDockRatios(dsid);
            ImGui.DockSpace(dsid, new Vector2(0, 0), ref GUI.DockGroup_ParamEditorView);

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
