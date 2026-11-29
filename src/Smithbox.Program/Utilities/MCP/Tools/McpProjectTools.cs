using ModelContextProtocol.Server;
using StudioCore.Application;
using System.ComponentModel;
using System.Collections.Generic;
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
    [McpServerTool(Name = "get_status", Title = "Get Smithbox status", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Smithbox version, the open project and game, which editors are loaded, the files with unsaved changes, " +
                 "and whether edits and saving are allowed. Call this first.")]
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
            var handler = project.Handler;

            var paramsLoaded = !loading && handler?.ParamEditor != null && handler.ParamData?.PrimaryBank?.Params?.Count > 0;
            var textLoaded = !loading && handler?.TextEditor != null && handler.TextData?.PrimaryBank != null;
            var mapsLoaded = !loading && handler?.MapEditor != null && handler.MapData?.PrimaryBank != null;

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
                editors = new
                {
                    @params = paramsLoaded,
                    text = textLoaded,
                    maps = mapsLoaded
                },
                unsaved = new
                {
                    @params = paramsLoaded ? handler.ParamEditor.GetUnsavedFiles() : new List<string>(),
                    text = textLoaded ? handler.TextEditor.GetUnsavedFiles() : new List<string>(),
                    maps = mapsLoaded ? handler.MapEditor.GetUnsavedFiles() : new List<string>()
                },
                allowEdits = CFG.Current.Program.Mcp_Allow_Edits,
                allowSaving = CFG.Current.Program.Mcp_Allow_Saving
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "undo", Title = "Undo the last edit", Destructive = true, OpenWorld = false)]
    [Description("Undoes the last action in the Param Editor, the Text Editor or the Map Editor (whoever made it: the " +
                 "assistant or the user). Returns the name of the action that was undone.")]
    public static Task<string> Undo(
        [Description("Which editor: 'params', 'text' or 'map'.")] string editor,
        CancellationToken cancellationToken)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var project = RequireProject();
            var which = editor?.Trim().ToLowerInvariant();

            // The Map Editor keeps its own (viewport) action history
            if (which is "map" or "maps")
            {
                var mapActions = McpMapTools.RequireMapEditor(project).View.ViewportActionManager;

                if (!mapActions.CanUndo())
                    throw Error("There is nothing to undo in the Map Editor.");

                var mapName = Editors.MapEditor.MapHistory.Describe(mapActions.PeekUndoAction());
                mapActions.UndoAction();

                return ToJson(new { undone = mapName ?? "(unnamed action)" });
            }

            Editors.Common.ActionManager actions = which switch
            {
                "params" or "param" => RequireParamEditor(project).ActionManager,
                "text" => RequireTextEditor(project).ViewHandler.ActiveView.ActionManager,
                _ => throw Error("editor must be 'params', 'text' or 'map'.")
            };

            if (!actions.CanUndo())
                throw Error("There is nothing to undo.");

            var name = actions.PeekUndoAction()?.DisplayName;
            actions.UndoAction();

            return ToJson(new { undone = name ?? "(unnamed action)" });
        }, cancellationToken);
    }

    [McpServerTool(Name = "save", Title = "Save the project", Destructive = true, OpenWorld = false)]
    [Description("Writes the unsaved param, text and/or map changes to the project folder, as Save does in Smithbox. " +
                 "Map saves run Smithbox's Save Check first, which can stop the save. Only use when the user wants the " +
                 "changes saved.")]
    public static async Task<string> Save(
        [Description("What to save: 'params', 'text', 'maps' or 'all' (every editor the project uses).")] string target,
        CancellationToken cancellationToken)
    {
        var which = target?.Trim().ToLowerInvariant();

        if (which is not ("params" or "param" or "text" or "maps" or "map" or "all"))
            throw Error("target must be 'params', 'text', 'maps' or 'all'.");

        // 'all' covers the editors this project has; naming one it doesn't have is an error (from its Require)
        var handler = await McpMainThread.Run(() => RequireProject().Handler, cancellationToken);
        var all = which == "all";

        var saveParams = which is "params" or "param" || (all && handler?.ParamEditor != null);
        var saveText = which is "text" || (all && handler?.TextEditor != null);
        var saveMaps = which is "maps" or "map" || (all && handler?.MapEditor != null);

        string paramResult = null;
        string textResult = null;
        string mapResult = null;

        if (saveParams)
        {
            paramResult = await McpMainThread.RunAsync(async () =>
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

        if (saveText)
        {
            textResult = await McpMainThread.Run(() =>
            {
                RequireSavingAllowed();
                var project = RequireProject();
                var editor = RequireTextEditor(project);

                var unsaved = editor.GetUnsavedFiles();
                if (unsaved.Count == 0)
                    return "No unsaved text changes.";

                editor.SaveAll();

                var failed = editor.GetUnsavedFiles();
                return failed.Count == 0
                    ? $"Saved {unsaved.Count} text file(s)."
                    : $"{failed.Count} text file(s) failed to save: {string.Join(", ", failed)}. Check the Smithbox log.";
            }, cancellationToken);
        }

        if (saveMaps)
        {
            mapResult = await McpMainThread.Run(() =>
            {
                RequireSavingAllowed();
                var (editor, _) = McpMapTools.RequireMapEditor(RequireProject());

                var unsaved = editor.GetUnsavedFiles();
                if (unsaved.Count == 0)
                    return "No unsaved map changes.";

                // The same save as the menu: the Save Check runs and may stop it (and open its window)
                editor.Save();

                var left = editor.GetUnsavedFiles();
                return left.Count == 0
                    ? $"Saved {unsaved.Count} map file(s)."
                    : $"Not saved: {string.Join(", ", left)}. Smithbox's Save Check may have found problems (shown in its " +
                      "Save Check window), or the save failed (see the Smithbox log).";
            }, cancellationToken);
        }

        return ToJson(new { @params = paramResult, text = textResult, maps = mapResult });
    }
}
