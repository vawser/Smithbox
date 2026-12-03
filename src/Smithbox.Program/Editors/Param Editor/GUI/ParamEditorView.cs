using Andre.Formats;
using Hexa.NET.ImGui;
using StudioCore.Application;
using StudioCore.Editors.Common;

namespace StudioCore.Editors.ParamEditor;


public class ParamEditorView : IEditorView
{
    public ParamEditorScreen Editor;
    public ProjectEntry Project;

    public ParamSelection Selection;

    public ParamListWindow ParamListWindow;
    public ParamTableWindow ParamTableWindow;
    public ParamRowWindow ParamRowWindow;
    public ParamFieldWindow ParamFieldWindow;
    public StayParamFieldWindow StayParamFieldWindow;
    public ParamToolMenu ToolMenu;

    public ParamRowDecorators RowDecorators;
    public ParamFieldDecorators FieldDecorators;
    public RandomAppearPanel RandomAppearPanel;
    public MapPlacementPanel MapPlacementPanel;
    public ParamFieldInput FieldInputHandler;
    public MassEdit MassEdit;

    public int ViewIndex;
    private int _imguiId = -1;

    public bool JumpToSelectedRow = false;
    public bool _isSearchBarActive = false;

    public ParamEditorView(ParamEditorScreen editor, ProjectEntry project, int imguiId)
    {
        Editor = editor;
        Project = project;

        ViewIndex = imguiId;
        _imguiId = imguiId;

        Selection = new(editor, project);

        RowDecorators = new ParamRowDecorators(editor, project, this);
        FieldDecorators = new ParamFieldDecorators(editor, project, this);
        RandomAppearPanel = new RandomAppearPanel(this);
        MapPlacementPanel = new MapPlacementPanel(this);
        FieldInputHandler = new ParamFieldInput(editor, project, this);
        MassEdit = new MassEdit(editor, project, this);

        ParamListWindow = new ParamListWindow(editor, project, this);
        ParamTableWindow = new ParamTableWindow(editor, project, this);
        ParamRowWindow = new ParamRowWindow(editor, project, this);
        ParamFieldWindow = new ParamFieldWindow(editor, project, this);
        StayParamFieldWindow = new StayParamFieldWindow(editor, project, this);
        ToolMenu = new ParamToolMenu(this, project);
    }

    /// <summary>
    /// The first time this view's dockspace is shown: Params, Tables, Rows and Fields as columns left to right
    /// (Tables only takes room for params shown as table groups; Stay Param fields share the Fields column), and
    /// the Tools window on the right. Once the layout exists it is left alone. Call right before ImGui.DockSpace.
    /// The windows are named "&lt;label&gt;###paramEditor_...", so they dock by the part from ###.
    /// </summary>
    public void BuildDefaultLayout(uint dockspaceId, int viewIndex)
    {
        if (!DockLayout.TryBegin(dockspaceId))
            return;

        DockLayout.Split(dockspaceId, ImGuiDir.Right, 0.22f, out var toolsId, out var restId);
        DockLayout.Split(restId, ImGuiDir.Left, 0.2f, out var paramsId, out var tablesRowsFieldsId);
        DockLayout.Split(tablesRowsFieldsId, ImGuiDir.Left, 0.45f, out var tablesRowsId, out var fieldsId);
        DockLayout.Split(tablesRowsId, ImGuiDir.Left, 0.5f, out var tablesId, out var rowsId);

        DockLayout.Dock($"###paramEditor_ParamList_{viewIndex}", paramsId);
        DockLayout.Dock($"###paramEditor_TableList_{viewIndex}", tablesId);
        DockLayout.Dock($"###paramEditor_RowList_{viewIndex}", rowsId);
        DockLayout.Dock($"###paramEditor_FieldList_{viewIndex}", fieldsId);
        DockLayout.Dock($"###paramEditor_StayParam_FieldList_{viewIndex}", fieldsId);
        DockLayout.Dock($"###paramEditor_ToolWindow_{viewIndex}", toolsId);

        DockLayout.Finish(dockspaceId);
    }

    public void Display(uint dockspaceId, int viewIndex, bool doFocus, bool isActiveView)
    {
        var scrollTo = 0f;

        var activeParam = Selection.GetActiveParam();
        Param.Row activeRow = Selection.GetActiveRow();

        // Params
        ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
        ImGui.SetNextWindowClass(ref GUI.DockGroup_ParamEditorView);
        if (ImGui.Begin($@"{LOC.Get("PARAM_Window_Params")}###paramEditor_ParamList_{viewIndex}", GUI.GetInnerWindowFlags()))
        {
            var width = ImGui.GetContentRegionAvail().X;
            var height = ImGui.GetContentRegionAvail().Y;

            if (IsWindowActivated())
            {
                FocusManager.SetFocus(EditorFocusContext.ParamEditor_ParamList);
                Editor.ViewHandler.ActiveView = this;
            }

            ParamListWindow.Display(doFocus, isActiveView, scrollTo);
        }

        ImGui.End();

        // Tables
        if (Selection.ActiveStayParam == null)
        {
            if (ParamTableWindow.IsInTableGroupMode(activeParam))
            {
                ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
                ImGui.SetNextWindowClass(ref GUI.DockGroup_ParamEditorView);
                if (ImGui.Begin($@"{LOC.Get("PARAM_Window_Tables")}###paramEditor_TableList_{viewIndex}", GUI.GetInnerWindowFlags()))
                {
                    var width = ImGui.GetContentRegionAvail().X;
                    var height = ImGui.GetContentRegionAvail().Y;

                    if (IsWindowActivated())
                    {
                        FocusManager.SetFocus(EditorFocusContext.ParamEditor_TableList);
                        Editor.ViewHandler.ActiveView = this;
                    }

                    ParamTableWindow.Display(doFocus, isActiveView, scrollTo, activeParam);
                }

                ImGui.End();
            }
        }

        // Rows
        if (Selection.ActiveStayParam == null)
        {
            ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
            ImGui.SetNextWindowClass(ref GUI.DockGroup_ParamEditorView);
            if (ImGui.Begin($@"{LOC.Get("PARAM_Window_Rows")}###paramEditor_RowList_{viewIndex}", GUI.GetInnerWindowFlags()))
            {
                var width = ImGui.GetContentRegionAvail().X;
                var height = ImGui.GetContentRegionAvail().Y;

                if (IsWindowActivated())
                {
                    FocusManager.SetFocus(EditorFocusContext.ParamEditor_RowList);
                    Editor.ViewHandler.ActiveView = this;
                }

                ParamRowWindow.Display(doFocus, isActiveView, scrollTo, activeParam);
            }

            ImGui.End();
        }

        if (Selection.ActiveStayParam == null)
        {
            // Fields
            ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
            ImGui.SetNextWindowClass(ref GUI.DockGroup_ParamEditorView);
            if (ImGui.Begin($@"{LOC.Get("PARAM_Window_Fields")}###paramEditor_FieldList_{viewIndex}", GUI.GetInnerWindowFlags()))
            {
                var width = ImGui.GetContentRegionAvail().X;
                var height = ImGui.GetContentRegionAvail().Y;

                if (IsWindowActivated())
                {
                    FocusManager.SetFocus(EditorFocusContext.ParamEditor_FieldList);
                    Editor.ViewHandler.ActiveView = this;
                }

                ParamFieldWindow.Display(isActiveView, activeParam, activeRow);
            }

            ImGui.End();
        }

        // Stay Param: Fields
        if (Selection.ActiveStayParam != null)
        {
            // Fields
            ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
            ImGui.SetNextWindowClass(ref GUI.DockGroup_ParamEditorView);
            if (ImGui.Begin($@"{LOC.Get("PARAM_Window_StayParam_Fields")}###paramEditor_StayParam_FieldList_{viewIndex}", GUI.GetInnerWindowFlags()))
            {
                var width = ImGui.GetContentRegionAvail().X;
                var height = ImGui.GetContentRegionAvail().Y;

                if (IsWindowActivated())
                {
                    FocusManager.SetFocus(EditorFocusContext.ParamEditor_StayParamFieldList);
                    Editor.ViewHandler.ActiveView = this;
                }

                StayParamFieldWindow.Display(isActiveView);
            }

            ImGui.End();
        }

        // Tools
        if (CFG.Current.Interface.Interface_ParamEditor_ToolWindow)
        {
            ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
            ImGui.SetNextWindowClass(ref GUI.DockGroup_ParamEditorView);
            if (ImGui.Begin($@"{LOC.Get("PARAM_Window_Tool_Window")}###paramEditor_ToolWindow_{viewIndex}", GUI.GetInnerWindowFlags()))
            {
                var width = ImGui.GetContentRegionAvail().X;
                var height = ImGui.GetContentRegionAvail().Y;

                if (IsWindowActivated())
                {
                    FocusManager.SetFocus(EditorFocusContext.ParamEditor_Tools);
                    Editor.ViewHandler.ActiveView = this;
                }

                ToolMenu.Draw();
            }

            ImGui.End();
        }
    }

    /// <summary>
    /// Whether the current window (or a child of it) should make this the active view: it has keyboard focus,
    /// or it was just clicked (left or right, so a right-click context menu also acts on this view).
    /// This used to be "hovered", which made shortcuts act on whichever view the mouse was resting over.
    /// </summary>
    private static bool IsWindowActivated()
    {
        if (ImGui.IsWindowFocused(ImGuiFocusedFlags.ChildWindows))
            return true;

        return ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows)
            && (ImGui.IsMouseClicked(ImGuiMouseButton.Left) || ImGui.IsMouseClicked(ImGuiMouseButton.Right));
    }

    public ParamData GetParamData()
    {
        return Project.Handler.ParamData;
    }

    public ParamBank GetPrimaryBank()
    {
        return Project.Handler.ParamData.PrimaryBank;
    }

    public ParamBank GetVanillaBank()
    {
        return Project.Handler.ParamData.VanillaBank;
    }

    public void RefreshDecorators()
    {
        RowDecorators.Refresh();
    }
}
