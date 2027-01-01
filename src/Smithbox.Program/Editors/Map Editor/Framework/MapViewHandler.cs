using Hexa.NET.ImGui;
using StudioCore.Application;
using StudioCore.Editors.ModelEditor;
using StudioCore.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace StudioCore.Editors.MapEditor;

public class MapViewHandler
{
    public MapEditorScreen Editor;
    public ProjectEntry Project;

    public List<MapEditorView> Views = new();
    public MapEditorView ActiveView;

    public bool AddNewView = false;

    // Docks the view windows into the editor's dockspace
    public readonly ViewDocking Docking = new("MapEditorView");

    public MapEditorView ViewToClose = null;

    public MapViewHandler(MapEditorScreen editor, ProjectEntry project)
    {
        Editor = editor;
        Project = project;

        var initialView = new MapEditorView(Editor, Project, 0);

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

    public MapEditorView AddView()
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

        MapEditorView view = new(Editor, Project, index);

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

    public bool RemoveView(MapEditorView view)
    {
        if (!Views.Contains(view))
        {
            return false;
        }

        // Its loads build their maps on other threads with this view's banks and render scene, which closing it
        // would dispose under them. Any view's load counts: closing finishes a prefab import or mass create at once,
        // and those wait while any map loads (the edit lock).
        if (view.IsAnyMapLoading())
        {
            Smithbox.LogError(this, LOC.Get("MAP_Universe_Log_Close_View_While_Loading"));
            return false;
        }

        // Completed before the prompt below, as finishing them adds objects, so the prompt sees those edits
        view.PrefabTool.FinishImport();
        view.CreateAction.MassCreate.Finish();

        // Maps loaded by this view are bound to its render scene and banks,
        // so they cannot outlive it; unload them, confirming first if any have unsaved changes
        var ownedMaps = Project.Handler.MapData.PrimaryBank.Maps.Values
            .Select(e => e.MapContainer)
            .Where(e => e != null && e.OwnerView == view)
            .ToList();

        // Save, discard or keep the view open
        if (!view.Universe.ConfirmUnload(ownedMaps, "MAP_View_Dialog_Close_Unsaved"))
        {
            return false;
        }

        // One collection at the end rather than two per map
        foreach (var map in ownedMaps)
        {
            view.Universe.UnloadMap(map.Name, collectGarbage: false);
        }

        Views[view.ViewIndex] = null;

        // Its render pipelines' queues would otherwise keep running every frame, and its GPU targets stay allocated
        view.Dispose();

        GC.Collect();

        if (view == ActiveView || ActiveView == null)
        {
            ActiveView = Views.FindLast(e => e != null);
        }

        return true;
    }

    /// <summary>
    /// Releases every view's viewports, for the project closing (the maps go with the project's map data)
    /// </summary>
    public void DisposeViews()
    {
        foreach (var view in Views)
        {
            view?.Dispose();
        }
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
            Docking.SetNextWindowClass(GUI.DockGroup_MapEditor, view.ViewIndex);
            if (ImGui.Begin($@"{displayTitle}###MapEditorView##{view.ViewIndex}", GUI.GetDisplayViewWindowFlags() | Docking.WindowFlags(view.ViewIndex)))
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

            var dsid = ImGui.GetID($"DockSpace_MapEdit_View{view.ViewIndex}");
            view.BuildDefaultLayout(dsid, view.ViewIndex);
            GUI.KeepDockRatios(dsid);
            ImGui.DockSpace(dsid, new Vector2(0, 0), ref GUI.DockGroup_MapEditorView);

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
