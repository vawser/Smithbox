using ModelContextProtocol.Server;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Editors.FaceGenEditor;
using System;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using static StudioCore.Utilities.MCP.McpTools;

namespace StudioCore.Utilities.MCP.Tools;

/// <summary>
/// Read tools for the FaceGen Editor, P7 of Claude/Documentation/MCP Analysis.md §11. Faces are FaceParam /
/// FaceGenParam rows: they are edited with the param tools (set_fields) and saved and undone as 'params'. These tools
/// add what the editor knows about a face: the characters wearing it, the models its part fields pick, and the
/// editor's check.
/// </summary>
[McpServerToolType]
public static class McpFaceGenTools
{
    private const int MaxListed = 300;

    [McpServerTool(Name = "get_face", Title = "Read a face's uses and parts", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("For a face (a FaceParam/FaceGenParam row): the character rows that wear it (NpcParam, " +
                 "CharaInitParam… by npcPlayerFaceGenId) and the model each part field (head, hair, beard, eyebrows…) " +
                 "picks, with whether it falls back to a default. Read its slider values with get_row.")]
    public static Task<string> GetFace(
        [Description("Face row ID.")] int id,
        [Description("Optional: the face param. Default the one characters point at.")] string param = null,
        [Description("Optional: 'female' or 'male' body for the parts. Default as the first character wearing it.")] string body = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var project = RequireProject();
            var (name, p) = RequireFaceParam(project, param);
            var row = p[id] ?? throw Error($"{name} has no row {id}.");

            var referenced = FaceGenParams.GetReferencedFaceParam(project);
            var users = name == referenced ? FaceGenParams.GetUsers(project).Get(id) : null;

            var female = body?.Trim().ToLowerInvariant() switch
            {
                "female" => true,
                "male" => false,
                null or "" => users?.Count > 0 && Convert.ToInt32(FaceGenParams.CellValue(users[0].Row, "npcPlayerSex") ?? 1, CultureInfo.InvariantCulture) == 0,
                _ => throw Error("body must be 'female' or 'male'.")
            };

            return ToJson(new
            {
                param = name,
                id,
                name = string.IsNullOrEmpty(row.Name) ? null : row.Name,
                body = female ? "female" : "male",
                users = users?.Take(MaxListed).Select(u => new { param = u.ParamName, row = u.Row.ID, name = string.IsNullOrEmpty(u.Row.Name) ? null : u.Row.Name }),
                usersNote = users == null ? $"Characters point at {referenced ?? "no face param"}, not {name}." : null,
                parts = FaceComposition.Resolve(project, row, female).Select(x => new
                {
                    field = x.Field,
                    value = x.Value,
                    model = x.Model,
                    fallback = x.IsFallback ? true : (bool?)null,
                    body = x.Body
                })
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "check_faces", Title = "Check the faces", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Runs the FaceGen Editor's check: character rows pointing at faces that don't exist, part fields " +
                 "naming no model, and sliders set where the game hides them. Also counts the faces no character wears.")]
    public static Task<string> CheckFaces(
        [Description("At most this many issues. Default 200.")] int limit = 200,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var project = RequireProject();
            RequireFaceParam(project, null);
            var result = FaceCheck.Run(project);

            return ToJson(new
            {
                faces = result.Faces,
                unusedFaces = result.UnusedFaces,
                issueCount = result.Issues.Count,
                byKind = result.Issues.GroupBy(i => i.Kind).ToDictionary(g => g.Key.ToString(), g => g.Count()),
                issues = result.Issues.Take(Math.Clamp(limit, 1, 2000)).Select(i => new
                {
                    kind = i.Kind.ToString(),
                    param = i.ParamName,
                    row = i.Row.ID,
                    name = string.IsNullOrEmpty(i.Row.Name) ? null : i.Row.Name,
                    face = i.FaceId >= 0 ? i.FaceId : (int?)null,
                    detail = i.Detail
                })
            });
        }, cancellationToken);
    }

    private static (string Name, Andre.Formats.Param Param) RequireFaceParam(ProjectEntry project, string param)
    {
        if (project.Handler?.FaceGenEditor == null)
            throw Error("The FaceGen Editor is not enabled for this project.");

        var names = FaceGenParams.GetFaceParams(project);
        if (names.Count == 0)
            throw Error("The project has no face param (FaceParam or FaceGenParam), or its params aren't loaded.");

        var name = string.IsNullOrWhiteSpace(param)
            ? FaceGenParams.GetReferencedFaceParam(project)
            : names.FirstOrDefault(n => n.Equals(param.Trim(), StringComparison.OrdinalIgnoreCase))
              ?? throw Error($"'{param}' is not a face param. Use one of: {string.Join(", ", names)}.");

        return (name, FaceGenParams.GetParam(project, name) ?? throw Error($"{name} isn't loaded."));
    }
}
