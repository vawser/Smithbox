using Andre.Formats;
using ModelContextProtocol;
using ModelContextProtocol.Server;
using StudioCore.Application;
using StudioCore.Editors.MapEditor;
using StudioCore.Editors.ParamEditor;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using static StudioCore.Utilities.MCP.McpTools;

namespace StudioCore.Utilities.MCP.Tools;

/// <summary>
/// find_row_references: which rows point at a param row, and what it points at, by the param meta's references.
/// MCP Analysis.md §11.2, P2.
/// </summary>
[McpServerToolType]
public static class McpParamReferenceTools
{
    [McpServerTool(Name = "find_row_references", Title = "Find a row's references", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("The references of a param row, as Smithbox's param meta defines them: 'incoming' lists the rows of " +
                 "every param whose reference fields point at this row (e.g. which weapons use a given " +
                 "SpEffectParam row); 'outgoing' lists the rows this row's fields point at. A reference only counts " +
                 "when its condition field (if any) has the condition value.")]
    public static Task<string> FindRowReferences(
        [Description("Param name.")] string param,
        [Description("Row ID.")] int id,
        [Description("'incoming', 'outgoing' or 'both'. Default 'both'.")] string direction = "both",
        [Description("Most incoming references to list, at most 1000. Default 200.")] int limit = 200,
        CancellationToken cancellationToken = default)
    {
        limit = Math.Clamp(limit, 1, 1000);
        var dir = (direction ?? "both").Trim().ToLowerInvariant();

        if (dir is not ("incoming" or "outgoing" or "both"))
            throw Error($"Unknown direction '{direction}'. Use incoming, outgoing or both.");

        return McpMainThread.Run(() =>
        {
            var editor = RequireParamEditor(RequireProject());
            var bank = Bank(editor);
            var target = RequireParam(bank, param);
            var targetName = McpParamTools.RequireParamName(bank, target);
            var row = target.Rows.FirstOrDefault(r => r.ID == id);

            if (row == null && dir != "incoming")
                throw Error($"{targetName} has no row {id}.");

            List<object> outgoing = null;
            List<object> incoming = null;
            var incomingTotal = 0;

            if (dir is "outgoing" or "both")
            {
                outgoing = new List<object>();
                var meta = GetParamMeta(editor, target);

                foreach (var col in target.Columns)
                {
                    var refs = GetFieldMeta(editor, meta, col.Def)?.RefTypes;
                    if (refs == null || refs.Count == 0 || !TryInt(row[col].Value, out var value))
                        continue;

                    foreach (var rf in refs)
                    {
                        if (!ConditionHolds(row, rf) || !bank.Params.TryGetValue(rf.ParamName, out var refParam))
                            continue;

                        var resolved = Resolve(editor, refParam, value, rf.Offset);
                        if (resolved == null)
                            continue;

                        outgoing.Add(new
                        {
                            field = col.Def.InternalName,
                            value,
                            param = rf.ParamName,
                            id = resolved.ID,
                            name = NullIfEmpty(resolved.Name)
                        });
                    }
                }
            }

            if (dir is "incoming" or "both")
            {
                incoming = new List<object>();

                foreach (var (sourceName, source) in bank.Params)
                {
                    var meta = GetParamMeta(editor, source);
                    if (meta == null)
                        continue;

                    var refColumns = new List<(Param.Column Column, List<ParamRef> Refs)>();

                    foreach (var col in source.Columns)
                    {
                        var refs = GetFieldMeta(editor, meta, col.Def)?.RefTypes?.Where(r => r.ParamName == targetName).ToList();
                        if (refs is { Count: > 0 })
                            refColumns.Add((col, refs));
                    }

                    if (refColumns.Count == 0)
                        continue;

                    foreach (var sourceRow in source.Rows)
                    {
                        foreach (var (col, refs) in refColumns)
                        {
                            if (!TryInt(sourceRow[col].Value, out var value))
                                continue;

                            // Cheap reject: the resolved ID is never far from the value
                            var hit = refs.FirstOrDefault(rf => ConditionHolds(sourceRow, rf)
                                && Resolve(editor, target, value, rf.Offset)?.ID == id);

                            if (hit == null)
                                continue;

                            incomingTotal++;

                            if (incoming.Count < limit)
                            {
                                incoming.Add(new
                                {
                                    param = sourceName,
                                    id = sourceRow.ID,
                                    name = NullIfEmpty(sourceRow.Name),
                                    field = col.Def.InternalName
                                });
                            }
                        }
                    }
                }
            }

            return ToJson(new
            {
                param = targetName,
                id,
                name = NullIfEmpty(row?.Name),
                exists = row != null,
                outgoing,
                incoming,
                incomingTotal = incoming != null ? incomingTotal : (int?)null,
                truncated = incomingTotal > limit ? true : (bool?)null
            });
        }, cancellationToken);
    }

    /// <summary>
    /// The row a reference value points at, as the param editor resolves it (ParamReferenceResolver): the value
    /// plus the reference's offset, then the target param's fixed offset and offset size when no row has that ID.
    /// </summary>
    private static Param.Row Resolve(ParamEditorScreen editor, Param target, int value, int offset)
    {
        var meta = GetParamMeta(editor, target);
        var id = value + offset;

        if (meta != null && meta.Row0Dummy && id == 0)
            return null;

        var row = target[id];

        if (row == null && id > 0 && meta != null)
        {
            if (meta.FixedOffset != 0)
                id = value + meta.FixedOffset;

            if (meta.OffsetSize > 0)
                id -= id % meta.OffsetSize;

            row = target[id];
        }

        return row;
    }

    private static bool ConditionHolds(Param.Row row, ParamRef rf)
    {
        if (string.IsNullOrEmpty(rf.ConditionField))
            return true;

        var cell = row[rf.ConditionField];

        // As the editor: a condition that can't be read doesn't hide the reference
        return cell == null || !TryInt(cell.Value.Value, out var v) || v == rf.ConditionValue;
    }

    private static bool TryInt(object value, out int result)
    {
        switch (value)
        {
            case int i: result = i; return true;
            case uint u when u <= int.MaxValue: result = (int)u; return true;
            case short s: result = s; return true;
            case ushort us: result = us; return true;
            case sbyte sb: result = sb; return true;
            case byte b: result = b; return true;
            default: result = 0; return false;
        }
    }

    private static string NullIfEmpty(string s) => string.IsNullOrWhiteSpace(s) ? null : s;
}

/// <summary>
/// query_maps: the Map Editor's MSB query (Tools > Map Query) over every map of the project, loaded or not.
/// MCP Analysis.md §11.2, P2.
/// </summary>
[McpServerToolType]
public static class McpMapQueryTools
{
    private static readonly TimeSpan QueryTimeout = TimeSpan.FromMinutes(3);

    [McpServerTool(Name = "query_maps", Title = "Search every map", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Searches the objects of every map in the project (maps need not be loaded), as the Map Editor's " +
                 "Map Query tool does. Every filter is optional; text filters match part of the text, '|' means OR " +
                 "and '+' means AND (e.g. name 'c1000|c1010'). With 'field', the match is on that field's value: give " +
                 "'value' and a 'comparison'. Returns the map, object and, for field searches, the field and value " +
                 "that matched. Slow on a whole game: narrow it with 'map' when you can.")]
    public static async Task<string> QueryMaps(
        [Description("Optional: map ID filter (e.g. m10_00 or m60_4).")] string map = null,
        [Description("'all', 'parts', 'regions' or 'events'. Default 'all'.")] string category = "all",
        [Description("Optional: MSB type filter (Enemy, Asset, Treasure, ...).")] string type = null,
        [Description("Optional: object name filter.")] string name = null,
        [Description("Optional: field name filter (e.g. EntityID, ModelName, NPCParamID).")] string field = null,
        [Description("The value to compare the field with. Without 'field', matches any field's value.")] string value = null,
        [Description("contains, equals, notEquals, less, lessOrEqual, greater, greaterOrEqual or between. Default contains.")] string comparison = "contains",
        [Description("between only: the upper bound.")] string value2 = null,
        [Description("Text filters match whole text, not part of it. Default false.")] bool exact = false,
        [Description("Skip dummy parts (DummyEnemy, DummyAsset). Default false.")] bool ignoreDummies = false,
        [Description("Most results, at most 2000. Default 200.")] int limit = 200,
        IProgress<ProgressNotificationValue> progress = null,
        CancellationToken cancellationToken = default)
    {
        limit = Math.Clamp(limit, 1, 2000);

        var cat = (category ?? "all").Trim().ToLowerInvariant() switch
        {
            "all" or "" => MsbQueryCategory.All,
            "parts" => MsbQueryCategory.Parts,
            "regions" => MsbQueryCategory.Regions,
            "events" => MsbQueryCategory.Events,
            _ => throw Error($"Unknown category '{category}'. Use all, parts, regions or events.")
        };

        if (!Enum.TryParse<MsbQueryComparison>(comparison ?? "contains", true, out var cmp))
            throw Error($"Unknown comparison '{comparison}'. Use contains, equals, notEquals, less, lessOrEqual, greater, greaterOrEqual or between.");

        var query = new MsbQuery(map ?? "", cat, type ?? "", name ?? "", field ?? "", value ?? "", exact, cmp, value2 ?? "", ignoreDummies);

        MsbQueryRun run = null;
        var results = new List<object>();

        try
        {
            return await McpMainThread.RunUntil<string>(() =>
            {
                var project = RequireProject();
                var (_, view) = McpMapTools.RequireMapEditor(project);
                var runner = new MsbQueryRunner(view, project);

                if (!runner.CanUse())
                    throw Error("Map queries aren't supported for this game.");

                var sources = runner.GetGlobalSources();
                run = runner.Start(query, sources, limit);

                return () =>
                {
                    while (run.Found.TryDequeue(out var match))
                    {
                        if (results.Count >= limit)
                            continue;

                        results.Add(new
                        {
                            map = match.MapID,
                            mapName = NullIfEmpty(match.Entry.Alias),
                            name = match.Entry.Name,
                            category = match.Entry.Category.ToString(),
                            type = match.Entry.TypeName,
                            field = match.Field?.Path,
                            value = match.Field?.Shown
                        });
                    }

                    if (!run.Done)
                        return McpPoll<string>.Wait($"Searched {run.Progress} of {run.Total} maps",
                            (float)run.Progress / Math.Max(1, run.Total));

                    return McpPoll<string>.Done(ToJson(new
                    {
                        mapsSearched = run.Total,
                        count = results.Count,
                        truncated = run.Truncated || results.Count >= limit ? true : (bool?)null,
                        results
                    }));
                };
            }, QueryTimeout, "The map query took too long. Narrow it with 'map', 'type' or 'name'.", progress, cancellationToken);
        }
        finally
        {
            // A timeout or a cancelled call stops the search; a finished one has nothing left to stop
            run?.Cancel();
        }
    }

    private static string NullIfEmpty(string s) => string.IsNullOrWhiteSpace(s) ? null : s;
}
