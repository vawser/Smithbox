using Hexa.NET.ImGui;
using StudioCore.Editors.Common;
using StudioCore.Keybinds;
using System.Numerics;

namespace StudioCore.Editors.SoundEditor;

/// <summary>
/// The Sound Editor: lists the sound banks of FMOD games (DS1–SDT .fsb) and Wwise games (ER, NR, AC6, DB_NT .bnk/.wem)
/// and plays their sounds through vgmstream. S2 is read-only; see Claude/Documentation/Sound Editor.md.
/// </summary>
public class SoundEditorScreen : EditorScreen, IDisposable
{
    private ProjectEntry Project;

    public SoundViewHandler ViewHandler;

    /// <summary>The view the menus, shortcuts and commands act on</summary>
    public SoundEditorView View => ViewHandler.ActiveView;

    /// <summary>The one player every view (and the inline Play buttons of the other editors) plays on</summary>
    public SoundPlayer Player = new();

    public SoundEditorScreen(ProjectEntry project)
    {
        Project = project;

        Player.Volume = CFG.Current.SoundEditor.SoundEditor_Volume;
        Player.Loop = CFG.Current.SoundEditor.SoundEditor_Loop;

        ViewHandler = new SoundViewHandler(this, project);
    }

    public string EditorName => "Sound Editor##SoundEditor";
    public string CommandEndpoint => "sound";
    public string SaveType => "Sound";
    public string WindowName => "";
    public bool HasDocked { get; set; }

    public void OnGUI(string[] commands)
    {
        ParseCommands(commands);
        ApplyPendingEntry();
        ApplyPendingEvent();
        // A finished save is taken once, for every view
        var reloaded = Project.Handler.SoundData?.Edits.ApplySaved();
        foreach (var view in ViewHandler.OpenViews)
            view.Update(reloaded);

        MonitorShortcuts();

        if (ImGui.BeginMenuBar())
        {
            FileMenu();
            EditMenu();
            ViewMenu();
            ImGui.EndMenuBar();
        }

        var dsid = ImGui.GetID("DockSpace_SoundEditor");
        GUI.KeepDockRatios(dsid);
        ViewHandler.Docking.Apply(dsid, ViewHandler.Views.Where(e => e != null).Select(e => e.ViewIndex));
        ImGui.DockSpace(dsid, new Vector2(0, 0), ImGuiDockNodeFlags.None, ref GUI.DockGroup_SoundEditor);

        ViewHandler.HandleViews(dsid);
    }

    /// <summary>
    /// sound/select/&lt;bank&gt;[/&lt;event ID, media ID or row&gt;] · sound/event/&lt;bank&gt;/&lt;event name&gt;[/play] ·
    /// sound/find/&lt;text&gt;. A bank is its name or its path with '|' for '/' (commands split on '/').
    /// </summary>
    private void ParseCommands(string[] commands)
    {
        var data = Project.Handler.SoundData;
        if (commands == null || commands.Length < 2 || data == null || View == null)
            return;

        if (commands[0] == "find")
        {
            View.SearchTool.SetQuery(string.Join("/", commands[1..]));
            return;
        }

        if (commands[0] is not ("select" or "event"))
            return;

        var key = commands[1].Replace('|', '/');
        var container = data.Containers.FirstOrDefault(c => string.Equals(c.Path, key, StringComparison.OrdinalIgnoreCase))
                        ?? data.Containers.FirstOrDefault(c => string.Equals(c.Name, key, StringComparison.OrdinalIgnoreCase));
        if (container == null)
            return;

        View.SelectContainer(container);
        View.ContainerList.ScrollToSelection = true;

        if (commands[0] == "select" && commands.Length > 2 && uint.TryParse(commands[2], out var n))
            _pendingEntry = (container, n);

        if (commands[0] == "event" && commands.Length > 2)
            _pendingEvent = (container, commands[2], commands.Length > 3 && commands[3] == "play");
    }

    // an event to select (and maybe play) once its bank has loaded (sound/event/...)
    private (SoundContainer Container, string Name, bool Play)? _pendingEvent;

    private void ApplyPendingEvent()
    {
        if (_pendingEvent is not { } p || p.Container.State is SoundLoadState.NotLoaded or SoundLoadState.Loading)
            return;

        _pendingEvent = null;
        if (p.Container.State != SoundLoadState.Loaded)
            return;

        var hash = WwiseBank.Hash(p.Name);
        var ev = p.Container.Events.FirstOrDefault(e => string.Equals(e.Name, p.Name, StringComparison.OrdinalIgnoreCase))
                 ?? p.Container.Events.FirstOrDefault(e => !e.FromFev && e.Id == hash);
        if (ev == null)
        {
            Smithbox.Log(this, LOC.Get("SOUND_Log_Event_Not_Found", p.Name, p.Container.Name));
            return;
        }

        View.GoToEvent(ev);
        if (p.Play)
            View.SelectEvent(ev, true);
    }

    // a row to select once its bank has loaded (sound/select/<bank>/<n>)
    private (SoundContainer Container, uint Key)? _pendingEntry;

    private void ApplyPendingEntry()
    {
        if (_pendingEntry is not { } p || p.Container.State != SoundLoadState.Loaded)
            return;

        _pendingEntry = null;

        // an event ID selects the event in the Events tab
        var ev = p.Container.Events.FirstOrDefault(x => x.Id == p.Key);
        if (ev != null)
        {
            View.GoToEvent(ev);
            return;
        }

        var e = p.Container.Entries.FirstOrDefault(x => x.MediaId == p.Key)
                ?? (p.Key < p.Container.Entries.Count ? p.Container.Entries[(int)p.Key] : null);
        if (e != null)
        {
            View.SelectEntry(e);
            View.EntryList.ScrollToSelection = true;
        }
    }

    public void ViewMenu()
    {
        if (ImGui.BeginMenu($"{LOC.Get("EDITOR_Menubar_Header_View")}##viewMenuHeader"))
        {
            DockLayout.ResetLayoutMenuItem();

            if (ImGui.MenuItem($"{LOC.Get("SOUND_View_Toggle_Play_On_Select")}##playOnSelect"))
            {
                CFG.Current.SoundEditor.SoundEditor_Play_On_Select = !CFG.Current.SoundEditor.SoundEditor_Play_On_Select;
            }
            GUI.Tooltip(LOC.Get("SOUND_View_Toggle_Play_On_Select_TT"));
            GUI.ShowActiveStatus(CFG.Current.SoundEditor.SoundEditor_Play_On_Select);

            if (ImGui.MenuItem($"{LOC.Get("SOUND_View_Toggle_Tools")}##toolsToggle"))
            {
                CFG.Current.Interface.Interface_SoundEditor_ToolWindow = !CFG.Current.Interface.Interface_SoundEditor_ToolWindow;
            }
            GUI.Tooltip(LOC.Get("SOUND_View_Toggle_Tools_TT"));
            GUI.ShowActiveStatus(CFG.Current.Interface.Interface_SoundEditor_ToolWindow);

            ImGui.Separator();

            ViewHandler.DisplayMenu();

            ImGui.EndMenu();
        }
    }

    private void MonitorShortcuts()
    {
        if (!FocusManager.IsInSoundEditor() || ImGui.GetIO().WantTextInput || View == null)
            return;

        if (InputManager.IsPressed(KeybindID.Save))
            Save();

        if (View.ActionManager.CanUndo() && InputManager.IsPressed(KeybindID.Undo))
            View.ActionManager.UndoAction();

        if (View.ActionManager.CanRedo() && InputManager.IsPressed(KeybindID.Redo))
            View.ActionManager.RedoAction();
    }

    public void FileMenu()
    {
        if (ImGui.BeginMenu($"{LOC.Get("EDITOR_Menubar_Header_File")}##fileMenuHeader"))
        {
            var edits = Project.Handler.SoundData?.Edits;
            bool canSave = edits is { Count: > 0, IsSaving: false };
            if (ImGui.MenuItem($"{LOC.Get("EDITOR_Menubar_Action_Save")}##saveAction", $"{InputManager.GetHint(KeybindID.Save)}", false, canSave))
            {
                Save();
            }
            GUI.Tooltip(LOC.Get("SOUND_Menubar_Save_TT"));

            ImGui.EndMenu();
        }
    }

    public void EditMenu()
    {
        if (ImGui.BeginMenu($"{LOC.Get("EDITOR_Menubar_Header_Edit")}##editMenuHeader"))
        {
            if (ImGui.MenuItem($"{LOC.Get("EDITOR_Menubar_Action_Undo")}##undoAction", $"{InputManager.GetHint(KeybindID.Undo)}", false, View.ActionManager.CanUndo()))
            {
                View.ActionManager.UndoAction();
            }

            if (ImGui.MenuItem($"{LOC.Get("EDITOR_Menubar_Action_Redo")}##redoAction", $"{InputManager.GetHint(KeybindID.Redo)}", false, View.ActionManager.CanRedo()))
            {
                View.ActionManager.RedoAction();
            }

            ImGui.EndMenu();
        }
    }

    /// <summary>Saves every replaced sound: the banks that hold or reference it, and its streamed .wem.</summary>
    public void Save()
    {
        View.SaveEdits();
        // and the volume/loop settings
        Smithbox.Instance.SaveConfiguration();
    }

    public List<string> GetUnsavedFiles()
        => Project.Handler.SoundData?.Edits is { Count: > 0 } edits ? edits.PendingFiles() : new();

    public void SaveUnsaved() => Save();

    public bool IsSavingUnsaved => Project.Handler.SoundData?.Edits?.IsSaving == true;

    public void OnDefocus()
    {
    }

    /// <summary>
    /// Back / Forward: the active view's bank and the event or sound shown in its list tab
    /// (sound/event/{bank}/{eventName}, or sound/select/{bank}[/{mediaId or row}]); the bank is its path with '|' for '/'
    /// </summary>
    public EditorLocation CurrentLocation()
    {
        var view = ViewHandler?.ActiveView;
        var container = view?.SelectedContainer;
        if (container == null)
            return null;

        var bank = !string.IsNullOrEmpty(container.Path) ? container.Path.Replace('/', '|') : container.Name;
        if (string.IsNullOrEmpty(bank))
            return null;

        var bankName = container.Name ?? container.Path;

        if (view.ActiveTab == SoundListTab.Events && view.SelectedEvent is { } ev)
        {
            // By name where it has one (the event verb matches names, then Wwise hashes), else by ID
            if (!string.IsNullOrEmpty(ev.Name) && !ev.Name.Contains('/'))
                return new EditorLocation(["sound", "event", bank, ev.Name], $"{bankName} · {ev.DisplayName}");

            return new EditorLocation(["sound", "select", bank, $"{ev.Id}"], $"{bankName} · {ev.DisplayName}");
        }

        if (view.ActiveTab == SoundListTab.Sounds && view.SelectedEntry is { } entry)
        {
            var key = entry.MediaId != 0 ? entry.MediaId : (uint)Math.Max(entry.Index, 0);
            var name = !string.IsNullOrEmpty(entry.Name) ? entry.Name : $"{key}";
            return new EditorLocation(["sound", "select", bank, $"{key}"], $"{bankName} · {name}");
        }

        return new EditorLocation(["sound", "select", bank], bankName);
    }

    public void Dispose()
    {
        foreach (var view in ViewHandler.OpenViews)
            view.Dispose();

        Player.Dispose();
        GC.SuppressFinalize(this);
    }
}
