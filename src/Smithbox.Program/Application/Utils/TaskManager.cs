#nullable enable
using Microsoft.Extensions.Logging;
using StudioCore.Logger;
using StudioCore.Utilities;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudioCore.Application;

public static class TaskManager
{
    /// <summary>
    ///     Behavior of a LiveTask when the same task ID is already running.
    /// </summary>
    public enum RequeueType
    {
        // Don't requeue.
        None,

        // Wait for already-active task to finish, then run this task.
        WaitThenRequeue,

        // Already-active task is told to run again after it finishes.
        Repeat
    }

    private static volatile ConcurrentDictionary<string, LiveTask> _liveTasks = new();

    /// <summary>
    ///     Number of non-passive tasks that are currently running.
    /// </summary>
    public static int ActiveTaskNum => Volatile.Read(ref _activeTaskNum);

    private static int _activeTaskNum;

    public static void Run(LiveTask liveTask)
    {
        liveTask.Run();
    }

    public static void RunPassiveTask(LiveTask liveTask)
    {
        liveTask.PassiveTask = true;
        liveTask.Run();
    }

    public static void WaitAll()
    {
        while (GetActiveTasks().Any())
        {
            IEnumerator<LiveTask> e = GetActiveTasks().GetEnumerator();
            e.MoveNext();
            e.Current.Task?.Wait();
        }
    }

    public static IEnumerable<LiveTask> GetActiveTasks()
    {
        return _liveTasks.Values.ToList().Where(t => !t.PassiveTask);
    }

    /// <summary>
    ///     Number of active tasks. Dpes not include passive tasks.
    /// </summary>
    public static bool AnyActiveTasks()
    {
        return ActiveTaskNum > 0;
    }

    public static List<string> GetLiveThreads()
    {
        return new List<string>(_liveTasks.Keys);
    }

    public static ConcurrentDictionary<string, LiveTask> GetTasks()
    {
        return _liveTasks;
    }

    /// <summary>
    ///     Called every frame. Task failures are logged inside the task (see <see cref="LiveTask"/>), so a failed
    ///     background task (a game process that can't be attached to, a report that can't be written) only fails
    ///     that task. This used to rethrow the failure here, on the main thread, which closed Smithbox.
    ///     Anything left in a task's exception is logged once and the task is dropped.
    /// </summary>
    public static void ThrowTaskExceptions()
    {
        foreach (KeyValuePair<string, LiveTask> task in _liveTasks)
        {
            AggregateException? ex = task.Value.Task?.Exception;
            if (ex != null && _liveTasks.TryRemove(task.Key, out _))
            {
                Smithbox.Log(typeof(TaskManager), $"Background task \"{task.Key}\" failed.",
                    LogLevel.Error, LogPriority.High, ex.InnerException ?? ex);
            }
        }
    }

    public class LiveTask
    {
        public readonly LogPriority LogPriority;

        /// <summary>
        ///     Behavior of a LiveTask when the same task ID is already running.
        /// </summary>
        public readonly RequeueType RequeueBehavior;

        /// <summary>
        ///     If true, exceptions will be suppressed and logged.
        /// </summary>
        public readonly bool SilentFail;

        public readonly Action TaskAction;

        /// <summary>
        ///     Unique identifier for task.
        ///     If more than one LiveTask with the same ID is run, RequeueType is checked.
        /// </summary>
        public readonly string TaskId;

        public readonly string TaskName;
        public readonly string TaskCompletedMessage;
        public readonly string TaskFailedMessage;

        /// <summary>
        ///     If true, task will run again after finishing.
        /// </summary>
        public bool HasScheduledRequeue;

        /// <summary>
        ///     True for tasks that are intended to be running as long as DSMS is running.
        /// </summary>
        public bool PassiveTask;

        // Unused by Smithbox; an empty task that does nothing
        public LiveTask()
        {
            TaskId = TaskName = TaskCompletedMessage = TaskFailedMessage = "";
            TaskAction = () => { };
        }

        public LiveTask(string taskId, string taskName, string taskCompletedMessage, string taskFailedMessage, RequeueType requeueType, bool silentFail, Action act)
        {
            TaskId = taskId;
            TaskName = taskName;
            TaskCompletedMessage = taskCompletedMessage;
            TaskFailedMessage = taskFailedMessage;

            RequeueBehavior = requeueType;
            SilentFail = silentFail;
            LogPriority = LogPriority.Normal;
            TaskAction = act;
        }

        public LiveTask(string taskId, string taskName, string taskCompletedMessage, string taskFailedMessage, RequeueType requeueType, bool silentFail, LogPriority logPriority,
            Action act)
        {
            TaskId = taskId;
            TaskName = taskName;
            TaskCompletedMessage = taskCompletedMessage;
            TaskFailedMessage = taskFailedMessage;
            RequeueBehavior = requeueType;
            SilentFail = silentFail;
            LogPriority = logPriority;
            TaskAction = act;
        }

        // Null until Run starts it
        public Task? Task { get; private set; }

        public void Run()
        {
            if (_liveTasks.TryGetValue(TaskId, out LiveTask? oldLiveTask))
            {
                if (oldLiveTask.RequeueBehavior == RequeueType.WaitThenRequeue)
                {
                    // Null if the earlier task was queued but never started
                    oldLiveTask.Task?.Wait();
                }
                else if (oldLiveTask.RequeueBehavior == RequeueType.Repeat)
                {
                    oldLiveTask.HasScheduledRequeue = true;
                    return;
                }
                else
                {
                    return;
                }
            }

            if (!PassiveTask)
            {
                Interlocked.Increment(ref _activeTaskNum);
            }

            // Created before it is registered, so anything waiting on the live tasks never finds one without a task
            var task = CreateTask();
            _liveTasks[TaskId] = this;
            task.Start();
        }

        private Task CreateTask()
        {
            return Task = new Task(() =>
            {
                if (PassiveTask)
                {
                    if (TaskName != "")
                    {
                        Smithbox.Log(this, $"{TaskName} {TaskCompletedMessage}",
                            LogLevel.Information, LogPriority);
                    }
                }

                try
                {
                    TaskAction.Invoke();
                    if (TaskName != "")
                    {
                        // A passive task logs its completed message when it starts, as it is meant to run until
                        // Smithbox closes, so a passive task that ends has stopped
                        var message = PassiveTask ? TaskFailedMessage : TaskCompletedMessage;

                        Smithbox.Log(this, $"{TaskName} {message}",
                        LogLevel.Information, LogPriority);
                    }
                }
                catch (Exception e)
                {
                    // A failed task is always logged, never rethrown: rethrowing reached the main thread through
                    // ThrowTaskExceptions and closed Smithbox. SilentFail tasks log at their own priority, the
                    // others at high priority so the failure is seen.
                    if (e.InnerException != null)
                    {
                        e = e.InnerException;
                    }

                    var name = string.IsNullOrEmpty(TaskName) ? $"Background task \"{TaskId}\"" : TaskName;
                    var message = string.IsNullOrEmpty(TaskFailedMessage) ? "failed." : TaskFailedMessage;

                    if (SilentFail && string.IsNullOrEmpty(TaskName))
                    {
                        // Silent tasks without a name were never logged before; keep them quiet in the log
                        // window but still record them
                        Smithbox.Log(this, $"{name} {message}", LogLevel.Debug, LogPriority, e);
                    }
                    else
                    {
                        Smithbox.Log(this, $"{name} {message}",
                            LogLevel.Error, SilentFail ? LogPriority : LogPriority.High, e);
                    }
                }

                // Always runs, so a failed task doesn't stay registered (which blocked its ID for good) or keep
                // the active count up
                if (HasScheduledRequeue)
                {
                    HasScheduledRequeue = false;
                    CreateTask().Start();
                }
                else
                {
                    if (!PassiveTask)
                    {
                        Interlocked.Decrement(ref _activeTaskNum);
                    }

                    _liveTasks.TryRemove(TaskId, out _);
                }
            });
        }
    }
}
