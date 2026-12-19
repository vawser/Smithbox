using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;
using System;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using static StudioCore.Utilities.MCP.McpTools;

namespace StudioCore.Utilities.MCP.Tools;

/// <summary>
/// MCP tools for Smithbox's log
/// </summary>
[McpServerToolType]
public static class McpLogTools
{
    [McpServerTool(Name = "get_recent_logs", Title = "Read Smithbox's log", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Recent messages from Smithbox's log (newest last): what it told the user, such as warnings from an " +
                 "edit, a load or a save. The last 500 messages are kept. Pass the " +
                 "returned 'next' as 'since' to get only newer messages.")]
    public static Task<string> GetRecentLogs(
        [Description("Lowest level to include: debug, information (default), warning or error.")] string minLevel = "information",
        [Description("Only messages after this sequence number (the 'next' of an earlier call). 0 for all.")] long since = 0,
        [Description("Only messages whose category (the part of Smithbox that logged it, e.g. MapEditorScreen) contains this text.")] string category = null,
        [Description("Most messages to return (the newest ones), 1–200. Default 50.")] int limit = 50,
        CancellationToken cancellationToken = default)
    {
        var level = ParseLevel(minLevel);
        limit = Math.Clamp(limit, 1, 200);

        return McpMainThread.Run(() =>
        {
            var entries = McpLog.Read(level, since, category, limit);

            return ToJson(new
            {
                next = McpLog.NextSeq - 1,
                messages = entries.Select(e => new
                {
                    seq = e.Seq,
                    time = e.Time.ToString("HH:mm:ss"),
                    level = e.Level.ToString().ToLowerInvariant(),
                    category = e.Category,
                    message = e.Message,
                    exception = e.Exception
                })
            });
        }, cancellationToken);
    }

    private static LogLevel ParseLevel(string text)
    {
        switch (text?.Trim().ToLowerInvariant())
        {
            case null:
            case "":
            case "info":
            case "information":
                return LogLevel.Information;
            case "trace":
            case "debug":
                return LogLevel.Debug;
            case "warn":
            case "warning":
                return LogLevel.Warning;
            case "error":
            case "critical":
                return LogLevel.Error;
            default:
                throw Error($"Unknown level '{text}'. Use debug, information, warning or error.");
        }
    }
}
