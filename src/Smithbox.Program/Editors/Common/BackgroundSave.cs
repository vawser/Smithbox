#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Andre.IO.VFS;

namespace StudioCore.Editors.Common;

/// <summary>
/// One file of a save. Serialized on the main thread before this is made, so <paramref name="Write"/> works on bytes
/// only: writing a file can change the edited objects (FMG sorts its entries, MSB re-indexes its parts).
/// </summary>
/// <param name="Write">Compresses and writes the file. Runs on a worker thread: no editor objects, no UI.</param>
/// <param name="Completed">Runs on the main thread afterwards, with the error if the write failed. Clears the unsaved
/// state here, and only if the file wasn't edited since (<see cref="EditState.ClearIfUnchanged"/>).</param>
public sealed record SaveJob(Action Write, Action<Exception?> Completed)
{
    /// <summary>
    /// The files it writes, and the file system they are in: anything else that uses them waits until they are written
    /// </summary>
    public (VirtualFileSystem Fs, string[] Paths)? Files { get; init; }
}

/// <summary>
/// Compresses and writes an editor's files on a worker thread. Compression is most of a save: 1.5 to 2.5 seconds for a
/// large ER map, against 0.1 to 0.6 to serialize it (Editor Performance Review §9.2).
/// Main thread only, apart from the writes themselves.
/// </summary>
public sealed class BackgroundSave
{
    private Task<Exception?[]>? _task;
    private IReadOnlyList<SaveJob> _jobs = [];
    private Action? _finished;

    /// <summary>
    /// True until the files are written. After that the unsaved state is updated by the next <see cref="Poll"/>.
    /// </summary>
    public bool IsWriting => _task is { IsCompleted: false };

    /// <summary>Starts writing the files. A save still running is finished first, so the newer one is written last.</summary>
    /// <param name="finished">Runs on the main thread after every file's Completed</param>
    public void Start(IReadOnlyList<SaveJob> jobs, Action? finished = null)
    {
        Finish();

        if (jobs.Count == 0)
        {
            finished?.Invoke();
            return;
        }

        _jobs = jobs;
        _finished = finished;

        // Before this returns, so nothing can read a file in between
        var reserved = Reserve(jobs);

        _task = Task.Run(() =>
        {
            var errors = new Exception?[jobs.Count];

            for (var i = 0; i < jobs.Count; i++)
                errors[i] = TryWrite(jobs[i], reserved[i]);

            return errors;
        });
    }

    /// <summary>Called every frame: completes a save whose files have been written</summary>
    public void Poll()
    {
        if (_task is { IsCompleted: true })
            Complete();
    }

    /// <summary>
    /// Waits for a running save and completes it. For what can't go on during one: another save, unloading what is
    /// being saved, closing the project.
    /// </summary>
    public void Finish()
    {
        if (_task != null)
            Complete();
    }

    private void Complete()
    {
        var errors = _task!.GetAwaiter().GetResult();
        var jobs = _jobs;
        var finished = _finished;

        // Cleared first: a callback can start another save
        _task = null;
        _jobs = [];
        _finished = null;

        for (var i = 0; i < jobs.Count; i++)
        {
            try
            {
                jobs[i].Completed(errors[i]);
            }
            catch (Exception e)
            {
                // The other files were written too, and still have to be marked as saved
                Smithbox.LogError(this, $"Completing a save failed: {e.Message}", e);
            }
        }

        finished?.Invoke();
    }

    private static PendingWrite?[] Reserve(IReadOnlyList<SaveJob> jobs)
    {
        var reserved = new PendingWrite?[jobs.Count];
        var taken = new HashSet<(VirtualFileSystem, string)>();

        // A file that two of the jobs write belongs to the last: waiting for the first one here, before either has
        // started, would never end
        for (var i = jobs.Count - 1; i >= 0; i--)
        {
            if (jobs[i].Files is { } files)
            {
                reserved[i] = files.Fs.ReserveWrites(files.Paths
                    .Where(p => taken.Add((files.Fs, p.Replace('\\', '/').TrimStart('/').ToLowerInvariant())))
                    .ToList());
            }
        }

        return reserved;
    }

    private static Exception? TryWrite(SaveJob job, PendingWrite? reserved)
    {
        try
        {
            if (reserved != null)
                reserved.Run(job.Write);
            else
                job.Write();

            return null;
        }
        catch (Exception e)
        {
            return e;
        }
        finally
        {
            reserved?.Dispose();
        }
    }
}
