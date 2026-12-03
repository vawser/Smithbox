using Hexa.NET.ImGui;
using StudioCore.Application;
using StudioCore.Editors.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace StudioCore.Editors.FileBrowser;

public class FileEditorView : IEditorView
{
    public FileBrowserScreen Editor;
    public ProjectEntry Project;

    public ActionManager ActionManager = new();

    public FileSelection Selection;

    public FileListView FileList;
    public FileItemView ItemViewer;
    public FileToolView ToolView;

    public int ViewIndex;

    public FileEditorView(FileBrowserScreen editor, ProjectEntry project, int imguiId)
    {
        Editor = editor;
        Project = project;

        ViewIndex = imguiId;

        Selection = new(this, project);

        FileList = new(this, project);
        ItemViewer = new(this, project);
        ToolView = new(this, project);
    }


    /// <summary>
    /// The first time this view's dockspace is shown: the File List on the left, the Item Viewer in the middle, and
    /// the Tools window on the right. Once the layout exists it is left alone. Call right before ImGui.DockSpace. The
    /// windows are named "&lt;label&gt;###fileBrowser_...", so they dock by the part from ###.
    /// </summary>
    public void BuildDefaultLayout(uint dockspaceId, int viewIndex)
    {
        if (!DockLayout.TryBegin(dockspaceId))
            return;

        DockLayout.Split(dockspaceId, ImGuiDir.Right, 0.26f, out var toolsId, out var restId);
        DockLayout.Split(restId, ImGuiDir.Left, 0.24f, out var fileListId, out var itemViewerId);

        DockLayout.Dock($"###fileBrowser_FileList_{viewIndex}", fileListId);
        DockLayout.Dock($"###fileBrowser_ItemViwwer_{viewIndex}", itemViewerId);
        DockLayout.Dock($"###fileBrowser_ToolWindow_{viewIndex}", toolsId);

        DockLayout.Finish(dockspaceId);
    }

    public void Display(uint dockspaceId, int viewIndex, bool doFocus, bool isActiveView)
    {
        // File List
        ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
        ImGui.SetNextWindowClass(ref GUI.DockGroup_FileBrowserView);
        if (ImGui.Begin($@"{LOC.Get("FILE_FileBrowser_File_List")}###fileBrowser_FileList_{viewIndex}", GUI.GetInnerWindowFlags()))
        {
            if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
            {
                FocusManager.SetFocus(EditorFocusContext.FileBrowser_FileList);
                Editor.ViewHandler.ActiveView = this;
            }

            FileList.Display();
        }

        ImGui.End();

        // Item Viewer
        ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
        ImGui.SetNextWindowClass(ref GUI.DockGroup_FileBrowserView);
        if (ImGui.Begin($@"{LOC.Get("FILE_FileBrowser_Item_Viewer")}###fileBrowser_ItemViwwer_{viewIndex}", GUI.GetInnerWindowFlags()))
        {
            if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
            {
                FocusManager.SetFocus(EditorFocusContext.FileBrowser_Item);
                Editor.ViewHandler.ActiveView = this;
            }

            ItemViewer.Display();
        }

        ImGui.End();


        if (CFG.Current.Interface.Interface_FileBrowser_ToolView)
        {
            // Tools
            ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
            ImGui.SetNextWindowClass(ref GUI.DockGroup_FileBrowserView);
            if (ImGui.Begin($@"{LOC.Get("FILE_FileBrowser_Tools")}###fileBrowser_ToolWindow_{viewIndex}", GUI.GetInnerWindowFlags()))
            {
                if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
                {
                    FocusManager.SetFocus(EditorFocusContext.FileBrowser_Tools);
                    Editor.ViewHandler.ActiveView = this;
                }

                ToolView.Display();
            }

            ImGui.End();
        }
    }
}
