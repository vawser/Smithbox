using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;

namespace StudioCore.Editors.EmevdEditor;

/// <summary>What the analysis reads from: the kind and the project, folder or file</summary>
public record EmevdMergeRequest(EmevdMergeSourceType Type, ProjectEntry OtherProject, string Path, EmevdMergeOptions Options);

/// <summary>
/// Runs an EMEVD Merge analysis off the UI thread (Claude/Documentation/EMEVD Merge Plan.md §7). The targets are
/// taken on the UI thread before anything awaits; the source is read and the plans built on a worker; the result
/// comes back through a queue the view drains every frame. A result is dropped if another analysis was started or
/// the analysis was cleared meanwhile. Holds the source (Add File reads from it) until cleared.
/// </summary>
public class EmevdMergeAnalyser
{
    private readonly ProjectEntry Project;

    private readonly ConcurrentQueue<Action> MainThreadQueue = new();
    private CancellationTokenSource Cancellation;
    private int RunId;

    public EmevdMergeAnalyser(ProjectEntry project)
    {
        Project = project;
    }

    public bool IsAnalysing { get; private set; }

    public EmevdMergeRequest Request { get; private set; }

    public EmevdMergeSource Source { get; private set; }

    public EmevdMergeAnalysisResult Result { get; private set; }

    /// <summary>Set when the analysis itself failed (not a problem the result lists)</summary>
    public string Error { get; private set; }

    /// <summary>Raised on the UI thread when a result (or an error) arrives</summary>
    public event Action Finished;

    /// <summary>Takes finished analyses; called every frame by the view</summary>
    public void ProcessPending()
    {
        while (MainThreadQueue.TryDequeue(out var action))
            action();
    }

    /// <summary>Starts an analysis, dropping the one before. Call on the UI thread.</summary>
    public void Start(EmevdMergeRequest request)
    {
        Clear();

        var id = ++RunId;
        var cancel = new CancellationTokenSource();
        Cancellation = cancel;

        IsAnalysing = true;
        Request = request;

        // On the UI thread: open files are copied here
        var targets = EmevdMergeSources.BuildTargets(Project);
        var data = Project.Handler.EmevdData;
        var options = request.Options with
        {
            Catalog = data?.Catalog,
            SharedFiles = data?.PrimaryBank?.SharedEventFiles ?? request.Options.SharedFiles
        };

        _ = Task.Run(async () =>
        {
            EmevdMergeSource source = null;
            EmevdMergeAnalysisResult result = null;
            string error = null;

            try
            {
                source = request.Type switch
                {
                    EmevdMergeSourceType.Project => await EmevdMergeSources.FromProject(Project, request.OtherProject),
                    EmevdMergeSourceType.ModFolder => EmevdMergeSources.FromModFolder(Project, request.Path),
                    _ => EmevdMergeSource.FromFile(request.Path)
                };

                result = EmevdMergeAnalysis.Run(targets, source, options, cancel.Token);
            }
            catch (Exception e)
            {
                error = e.Message;
            }

            MainThreadQueue.Enqueue(() =>
            {
                if (id != RunId)
                {
                    source?.Dispose();
                    return;
                }

                IsAnalysing = false;
                Source = source;
                Result = result;
                Error = error;

                if (error != null)
                    Smithbox.LogError(this, LOC.Get("EMEVD_Merge_Analysis_Failed", error));

                Finished?.Invoke();
            });
        }, cancel.Token);
    }

    /// <summary>Drops the analysis (and any still running) and releases the source</summary>
    public void Clear()
    {
        RunId++;
        Cancellation?.Cancel();
        Cancellation = null;

        IsAnalysing = false;
        Request = null;
        Result = null;
        Error = null;

        Source?.Dispose();
        Source = null;
    }
}
