using StudioCore.Utilities;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;

namespace StudioCore.Renderer;

/// <summary>
///     A named job that loads one or more containers and whose progress will appear in the progress window
/// </summary>
public class ResourceJob
{
    internal const int MaxResourceCommitsPerFrame = 64;

    private readonly ActionBlock<ContainerLoadAction> _loadContainers;
    private readonly BufferBlock<ResourceLoadedReply> _processedResources;
    private int _containersRead;
    private int _courseSize;
    private int TotalSize;

    public ResourceJob(string name)
    {
        Name = name;

        // Containers are read on a scheduler shared by every job, which limits how many are read at once in all
        // (see LoadMemoryBudget.ContainerReaders), or on the default scheduler when there is no limit
        ExecutionDataflowBlockOptions options = new()
        {
            MaxDegreeOfParallelism = DataflowBlockOptions.Unbounded,
            TaskScheduler = LoadMemoryBudget.ReaderScheduler ?? TaskScheduler.Default
        };

        _loadContainers = new ActionBlock<ContainerLoadAction>(a =>
        {
            a.Run(this);
            Interlocked.Increment(ref _containersRead);
        }, options);

        _processedResources = new BufferBlock<ResourceLoadedReply>();

        FlverLoadPipeline = new ResourceLoadPipeline<FlverResource>(_processedResources);
        HavokCollisionLoadPipeline = new ResourceLoadPipeline<HavokCollisionResource>(_processedResources);
        HavokNavmeshLoadPipeline = new ResourceLoadPipeline<HavokNavmeshResource>(_processedResources);
        NVMNavmeshLoadPipeline = new ResourceLoadPipeline<NVMNavmeshResource>(_processedResources);
        TPFTextureLoadPipeline = new TextureLoadPipeline(_processedResources);
    }

    public string Name { get; }
    public int Progress { get; private set; }

    /// <summary>
    ///     Kept out of the resource load window, for loads the user isn't waiting on.
    /// </summary>
    public bool Hidden { get; set; }

    // Asset load pipelines
    internal IResourceLoadPipeline FlverLoadPipeline { get; }
    internal IResourceLoadPipeline HavokCollisionLoadPipeline { get; }
    internal IResourceLoadPipeline HavokNavmeshLoadPipeline { get; }
    internal IResourceLoadPipeline NVMNavmeshLoadPipeline { get; }
    internal IResourceLoadPipeline TPFTextureLoadPipeline { get; }

    public bool Finished { get; private set; }

    internal void IncrementEstimateTaskSize(int size)
    {
        Interlocked.Add(ref TotalSize, size);
    }

    /// <summary>
    ///     True until every container has been read, as the size of the job isn't known before then.
    /// </summary>
    public bool IsEstimating => Volatile.Read(ref _containersRead) < Volatile.Read(ref _courseSize);

    public int GetEstimateTaskSize()
    {
        var read = Volatile.Read(ref _containersRead);
        var total = Volatile.Read(ref TotalSize);

        if (read == 0)
        {
            return Math.Max(total, _courseSize);
        }

        // The number of resources in a container is only known once it is read,
        // so assume that the containers yet to be read hold as many as the ones that have been
        return Math.Max(total, (int)((long)total * _courseSize / read));
    }

    internal void AddContainer(ContainerLoadAction action)
    {
        Interlocked.Increment(ref _courseSize);
        _loadContainers.Post(action);
    }

    /// <summary>
    ///     Hands finished resources to their pools. Runs on the main thread, so it stops once the frame's load budget
    ///     is spent (<paramref name="frameClock"/> past <paramref name="budgetMs"/>), after at least
    ///     <paramref name="minimum"/> commits so the job keeps moving however slow the frame.
    /// </summary>
    public int ProcessLoadedResources(System.Diagnostics.Stopwatch frameClock, double budgetMs, int minimum)
    {
        var committed = 0;

        while (committed < MaxResourceCommitsPerFrame &&
               (committed < minimum || frameClock.Elapsed.TotalMilliseconds < budgetMs) &&
               _processedResources.TryReceive(out ResourceLoadedReply p))
        {
            p.Context.Pool.Register(p.Context, p.Resource, p.AccessLevel);
            ResourceLoadTracker.SetCurrentFile(p.Context.Name);
            committed++;
        }

        Progress += committed;
        return committed;
    }

    /// <summary>
    ///     Whether loaded resources are still waiting to be handed to their pools.
    /// </summary>
    public bool HasPendingCommits => _processedResources.Count > 0;

    public Task Complete()
    {
        return ResourceManager.JobTaskFactory.StartNew(() =>
        {
            // A block that faulted throws from its Completion.Wait(). Each wait is caught on its own, so the other
            // blocks are still waited for, and the job is always marked finished (otherwise it is never retired and
            // its load progress stays on screen)
            var failed = false;

            void WaitFor(IDataflowBlock block)
            {
                try
                {
                    block.Completion.Wait();
                }
                catch (Exception e)
                {
                    failed = true;
                    Smithbox.LogError(this, LOC.Get("REND_Job_Stage_Failed", Name), e);
                }
            }

            try
            {
                // All containers have been read and their entries posted to the pipelines
                _loadContainers.Complete();
                WaitFor(_loadContainers);

                FlverLoadPipeline.LoadByteResourceBlock.Complete();
                FlverLoadPipeline.LoadFileResourceRequest.Complete();

                HavokCollisionLoadPipeline.LoadByteResourceBlock.Complete();
                HavokCollisionLoadPipeline.LoadFileResourceRequest.Complete();

                HavokNavmeshLoadPipeline.LoadByteResourceBlock.Complete();
                HavokNavmeshLoadPipeline.LoadFileResourceRequest.Complete();

                NVMNavmeshLoadPipeline.LoadByteResourceBlock.Complete();
                NVMNavmeshLoadPipeline.LoadFileResourceRequest.Complete();

                TPFTextureLoadPipeline.LoadTPFTextureResourceRequest.Complete();

                WaitFor(FlverLoadPipeline.LoadByteResourceBlock);
                WaitFor(FlverLoadPipeline.LoadFileResourceRequest);

                WaitFor(HavokCollisionLoadPipeline.LoadByteResourceBlock);
                WaitFor(HavokCollisionLoadPipeline.LoadFileResourceRequest);

                WaitFor(HavokNavmeshLoadPipeline.LoadByteResourceBlock);
                WaitFor(HavokNavmeshLoadPipeline.LoadFileResourceRequest);

                WaitFor(NVMNavmeshLoadPipeline.LoadByteResourceBlock);
                WaitFor(NVMNavmeshLoadPipeline.LoadFileResourceRequest);

                WaitFor(TPFTextureLoadPipeline.LoadTPFTextureResourceRequest);
            }
            catch (Exception e)
            {
                failed = true;
                Smithbox.LogError(this, LOC.Get("REND_Job_Stage_Failed", Name), e);
            }
            finally
            {
                if (!failed)
                {
                    Smithbox.Log(this, LOC.Get("REND_Job_Finished", Name));
                }

                Finished = true;
            }
        });
    }
}
