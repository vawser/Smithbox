using ModelContextProtocol.Server;
using StudioCore.Application;
using StudioCore.Editors.TimeActEditor;
using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using static StudioCore.Utilities.MCP.McpTools;

namespace StudioCore.Utilities.MCP.Tools;

/// <summary>
/// MCP tools for the project as a whole: status, undo and save.
/// </summary>
[McpServerToolType]
public static class McpProjectTools
{
    /// <summary>
    /// The editors the undo and save tools take, in the order 'all' saves them
    /// </summary>
    private static readonly string[] EditorNames =
        { "params", "text", "maps", "gparams", "timeacts", "emevd", "esd", "lua", "materials", "behaviors", "cutscenes", "fx", "havok", "models", "textures" };

    [McpServerTool(Name = "get_status", Title = "Get Smithbox status", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Smithbox version, the open project and game, which editors are available, the files with unsaved " +
                 "changes in each, and whether edits and saving are allowed. Call this first.")]
    public static Task<string> GetStatus(CancellationToken cancellationToken)
    {
        return McpMainThread.Run(() =>
        {
            var project = Smithbox.Orchestrator?.SelectedProject;

            if (project == null)
            {
                return ToJson(new
                {
                    smithboxVersion = Smithbox.Instance?._version,
                    project = (object)null,
                    message = "No project is open. Ask the user to open or create a project in Smithbox."
                });
            }

            var loading = project.IsInitializing || project.IsLoadingData || project.IsCreatingEditors || !project.Initialized;

            var editors = new Dictionary<string, bool>();
            var unsaved = new Dictionary<string, List<string>>();

            if (!loading)
            {
                foreach (var name in EditorNames)
                {
                    var files = UnsavedFiles(project, name);
                    editors[name] = files != null;

                    if (files?.Count > 0)
                        unsaved[name] = files;
                }
            }

            return ToJson(new
            {
                smithboxVersion = Smithbox.Instance?._version,
                project = new
                {
                    name = project.Descriptor.ProjectName,
                    game = project.Descriptor.ProjectType.ToString(),
                    projectFolder = project.Descriptor.ProjectPath,
                    loading
                },
                editors,
                unsaved,
                allowEdits = AllowEdits,
                allowSaving = AllowSaving,
                allowFileAccess = AllowFileAccess,
                captureMode = McpCaptureMode.Active ? McpCaptureMode.State : null,
                toolGroups = McpToolGroups.EnabledGroups()
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "undo", Title = "Undo the last edit", Destructive = true, OpenWorld = false)]
    [Description("Undoes the last action in one editor (whoever made it: the assistant or the user). Returns the name of " +
                 "the action that was undone. The Lua Editor keeps an undo history per script: pass script, else the " +
                 "script selected in the Lua Editor is used.")]
    public static Task<string> Undo(
        [Description("Which editor: 'params', 'text', 'map', 'gparams', 'timeacts', 'emevd', 'esd', 'lua', 'materials', 'behaviors', 'cutscenes', 'fx', 'havok', 'models' or 'textures'. Faces are params rows (FaceParam): undo them as 'params'.")] string editor,
        [Description("Lua only: the script as 'binder/entry', e.g. 430000_battle/430000_battle.lua.")] string script = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var which = Normalise(editor, allowAll: false);
            RequireEditsAllowed();
            var project = RequireProject();

            switch (which)
            {
                // The Map and Time Act Editors keep viewport action histories
                case "maps":
                {
                    McpMapTools.RequireNotLoading(McpMapTools.RequireMapEditor(project).View);
                    var mapActions = McpMapTools.RequireMapEditor(project).View.ViewportActionManager;
                    if (!mapActions.CanUndo())
                        throw Error("There is nothing to undo in the Map Editor.");

                    var mapName = Editors.MapEditor.MapHistory.Describe(mapActions.PeekUndoAction());
                    mapActions.UndoAction();
                    return ToJson(new { undone = mapName ?? "(unnamed action)" });
                }

                case "timeacts":
                {
                    var taeActions = McpTimeActTools.RequireTimeActEditor(project).View.ViewportActionManager;
                    if (!taeActions.CanUndo())
                        throw Error("There is nothing to undo in the Time Act Editor.");

                    var taeName = (taeActions.PeekUndoAction() as TimeActAction)?.Describe();
                    taeActions.UndoAction();
                    return ToJson(new { undone = taeName ?? "(unnamed action)" });
                }

                // Each Lua script has its own text history
                case "lua":
                    return McpLuaTools.Undo(project, script);

                // As Ctrl+Z in the FX Editor: a value being edited is committed first
                case "fx":
                {
                    var fxView = McpFxTools.RequireFxEditor(project).View;
                    if (!fxView.ActionManager.CanUndo())
                        throw Error("There is nothing to undo in the FX Editor.");

                    fxView.FlushEdits();
                    var fxName = fxView.ActionManager.PeekUndoAction()?.DisplayName;
                    fxView.ActionManager.UndoAction();
                    return ToJson(new { undone = fxName ?? "(unnamed action)" });
                }

                // The Model Editor keeps a viewport action history
                case "models":
                {
                    var modelActions = McpModelTools.RequireModelEditor(project).View.ViewportActionManager;
                    if (!modelActions.CanUndo())
                        throw Error("There is nothing to undo in the Model Editor.");

                    var modelName = Editors.ModelEditor.ModelHistory.Describe(modelActions.PeekUndoAction());
                    modelActions.UndoAction();
                    return ToJson(new { undone = modelName ?? "(unnamed action)" });
                }

                // As Ctrl+Z in the Havok Editor: the view shows the file the action changes, then undoes it
                case "havok":
                {
                    var havokView = McpHavokTools.RequireHavokEditor(project).View;
                    if (!havokView.ActionManager.CanUndo())
                        throw Error("There is nothing to undo in the Havok Editor.");

                    var havokName = havokView.ActionManager.PeekUndoAction()?.DisplayName;
                    havokView.Undo();
                    return ToJson(new { undone = havokName ?? "(unnamed action)" });
                }

                // As Ctrl+Z in the Behavior Editor: the view shows the file the action changes, then undoes it
                case "behaviors":
                {
                    // AC6: the .bhv view keeps one undo stack for every file
                    if (project.Handler?.BehaviorEditor?.View is { } bhvView)
                    {
                        if (!bhvView.ActionManager.CanUndo())
                            throw Error("There is nothing to undo in the Behavior Editor.");

                        var bhvName = bhvView.ActionManager.PeekUndoAction()?.DisplayName;
                        bhvView.ActionManager.UndoAction();
                        return ToJson(new { undone = bhvName ?? "(unnamed action)" });
                    }

                    var behaviorView = McpBehaviorTools.RequireBehaviorEditor(project).View;
                    if (!behaviorView.ActionManager.CanUndo())
                        throw Error("There is nothing to undo in the Behavior Editor.");

                    var behaviorName = behaviorView.ActionManager.PeekUndoAction()?.DisplayName;
                    behaviorView.Undo();
                    return ToJson(new { undone = behaviorName ?? "(unnamed action)" });
                }
            }

            Editors.Common.ActionManager actions = which switch
            {
                "params" => RequireParamEditor(project).ActionManager,
                "text" => RequireTextEditor(project).ViewHandler.ActiveView.ActionManager,
                "gparams" => McpGparamTools.RequireGparamEditor(project).View.ActionManager,
                "emevd" => McpEmevdTools.RequireEmevdEditor(project).View.ActionManager,
                "esd" => McpEsdTools.RequireEsdEditor(project).View.ActionManager,
                "materials" => McpMaterialTools.RequireMaterialEditor(project).View.ActionManager,
                "behaviors" => McpBehaviorTools.RequireBehaviorEditor(project).View.ActionManager,
                "cutscenes" => McpCutsceneTools.RequireCutsceneEditor(project).View.ActionManager,
                "textures" => (project.Handler?.TextureViewer?.ViewHandler?.ActiveView ?? throw Error("The Texture Viewer is not enabled for this project.")).ActionManager,
                _ => throw Error("Unknown editor.")
            };

            if (!actions.CanUndo())
                throw Error("There is nothing to undo.");

            var name = actions.PeekUndoAction()?.DisplayName;
            actions.UndoAction();

            return ToJson(new { undone = name ?? "(unnamed action)" });
        }, cancellationToken);
    }

    [McpServerTool(Name = "save", Title = "Save the project", Destructive = true, OpenWorld = false)]
    [Description("Writes one editor's unsaved changes (or every editor's, with 'all') to the project folder, as Save does " +
                 "in Smithbox. Some editors check before saving and can stop the save (map Save Check, time act save " +
                 "check, material errors, Lua syntax problems); what wasn't saved is reported. Only use when the user " +
                 "wants the changes saved.")]
    public static async Task<string> Save(
        [Description("What to save: 'params', 'text', 'maps', 'gparams', 'timeacts', 'emevd', 'esd', 'lua', 'materials', " +
                     "'behaviors', 'cutscenes', 'fx', 'havok', 'models', 'textures' or 'all' (every editor the project uses).")] string target,
        CancellationToken cancellationToken)
    {
        var which = Normalise(target, allowAll: true);

        // 'all' covers the editors this project has; naming one it doesn't have is an error (from its Require)
        var targets = which == "all"
            ? await McpMainThread.Run(() =>
            {
                var project = RequireProject();
                return EditorNames.Where(n => UnsavedFiles(project, n) != null).ToList();
            }, cancellationToken)
            : new List<string> { which };

        var results = new Dictionary<string, string>();

        foreach (var name in targets)
        {
            results[name] = name switch
            {
                "params" => await SaveParams(cancellationToken),
                "gparams" => await SaveGparams(cancellationToken),
                "timeacts" => await SaveTimeActs(cancellationToken),
                "fx" => await SaveFx(cancellationToken),
                _ => await SaveSync(name, cancellationToken)
            };
        }

        return ToJson(results);
    }

    #region Saving
    private static Task<string> SaveParams(CancellationToken cancellationToken)
    {
        return McpMainThread.RunAsync(async () =>
        {
            RequireSavingAllowed();
            var editor = RequireParamEditor(RequireProject());

            var unsaved = editor.GetUnsavedFiles();
            if (unsaved.Count == 0)
                return "No unsaved param changes.";

            return await editor.SaveAsync()
                ? $"Saved {unsaved.Count} modified param(s)."
                : "The param save failed. Check the Smithbox log.";
        }, cancellationToken);
    }

    private static Task<string> SaveGparams(CancellationToken cancellationToken)
    {
        return McpMainThread.RunAsync(async () =>
        {
            RequireSavingAllowed();
            var project = RequireProject();
            var (editor, bank, _) = McpGparamTools.RequireGparamEditor(project);

            var unsaved = editor.GetUnsavedFiles();
            if (unsaved.Count == 0)
                return "No unsaved graphics param changes.";

            await bank.SaveAllGraphicsParams();
            Smithbox.Instance.SaveConfiguration();

            return Report(unsaved, editor.GetUnsavedFiles(), "graphics param file(s)");
        }, cancellationToken);
    }

    /// <summary>
    /// The Time Act Editor saves in the background (Oodle compression is slow), so the save is started on the UI
    /// thread and then waited for, a frame at a time.
    /// </summary>
    private static async Task<string> SaveTimeActs(CancellationToken cancellationToken)
    {
        var unsaved = await McpMainThread.Run(() =>
        {
            RequireSavingAllowed();
            var (editor, _, _) = McpTimeActTools.RequireTimeActEditor(RequireProject());

            var files = editor.GetUnsavedFiles();
            if (files.Count > 0)
                editor.SaveUnsaved();

            return files;
        }, cancellationToken);

        if (unsaved.Count == 0)
            return "No unsaved time act changes.";

        var start = DateTime.UtcNow;

        while (DateTime.UtcNow - start < TimeSpan.FromMinutes(5))
        {
            var left = await McpMainThread.Run(() =>
            {
                var (editor, _, _) = McpTimeActTools.RequireTimeActEditor(RequireProject());
                return editor.IsSaving ? null : editor.GetUnsavedFiles();
            }, cancellationToken);

            if (left != null)
                return Report(unsaved, left, "time act source(s)");

            await Task.Delay(500, cancellationToken);
        }

        return "The time act save is still running after 5 minutes. Check get_status later.";
    }

    /// <summary>The FX Editor writes its binders on a worker thread: started on the UI thread, then waited for</summary>
    private static async Task<string> SaveFx(CancellationToken cancellationToken)
    {
        var unsaved = await McpMainThread.Run(() =>
        {
            RequireSavingAllowed();
            var (editor, _, view) = McpFxTools.RequireFxEditor(RequireProject());

            if (editor.IsSavingUnsaved)
                throw Error("An effect save is already running. Try again when it has finished.");

            var files = editor.GetUnsavedFiles();
            if (files.Count > 0)
            {
                view.FlushEdits();
                editor.SaveUnsaved();
            }

            return files;
        }, cancellationToken);

        if (unsaved.Count == 0)
            return "No unsaved effect changes.";

        var start = DateTime.UtcNow;

        while (DateTime.UtcNow - start < TimeSpan.FromMinutes(5))
        {
            var left = await McpMainThread.Run(() =>
            {
                var (editor, _, _) = McpFxTools.RequireFxEditor(RequireProject());
                return editor.IsSavingUnsaved ? null : editor.GetUnsavedFiles();
            }, cancellationToken);

            if (left != null)
                return Report(unsaved, left, "effect binder(s)");

            await Task.Delay(250, cancellationToken);
        }

        return "The effect save is still running after 5 minutes. Check get_status later.";
    }

    private static Task<string> SaveSync(string name, CancellationToken cancellationToken)
    {
        return McpMainThread.Run(() =>
        {
            RequireSavingAllowed();
            var project = RequireProject();
            var handler = project.Handler;

            switch (name)
            {
                case "text":
                {
                    var editor = RequireTextEditor(project);
                    var unsaved = editor.GetUnsavedFiles();
                    if (unsaved.Count == 0)
                        return "No unsaved text changes.";
                    editor.SaveAll(wait: true);
                    return Report(unsaved, editor.GetUnsavedFiles(), "text file(s)");
                }
                case "maps":
                {
                    var (editor, _) = McpMapTools.RequireMapEditor(project);
                    var unsaved = editor.GetUnsavedFiles();
                    if (unsaved.Count == 0)
                        return "No unsaved map changes.";

                    // The same save as the menu: the Save Check runs and may stop it (and open its window)
                    editor.Save(wait: true);

                    var left = editor.GetUnsavedFiles();
                    return left.Count == 0
                        ? $"Saved {unsaved.Count} map file(s)."
                        : $"Not saved: {string.Join(", ", left)}. Smithbox's Save Check may have found problems (shown in its " +
                          "Save Check window), or the save failed (see the Smithbox log).";
                }
                case "emevd":
                {
                    var (editor, _, _) = McpEmevdTools.RequireEmevdEditor(project);
                    var unsaved = editor.GetUnsavedFiles();
                    if (unsaved.Count == 0)
                        return "No unsaved event script changes.";
                    editor.Save(wait: true);
                    return Report(unsaved, editor.GetUnsavedFiles(), "event script file(s)");
                }
                case "esd":
                {
                    var (editor, _, _) = McpEsdTools.RequireEsdEditor(project);
                    var unsaved = editor.GetUnsavedFiles();
                    if (unsaved.Count == 0)
                        return "No unsaved ESD changes.";
                    editor.Save(wait: true);
                    return Report(unsaved, editor.GetUnsavedFiles(), "ESD file(s)");
                }
                case "lua":
                {
                    var editor = McpLuaTools.RequireLuaEditor(project);
                    var unsaved = editor.GetUnsavedFiles();
                    if (unsaved.Count == 0)
                        return "No unsaved Lua changes.";
                    editor.Save(wait: true);
                    var left = editor.GetUnsavedFiles();
                    return left.Count == 0
                        ? $"Saved {unsaved.Count} Lua binder(s)."
                        : $"Not saved: {string.Join(", ", left)}. A script with a syntax problem, an incomplete decompile " +
                          "or a character Shift-JIS can't hold is refused (get_lua_script shows saveProblem).";
                }
                case "materials":
                {
                    var (editor, _, _) = McpMaterialTools.RequireMaterialEditor(project);
                    var unsaved = editor.GetUnsavedFiles();
                    if (unsaved.Count == 0)
                        return "No unsaved material changes.";
                    editor.Save(wait: true);
                    var left = editor.GetUnsavedFiles();
                    return left.Count == 0
                        ? $"Saved {unsaved.Count} material(s)."
                        : $"Not saved: {string.Join(", ", left)}. A material with a check error is refused (get_material shows checks).";
                }
                case "behaviors":
                {
                    var editor = handler?.BehaviorEditor ?? throw Error("The Behavior Editor is not enabled for this project.");
                    var unsaved = editor.GetUnsavedFiles();
                    if (unsaved.Count == 0)
                        return "No unsaved behavior changes.";
                    editor.Save(wait: true);
                    return Report(unsaved, editor.GetUnsavedFiles(), "behavior file(s)");
                }
                case "cutscenes":
                {
                    var (editor, _, _) = McpCutsceneTools.RequireCutsceneEditor(project);
                    var unsaved = editor.GetUnsavedFiles();
                    if (unsaved.Count == 0)
                        return "No unsaved cutscene changes.";
                    editor.SaveUnsaved();
                    return Report(unsaved, editor.GetUnsavedFiles(), "cutscene file(s)");
                }
                case "havok":
                {
                    var editor = McpHavokTools.RequireHavokEditor(project).Editor;
                    var unsaved = editor.GetUnsavedFiles();
                    if (unsaved.Count == 0)
                        return "No unsaved Havok file changes.";
                    editor.SaveUnsaved();
                    return Report(unsaved, editor.GetUnsavedFiles(), "Havok file(s)");
                }
                case "models":
                {
                    var editor = McpModelTools.RequireModelEditor(project).Editor;
                    var unsaved = editor.GetUnsavedFiles();
                    if (unsaved.Count == 0)
                        return "No unsaved model changes.";
                    // With the Save Check on, a model with a check error (or warning, as set) stops the save
                    editor.SaveAll(wait: true);
                    var left = editor.GetUnsavedFiles();
                    return left.Count == 0
                        ? $"Saved {unsaved.Count} model(s)."
                        : $"Not saved: {string.Join(", ", left.Take(10))}. The Save Check may have stopped it: check_model shows the problems.";
                }
                case "textures":
                {
                    var editor = handler?.TextureViewer ?? throw Error("The Texture Viewer is not enabled for this project.");
                    var unsaved = editor.GetUnsavedFiles();
                    if (unsaved.Count == 0)
                        return "No unsaved texture changes.";
                    editor.SaveUnsaved();
                    return Report(unsaved, editor.GetUnsavedFiles(), "texture file(s)");
                }
                default:
                    throw Error("Unknown editor.");
            }
        }, cancellationToken);
    }

    private static string Report(List<string> before, List<string> after, string what)
    {
        return after.Count == 0
            ? $"Saved {before.Count} {what}."
            : $"{after.Count} {what} not saved: {string.Join(", ", after.Take(10))}. Check the Smithbox log.";
    }
    #endregion

    #region Editors
    private static string Normalise(string editor, bool allowAll)
    {
        var e = editor?.Trim().ToLowerInvariant();

        return e switch
        {
            "params" or "param" => "params",
            "text" => "text",
            "map" or "maps" => "maps",
            "gparam" or "gparams" or "graphics" => "gparams",
            "timeact" or "timeacts" or "tae" => "timeacts",
            "emevd" or "events" => "emevd",
            "esd" => "esd",
            "lua" => "lua",
            "material" or "materials" => "materials",
            "behavior" or "behaviors" or "behaviour" or "behaviours" => "behaviors",
            "cutscene" or "cutscenes" => "cutscenes",
            "fx" or "effect" or "effects" or "sfx" => "fx",
            "havok" => "havok",
            "model" or "models" => "models",
            "texture" or "textures" => "textures",
            "all" when allowAll => "all",
            _ => throw Error($"Unknown editor '{editor}'. Use one of: {string.Join(", ", EditorNames)}{(allowAll ? ", all" : "")}.")
        };
    }

    /// <summary>
    /// Whether the project has the editor (and its data) a tool group needs, without asking for its unsaved files.
    /// The same conditions as <see cref="UnsavedFiles"/>, except behaviors: an AC6 project has the Behavior Editor (so
    /// 'save all' saves it) but its .bhv files have no tools.
    /// </summary>
    internal static bool HasEditor(ProjectEntry project, string name)
    {
        var h = project.Handler;
        if (h == null)
            return false;

        try
        {
            return name switch
            {
                "params" => h.ParamEditor != null && h.ParamData?.PrimaryBank?.Params?.Count > 0,
                "text" => h.TextEditor != null && h.TextData?.PrimaryBank != null,
                "maps" => h.MapEditor != null && h.MapData?.PrimaryBank != null,
                "gparams" => h.GparamEditor != null && h.GparamData?.PrimaryBank != null,
                "timeacts" => h.TimeActEditor != null && h.TimeActData?.PrimaryBank != null,
                "emevd" => h.EmevdEditor != null && h.EmevdData?.PrimaryBank != null,
                "esd" => h.EsdEditor != null && h.EsdData?.PrimaryBank != null,
                "lua" => h.LuaEditor?.Bank != null,
                "materials" => h.MaterialEditor != null && h.MaterialData?.PrimaryBank != null,
                // The tools cover the Havok behaviors only, not AC6's .bhv
                "behaviors" => h.BehaviorEditor?.HavokBehaviors != null,
                "cutscenes" => h.CutsceneEditor != null && h.CutsceneData != null,
                "fx" => h.FxEditor != null && h.FxData?.Bank != null,
                "projectiles" => h.ProjectileEditor != null && h.ParamEditor != null,
                "havok" => h.HavokEditor != null,
                "bhv" => h.BehaviorEditor?.View != null && h.BehaviorData?.PrimaryBank != null,
                "sounds" => h.SoundEditor != null && h.SoundData != null,
                "animations" => h.AnimationEditor?.View?.Bank != null,
                "faces" => h.FaceGenEditor != null && h.ParamEditor != null,
                "textures" => h.TextureViewer != null && h.TextureData?.PrimaryBank != null,
                // Thumbnails need no editor, only the Vulkan renderer
                "models" => StudioCore.Renderer.ModelPreviewCache.IsSupported || h.ModelEditor != null && h.ModelData?.PrimaryBank != null,
                // Captures of the FX, Cutscene, Animation, FaceGen and Projectile Editors' viewports
                "views" => StudioCore.Renderer.ModelPreviewCache.IsSupported
                           && (h.FxEditor != null || h.CutsceneEditor != null || h.AnimationEditor != null
                               || h.FaceGenEditor != null || h.ProjectileEditor != null),
                _ => false
            };
        }
        catch (Exception)
        {
            return false;
        }
    }

    /// <summary>
    /// The editor's unsaved files, or null when the project doesn't have that editor (or it isn't ready)
    /// </summary>
    private static List<string> UnsavedFiles(ProjectEntry project, string name)
    {
        var h = project.Handler;
        if (h == null)
            return null;

        try
        {
            return name switch
            {
                "params" => h.ParamEditor != null && h.ParamData?.PrimaryBank?.Params?.Count > 0 ? h.ParamEditor.GetUnsavedFiles() : null,
                "text" => h.TextEditor != null && h.TextData?.PrimaryBank != null ? h.TextEditor.GetUnsavedFiles() : null,
                "maps" => h.MapEditor != null && h.MapData?.PrimaryBank != null ? h.MapEditor.GetUnsavedFiles() : null,
                "gparams" => h.GparamEditor != null && h.GparamData?.PrimaryBank != null ? h.GparamEditor.GetUnsavedFiles() : null,
                "timeacts" => h.TimeActEditor != null && h.TimeActData?.PrimaryBank != null ? h.TimeActEditor.GetUnsavedFiles() : null,
                "emevd" => h.EmevdEditor != null && h.EmevdData?.PrimaryBank != null ? h.EmevdEditor.GetUnsavedFiles() : null,
                "esd" => h.EsdEditor != null && h.EsdData?.PrimaryBank != null ? h.EsdEditor.GetUnsavedFiles() : null,
                "lua" => h.LuaEditor?.Bank != null ? h.LuaEditor.GetUnsavedFiles() : null,
                "materials" => h.MaterialEditor != null && h.MaterialData?.PrimaryBank != null ? h.MaterialEditor.GetUnsavedFiles() : null,
                // Only the Havok behaviors have tools; AC6's .bhv files are saved by 'all' through the editor all the same
                "behaviors" => h.BehaviorEditor?.GetUnsavedFiles(),
                "cutscenes" => h.CutsceneEditor != null && h.CutsceneData != null ? h.CutsceneEditor.GetUnsavedFiles() : null,
                "fx" => h.FxEditor != null && h.FxData?.Bank?.IsIndexed == true ? h.FxEditor.GetUnsavedFiles() : null,
                "havok" => h.HavokEditor?.GetUnsavedFiles(),
                "models" => h.ModelEditor != null && h.ModelData?.PrimaryBank != null ? h.ModelEditor.GetUnsavedFiles() : null,
                "textures" => h.TextureViewer != null && h.TextureData?.PrimaryBank != null ? h.TextureViewer.GetUnsavedFiles() : null,
                _ => null
            };
        }
        catch (Exception)
        {
            // An editor still setting up its data: treat as not available
            return null;
        }
    }
    #endregion
}
