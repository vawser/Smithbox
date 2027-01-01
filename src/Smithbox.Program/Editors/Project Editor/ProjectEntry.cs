#nullable enable
using StudioCore.Editors.Common;
using StudioCore.Editors.GparamEditor;
using StudioCore.Editors.BehaviorEditor;
using StudioCore.Editors.EmevdEditor;
using StudioCore.Editors.EsdEditor;
using StudioCore.Editors.FxEditor;
using StudioCore.Editors.HavokEditor;
using StudioCore.Editors.MapEditor;
using StudioCore.Editors.MaterialEditor;
using StudioCore.Utilities;
using StudioCore.Editors.MetadataEditor;
using StudioCore.Editors.ModelEditor;
using StudioCore.Editors.ParamEditor;
using StudioCore.Editors.TextEditor;
using StudioCore.Logger;
using StudioCore.Renderer;
using Veldrid;
using Veldrid.Sdl2;

namespace StudioCore.Application;

public class ProjectEntry
{
    // Filled when the project is created or loaded, before any use
    public ProjectDescriptor Descriptor = null!;

    /// <summary>What sets the project's game apart (its file layout and so on)</summary>
    public GameProfile Profile => GameProfile.For(Descriptor.ProjectType);

    // Created by project initialization; null before it and after Dispose (callers check Initialized)
    public ProjectVFS VFS = null!;
    public ProjectFileLocator Locator = null!;
    public ProjectEditorHandler Handler = null!;

    // State
    public bool Initialized = false;
    public bool IsInitializing = false;
    public bool IsLoadingData { get; private set; }
    public bool IsCreatingEditors { get; private set; }

    public bool IsSelected = false;

    /// <summary>
    /// Initialized only for another project's comparison data (see <see cref="ProjectOrchestrator.LoadAuxiliaryProject"/>),
    /// with only some of its editors. Not offered as an open project.
    /// </summary>
    public bool IsAuxiliary = false;

    /// <summary>
    /// Fully loaded and listed under Active Projects. Several projects can be active at once; the selected one is
    /// the one the editors show.
    /// </summary>
    public bool IsActive => Initialized && !IsAuxiliary;

    public int AutomaticSaveInterval = 60;
    public DateTime _nextAutoSaveTime = DateTime.MinValue;

    public ProjectEntry() { }

    public void Draw(GraphicsDevice device, CommandList cl)
    {
        // The Project Editor covers the host area, so the last editor's viewport would render unseen behind it,
        // unless editors are popped out, whose windows are drawn beside it
        var editorShown = Smithbox.Orchestrator?.ResolveActiveEditor() != null || Handler?.DrawnEditors.Count > 0;

        if (Handler != null && !editorShown)
        {
            StudioCore.Editors.Viewport.ViewportCapture.Draw(device, cl);
            ModelPreviewCache.Draw(this);
            MeshPreviewRenderer.Draw();
        }
        else if (Handler != null)
        {
            EditorStub.Draw(Handler, device, cl);

            // Viewports being captured offscreen that no editor drew
            StudioCore.Editors.Viewport.ViewportCapture.Draw(device, cl);

            ModelPreviewCache.Draw(this);
            MeshPreviewRenderer.Draw();
        }
    }

    /// <param name="activeEditor">The editor the editor host shows, or null when the Project Editor is shown</param>
    /// <param name="commands">This frame's editor command, already used to pick <paramref name="activeEditor"/></param>
    /// <param name="poppedOut">The popped-out editors to draw in their own windows (never the active one)</param>
    /// <param name="keyboardOwnerId">The editor that gets the keyboard shortcuts when more than one is drawn</param>
    public void Update(float dt, EditorEntry? activeEditor, string[]? commands,
        IReadOnlyList<EditorEntry>? poppedOut = null, string? keyboardOwnerId = null)
    {
        Handler?.DrawnEditors.Clear();

        // Only the shown editor is drawn, as only the selected tab was when the editors were docked tabs, plus
        // any popped out. Each takes the command that is for it.
        if (Handler != null)
        {
            var popOutCount = poppedOut?.Count ?? 0;
            var drawnCount = (activeEditor != null ? 1 : 0) + popOutCount;

            // With one editor drawn it has the keyboard, as before; with more, only the one being worked in
            bool Owns(EditorEntry entry) => drawnCount <= 1 || entry.Id == keyboardOwnerId;

            if (activeEditor != null)
                activeEditor.Display(Handler, dt, commands, false, Owns(activeEditor));

            for (var i = 0; i < popOutCount; i++)
                poppedOut![i].Display(Handler, dt, commands, true, Owns(poppedOut[i]));
        }

        // Map and model loads run in the background: their queues and finished selections are handled whichever
        // editor is shown
        Handler?.MapEditor?.ProcessLoadQueues();
        Handler?.ModelEditor?.ProcessLoadQueues();
        Handler?.TimeActEditor?.ProcessLoadQueues();

        // As are the saves they finished writing
        foreach (var editor in AllEditors())
            editor.Saves?.Poll();

        // Auto-Save
        AutomaticSaveInterval = (int)CFG.Current.Project.Project_Automatic_Save_Interval;

        // Do this so we don't auto-save at init
        if (!AutomaticSaveSetup)
        {
            AutomaticSaveSetup = true;
            _nextAutoSaveTime = DateTime.UtcNow.AddSeconds(AutomaticSaveInterval);
        }
        else if (AutomaticSaveInterval > 0 && DateTime.UtcNow >= _nextAutoSaveTime)
        {
            PerformAutoSave();
            _nextAutoSaveTime = DateTime.UtcNow.AddSeconds(AutomaticSaveInterval);
        }
    }

    public void EditorResized(Sdl2Window window, GraphicsDevice device)
    {
        if (Handler != null)
        {
            EditorStub.EditorResized(Handler, window, device);
        }
    }

    /// <summary>
    /// Checks the descriptor can be initialized, logging why not.
    /// </summary>
    public bool ValidateForInit()
    {
        return ValidateForInit(out _);
    }

    /// <param name="reason">Why the project can't be initialized, or null if it can.</param>
    public bool ValidateForInit([System.Diagnostics.CodeAnalysis.NotNullWhen(false)] out string? reason)
    {
        reason = null;

        if (Descriptor.ProjectType is ProjectType.Undefined)
            reason = LOC.Get("PROJECT_Setup_Failed_Init_Undefined_Type");
        else if (!Directory.Exists(Descriptor.ProjectPath))
            reason = LOC.Get("PROJECT_Setup_Failed_Init_Bad_Project_Path", Descriptor.ProjectPath);
        else if (!Directory.Exists(Descriptor.DataPath))
            reason = LOC.Get("PROJECT_Setup_Failed_Init_Bad_Data_Path", Descriptor.DataPath);

        if (reason == null)
            return true;

        Smithbox.LogError(this, reason, LogPriority.High);

        return false;
    }

    // One initialization at a time: a second one (Param Compare picked twice, a compare and a merge on the same
    // project, Load clicked during a compare load) disposed and replaced VFS/Handler under the first, which then
    // filled the new handler or read a disposed file system. The second now waits for the first, then runs.
    private readonly SemaphoreSlim _initGate = new(1, 1);

    public async Task<bool> Init(Action<ProjectLoadProgress> reportProgress, bool silent = false, ProjectInitType initType = ProjectInitType.ProjectDefined)
    {
        await _initGate.WaitAsync();

        try
        {
            return await InitCore(reportProgress, silent, initType);
        }
        finally
        {
            _initGate.Release();
        }
    }

    private async Task<bool> InitCore(Action<ProjectLoadProgress> reportProgress, bool silent, ProjectInitType initType)
    {
        if (!ValidateForInit())
            return false;

        // Re-initializing (a reload, or an auxiliary project loaded again) replaces the previous parts, so release them
        Dispose();

        Initialized = false;
        IsInitializing = true;

        // Everything above stays on the caller's thread: Dispose releases the previous editors' viewports, GPU meshes,
        // audio device and preview cache, which belong to the main thread. The rest (constructing the parts, mounting
        // the game archives) is file work, and ran on the UI thread until the first real await, freezing the program
        // while the archive headers were read. Nothing draws or updates this project until Initialized is set, and
        // the work that has to happen on the main thread afterwards already goes through RunOnMainThread.
        await Task.Yield();

        // Project load log (LoadTrace): kept on disk, so a load that closes the program still shows where it stopped
        var traceName = $"Project \"{Descriptor.ProjectName}\" ({Descriptor.ProjectType}, {initType}{(silent ? ", silent" : "")})";
        LoadTrace.Write($"{traceName}: init start");


        VFS = new(this);
        Locator = new(this);
        Handler = new(this);

        try
        {
            SetupDLLs();
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, LOC.Get("PROJECT_Setup_Failed_Init_Failed_DLL_Setup"), e);
        }

        if (!silent)
        {
            reportProgress?.Invoke(new()
            {
                PhaseLabel = LOC.Get("PROJECT_Setup_Progress_Phase_Init_Project"),
                StepLabel = LOC.Get("PROJECT_Setup_Progress_Step_Setup_VFS"),
                Percent = 0.05f
            });
        }

        LoadTrace.Write($"{traceName}: VFS start");

        try
        {
            VFS.Initialize();
        }
        catch (Exception e)
        {
            // Without a file system every later stage fails and the editors open empty, so the load is reported as
            // failed (the caller shows the failure popup) instead of carrying on
            Smithbox.LogError(this, LOC.Get("PROJECT_Setup_Failed_Init_Failed_VFS_Setup"), e);
            LoadTrace.Write($"{traceName}: VFS threw {e.GetType().Name}: {e.Message}");

            IsInitializing = false;
            return false;
        }

        if (!silent)
        {
            reportProgress?.Invoke(new()
            {
                PhaseLabel = LOC.Get("PROJECT_Setup_Progress_Phase_Init_Project"),
                StepLabel = LOC.Get("PROJECT_Setup_Progress_Step_Setup_Editor_Stub"),
                Percent = 0.1f
            });
        }

        try
        {
            Handler.InitHost();
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, LOC.Get("PROJECT_Setup_Failed_Init_Failed_Editor_Stub_Setup"), e);
        }

        if (!silent)
        {
            reportProgress?.Invoke(new()
            {
                PhaseLabel = LOC.Get("PROJECT_Setup_Progress_Phase_Init_Project"),
                StepLabel = LOC.Get("PROJECT_Setup_Progress_Step_Index_Project_Files"),
                Percent = 0.2f
            });
        }

        LoadTrace.Write($"{traceName}: locator start");

        try
        {
            await Locator.Initialize(reportProgress, silent);
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, LOC.Get("PROJECT_Setup_Failed_Init_Failed_Locator_Setup"), e);
        }

        IsLoadingData = true;

        if (!silent)
        {
            reportProgress?.Invoke(new()
            {
                PhaseLabel = LOC.Get("PROJECT_Setup_Progress_Phase_Init_Project"),
                StepLabel = LOC.Get("PROJECT_Setup_Progress_Step_Load_Project_Data"),
                Percent = 0.4f
            });
        }

        LoadTrace.Write($"{traceName}: data start");
        LoadTrace.StartMemorySampling();

        try
        {
            await Handler.InitializeData(initType, silent);
        }
        catch (Exception e)
        {
            LoadTrace.Write($"{traceName}: data threw {e.GetType().Name}: {e.Message}");
            Smithbox.LogError(this, LOC.Get("PROJECT_Setup_Failed_Init_Failed_Project_Data_Setup"), e);
        }
        finally
        {
            LoadTrace.StopMemorySampling();
        }

        LoadTrace.Write($"{traceName}: editors start");

        IsLoadingData = false;
        IsCreatingEditors = true;

        if (!silent)
        {
            reportProgress?.Invoke(new()
            {
                PhaseLabel = LOC.Get("PROJECT_Setup_Progress_Phase_Init_Project"),
                StepLabel = LOC.Get("PROJECT_Setup_Progress_Step_Load_Project_Editors"),
                Percent = 0.8f
            });
        }

        try
        {
            Handler.InitializeEditors(initType);
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, LOC.Get("PROJECT_Setup_Failed_Init_Failed_Project_Editor_Setup"), e);
        }

        IsCreatingEditors = false;
        Initialized = true;
        IsInitializing = false;

        LoadTrace.Write($"{traceName}: init done");

        if (!silent)
        {
            reportProgress?.Invoke(new()
            {
                PhaseLabel = LOC.Get("PROJECT_Setup_Progress_Phase_Init_Project"),
                StepLabel = LOC.Get("PROJECT_Setup_Progress_Step_Finalizing"),
                Percent = 1.0f
            });
        }

        return true;
    }

    #region Unsaved Changes
    /// <summary>
    /// The alias types changed in the Project Metadata editor since they were last saved. Set by
    /// <see cref="ProjectAliasMenu"/>, which saves one alias type at a time.
    /// </summary>
    public HashSet<ProjectAliasType> UnsavedAliasTypes = new();

    /// <summary>
    /// Whether the param enums were changed in the Project Metadata editor since they were last saved
    /// </summary>
    public bool HasUnsavedEnums;

    /// <summary>
    /// The editors of this project, for the unsaved changes prompt. Empty unless the project is active.
    /// </summary>
    public IEnumerable<EditorScreen> GetEditors() => IsActive ? AllEditors() : [];

    private IEnumerable<EditorScreen> AllEditors()
    {
        if (Handler == null)
            yield break;

        EditorScreen[] editors =
        [
            Handler.MapEditor,
            Handler.ModelEditor,
            Handler.TimeActEditor,
            Handler.ParamEditor,
            Handler.TextEditor,
            Handler.GparamEditor,
            Handler.MaterialEditor,
            Handler.HavokEditor,
            Handler.FxEditor,
            Handler.CutsceneEditor,
            Handler.AnimationEditor,
            Handler.ProjectileEditor,
            Handler.FaceGenEditor,
            Handler.BehaviorEditor,
            Handler.EmevdEditor,
            Handler.EsdEditor,
            Handler.LuaEditor,
            Handler.SoundEditor,
            Handler.TextureViewer,
            Handler.FileBrowser,
        ];

        foreach (var editor in editors)
        {
            if (editor != null)
                yield return editor;
        }
    }

    /// <summary>
    /// Whether the project configuration form holds edits of this project not yet applied with Update
    /// </summary>
    public bool HasUnsavedConfiguration()
    {
        var menu = Smithbox.Orchestrator?.ProjectEditor?.ConfigureMenu;

        return menu != null && menu.Project == this && menu.HasUnsavedChanges();
    }

    /// <summary>
    /// The editors with unsaved changes, and the files each lists
    /// </summary>
    /// <param name="includeConfiguration">Also the configuration form's unapplied edits, for actions that lose them
    /// (exit and unload). Checked even for a project that isn't loaded, as the form edits those too.</param>
    public List<UnsavedEditor> GetUnsavedChanges(bool includeConfiguration = false)
    {
        var result = new List<UnsavedEditor>();

        if (includeConfiguration && HasUnsavedConfiguration())
        {
            var menu = Smithbox.Orchestrator.ProjectEditor.ConfigureMenu;

            AddUnsaved(result, LOC.Get("UNSAVED_Configuration"),
                () => HasUnsavedConfiguration() ? [LOC.Get("UNSAVED_Configuration_File")] : new List<string>(),
                () => menu.ApplyWithoutReload());
        }

        foreach (var editor in GetEditors())
        {
            var screen = editor;

            // Some names carry an ImGui id ("Material Editor##MaterialEditor"), which would hide the prompt's file count
            var name = screen.EditorName ?? "";
            var idStart = name.IndexOf("##", StringComparison.Ordinal);
            if (idStart >= 0)
                name = name[..idStart];

            AddUnsaved(result, name, () => screen.GetUnsavedFiles(), () => screen.SaveUnsaved());
        }

        // The alias and enum editors are shared by every project, so their edits are kept on the project
        if (IsActive)
        {
            var metadata = Smithbox.Orchestrator?.ProjectEditor;

            if (metadata != null)
            {
                AddUnsaved(result, LOC.Get("UNSAVED_Metadata_Aliases"),
                    () => UnsavedAliasTypes.Select(e => LOC.Get(e.GetDisplayName())).OrderBy(e => e).ToList(),
                    () => metadata.AliasMenu.SaveUnsavedLocal(this));

                AddUnsaved(result, LOC.Get("UNSAVED_Metadata_Enums"),
                    () => HasUnsavedEnums ? [LOC.Get("UNSAVED_Metadata_Enums_File")] : new List<string>(),
                    () => metadata.EnumMenu.SaveUnsavedLocal(this));
            }
        }

        return result;
    }

    private void AddUnsaved(List<UnsavedEditor> result, string name, Func<List<string>> getFiles, Action save)
    {
        List<string> files;

        try
        {
            files = getFiles();
        }
        catch (Exception e)
        {
            // A failed check must not stop the prompt, or the app couldn't be closed
            Smithbox.LogError(this, LOC.Get("UNSAVED_Check_Failed", name), e);
            return;
        }

        if (files is { Count: > 0 })
            result.Add(new UnsavedEditor(name, files, save));
    }

    /// <summary>
    /// True while a save started by the unsaved changes prompt is still running in any editor
    /// </summary>
    public bool IsSavingUnsaved()
    {
        return GetEditors().Any(e => e.IsSavingUnsaved);
    }
    #endregion

    #region Automatic Save
    private bool AutomaticSaveSetup = false;

    private void PerformAutoSave()
    {
        if (CFG.Current.Project.Project_Enable_Automatic_Save)
        {
            if (Handler != null)
            {
                using var automatic = GameReadGuard.AutomaticSave();

                // The editors shown: the focused one and any drawn beside it (popped out), as each may have edits
                bool Shown(Func<EditorScreen?, bool> match) => match(Handler.FocusedEditor) || Handler.DrawnEditors.Any(match);

                try
                {
                    Smithbox.Log(this, LOC.Get("PROJECT_Setup_AutoSave_Triggered"));

                    if (CFG.Current.Project.Project_Automatic_Save_Include_Map_Editor)
                    {
                        if (Handler.MapEditor != null && Shown(e => e is MapEditorScreen))
                        {
                            Handler.MapEditor.Save(true);
                        }
                    }

                    if (CFG.Current.Project.AutomaticSave_ModelEditor)
                    {
                        if (Handler.ModelEditor != null && Shown(e => e is ModelEditorScreen))
                        {
                            Handler.ModelEditor.Save(true);
                        }
                    }

                    // The Projectile Editor edits the Param Editor's params, so they are saved while it is shown too.
                    // The FaceGen Editor is left out: its param edits are saved only when the user saves them.
                    if (CFG.Current.Project.Project_Automatic_Save_Include_Param_Editor &&
                        Shown(e => e is ParamEditorScreen
                            or StudioCore.Editors.ProjectileEditor.ProjectileEditorScreen))
                    {
                        if (Handler.ParamEditor != null)
                        {
                            Handler.ParamEditor.Save(true);
                        }
                    }

                    if (CFG.Current.Project.Project_Automatic_Save_Include_Text_Editor && Shown(e => e is TextEditorScreen))
                    {
                        if (Handler.TextEditor != null)
                        {
                            // All changed containers, matching the Text Editor's Save keybind
                            Handler.TextEditor.SaveAll(true);
                        }
                    }

                    if (CFG.Current.Project.Project_Automatic_Save_Include_Gparam_Editor && Shown(e => e is GparamEditorScreen))
                    {
                        if (Handler.GparamEditor != null)
                        {
                            Handler.GparamEditor.Save(true);
                        }
                    }

                    if (CFG.Current.Project.Project_Automatic_Save_Include_Material_Editor && Shown(e => e is MaterialEditorScreen))
                    {
                        if (Handler.MaterialEditor != null)
                        {
                            Handler.MaterialEditor.Save(true);
                        }
                    }

                    // Gated by HavokEditor_Allow_Automatic_Save within the editor
                    if (Shown(e => e is HavokEditorScreen))
                    {
                        if (Handler.HavokEditor != null)
                        {
                            Handler.HavokEditor.SaveAll(true);
                        }
                    }

                    // Gated by FxEditor_Allow_Automatic_Save within the editor
                    if (Shown(e => e is FxEditorScreen))
                    {
                        Handler.FxEditor?.SaveAll(true);
                    }

                    // Gated by BehaviorEditor_Allow_Automatic_Save within the editor
                    if (Shown(e => e is BehaviorEditorScreen))
                    {
                        Handler.BehaviorEditor?.Save(true);
                    }

                    // Gated by EmevdEditor_Allow_Automatic_Save within the editor
                    if (Shown(e => e is EmevdEditorScreen))
                    {
                        Handler.EmevdEditor?.Save(true);
                    }
                }
                catch (Exception ex)
                {
                    Smithbox.LogError(this, LOC.Get("PROJECT_Setup_AutoSave_Failed"), ex);
                }
            }
        }
    }
    #endregion

    #region Setup DLLS
    public void SetupDLLs()
    {
        OodleSetup.CopyFromGameDirectory(Descriptor.DataPath);
    }
    #endregion

    #region Dispose
    public void Dispose()
    {
        // Written and completed while the editors' data is still there
        foreach (var editor in AllEditors())
            editor.Saves?.Finish();

        Handler?.Dispose();
        Locator?.Dispose();
        VFS?.Dispose();

        Handler = null!;
        Locator = null!;
        VFS = null!;

        Initialized = false;
        IsInitializing = false;

        // The edited aliases and enums were held by the data just released
        UnsavedAliasTypes.Clear();
        HasUnsavedEnums = false;
    }
    #endregion
}
