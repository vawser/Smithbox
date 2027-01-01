using Hexa.NET.ImGui;
using StudioCore.Editors.Common;
using StudioCore.Keybinds;
using System.Numerics;
using Veldrid;
using Veldrid.Sdl2;

namespace StudioCore.Editors.LuaEditor;

/// <summary>
/// The Lua Editor: the Lua scripts in a project's binders (the AI of ER and NR, *.luabnd), as text. Bytecode is decompiled when a
/// script is first shown; an edited script is saved as Shift-JIS source, which the game loads. See
/// Claude/Documentation/Lua and AI.md.
/// </summary>
public class LuaEditorScreen : EditorScreen
{
    public ProjectEntry Project;

    public LuaFileList FileList;
    public LuaScriptView ScriptView;
    public LuaBattleView BattleView;
    public LuaToolWindow ToolWindow;
    public LuaViewer Viewer;
    public LuaDefinitionIndex Definitions;
    public LuaCompletionSource Completion;
    public LuaScriptCommands Commands;

    public LuaContainer SelectedContainer { get; private set; }
    public LuaScript SelectedScript { get; private set; }

    public LuaEditorScreen(ProjectEntry project)
    {
        Project = project;
        FileList = new(this);
        ScriptView = new(this);
        BattleView = new(this);
        ToolWindow = new(this);
        Viewer = new(this);
        Definitions = new(this);
        Completion = new(this);
        Commands = new(this);
    }

    public string EditorName => "Lua Editor##LuaEditor";
    public string CommandEndpoint => "lua";
    public string SaveType => "Lua";
    public string WindowName => "";
    public bool HasDocked { get; set; }

    public LuaBank Bank => Project.Handler.LuaData?.PrimaryBank;

    public void OnGUI(string[] commands)
    {
        MonitorShortcuts();
        ParseCommands(commands);

        if (ImGui.BeginMenuBar())
        {
            FileMenu();
            EditMenu();
            ViewMenu();
            ImGui.EndMenuBar();
        }

        var dsid = ImGui.GetID("DockSpace_LuaEditor");
        BuildDefaultLayout(dsid);
        GUI.KeepDockRatios(dsid);
        ImGui.DockSpace(dsid, new Vector2(0, 0), ImGuiDockNodeFlags.None, ref GUI.DockGroup_LuaEditor);

        if (Bank == null)
            return;

        Definitions.Update();

        Window("LUA_Window_Files", "luaEditor_Files", EditorFocusContext.LuaEditor_FileList, dsid, FileList.Draw);
        Window("LUA_Window_Script", "luaEditor_Script", EditorFocusContext.LuaEditor_Script, dsid, ScriptView.Draw,
            GUI.GetInnerWindowFlags() | ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoScrollWithMouse);
        // The battle simulation follows the selected script even while its tool is closed (it is drawn in the Tools window)
        BattleView.Sync();
        if (CFG.Current.Interface.Interface_LuaEditor_ToolWindow)
            Window("LUA_Window_Tools", "luaEditor_Tools", EditorFocusContext.LuaEditor_Tools, dsid, ToolWindow.Draw);

        // The AI simulation's viewport: one window, docked with the others
        Viewer.Display(dsid);

        // The create / duplicate / delete script dialogs
        Commands.Draw();
    }

    /// <summary>
    /// The first time the editor's dockspace is shown: Files over the Script on the left, the AI simulation's viewport
    /// in the middle, and the Tools window on the right. Once the layout exists it is left alone. Call right before
    /// ImGui.DockSpace. The windows are named "&lt;label&gt;###luaEditor_...", so they dock by the part from ###.
    /// </summary>
    private void BuildDefaultLayout(uint dockspaceId)
    {
        if (!DockLayout.TryBegin(dockspaceId))
            return;

        DockLayout.Split(dockspaceId, ImGuiDir.Right, 0.31f, out var toolsId, out var restId);
        DockLayout.Split(restId, ImGuiDir.Left, 0.34f, out var leftId, out var viewportId);
        DockLayout.Split(leftId, ImGuiDir.Up, 0.5f, out var filesId, out var scriptId);

        DockLayout.Dock("###luaEditor_Files", filesId);
        DockLayout.Dock("###luaEditor_Script", scriptId);
        DockLayout.Dock("###LuaEditorViewport", viewportId);
        DockLayout.Dock("###luaEditor_Tools", toolsId);

        DockLayout.Finish(dockspaceId);
    }

    private void Window(string titleKey, string id, EditorFocusContext focus, uint dockspaceId, Action draw, ImGuiWindowFlags? flags = null)
    {
        ImGui.SetNextWindowDockID(dockspaceId, ImGuiCond.FirstUseEver);
        ImGui.SetNextWindowClass(ref GUI.DockGroup_LuaEditorView);

        if (ImGui.Begin($"{LOC.Get(titleKey)}###{id}", flags ?? GUI.GetInnerWindowFlags()))
        {
            if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
                FocusManager.SetFocus(focus);

            draw();
        }

        ImGui.End();
    }

    public void SelectContainer(LuaContainer container)
    {
        SelectedContainer = container;
        if (container == null)
        {
            SelectScript(null);
            return;
        }
        if (container.EnsureLoaded() && (SelectedScript == null || SelectedScript.Container != container))
            SelectScript(container.Scripts.FirstOrDefault());
    }

    public void SelectScript(LuaScript script)
    {
        if (script == SelectedScript)
            return;
        ScriptView.CommitPending();
        SelectedScript = script;
        if (script != null)
            SelectedContainer = script.Container;
    }

    /// <summary>Selects a script and shows a line (1-based) in it</summary>
    public void ShowLine(LuaScript script, int line)
    {
        SelectScript(script);
        ScriptView.JumpTo(line);
        FileList.ScrollToSelection = true;
    }

    /// <summary>lua/select/&lt;binder&gt;[/&lt;entry&gt;[/&lt;line&gt;]], e.g. lua/select/430000_battle/430000_battle.lua/120</summary>
    private void ParseCommands(string[] commands)
    {
        if (commands == null || commands.Length < 2 || commands[0] != "select" || Bank == null)
            return;

        var container = Bank.FindContainer(commands[1]);
        if (container == null || !container.EnsureLoaded())
            return;

        SelectContainer(container);
        FileList.ScrollToSelection = true;

        if (commands.Length > 2 && !string.IsNullOrEmpty(commands[2]))
        {
            var script = container.Scripts.FirstOrDefault(s => s.EntryName.Equals(commands[2], StringComparison.OrdinalIgnoreCase));
            if (script != null)
                SelectScript(script);
        }

        if (commands.Length > 3 && int.TryParse(commands[3], out var line))
            ScriptView.JumpTo(line);
    }

    private void MonitorShortcuts()
    {
        if (!FocusManager.IsInLuaEditor())
            return;

        if (InputManager.IsPressed(KeybindID.Save))
            Save();

        // While typing, the text box has its own undo
        if (ImGui.GetIO().WantTextInput)
            return;

        if (InputManager.IsPressed(KeybindID.Undo))
            Undo();
        if (InputManager.IsPressed(KeybindID.Redo))
            Redo();
    }

    /// <summary>
    /// Opens the new script dialog for the selection: into the selected script's or map binder's binder when it holds
    /// several goals, otherwise as a new binder of the selected script's kind
    /// </summary>
    public void NewScript()
    {
        if (Bank == null)
            return;

        if (SelectedScript is { } script)
            Commands.AskCreate(script.Container, script.Kind);
        else if (SelectedContainer is { HoldsManyGoals: true } container)
            Commands.AskCreate(container.Kind == LuaBinderKind.Map ? container : null);
        else
            Commands.AskCreate(null);
    }

    /// <summary>The Files window shows the selected binder or script</summary>
    public void GoToSelection() => FileList.ScrollToSelection = true;

    public bool CanUndo => SelectedScript?.CanUndo == true || ScriptView.HasPendingEdit;
    public bool CanRedo => SelectedScript?.CanRedo == true;
    public bool CanSave => (Bank?.GetDirtyFiles().Count ?? 0) > 0 || ScriptView.HasPendingEdit;

    public void Undo()
    {
        ScriptView.CommitPending();
        if (SelectedScript?.CanUndo == true)
            SelectedScript.Undo();
    }

    public void Redo()
    {
        ScriptView.CommitPending();
        if (SelectedScript?.CanRedo == true)
            SelectedScript.Redo();
    }

    public void FileMenu()
    {
        if (ImGui.BeginMenu($"{LOC.Get("EDITOR_Menubar_Header_File")}##fileMenuHeader"))
        {
            var dirty = Bank?.GetDirtyFiles().Count ?? 0;
            if (ImGui.MenuItem($"{LOC.Get("EDITOR_Menubar_Action_Save")}##saveAction", $"{InputManager.GetHint(KeybindID.Save)}", false, dirty > 0 || ScriptView.HasPendingEdit))
                Save();
            GUI.Tooltip(LOC.Get("LUA_Menubar_Save_TT", dirty));

            ImGui.EndMenu();
        }
    }

    public void EditMenu()
    {
        if (ImGui.BeginMenu($"{LOC.Get("EDITOR_Menubar_Header_Edit")}##editMenuHeader"))
        {
            var script = SelectedScript;
            if (ImGui.MenuItem($"{LOC.Get("EDITOR_Menubar_Action_Undo")}##undoAction", $"{InputManager.GetHint(KeybindID.Undo)}", false, script?.CanUndo == true || ScriptView.HasPendingEdit))
                Undo();

            if (ImGui.MenuItem($"{LOC.Get("EDITOR_Menubar_Action_Redo")}##redoAction", $"{InputManager.GetHint(KeybindID.Redo)}", false, script?.CanRedo == true))
                Redo();

            ImGui.Separator();

            if (ImGui.MenuItem($"{LOC.Get("LUA_Edit_Toggle_Editing")}##luaEditToggle", "", ScriptView.Editing, script?.Text != null))
                ScriptView.SetEditing(!ScriptView.Editing);
            GUI.Tooltip(LOC.Get("LUA_Edit_Toggle_Editing_TT"));

            ImGui.Separator();

            // New, duplicate, delete: the selected script (a new one goes into the selected map's binder, if any)
            if (script != null)
                Commands.ScriptMenuItems(script);
            else if (SelectedContainer?.HoldsManyGoals == true)
                Commands.BinderMenuItems(SelectedContainer);
            else if (ImGui.MenuItem($"{LOC.Get("LUA_Struct_New")}##luaNewScriptMenu", "", false, Bank != null))
                Commands.AskCreate(null);

            ImGui.EndMenu();
        }
    }

    public void ViewMenu()
    {
        if (ImGui.BeginMenu($"{LOC.Get("EDITOR_Menubar_Header_View")}##viewMenuHeader"))
        {
            DockLayout.ResetLayoutMenuItem();

            if (ImGui.MenuItem($"{LOC.Get("LUA_View_Toggle_Tools")}##luaToolWindowToggle"))
                CFG.Current.Interface.Interface_LuaEditor_ToolWindow = !CFG.Current.Interface.Interface_LuaEditor_ToolWindow;
            GUI.ShowActiveStatus(CFG.Current.Interface.Interface_LuaEditor_ToolWindow);

            // (Line numbers and readable names are in the Script window's cog menu, NpcThinkParam users in the Files window's)

            ImGui.EndMenu();
        }
    }

    public BackgroundSave Saves => Bank?.Saves;

    public List<string> GetUnsavedFiles()
    {
        // A save that has just been written still lists its binders until it is completed
        Saves?.Poll();
        ScriptView.CommitPending();
        return Bank?.GetDirtyFiles() ?? new();
    }

    public void SaveUnsaved()
    {
        Save(wait: true);
    }

    public void SaveAll()
    {
        Save();
    }

    /// <summary>Saves every binder with unsaved changes into the project</summary>
    /// <param name="wait">Return once the files are written, rather than writing them in the background</param>
    public void Save(bool wait = false)
    {
        var bank = Bank;
        if (bank == null)
            return;

        ScriptView.CommitPending();
        bank.Saves.Finish();

        if (bank.GetDirtyFiles().Count == 0)
            Smithbox.Log(this, LOC.Get("EDITOR_Data_Skip_File_Save", SelectedContainer?.Name ?? LOC.Get("LUA_Editor_Stub")));
        else
            bank.SaveAllDirty(wait);

        Smithbox.Instance.SaveConfiguration();
    }

    public void OnDefocus()
    {
        ScriptView.CommitPending();
    }

    // The character viewport's camera, rendering and resizing
    public void Update(float deltaTime) => Viewer.Update(deltaTime);

    public void Draw(GraphicsDevice device, CommandList cl) => Viewer.Draw(device, cl);

    public void EditorResized(Sdl2Window window, GraphicsDevice device) => Viewer.EditorResized(window, device);

    public bool InputCaptured() => Viewer.InputCaptured();

    /// <summary>
    /// Back / Forward: the selected binder, script and caret line (lua/select/{binder}[/{entry}[/{line}]])
    /// </summary>
    public EditorLocation CurrentLocation()
    {
        var container = SelectedContainer;
        if (container?.Name == null)
            return null;

        var script = SelectedScript;
        if (script?.EntryName == null || container.Scripts?.Contains(script) != true)
            return new EditorLocation(["lua", "select", container.Name], container.Name);

        if (ScriptView?.CurrentLine is int line && line > 0)
        {
            return new EditorLocation(["lua", "select", container.Name, script.EntryName, $"{line}"],
                $"{script.EntryName}:{line} ({container.Name})");
        }

        return new EditorLocation(["lua", "select", container.Name, script.EntryName], $"{script.EntryName} ({container.Name})");
    }
}
