using Microsoft.Extensions.Logging;
using StudioCore.Logger;
using System.Collections.Generic;
using System.Linq;

namespace StudioCore.Utilities.MCP;

/// <summary>
/// The last <see cref="Capacity"/> log messages, for the get_recent_logs tool: what Smithbox told the user, so an
/// assistant can see the warning its edit or save produced. Fed by a <see cref="TaskLogs"/> subscription that
/// <see cref="Pump"/> empties once per frame (from McpMainThread.Drain), so the buffer is only touched on the UI thread.
/// </summary>
public static class McpLog
{
    public const int Capacity = 500;

    public sealed record Entry(long Seq, System.DateTime Time, LogLevel Level, string Category, string Message,
        string Exception);

    private static readonly LinkedList<Entry> Entries = new();
    private static LogSubscription _subscription;
    private static long _seq;

    /// <summary>
    /// The sequence number the next message will get. A client passes the last one it saw as 'since'.
    /// </summary>
    public static long NextSeq => _seq + 1;

    /// <summary>
    /// Moves new messages into the buffer. Subscribes on first use, so messages are kept from the first frame.
    /// </summary>
    public static void Pump()
    {
        _subscription ??= TaskLogs.Subscribe(_ => true);

        while (_subscription.TryDequeue(out var evt))
        {
            Entries.AddLast(new Entry(++_seq, evt.Time, evt.Level, evt.Category, evt.Message,
                evt.Exception == null ? null : $"{evt.Exception.GetType().Name}: {evt.Exception.Message}"));

            if (Entries.Count > Capacity)
                Entries.RemoveFirst();
        }
    }

    /// <summary>
    /// The messages at or above minLevel, after 'since', optionally only those whose category contains a text,
    /// newest last, at most 'limit' (the newest ones).
    /// </summary>
    public static List<Entry> Read(LogLevel minLevel, long since, string category, int limit)
    {
        IEnumerable<Entry> query = Entries.Where(e => e.Seq > since && e.Level >= minLevel);

        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(e => e.Category?.Contains(category, System.StringComparison.OrdinalIgnoreCase) == true);

        var list = query.ToList();
        return list.Count > limit ? list.GetRange(list.Count - limit, limit) : list;
    }
}
