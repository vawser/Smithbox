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
                    text = textLoaded
                },
                unsaved = new
                {
                    @params = paramsLoaded ? handler.ParamEditor.GetUnsavedFiles() : new List<string>(),
                    text = textLoaded ? handler.TextEditor.GetUnsavedFiles() : new List<string>()
                },
                allowEdits = CFG.Current.Program.Mcp_Allow_Edits,
                allowSaving = CFG.Current.Program.Mcp_Allow_Saving
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "undo", Title = "Undo the last edit", Destructive = true, OpenWorld = false)]
    [Description("Undoes the last action in the Param Editor or the Text Editor (whoever made it: the assistant or the user). " +
                 "Returns the name of the action that was undone.")]
    public static Task<string> Undo(
        [Description("Which editor: 'params' or 'text'.")] string editor,
        CancellationToken cancellationToken)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var project = RequireProject();

            Editors.Common.ActionManager actions = editor?.Trim().ToLowerInvariant() switch
            {
                "params" or "param" => RequireParamEditor(project).ActionManager,
                "text" => RequireTextEditor(project).ViewHandler.ActiveView.ActionManager,
                _ => throw Error("editor must be 'params' or 'text'.")
            };

            if (!actions.CanUndo())
                throw Error("There is nothing to undo.");

            var name = actions.PeekUndoAction()?.DisplayName;
            actions.UndoAction();

            return ToJson(new { undone = name ?? "(unnamed action)" });
        }, cancellationToken);
    }

    [McpServerTool(Name = "save", Title = "Save the project", Destructive = true, OpenWorld = false)]
    [Description("Writes the unsaved param and/or text changes to the project folder, as Save does in Smithbox. " +
                 "Only use when the user wants the changes saved.")]
    public static async Task<string> Save(
        [Description("What to save: 'params', 'text' or 'all'.")] string target,
        CancellationToken cancellationToken)
    {
        var which = target?.Trim().ToLowerInvariant();

        if (which is not ("params" or "param" or "text" or "all"))
            throw Error("target must be 'params', 'text' or 'all'.");

        var saveParams = which is "params" or "param" or "all";
        var saveText = which is "text" or "all";

        string paramResult = null;
        string textResult = null;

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

        return ToJson(new { @params = paramResult, text = textResult });
    }
}
