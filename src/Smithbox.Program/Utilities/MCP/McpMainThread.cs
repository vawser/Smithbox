using ModelContextProtocol;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace StudioCore.Utilities.MCP;

/// <summary>
/// Runs MCP tool bodies (and Soapstone's edits) on the UI thread. Both servers answer on Kestrel's thread pool, but the banks, views and
/// ActionManagers are only safe to touch from the UI thread (ImGui reads them every frame), so each tool queues its
/// work here and <see cref="Drain"/> runs it at the start of the next frame.
/// </summary>
public static class McpMainThread
{
    /// <summary>
    /// How long a call waits for a frame before giving up. The window still updates (more slowly) when it isn't
    /// focused, so this is only reached when the app is stalled, e.g. by a modal dialog or a long load.
    /// </summary>
    public static readonly TimeSpan Timeout = TimeSpan.FromSeconds(30);

    private static readonly ConcurrentQueue<Action> Queue = new();

    // Calls waiting over several frames (RunUntil): each is polled once per frame until it finishes
    private static readonly List<Func<bool>> Pollers = new();

    /// <summary>
    /// Runs the queued calls and polls the multi-frame ones. Called once per frame by Smithbox.Update.
    /// </summary>
    public static void Drain()
    {
        // Only what was queued before this frame, so a call that queues another can't stall the frame
        var count = Queue.Count;

        for (var i = 0; i < count && Queue.TryDequeue(out var action); i++)
        {
            action();
        }

        // A poller returns true when it's done (finished, failed, timed out or cancelled)
        for (var i = Pollers.Count - 1; i >= 0; i--)
        {
            if (Pollers[i]())
                Pollers.RemoveAt(i);
        }

        // The server's per-frame upkeep: the log buffer and the tool groups
        McpLog.Pump();
        McpToolGroups.Update();
    }

    /// <summary>
    /// Runs a call that needs several frames (a load, a render, a background save): <paramref name="start"/> runs on
    /// the UI thread and returns a poll function, which then runs once per frame, also on the UI thread, until it
    /// returns <see cref="McpPoll{T}.Done"/>. Waiting statuses are reported as MCP progress when the client asked for
    /// it. After <paramref name="timeout"/> (counted from the start) the call fails with <paramref name="timeoutMessage"/>;
    /// what the start began (e.g. a map load) carries on in Smithbox.
    /// </summary>
    public static async Task<T> RunUntil<T>(Func<Func<McpPoll<T>>> start, TimeSpan timeout, string timeoutMessage,
        IProgress<ProgressNotificationValue> progress = null, CancellationToken cancellationToken = default)
    {
        var poll = await Run(start, cancellationToken).ConfigureAwait(false);

        var tcs = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
        var deadline = DateTime.UtcNow + timeout;
        var steps = 0;
        string lastStatus = null;

        Queue.Enqueue(() => Pollers.Add(() =>
        {
            if (cancellationToken.IsCancellationRequested)
            {
                tcs.TrySetCanceled(cancellationToken);
                return true;
            }

            try
            {
                var result = poll();

                if (result.IsDone)
                {
                    tcs.TrySetResult(result.Value);
                    return true;
                }

                if (progress != null && result.Status != null && result.Status != lastStatus)
                {
                    lastStatus = result.Status;
                    progress.Report(new ProgressNotificationValue
                    {
                        Progress = result.Progress ?? ++steps,
                        Total = result.Progress != null ? 1 : null,
                        Message = result.Status
                    });
                }
            }
            catch (Exception e)
            {
                tcs.TrySetException(e);
                return true;
            }

            if (DateTime.UtcNow > deadline)
            {
                tcs.TrySetException(new McpException(timeoutMessage));
                return true;
            }

            return false;
        }));

        return await tcs.Task.ConfigureAwait(false);
    }

    /// <summary>
    /// Runs func on the UI thread and returns its result. If no frame picks it up within <see cref="Timeout"/>, the
    /// call is abandoned and never runs (so a write can't land after the caller was told it failed).
    /// </summary>
    public static async Task<T> Run<T>(Func<T> func, CancellationToken cancellationToken = default)
    {
        // 0 = queued, 1 = running or done, 2 = abandoned
        var state = 0;
        var tcs = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);

        Queue.Enqueue(() =>
        {
            if (Interlocked.CompareExchange(ref state, 1, 0) != 0)
            {
                return;
            }

            try
            {
                tcs.TrySetResult(func());
            }
            catch (Exception e)
            {
                tcs.TrySetException(e);
            }
        });

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(Timeout);

        using (timeout.Token.Register(() =>
        {
            // Only a call that hasn't started is abandoned; one that's running is waited for
            if (Interlocked.CompareExchange(ref state, 2, 0) == 0)
            {
                tcs.TrySetException(new McpException(
                    "Smithbox did not respond in time. It may be busy (loading, saving or showing a dialog). Try again."));
            }
        }))
        {
            return await tcs.Task.ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Runs an async func that must start on the UI thread (e.g. a save, whose first part reads the UI state) and
    /// awaits it to the end. Only its synchronous start is bounded by the timeout.
    /// </summary>
    public static async Task<T> RunAsync<T>(Func<Task<T>> func, CancellationToken cancellationToken = default)
    {
        var task = await Run(func, cancellationToken).ConfigureAwait(false);
        return await task.ConfigureAwait(false);
    }
}

/// <summary>
/// What a <see cref="McpMainThread.RunUntil{T}"/> poll returns each frame: done with a value, or still waiting
/// (with an optional status and 0–1 progress for the client).
/// </summary>
public readonly struct McpPoll<T>
{
    public bool IsDone { get; }
    public T Value { get; }
    public string Status { get; }
    public float? Progress { get; }

    private McpPoll(bool isDone, T value, string status, float? progress)
    {
        IsDone = isDone;
        Value = value;
        Status = status;
        Progress = progress;
    }

    public static McpPoll<T> Done(T value) => new(true, value, null, null);

    public static McpPoll<T> Wait(string status = null, float? progress = null) => new(false, default, status, progress);
}
