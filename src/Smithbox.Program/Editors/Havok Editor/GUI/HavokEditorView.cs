using Hexa.NET.ImGui;
using StudioCore.Editors.Common;

namespace StudioCore.Editors.HavokEditor;

public class HavokEditorView : IEditorView
{
    public HavokEditorScreen Editor;
    public ProjectEntry Project;

    /// <summary>
    /// The file bank, shared by every view so they all edit and save the same objects
    /// </summary>
    public HavokBank HavokBank => Editor.HavokBank;

    public ActionManager ActionManager;

    public HavokSelection Selection;

    public HavokPropertyCache PropertyCache = new();

    public HavokCategoryView CategoryView;
    public HavokBinderView BinderView;
    public HavokFileView FileView;
    public HavokPropertyView PropertyView;
    public HavokToolView Tools;

    public int ViewIndex;
    private int _imguiId = -1;

    public HavokEditorView(HavokEditorScreen editor, ProjectEntry project, int imguiId)
    {
        Editor = editor;
        Project = project;

        ViewIndex = imguiId;
        _imguiId = imguiId;

        Selection = new(this, project);

        // The Behavior Editor's views only show behbnds
        if (editor.BehaviorMode)
            Selection.CategoryMode = HavokCategoryMode.Behavior;
        // The shown file's own profile (a file of another SDK or variant reads with its own), else the game's
        var projectProfile = HavokTypeUtils.GetProfile(project);
        PropertyCache.ProfileSource = () => Selection.SelectedFileWrapper?.Document?.Profile ?? projectProfile;
        ActionManager = new();

        // ActionPerformed is raised before the action is pushed onto the undo/redo stack,
        // so the stacks are checked on the next frame instead
        ActionManager.ActionPerformed += () =>
        {
            CheckForStructureChange = true;

            // The Properties window's vanilla colours are worked out again (files are shared by every view)
            HavokBank?.FieldCompare.Invalidate();

            // A val: search matches values, so any edit can change its matches (in every view, as they share files)
            foreach (var view in Editor.ViewHandler?.Views ?? new())
            {
                if (view != null && view.PropertyView.PropFilter.StartsWith("val:"))
                {
                    view.PropertyView.InvalidateSearchCache();
                }
            }
        };

        CategoryView = new(this, project);
        BinderView = new(this, project);
        FileView = new(this, project);
        PropertyView = new(this, project);
        Tools = new(this, project);
    }

    /// <summary>
    /// Undo the last action, first showing the file (or binder) it changes if another one is shown
    /// </summary>
    public void Undo()
    {
        if (!ActionManager.CanUndo())
            return;

        ShowActionTarget(ActionManager.PeekUndoAction());
        ActionManager.UndoAction();
    }

    /// <summary>
    /// Redo the last undone action, first showing the file (or binder) it changes if another one is shown
    /// </summary>
    public void Redo()
    {
        if (!ActionManager.CanRedo())
            return;

        ShowActionTarget(ActionManager.PeekRedoAction());
        ActionManager.RedoAction();
    }

    /// <summary>
    /// Select the category, binder and file an action applies to, so an undo/redo is never applied out of view.
    /// Logs which file it switched to.
    /// </summary>
    private void ShowActionTarget(EditorAction action)
    {
        HavokCategoryMode category;
        FileDictionaryEntry binderEntry;
        string filePath = null;

        if (action is IHavokFileAction { FileWrapper: not null } fileAction)
        {
            if (!HavokBank.FindWrapper(fileAction.FileWrapper, out category, out binderEntry, out filePath))
                return;
        }
        else if (action is IHavokBinderAction binderAction)
        {
            binderEntry = binderAction.BinderEntry;

            if (!HavokBank.FindBinder(binderEntry, out category, Selection.CategoryMode))
                return;
        }
        else
        {
            return;
        }

        var sameBinder = Selection.CategoryMode == category && Equals(Selection.BinderFileEntry, binderEntry);

        // Already shown (for a file action, the binder is enough)
        if (sameBinder && (filePath == null || filePath == Selection.FilePath))
            return;

        if (Selection.CategoryMode != category)
        {
            Selection.ClearSelection();
            Selection.CategoryMode = category;
            Selection.RebuildBinderAliasCache();
        }

        if (!sameBinder)
        {
            Selection.ClearFileSelection();
            Selection.BinderFileEntry = binderEntry;

            // No cache clear: the binder is already in the bank, and nothing needs evicting
            BinderView.PopulateFileList();
        }

        if (filePath != null)
        {
            FileView.SelectFile(filePath);

            Smithbox.Log(this, LOC.Get("HAVOK_Undo_Showing_File", Path.GetFileName(filePath), binderEntry.Filename));
        }
        else
        {
            Smithbox.Log(this, LOC.Get("HAVOK_Undo_Showing_Binder", binderEntry.Filename));
        }
    }

    private bool CheckForStructureChange = false;

    /// <summary>
    /// After an action that can add or remove objects (or its undo/redo), every view rebuilds
    /// the object lists it built from the file (the behavior tabs), since the views share the files
    /// </summary>
    private void HandleStructureChange()
    {
        if (!CheckForStructureChange)
            return;

        CheckForStructureChange = false;

        var changed = ActionManager.PeekUndoAction() is IHavokFileAction { ChangesStructure: true }
            || ActionManager.PeekRedoAction() is IHavokFileAction { ChangesStructure: true };

        if (!changed)
            return;

        foreach (var view in Editor.ViewHandler.Views)
        {
            if (view != null)
            {
                view.Selection.AppliedHavokTreeSearch = false;
                view.PropertyView.InvalidateSearchCache();
            }
        }
    }

    // The window names, shared by ImGui.Begin and the default layout, which docks windows by name
    private string CategoryListWindowName(int viewIndex) => $@"{LOC.Get("HAVOK_Window_Category_List")}##{Editor.IdPrefix}_CategoryList_{viewIndex}";
    private string BinderListWindowName(int viewIndex) => $@"{LOC.Get("HAVOK_Window_Binder_List")}##{Editor.IdPrefix}_BinderList_{viewIndex}";
    private string FileListWindowName(int viewIndex) => $@"{LOC.Get("HAVOK_Window_File_List")}##{Editor.IdPrefix}_FileList_{viewIndex}";
    private string CategoriesWindowName(int viewIndex) => $@"{LOC.Get("HAVOK_Window_Categories")}###{Editor.IdPrefix}_BehaviorCategories_{viewIndex}";
    private string ContentsWindowName(int viewIndex) => $@"{LOC.Get("HAVOK_Window_Contents")}##{Editor.IdPrefix}_Contents_{viewIndex}";
    private string GraphWindowName(int viewIndex) => $@"{LOC.Get("HAVOK_Window_Graph")}##{Editor.IdPrefix}_Graph_{viewIndex}";
    private string ScriptWindowName(int viewIndex) => $@"{LOC.Get("HAVOK_Window_Script")}##{Editor.IdPrefix}_Script_{viewIndex}";
    private string PropertiesWindowName(int viewIndex) => $@"{LOC.Get("HAVOK_Window_Properties")}##{Editor.IdPrefix}_Properties_{viewIndex}";
    private string ToolsWindowName(int viewIndex) => $@"{LOC.Get("HAVOK_Window_Tools")}##{Editor.IdPrefix}_Tools_{viewIndex}";

    /// <summary>
    /// The first time this view's dockspace is shown: a list column on the left (the Category, Binder and File lists;
    /// in the Behavior Editor, which has no Category or Binder list, the File list over the Categories), then the
    /// Contents with the Script as a tab (and the Categories above them in the Havok Editor), the Graph over the
    /// Properties, and the Tools window on the right. In the Behavior Editor the first view, which holds the character
    /// viewport, also gets a column with the Viewport over the Animation window, beside the Tools. Once the layout
    /// exists it is left alone. Call right before ImGui.DockSpace.
    /// </summary>
    public void BuildDefaultLayout(uint dockspaceId, int viewIndex)
    {
        if (!DockLayout.TryBegin(dockspaceId))
            return;

        // The viewport and its Animation window are shown in the first open view only: docking them into another
        // view's layout would move them out of the first view
        var hasViewer = Editor.BehaviorMode
            && Editor.ViewHandler.Views.FirstOrDefault(v => v != null)?.ViewIndex == viewIndex;

        DockLayout.Split(dockspaceId, ImGuiDir.Right, hasViewer ? 0.2f : 0.3f, out var toolsId, out var restId);

        if (hasViewer)
        {
            DockLayout.Split(restId, ImGuiDir.Right, 0.33f, out var viewerId, out var viewerRestId);
            restId = viewerRestId;
            DockLayout.Split(viewerId, ImGuiDir.Up, 0.42f, out var viewportId, out var animationId);

            DockLayout.Dock("###BehaviorEditorViewport", viewportId);
            DockLayout.Dock($"###{Editor.IdPrefix}_Animation", animationId);
        }

        DockLayout.Split(restId, ImGuiDir.Left, 0.15f, out var leftId, out var middleId);
        DockLayout.Split(middleId, ImGuiDir.Right, 0.5f, out var graphPropertiesId, out var contentsId);
        DockLayout.Split(graphPropertiesId, ImGuiDir.Up, 0.4f, out var graphId, out var propertiesId);

        if (Editor.BehaviorMode)
        {
            DockLayout.Split(leftId, ImGuiDir.Up, 0.34f, out var fileListId, out var categoriesId);

            DockLayout.Dock(FileListWindowName(viewIndex), fileListId);
            DockLayout.Dock(CategoriesWindowName(viewIndex), categoriesId);
        }
        else
        {
            DockLayout.Split(leftId, ImGuiDir.Up, 0.26f, out var categoryListId, out var bindersFilesId);
            DockLayout.Split(bindersFilesId, ImGuiDir.Up, 0.5f, out var binderListId, out var fileListId);
            DockLayout.Split(contentsId, ImGuiDir.Up, 0.13f, out var categoriesId, out var contentsRestId);
            contentsId = contentsRestId;

            DockLayout.Dock(CategoryListWindowName(viewIndex), categoryListId);
            DockLayout.Dock(BinderListWindowName(viewIndex), binderListId);
            DockLayout.Dock(FileListWindowName(viewIndex), fileListId);
            DockLayout.Dock(CategoriesWindowName(viewIndex), categoriesId);
        }

        DockLayout.Dock(ContentsWindowName(viewIndex), contentsId);
        DockLayout.Dock(ScriptWindowName(viewIndex), contentsId);
        DockLayout.Dock(GraphWindowName(viewIndex), graphId);
        DockLayout.Dock(PropertiesWindowName(viewIndex), propertiesId);
        DockLayout.Dock(ToolsWindowName(viewIndex), toolsId);

        DockLayout.Finish(dockspaceId);

        // The tab shown first, where windows share a node
        DockLayout.Select(ContentsWindowName(viewIndex), contentsId);
    }

    public void Display(uint dockspaceId, int viewIndex, bool doFocus, bool isActiveView)
    {
        HandleStructureChange();

        // The Behavior Editor shows behbnds only, as one list of their files: no Category or Binder window
        if (!Editor.BehaviorMode)
            DisplayCategoryAndBinderWindows(dockspaceId, viewIndex);

        DisplayCommonWindows(dockspaceId, viewIndex);
    }

    private void DisplayCategoryAndBinderWindows(uint dockspaceId, int viewIndex)
    {
        // Category
        // -> Type of hkx to populate/reference

        ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
        ImGui.SetNextWindowClass(ref Editor.ViewDockGroup);
        if (ImGui.Begin(CategoryListWindowName(viewIndex), GUI.GetInnerWindowFlags()))
        {
            var width = ImGui.GetContentRegionAvail().X;
            var height = ImGui.GetContentRegionAvail().Y;

            if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
            {
                Editor.SetFocus(EditorFocusContext.HavokEditor_CategoryList);
                Editor.ViewHandler.ActiveView = this;
            }

            CategoryView.Draw();
        }

        ImGui.End();

        // Binder List
        // -> Binders that contain the specified type of hkx files

        ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
        ImGui.SetNextWindowClass(ref Editor.ViewDockGroup);
        if (ImGui.Begin(BinderListWindowName(viewIndex), GUI.GetInnerWindowFlags()))
        {
            var width = ImGui.GetContentRegionAvail().X;
            var height = ImGui.GetContentRegionAvail().Y;

            if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
            {
                Editor.SetFocus(EditorFocusContext.HavokEditor_BinderList);
                Editor.ViewHandler.ActiveView = this;
            }

            BinderView.Draw();
        }

        ImGui.End();
    }

    private void DisplayCommonWindows(uint dockspaceId, int viewIndex)
    {
        // File List
        // -> The hkx files within a binder

        ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
        ImGui.SetNextWindowClass(ref Editor.ViewDockGroup);
        if (ImGui.Begin(FileListWindowName(viewIndex), GUI.GetInnerWindowFlags()))
        {
            var width = ImGui.GetContentRegionAvail().X;
            var height = ImGui.GetContentRegionAvail().Y;

            if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
            {
                Editor.SetFocus(EditorFocusContext.HavokEditor_FileList);
                Editor.ViewHandler.ActiveView = this;
            }

            FileView.Draw();
        }

        ImGui.End();

        // The behavior symbols (or the file outline) are built from the shown file before the
        // Categories and Contents windows draw (the Properties window used to do this, but it now draws after them)
        if (Selection.SelectedFileWrapper?.Root is { } shownRoot)
        {
            Selection.ApplyFileSpecificTreeSearches(shownRoot);
        }

        var behaviorView = PropertyView.BehaviorView;
        var fileOutlineView = PropertyView.FileOutlineView;

        // A Problems or Search result waiting for its file to be shown
        behaviorView.ProcessPendingJump();

        // The shown file's changes against the game's copy, for the lists' colours
        behaviorView.Changes.Update(behaviorView.IsShown ? behaviorView.Symbols : null);

        // Categories
        // -> What the Contents window lists: for a behavior (Outline, Animations, State Machines ...),
        //    for any other file (Outline)

        ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
        ImGui.SetNextWindowClass(ref Editor.ViewDockGroup);
        if (ImGui.Begin(CategoriesWindowName(viewIndex), GUI.GetInnerWindowFlags()))
        {
            if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
            {
                Editor.SetFocus(EditorFocusContext.HavokEditor_BehaviorCategories);
                Editor.ViewHandler.ActiveView = this;
            }

            if (behaviorView.IsShown)
                behaviorView.DisplayCategoryWindow();
            else
                fileOutlineView.DisplayCategoryWindow();
        }

        ImGui.End();

        // Contents
        // -> The selected category's list (the Outline tree, the Animations table ...)

        ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
        ImGui.SetNextWindowClass(ref Editor.ViewDockGroup);
        if (ImGui.Begin(ContentsWindowName(viewIndex), GUI.GetInnerWindowFlags()))
        {
            if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
            {
                Editor.SetFocus(EditorFocusContext.HavokEditor_Contents);
                Editor.ViewHandler.ActiveView = this;

                // The property panel follows the window clicked last
                if (ImGui.IsMouseClicked(ImGuiMouseButton.Left) || ImGui.IsMouseClicked(ImGuiMouseButton.Right))
                    behaviorView.SelectionSource = HavokBehaviorSelectionSource.Contents;
            }

            if (behaviorView.IsShown)
                behaviorView.DisplayContentsWindow();
            else
                fileOutlineView.DisplayContentsWindow();
        }

        ImGui.End();

        // Graph
        // -> The state machine of the Contents selection
        // Hidden unless a behavior graph is shown, or the Behavior category is picked and its file is still to be chosen
        // (a window that isn't submitted keeps its dock slot, so it comes back where it was)

        var showGraph = behaviorView.IsShown
            || (Selection.CategoryMode is HavokCategoryMode.Behavior && Selection.SelectedFileWrapper?.Root == null);

        if (showGraph)
        {
            ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
            ImGui.SetNextWindowClass(ref Editor.ViewDockGroup);
            if (ImGui.Begin(GraphWindowName(viewIndex), GUI.GetInnerWindowFlags()))
            {
                if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
                {
                    Editor.SetFocus(EditorFocusContext.HavokEditor_Graph);
                    Editor.ViewHandler.ActiveView = this;

                    if (ImGui.IsMouseClicked(ImGuiMouseButton.Left))
                        behaviorView.SelectionSource = HavokBehaviorSelectionSource.Graph;
                }

                behaviorView.DisplayGraphWindow();
            }

            ImGui.End();
        }

        // Script
        // -> The shown behavior file's action scripts (decompiled), where call sites and callbacks jump to
        if (behaviorView.IsShown)
        {
            ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
            ImGui.SetNextWindowClass(ref Editor.ViewDockGroup);

            if (behaviorView.ScriptView.FocusRequested)
            {
                ImGui.SetNextWindowFocus();
                behaviorView.ScriptView.FocusRequested = false;
            }

            if (ImGui.Begin(ScriptWindowName(viewIndex), GUI.GetInnerWindowFlags()))
            {
                if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
                    Editor.ViewHandler.ActiveView = this;

                behaviorView.ScriptView.DisplayWindow();
            }

            ImGui.End();
        }

        // Properties
        // -> Editor for the havok properties (copy MapHavokPropertyView)

        ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
        ImGui.SetNextWindowClass(ref Editor.ViewDockGroup);
        if (ImGui.Begin(PropertiesWindowName(viewIndex), GUI.GetInnerWindowFlags()))
        {
            var width = ImGui.GetContentRegionAvail().X;
            var height = ImGui.GetContentRegionAvail().Y;

            if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
            {
                Editor.SetFocus(EditorFocusContext.HavokEditor_Properties);
                Editor.ViewHandler.ActiveView = this;
            }

            PropertyView.Draw();
        }

        ImGui.End();

        // Tools
        if (Editor.ShowToolWindow)
        {
            ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
            ImGui.SetNextWindowClass(ref Editor.ViewDockGroup);
            if (ImGui.Begin(ToolsWindowName(viewIndex), GUI.GetInnerWindowFlags()))
            {
                var width = ImGui.GetContentRegionAvail().X;
                var height = ImGui.GetContentRegionAvail().Y;

                if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
                {
                    Editor.SetFocus(EditorFocusContext.HavokEditor_Tools);
                    Editor.ViewHandler.ActiveView = this;
                }

                Tools.Draw();
            }

            ImGui.End();
        }

        // Viewport and Animation
        // -> The behavior selection's clips played on a character (the Behavior Editor's only)
        if (Editor.BehaviorMode)
            Editor.Viewer?.Display(dockspaceId, this);

        // The behavior dialogs (Add Animation, Clone State ...) can be opened from the Contents or Graph window,
        // so they're drawn here, outside both, where they're opened and drawn in the same place
        behaviorView.ActionsView.DisplayDialogs();
    }
}
