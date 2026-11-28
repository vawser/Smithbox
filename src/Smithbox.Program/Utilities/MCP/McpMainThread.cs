using ModelContextProtocol;
using System;
using System.Collections.Concurrent;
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

    /// <summary>
    /// Runs the queued calls. Called once per frame by Smithbox.Update.
    /// </summary>
    public static void Drain()
    {
        // Only what was queued before this frame, so a call that queues another can't stall the frame
        var count = Queue.Count;

        for (var i = 0; i < count && Queue.TryDequeue(out var action); i++)
        {
            action();
        }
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
