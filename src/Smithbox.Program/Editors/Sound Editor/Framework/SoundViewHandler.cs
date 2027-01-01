using StudioCore.Application;
using Hexa.NET.ImGui;
using System.Numerics;

namespace StudioCore.Editors.SoundEditor;

/// <summary>
/// The Sound Editor's views: each has its own selection, windows and undo history, over the shared banks and player
/// </summary>
public class SoundViewHandler
{
    public SoundEditorScreen Editor;
    public ProjectEntry Project;

    public List<SoundEditorView> Views = new();
    public SoundEditorView ActiveView;

    public bool AddNewView = false;

    // Docks the view windows into the editor's dockspace
    public readonly ViewDocking Docking = new("SoundEditorView");

    public SoundEditorView ViewToClose = null;

    public SoundViewHandler(SoundEditorScreen editor, ProjectEntry project)
    {
        Editor = editor;
        Project = project;

        var initialView = new SoundEditorView(Editor, Project, 0);

        Views = [initialView];
        ActiveView = initialView;
    }

    /// <summary>The open views (closed views leave a null in <see cref="Views"/> so their index can be reused)</summary>
    public IEnumerable<SoundEditorView> OpenViews => Views.Where(e => e != null);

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

    public SoundEditorView AddView()
    {
        var index = 0;
        while (index < Views.Count)
        {
            if (Views[index] == null)
                break;

            index++;
        }

        SoundEditorView view = new(Editor, Project, index);

        if (index < Views.Count)
            Views[index] = view;
        else
            Views.Add(view);

        Docking.ViewAdded(index, ActiveView?.ViewIndex);
        ActiveView = view;

        return view;
    }

    public bool RemoveView(SoundEditorView view)
    {
        if (!Views.Contains(view))
            return false;

        Views[view.ViewIndex] = null;

        if (view == ActiveView || ActiveView == null)
            ActiveView = Views.FindLast(e => e != null);

        return true;
    }

    public int CountViews()
    {
        return Views.Count(e => e != null);
    }

    public void HandleViews(uint editorDockspaceId)
    {
        var activeView = ActiveView;

        foreach (var view in Views)
        {
            if (view == null)
                continue;

            var displayTitle = LOC.Get("EDITOR_Active_View");

            if (view != activeView)
                displayTitle = LOC.Get("EDITOR_Inactive_View");

            displayTitle = $"{displayTitle} [{view.ViewIndex}]";

            ImGui.SetNextWindowSize(new Vector2(300.0f, 200.0f) * DPI.UIScale(), ImGuiCond.FirstUseEver);

            if (CountViews() == 1)
                displayTitle = LOC.Get("EDITOR_Active_View");

            Docking.SetNextWindowDock(editorDockspaceId, view.ViewIndex);
            Docking.SetNextWindowClass(GUI.DockGroup_SoundEditor, view.ViewIndex);
            if (ImGui.Begin($@"{displayTitle}###SoundEditorView##{view.ViewIndex}", GUI.GetInnerWindowFlags() | Docking.WindowFlags(view.ViewIndex)))
            {
                if (ImGui.IsItemClicked(ImGuiMouseButton.Left))
                    ActiveView = view;

                if (ImGui.BeginPopupContextItem())
                {
                    if (ImGui.MenuItem($"{LOC.Get("EDITOR_Add_View")}##addView"))
                        AddNewView = true;

                    // Don't let the user close the only view
                    if (CountViews() > 1)
                    {
                        if (ImGui.MenuItem($"{LOC.Get("EDITOR_Close_View")}##closeView"))
                            ViewToClose = view;
                    }

                    ImGui.EndPopup();
                }
            }

            Docking.ViewShown(view.ViewIndex);

            var dsid = ImGui.GetID($"DockSpace_SoundEditor_View{view.ViewIndex}");
            view.BuildDefaultLayout(dsid);
            GUI.KeepDockRatios(dsid);
            ImGui.DockSpace(dsid, new Vector2(0, 0), ref GUI.DockGroup_SoundEditorView);

            view.Display(dsid);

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
