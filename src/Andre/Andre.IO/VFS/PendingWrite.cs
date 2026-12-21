using System.Collections.Concurrent;

namespace Andre.IO.VFS;

/// <summary>
/// Files that a background save is about to write. Until it has, anything else that asks for them through a file
/// system waits, so nothing reads the old file, changes it, and then writes over the save.
/// Dispose it once the files are written, or the write has failed.
/// </summary>
public sealed class PendingWrite : IDisposable
{
    // By full path
    private static readonly ConcurrentDictionary<string, PendingWrite> Pending = new(StringComparer.OrdinalIgnoreCase);

    // A write on this thread doesn't wait: for itself, or for a later file of the same save. No other save has its
    // files, as only one write at a time can be pending for each.
    [ThreadStatic] private static bool isWriting;

    private readonly ManualResetEventSlim done = new();
    private readonly string[] paths;

    internal PendingWrite(IEnumerable<string> fullPaths)
    {
        paths = fullPaths.Select(Path.GetFullPath).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();

        foreach (var path in paths)
        {
            // One write at a time per file
            while (!Pending.TryAdd(path, this))
                WaitFor(path);
        }
    }

    /// <summary>Runs the write of these files on this thread</summary>
    public void Run(Action write)
    {
        isWriting = true;

        try
        {
            write();
        }
        finally
        {
            isWriting = false;
        }
    }

    public void Dispose()
    {
        foreach (var path in paths)
            Pending.TryRemove(new KeyValuePair<string, PendingWrite>(path, this));

        // Not disposed: another thread may be about to wait on it
        done.Set();
    }

    internal static void WaitFor(string fullPath)
    {
        // Nearly always: no save is running
        if (Pending.IsEmpty || isWriting)
            return;

        if (Pending.TryGetValue(Path.GetFullPath(fullPath), out var write))
            write.done.Wait();
    }
}
