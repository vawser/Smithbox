#nullable enable
using Hexa.NET.ImGui;
using Microsoft.Extensions.Logging;
using SoulsFormats;
using StudioCore.Editors.Common;
using StudioCore.Editors.MetadataEditor;
using StudioCore.Keybinds;
using StudioCore.Logger;
using StudioCore.Renderer;
using StudioCore.Utilities;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text.Json;
using System.Threading.Tasks;
using Veldrid;
using Veldrid.Sdl2;

namespace StudioCore.Application;

public class ProjectOrchestrator : IDisposable
{
    public List<ProjectEntry> Projects = new();

    public ProjectEntry? SelectedProject;

    public bool IsProjectLoading = false;

    /// <summary>
    /// The project being started or reloaded, if any. Read by the crash recovery to stop a project that crashed
    /// while loading from being loaded automatically again.
    /// </summary>
    public volatile ProjectEntry? LoadingProject;

    private readonly ConcurrentQueue<Action> _mainThreadActions = new();
    public bool FinishedProjectLoad = false;

    public ProjectLoadProgress LoadProgress;
    public Action<ProjectLoadProgress> ReportProgress;
    private readonly object _progressLock = new();

    public ActionManager ActionManager;

    private bool InitExistingProjects = false;

    // Set on the main thread once the stored projects are in Projects
    private bool _existingProjectsAdded = false;

    /// <summary>
    /// Whether the stored projects have been read into <see cref="Projects"/>, which happens on the first frames.
    /// </summary>
    public bool ExistingProjectsRead => _existingProjectsAdded;

    // Top-Level Editors
    public ProjectScreen ProjectEditor;
    public StudioCore.Editors.SettingsEditor.SettingsEditor SettingsEditor = new();

    // What is brought to the front once the load in progress finishes
    private LoadFocus _loadFocus = LoadFocus.ProjectEditor;

    public ProjectOrchestrator()
    {
        ReportProgress = SetProgress;

        ProjectEditor = new();

        ActionManager = new();

        SetupFolders();
    }

    public void Update(float dt, uint mainDockspaceID)
    {
        // First, so the frame draws the state the finished loads left
        RunMainThreadActions();

        // Before anything is drawn, so the loaded project opens straight onto the editor it should show
        if (FinishedProjectLoad)
        {
            FinishedProjectLoad = false;

            var firstEditor = _loadFocus is LoadFocus.FirstEditor
                ? EditorRegistry.FindByScreen(SelectedProject?.Handler, SelectedProject?.Handler?.FocusedEditor)
                : null;

            ActiveEditorId = firstEditor?.Id ?? EditorRegistry.ProjectEditorId;
        }

        var projectReady = SelectedProject is { Initialized: true };

        // An editor command switches to the editor it is for, which is then the one drawn and given it
        string[]? commands = null;

        // Back / Forward history belongs to one project
        if (!ReferenceEquals(_historyProject, SelectedProject))
        {
            NavigationHistory.Clear();
            _historyProject = SelectedProject;
        }

        if (projectReady)
        {
            HandleNavigationShortcuts();

            commands = EditorCommandQueue.GetNextCommand();

            if (commands is { Length: > 0 })
            {
                // The place a link jump leaves, for Back
                NavigationHistory.OnCommand(commands, ImGui.GetFrameCount(), CurrentNavLocation);
                ActivateEditor(commands[0]);
            }
        }

        var activeEditor = ResolveActiveEditor();
        var showSettings = ActiveEditorId == EditorRegistry.SettingsEditorId;

        EditorRail.Display(this, activeEditor);

        // Neither is drawn through EditorStub, so they get its error guard here: an exception in their drawing or
        // a click handler (a theme folder that is missing, a project folder that can't be written) is logged and
        // recovered from instead of closing Smithbox
        if (showSettings)
            EditorFaults.Guard(LOC.Get("SETTINGS_Editor_Title"), SettingsEditor.OnGUI);
        else if (activeEditor == null)
            EditorFaults.Guard(LOC.Get("PROJECT_Editor_Title"), () => ProjectEditor.OnGUI(mainDockspaceID));

        SettingsEditor.Update(showSettings);

        // Checked again: the UI above can start a reload (e.g. applying the project configuration), which deselects
        // the project straight away (LoadProject, before its first await)
        if (projectReady && SelectedProject is { Initialized: true } project)
        {
            project.Update(dt, activeEditor, commands);

            // "Find usages" results, over whichever editor is shown
            EditorFaults.Guard(LOC.Get("REF_Usages_Title"), () => RefUsagesWindow.Display(project));
            EditorFaults.Guard(LOC.Get("PALETTE_Title"), () => CommandPalette.Display(this));
        }

        // Problems the game will have with the files just saved, whichever editor saved them
        if (SelectedProject is { Initialized: true } checkedProject)
            EditorFaults.Guard(LOC.Get("PROJECT_GameRead_Window_Title"), () => GameReadWindow.Display(checkedProject.VFS?.GameRead));

        if (!Smithbox.FirstFrame && !InitExistingProjects)
        {
            InitExistingProjects = true;

            _ = LoadExistingProjects();
        }

        DrawProjectLoadingUI();
        DrawLoadFailureUI();

        // After the loading and load failure popups have closed, as only one modal can be open
        if (!IsProjectLoading && _loadFailureMessage == null)
        {
            UnsavedChangesPrompt.Draw();
        }

        // A render snapshot run started from the command line, if any
        StudioCore.Editors.ModelEditor.RenderSnapshotAutomation.Update();

        // The headless MCP capture mode, if Smithbox was started in it
        StudioCore.Utilities.MCP.McpCaptureMode.Update();

        // Offscreen viewport captures (MCP render_map / render_model), before the editors update and draw
        StudioCore.Editors.Viewport.ViewportCapture.Update();

    }

    /// <summary>
    /// Id of the editor the editor host shows (an <see cref="EditorEntry.Id"/>, or
    /// <see cref="EditorRegistry.ProjectEditorId"/>). Kept when the selected project doesn't have that editor, so
    /// switching back to a project that does shows it again.
    /// </summary>
    public string ActiveEditorId = EditorRegistry.ProjectEditorId;

    /// <summary>
    /// The editor the editor host shows for the selected project, or null when the Project Editor is shown.
    /// </summary>
    public EditorEntry? ResolveActiveEditor()
    {
        if (ActiveEditorId is EditorRegistry.ProjectEditorId or EditorRegistry.SettingsEditorId)
            return null;

        var project = SelectedProject;

        if (project is not { Initialized: true } || project.Handler == null)
            return null;

        var entry = EditorRegistry.FindById(ActiveEditorId);

        if (entry == null || !entry.IsAvailable(project))
            return null;

        return entry;
    }

    private ProjectEntry? _historyProject;

    /// <summary>
    /// Where the user is now, for Back / Forward: the editor shown and, when it can say, the command that returns to
    /// its current place (<see cref="EditorScreen.CurrentLocation"/>).
    /// </summary>
    public NavLocation? CurrentNavLocation()
    {
        var entry = ResolveActiveEditor();
        if (entry == null)
        {
            var label = ActiveEditorId == EditorRegistry.SettingsEditorId
                ? LOC.Get("SETTINGS_Editor_Title")
                : LOC.Get("PROJECT_Editor_Title");
            return new NavLocation(ActiveEditorId, null, label);
        }

        var editorName = LOC.Get(entry.LabelKey);
        EditorLocation? location = null;
        try
        {
            var screen = SelectedProject?.Handler != null ? entry.Screen(SelectedProject.Handler) : null;
            location = screen?.CurrentLocation();
        }
        catch (Exception e)
        {
            // An editor that can't say where it is is shown again as it was left
            Smithbox.LogError(this, LOC.Get("NAV_Location_Failed", editorName), e);
        }

        var text = string.IsNullOrEmpty(location?.Label) ? editorName : $"{editorName}: {location.Label}";
        return new NavLocation(entry.Id, location?.Command, text);
    }

    /// <summary>
    /// Saves every editor of the selected project that has unsaved changes (and its alias and enum edits), as the
    /// unsaved changes prompt's Save does. Saves that run in the background finish on later frames.
    /// </summary>
    public void SaveAllEditors()
    {
        var project = SelectedProject;
        if (project is not { Initialized: true, Handler: not null })
            return;

        if (project.IsSavingUnsaved())
        {
            Smithbox.Log(this, LOC.Get("SAVEALL_Busy"));
            return;
        }

        var unsaved = project.GetUnsavedChanges();
        if (unsaved.Count == 0)
        {
            Smithbox.Log(this, LOC.Get("SAVEALL_Nothing"));
            return;
        }

        Smithbox.Log(this, LOC.Get("SAVEALL_Saving", string.Join(", ", unsaved.Select(u => u.Name))));

        foreach (var editor in unsaved)
        {
            try
            {
                editor.Save();
            }
            catch (Exception e)
            {
                // The others are still saved; this one keeps its unsaved marker
                Smithbox.LogError(this, LOC.Get("UNSAVED_Save_Failed_Log", editor.Name), e);
            }
        }
    }

    /// <summary>Returns to the place the last link jump left (Back)</summary>
    public void NavigateBack() => Navigate(NavigationHistory.Back(CurrentNavLocation(), ImGui.GetFrameCount()));

    /// <summary>Undoes the last Back (Forward)</summary>
    public void NavigateForward() => Navigate(NavigationHistory.Forward(CurrentNavLocation(), ImGui.GetFrameCount()));

    private void Navigate(NavLocation? target)
    {
        if (target == null)
            return;

        ActivateEditor(target.EditorId);

        if (target.Command is not { Length: > 0 })
            return;

        // An editor still where Back returns to (it was hidden, not moved) is only shown: sending the command again
        // would reload (a model loaded again drops its undo history, a map is framed again)
        var entry = EditorRegistry.FindById(target.EditorId);
        EditorLocation? now = null;
        try
        {
            var screen = SelectedProject?.Handler != null ? entry?.Screen(SelectedProject.Handler) : null;
            now = screen?.CurrentLocation();
        }
        catch (Exception)
        {
            // Sent anyway
        }

        if (now?.Command != null && now.Command.SequenceEqual(target.Command))
            return;

        EditorCommandQueue.AddCommand(target.Command);
    }

    /// <summary>
    /// Alt+Left / Alt+Right (rebindable). Not while typing (Alt+Left moves the text cursor), and not in the Havok
    /// Editor, whose outline has its own Back / Forward on the same keys.
    /// </summary>
    private void HandleNavigationShortcuts()
    {
        // Ctrl+P opens quick open from anywhere, a text field included (it has no use for the key there)
        if (InputManager.IsPressed(KeybindID.Open_Command_Palette))
        {
            if (CommandPalette.IsOpen)
                CommandPalette.Close();
            else
                CommandPalette.Open();
        }

        if (ImGui.GetIO().WantTextInput)
            return;

        // Ctrl+Shift+S; it consumes Ctrl+S (also down), so the shown editor isn't saved twice at once
        if (InputManager.IsPressed(KeybindID.Save_All))
        {
            InputManager.Consume(KeybindID.Save);
            SaveAllEditors();
        }

        // Ctrl+1..9: the editors in rail order
        var shown = EditorRail.ShownEditorIds;
        for (var i = 0; i < 9 && i < shown.Count; i++)
        {
            if (InputManager.IsPressed(KeybindID.Switch_Editor_1 + i))
            {
                ActivateEditor(shown[i]);
                break;
            }
        }

        if (ActiveEditorId == "hkx" || ActiveEditorId == "behavior" && SelectedProject?.Handler?.UsesHavokBehaviorEditor() == true)
            return;

        if (InputManager.IsPressed(KeybindID.Navigate_Back))
            NavigateBack();
        else if (InputManager.IsPressed(KeybindID.Navigate_Forward))
            NavigateForward();
    }

    /// <summary>
    /// Shows an editor in the editor host, from its id or command endpoint.
    /// </summary>
    /// <returns>Whether the id names the Project Editor or an editor the selected project has.</returns>
    public bool ActivateEditor(string id)
    {
        if (id is EditorRegistry.ProjectEditorId or EditorRegistry.SettingsEditorId)
        {
            ActiveEditorId = id;
            return true;
        }

        var entry = EditorRegistry.FindById(id);
        var project = SelectedProject;

        if (entry == null || project is not { Initialized: true } || !entry.IsAvailable(project))
            return false;

        ActiveEditorId = id;
        return true;
    }

    /// <summary>
    /// What the game file check found in the selected project's saves
    /// </summary>
    public readonly GameReadWindow GameReadWindow = new();

    /// <summary>
    /// Asked before Smithbox closes and before a project is unloaded, reloaded or removed
    /// </summary>
    public UnsavedChangesPrompt UnsavedChangesPrompt = new();

    /// <summary>
    /// Closes Smithbox through <paramref name="close"/>, first asking what to do with any unsaved changes
    /// </summary>
    public void RequestExit(Action close)
    {
        UnsavedChangesPrompt.Request(UnsavedChangesAction.Exit, Projects.ToList(), close);
    }

    /// <summary>
    /// Runs <paramref name="action"/> on the project, first asking what to do with its unsaved changes
    /// </summary>
    public void RequestProjectAction(ProjectEntry project, UnsavedChangesAction kind, Action action)
    {
        UnsavedChangesPrompt.Request(kind, [project], action);
    }

    /// <summary>
    public void EditorResized(Sdl2Window window, GraphicsDevice device)
    {
        if (SelectedProject == null)
            return;

        if (SelectedProject.Initialized)
            SelectedProject.EditorResized(window, device);
    }

    public void Draw(GraphicsDevice device, CommandList cl)
    {
        if (SelectedProject == null)
            return;

        if(SelectedProject.Initialized)
            SelectedProject.Draw(device, cl);
    }

    public void Exit()
    {
        foreach (var projectEntry in Projects)
        {
            SaveProject(projectEntry);
        }
    }

    public void SetupFolders()
    {
        var folder = ProjectUtils.GetBaseFolder();
        if (!Directory.Exists(folder))
        {
            Directory.CreateDirectory(folder);
        }

        folder = ProjectUtils.GetConfigurationFolder();
        if (!Directory.Exists(folder))
        {
            Directory.CreateDirectory(folder);
        }

        folder = ProjectUtils.GetProjectsFolder();
        if (!Directory.Exists(folder))
        {
            Directory.CreateDirectory(folder);
        }
    }

    /// <summary>
    /// Saves the project's descriptor (and, when first created, the legacy project.json). Logs and returns false on
    /// failure instead of throwing: it runs on close for every project and from Project Editor clicks, where an
    /// exception would close Smithbox and skip the remaining saves.
    /// </summary>
    public bool SaveProject(ProjectEntry curProject, bool firstCreated = false)
    {
        if (curProject == null)
            return false;

        // Update the legacy project.json. It's only for other tools, so a mod folder that can't be written
        // (read-only drive) doesn't stop the descriptor from being saved.
        try
        {
            CreateLegacyProjectJSON(curProject, firstCreated);
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, LOC.Get("EDITOR_Data_Failed_Write_File",
                Path.Combine(curProject.Descriptor.ProjectPath ?? "", "project.json")), e);
        }

        var file = Path.Combine(ProjectUtils.GetProjectsFolder(), $"{curProject.Descriptor.ProjectGUID}.json");

        try
        {
            var json = JsonSerializer.Serialize(curProject.Descriptor, ProjectJsonSerializerContext.Default.ProjectDescriptor);

            // Temp file + move, so an interrupted write can't truncate the descriptor (the project would drop out
            // of the list on the next launch)
            ConfigFiles.Write(file, json);

            return true;
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, LOC.Get("EDITOR_Data_Failed_Write_File", file), e);
            return false;
        }
    }

    public static List<string> GetStoredProjectJsonList()
    {
        var projectJsonList = new List<string>();
        var folder = ProjectUtils.GetProjectsFolder();

        var files = Directory.EnumerateFiles(folder, "*.json");
        if (files.Any())
        {
            projectJsonList = files.ToList();
        }

        return projectJsonList;
    }

    private async Task LoadExistingProjects()
    {
        // Started without being awaited, so a failure has to be reported here or it is lost
        try
        {
            await LoadExistingProjectsCore();
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, "Failed to load the existing projects.", LogPriority.High, e);

            RunOnMainThread(() => _existingProjectsAdded = true);
        }
    }

    private async Task LoadExistingProjectsCore()
    {
        // Read all the stored project jsons. The awaits below resume on the thread pool, so the entries are
        // collected here and added to Projects on the main thread, which the UI reads every frame.
        var projectJsonList = GetStoredProjectJsonList();
        var readProjects = new List<ProjectEntry>();

        for (int i = 0; i < projectJsonList.Count; i++)
        {
            var entry = projectJsonList[i];

            if (File.Exists(entry))
            {
                try
                {
                    var filestring = await File.ReadAllTextAsync(entry);

                    var curProjectDescriptor =
                        JsonSerializer.Deserialize(filestring, ProjectJsonSerializerContext.Default.ProjectDescriptor);

                    if (curProjectDescriptor == null)
                    {
                        Smithbox.LogError(this, LOC.Get("PROJECT_Setup_Load_Project_FAIL", entry));
                    }
                    else
                    {
                        var newProject = new ProjectEntry();
                        newProject.Descriptor = curProjectDescriptor;

                        readProjects.Add(newProject);
                    }
                }
                catch (Exception e)
                {
                    Smithbox.LogError(this, LOC.Get("PROJECT_Setup_Read_Project_FAIL", entry), e);
                }
            }
        }

        RunOnMainThread(() =>
        {
            Projects.AddRange(readProjects);
            _existingProjectsAdded = true;

            // A render snapshot run loads its own projects
            if (CFG.Current.Project.Project_Enable_Auto_Load && !StudioCore.Editors.ModelEditor.RenderSnapshotAutomation.Active
                && !StudioCore.Utilities.MCP.McpCaptureMode.Active)
            {
                // Auto-load marks a single project (SetAsAutoLoad clears the others), so the first marked is used
                var projectEntry = readProjects.FirstOrDefault(e => e.Descriptor.AutoSelect);

                if (projectEntry != null && !IsProjectLoading)
                {
                    // StartupProject selects it, which also points the Project Editor at it
                    _ = StartupProject(projectEntry);
                }
            }
        });
    }

    public ProjectEntry CreateProject(ProjectDescriptor newProjectDescriptor)
    {
        var newProject = new ProjectEntry();
        newProject.Descriptor = ProjectDescriptor.CreateNew(newProjectDescriptor);
        newProject.Descriptor.ProjectName = newProject.Descriptor.ProjectName.Trim();

        Projects.Add(newProject);

        SaveProject(newProject, true);

        if (!IsProjectLoading)
        {
            // The Project Editor stays in front, its overview confirming the new project loaded
            _ = StartupProject(newProject, null, LoadFocus.ProjectEditor);
        }
        else
        {
            Smithbox.Log(this, LOC.Get("PROJECT_Setup_Create_Not_Loaded_Loading"));
        }

        return newProject;
    }

    /// <summary>
    /// Applies the edited settings to the project and saves it. The project is reloaded only if it is active.
    /// </summary>
    /// <remarks>
    /// Only the settings the configuration form edits are copied, so state changed elsewhere since the form was
    /// filled (pins, auto-load) is kept, and the form keeps its own descriptor rather than sharing the live one.
    /// </remarks>
    public void UpdateProject(ProjectEntry project, ProjectDescriptor editedDescriptor)
    {
        project.Descriptor.ApplyConfiguration(editedDescriptor);

        SaveProject(project);

        if (!project.IsActive)
            return;

        if (IsProjectLoading)
        {
            Smithbox.Log(this, LOC.Get("PROJECT_Setup_Update_Deferred_Loading"));
            return;
        }

        _ = ReloadProject(project);
    }

    /// <summary>
    /// Removes a project from Smithbox. The files in its project directory are not touched.
    /// </summary>
    public void RemoveProject(ProjectEntry project)
    {
        if (project == null)
            return;

        var file = Path.Combine(ProjectUtils.GetProjectsFolder(), $"{project.Descriptor.ProjectGUID}.json");

        if (File.Exists(file))
        {
            File.Delete(file);
        }

        if (project == SelectedProject)
        {
            UnloadProject(project);
        }
        else if (project.Initialized || project.IsInitializing)
        {
            project.Dispose();
        }

        Projects.Remove(project);

        ProjectEditor.OnProjectRemoved(project);
    }

    /// <summary>
    /// Loads a project and selects it.
    /// </summary>
    /// <param name="onLoaded">Run on the main thread once the project is selected.</param>
    /// <param name="focus">What to bring to the front once it has loaded.</param>
    /// <returns>Whether the project loaded.</returns>
    public Task<bool> StartupProject(ProjectEntry curProject, Action? onLoaded = null, LoadFocus focus = LoadFocus.ProjectEditor)
    {
        return LoadProject(curProject, CFG.Current.Project.Project_Enable_Automatic_Auto_Load_Assignment, onLoaded, focus);
    }

    /// <summary>
    /// Loads a project that isn't in the project list, without marking it to load at startup, so nothing about it is
    /// saved. Used by the render snapshot automation for its vanilla projects.
    /// </summary>
    public Task<bool> StartupTemporaryProject(ProjectEntry curProject)
    {
        return LoadProject(curProject, false, null, LoadFocus.FirstEditor);
    }

    /// <summary>
    /// Reloads a project. Reloads are started from the Project Editor, which stays in front.
    /// </summary>
    public Task ReloadProject(ProjectEntry curProject)
    {
        return LoadProject(curProject, false, null, LoadFocus.ProjectEditor);
    }

    /// <summary>
    /// Initializes a project, then selects it on the main thread.
    /// </summary>
    /// <remarks>
    /// The banks load in parallel and their continuations resume on thread pool threads, while the UI reads the
    /// selection every frame. So only the loading runs off the main thread: selecting the project is queued and
    /// applied at the start of the next <see cref="Update"/>.
    /// </remarks>
    private async Task<bool> LoadProject(ProjectEntry curProject, bool assignAutoLoad, Action? onLoaded, LoadFocus focus)
    {
        // Checked before the open project is disposed, so a project that can't load leaves the open one in place
        if (!curProject.ValidateForInit(out var invalidReason))
        {
            ShowLoadFailure(curProject, invalidReason);

            return false;
        }

        Smithbox.Instance.SetProgramName(curProject);

        CreateLegacyProjectJSON(curProject);

        // Several projects can be active at once; loading one leaves the others as they are. Only a reload replaces
        // something: Init releases the project's previous parts itself.
        if (curProject.Initialized || curProject.IsInitializing)
        {
            // Deselected first, so nothing draws the project while its parts are replaced
            if (SelectedProject == curProject)
            {
                SelectedProject = null;
                curProject.IsSelected = false;
            }

            // The pools are shared by every project, so they are only cleared when no other project uses them
            if (!Projects.Any(e => e != curProject && e.IsActive))
            {
                ResourceManager.ClearAllPools();
            }
        }

        // A full load replaces any auxiliary (comparison-only) initialization
        curProject.IsAuxiliary = false;

        IsProjectLoading = true;
        LoadingProject = curProject;

        try
        {
            LoadProgress = default;

            SetProgress(new ProjectLoadProgress
            {
                PhaseLabel = LOC.Get("PROJECT_Setup_Project_Phase_Start"),
                StepLabel = LOC.Get("PROJECT_Setup_Project_Step_Preparing"),
                Percent = 0f
            });

            if (!await curProject.Init(ReportProgress))
            {
                ShowLoadFailure(curProject, LOC.Get("PROJECT_Load_Failed_Init"));

                RunOnMainThread(() =>
                {
                    Smithbox.Instance.ResetProgramName();
                    EndProjectLoad();
                });

                return false;
            }
        }
        catch (Exception e)
        {
            // Callers don't await this, so without the catch the failure would vanish and leave the load
            // popup open, with every further load refused
            LogProjectLoadFailure(curProject, e);
            ShowLoadFailure(curProject, e.Message);

            RunOnMainThread(EndProjectLoad);

            return false;
        }

        // Continuations run asynchronously so awaiting callers don't run inside the queue drain
        var selected = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

        RunOnMainThread(() =>
        {
            try
            {
                _loadFocus = focus;

                SelectLoadedProject(curProject, assignAutoLoad);

                onLoaded?.Invoke();

                selected.SetResult(true);
            }
            catch (Exception e)
            {
                LogProjectLoadFailure(curProject, e);
                ShowLoadFailure(curProject, e.Message);

                selected.SetResult(false);
            }
            finally
            {
                EndProjectLoad();
            }
        });

        return await selected.Task;
    }

    private void SelectLoadedProject(ProjectEntry curProject, bool assignAutoLoad)
    {
        foreach (var tEntry in Projects)
        {
            tEntry.IsSelected = false;
        }

        curProject.IsSelected = true;

        SelectedProject = curProject;

        // Used for the DCX heuristic
        BinaryReaderEx.CurrentProjectType = $"{curProject.Descriptor.ProjectType}";

        if (assignAutoLoad)
        {
            SetAsAutoLoad(curProject);
        }

        ProjectEditor.OnProjectSelected(curProject);

        SetProgress(new ProjectLoadProgress
        {
            PhaseLabel = LOC.Get("PROJECT_Setup_Project_Phase_Complete"),
            StepLabel = "",
            Percent = 1f
        });

        FinishedProjectLoad = true;
    }

    private void EndProjectLoad()
    {
        IsProjectLoading = false;
        LoadingProject = null;
    }

    /// <summary>
    /// Queues an action to run on the main thread, at the start of the next <see cref="Update"/>.
    /// </summary>
    public void RunOnMainThread(Action action)
    {
        _mainThreadActions.Enqueue(action);
    }

    private void RunMainThreadActions()
    {
        // Only what was queued before this frame, so an action that queues another can't stall the frame
        var count = _mainThreadActions.Count;

        for (int i = 0; i < count && _mainThreadActions.TryDequeue(out var action); i++)
        {
            action();
        }
    }

    // Set on the main thread; shown in a popup until dismissed
    private string? _loadFailureMessage;

    /// <summary>
    /// Shows why a project failed to load in a popup, as well as the log.
    /// </summary>
    private void ShowLoadFailure(ProjectEntry curProject, string reason)
    {
        var message = LOC.Get("PROJECT_Load_Failed_Message", curProject.Descriptor?.ProjectName ?? "", reason ?? "");

        RunOnMainThread(() => _loadFailureMessage = message);
    }

    private void DrawLoadFailureUI()
    {
        // After the loading popup has closed, as only one modal can be open
        if (_loadFailureMessage == null || IsProjectLoading)
            return;

        var title = $"{LOC.Get("PROJECT_Load_Failed_Header")}##ProjectLoadFailed";

        if (!ImGui.IsPopupOpen(title))
            ImGui.OpenPopup(title);

        if (ImGui.BeginPopupModal(title, ImGuiWindowFlags.AlwaysAutoResize))
        {
            ImGui.PushTextWrapPos(500.0f * DPI.UIScale());
            ImGui.TextUnformatted(_loadFailureMessage);
            ImGui.PopTextWrapPos();

            ImGui.Spacing();

            if (ImGui.Button($"{LOC.Get("PROJECT_Load_Failed_Dismiss")}##dismissLoadFailure"))
            {
                _loadFailureMessage = null;
                ImGui.CloseCurrentPopup();
            }

            ImGui.EndPopup();
        }
    }

    private void LogProjectLoadFailure(ProjectEntry curProject, Exception e)
    {
        Smithbox.LogError(this,
            $"Failed to load project \"{curProject.Descriptor?.ProjectName}\".",
            LogPriority.High, e);
    }

    public void SetAsAutoLoad(ProjectEntry curProject)
    {
        // Automatically set the latest project to auto-load, and disable it for all others
        foreach (var project in Projects)
        {
            project.Descriptor.AutoSelect = false;

            if (curProject == project)
            {
                curProject.Descriptor.AutoSelect = true;
            }

            SaveProject(project);
        }
    }

    public async Task<bool> LoadAuxiliaryProject(ProjectEntry targetProject, ProjectInitType initType, bool reloadProject)
    {
        // An active project is already fully initialized; re-initializing it for one editor would replace its editors
        if (targetProject.IsActive)
            return true;

        if (!targetProject.Initialized)
            targetProject.IsAuxiliary = true;

        // False when the project failed to initialize (for example, its file system couldn't be set up)
        if (reloadProject || !targetProject.Initialized)
        {
            return await targetProject.Init(ReportProgress, true, initType);
        }

        return true;
    }

    public void UnloadProject(ProjectEntry project)
    {
        var isSelected = SelectedProject == project;

        if (isSelected)
            SelectedProject = null;

        project.IsSelected = false;
        project.Dispose();

        // The pools are shared by every project, so they are only cleared when no other project uses them
        var nextProject = Projects.FirstOrDefault(e => e != project && e.IsActive);

        if (nextProject == null)
        {
            ResourceManager.ClearAllPools();
        }

        if (isSelected)
        {
            // Another active project takes its place, rather than leaving nothing selected
            if (nextProject != null)
            {
                SelectProject(nextProject);
            }
            else
            {
                Smithbox.Instance.ResetProgramName();
            }
        }
    }

    /// <summary>
    /// Makes an active project the one the editors show.
    /// </summary>
    public void SelectProject(ProjectEntry project)
    {
        foreach (var tEntry in Projects)
        {
            tEntry.IsSelected = false;
        }

        project.IsSelected = true;
        SelectedProject = project;

        BinaryReaderEx.CurrentProjectType = $"{project.Descriptor.ProjectType}";

        Smithbox.Instance.SetProgramName(project);

        // Switching to a project makes it the next startup's auto-load, as loading one does.
        // Skipped when it already is, as SetAsAutoLoad saves every project's descriptor.
        if (!project.Descriptor.AutoSelect)
        {
            SetAsAutoLoad(project);
        }

        ProjectEditor.OnProjectSelected(project);
    }

    /// <summary>
    /// Creates a legacy project.json file for other tools to use.
    /// </summary>
    /// <param name="curProject"></param>
    public void CreateLegacyProjectJSON(ProjectEntry curProject, bool firstTime = false)
    {
        var jsonPath = Path.Combine(curProject.Descriptor.ProjectPath, "project.json");

        // Only create this if it doesn't already exist
        if (firstTime)
        {
            if (!File.Exists(jsonPath) && Directory.Exists(curProject.Descriptor.ProjectPath))
            {
                var legacyProjectJson = new LegacyProjectDescriptor(curProject);

                var json = JsonSerializer.Serialize(legacyProjectJson, ProjectJsonSerializerContext.Default.LegacyProjectDescriptor);

                StudioCore.Application.ConfigFiles.Write(jsonPath, json);
            }
        }
    }
    public ProjectEntry? CreateProjectFromLegacyJson(string path)
    {
        ProjectDescriptor? newProjectDescriptor = null;

        // Unfortunately the PinnedRows/PinnedFields have been saved as both List and Dictionary,
        // so we need to fallback to the incorrect form if the correct form fails deserialization.
        // Only the reading is retried: creating the project twice would register it twice.
        try
        {
            var jsonText = File.ReadAllText(path);

            try
            {
                var legacyDescriptor = JsonSerializer.Deserialize(jsonText, ProjectJsonSerializerContext.Default.LegacyProjectDescriptor)
                    ?? throw new JsonException("The project file holds no descriptor");

                newProjectDescriptor = new ProjectDescriptor(legacyDescriptor, path);
            }
            catch (Exception)
            {
                var legacyDescriptor = JsonSerializer.Deserialize(jsonText, ProjectJsonSerializerContext.Default.LegacyProjectDescriptorAlt)
                    ?? throw new JsonException("The project file holds no descriptor");

                newProjectDescriptor = new ProjectDescriptor(legacyDescriptor, path);
            }
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, LOC.Get("PROJECT_Setup_Read_Legacy_Project_FAIL", path), e);

            return null;
        }

        try
        {
            return CreateProject(newProjectDescriptor);
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, LOC.Get("PROJECT_Setup_Read_Legacy_Project_FAIL", path), e);

            return null;
        }
    }

    private void SetProgress(ProjectLoadProgress progress)
    {
        lock (_progressLock)
        {
            LoadProgress = progress;
        }
    }

    private bool InitialLayout = false;

    private void DrawProjectLoadingUI()
    {
        if (!IsProjectLoading)
            return;

        ImGui.OpenPopup($"Loading Project##ProjectLoad");

        if (!InitialLayout)
        {
            GUI.SetupPopupWindow();
            InitialLayout = true;
        }

        if (ImGui.BeginPopupModal(
            $"Loading Project##ProjectLoad",
            ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoMove))
        {
            ProjectLoadProgress progress;
            lock (_progressLock)
                progress = LoadProgress;

            ImGui.Text(progress.PhaseLabel);
            ImGui.Spacing();

            ImGui.ProgressBar(
                Math.Clamp(progress.Percent, 0f, 1f),
                new System.Numerics.Vector2(400, 0),
                $"{(int)(progress.Percent * 100)}%"
            );

            if (!string.IsNullOrEmpty(progress.StepLabel))
            {
                ImGui.Spacing();
                ImGui.TextDisabled(progress.StepLabel);
            }

            ImGui.EndPopup();
        }
    }

    #region Dispose
    private bool _disposed;

    public void Dispose()
    {
        GC.SuppressFinalize(this);
        if (_disposed)
            return;

        foreach (var project in Projects)
        {
            project.Dispose();
        }

        Projects.Clear();
        SelectedProject = null;

        _disposed = true;
    }
    #endregion
}

/// <summary>
/// What is brought to the front once a project has loaded.
/// </summary>
public enum LoadFocus
{
    /// <summary>The project's first editor. Not used by default: loads keep the Project Editor in front</summary>
    FirstEditor,

    /// <summary>The Project Editor, for loads started there whose result the user wants to see</summary>
    ProjectEditor
}

public struct ProjectLoadProgress
{
    public string PhaseLabel;
    public string StepLabel;
    public float Percent; 
}