using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;

namespace StudioCore.Editors.EsdEditor;

/// <summary>What the analysis reads from: the kind and the project, folder or file</summary>
public record EsdMergeRequest(EsdMergeSourceType Type, ProjectEntry OtherProject, string Path, EsdMergeOptions Options);

/// <summary>
/// Runs an ESD Merge analysis off the UI thread (Claude/Documentation/ESD Merge Plan.md §7). The targets are taken on
/// the UI thread before anything awaits; the source is read and the plans built on a worker; the result comes back
/// through a queue the view drains every frame. A result is dropped if another analysis was started or the analysis
/// was cleared meanwhile. Holds the source (Add Files reads from it) until cleared.
/// </summary>
public class EsdMergeAnalyser
{
    private readonly ProjectEntry Project;

    private readonly ConcurrentQueue<Action> MainThreadQueue = new();
    private CancellationTokenSource Cancellation;
    private int RunId;

    public EsdMergeAnalyser(ProjectEntry project)
    {
        Project = project;
    }

    public bool IsAnalysing { get; private set; }

    public EsdMergeRequest Request { get; private set; }

    public EsdMergeSource Source { get; private set; }

    public EsdMergeAnalysisResult Result { get; private set; }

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
    public void Start(EsdMergeRequest request)
    {
        Clear();

        var id = ++RunId;
        var cancel = new CancellationTokenSource();
        Cancellation = cancel;

        IsAnalysing = true;
        Request = request;

        // On the UI thread: open containers are copied here
        var targets = EsdMergeSources.BuildTargets(Project);
        var catalog = Project.Handler.EsdData?.Catalog;
        Func<string, EsdKindCatalog> catalogFor = catalog == null ? null : path => catalog.For(EsdBank.KindOf(path));

        _ = Task.Run(async () =>
        {
            EsdMergeSource source = null;
            EsdMergeAnalysisResult result = null;
            string error = null;

            try
            {
                source = request.Type switch
                {
                    EsdMergeSourceType.Project => await EsdMergeSources.FromProject(Project, request.OtherProject),
                    EsdMergeSourceType.ModFolder => EsdMergeSources.FromModFolder(request.Path),
                    _ => EsdMergeSource.FromFile(request.Path)
                };

                result = EsdMergeAnalysis.Run(targets, source, request.Options, catalogFor, cancel.Token);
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
                    Smithbox.LogError(this, LOC.Get("ESD_Merge_Analysis_Failed", error));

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
