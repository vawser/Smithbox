using StudioCore.Application;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Tracy;
using Veldrid;
using Vortice.Vulkan;

namespace StudioCore.Renderer;

public static class SceneRenderer
{
    public enum DefaultTexture
    {
        Gray = 0,
        Normal = 1,
        Black = 2,
        EnvMap = 3
    }

    public static GraphicsDevice Device;

    /// <summary>
    /// Whether <see cref="Initialize" /> has finished, so the device, allocators and texture pools exist and
    /// <see cref="Frame" /> runs the queued work. False under OpenGL, and after <see cref="Reset" />.
    /// </summary>
    public static bool IsInitialized { get; private set; }

    // Set from the start of Initialize, which itself queues uploads (the default textures), until Reset. Work added
    // while it is false is dropped, as no frame would ever run it.
    private static bool _acceptsWork;

    // The queues exist before Initialize, so code that runs on either backend (the resource manager) can read and
    // add to them. Without a renderer nothing runs them, so work added then is dropped instead (see the Add methods).
    private static List<RenderQueue> RenderQueues = new();
    private static Queue<Action<GraphicsDevice, CommandList>> BackgroundUploadQueue = new();
    private static Queue<Action<GraphicsDevice, CommandList>> LowPriorityBackgroundUploadQueue = new();
    private static Queue<Action<GraphicsDevice, CommandList>> LowPriorityBackgroundUploadQueueBackfill = new();

    // Guards the backfill queue and the swap of the two low-priority queues. A fixed object: the queues themselves
    // are swapped, so locking on one of them let a producer that was waiting on the old object enqueue into a queue
    // another thread was using (Code Quality Review §5.1)
    private static readonly object LowPriorityQueueLock = new();

    private static Fence _readbackFence;
    private static Queue<(DeviceBuffer, DeviceBuffer, Action<GraphicsDevice>)> _readbackQueue = new();
    private static Queue<(DeviceBuffer, DeviceBuffer, Action<GraphicsDevice>)> _readbackPendingQueue = new();

    private static ConcurrentQueue<(DeviceBuffer, DeviceBuffer, VkAccessFlags2, Action<GraphicsDevice>)>
        _asyncTransfersPendingQueue = new();

    private static List<(Fence, Action<GraphicsDevice>)> _asyncTransfers = new();
    private static Queue<Fence> _freeTransferFences = new();

    private static bool _readyForReadback;
    private static int _readbackPendingFence = -1;

    // Frames in flight: each has its draw fence, and its own copy of the texture pools' descriptor sets
    internal const int BUFFER_COUNT = 3;

    // The bindless texture pools' sizes. The shaders clamp every index to these (Assets/Shaders/TexturePools.glsl), so
    // the two must match: a unit test checks them.
    public const uint TexturePoolSize = 32768;
    public const uint CubeTexturePoolSize = 500;
    public const uint VolumeTexturePoolSize = 2048;

    // The range of the FLVER bone buffer limit, in bones of 64 bytes: 64 KiB to 256 MiB
    private const uint MinBoneLimit = 1024;
    private const uint MaxBoneLimit = 4 * 1024 * 1024;
    private static readonly List<Fence> _drawFences = new();
    private static int _currentBuffer;

    // The frame slot being recorded, from the start of the context's Draw to its submission. Unlike _currentBuffer, which
    // Frame moves on before the UI is recorded, it is the same for everything the frame records, and the main list is
    // submitted with _drawFences[_recordingSlot].
    private static int _recordingSlot;
    private static long _frameIndex;

    /// <summary>The frame slot (0 to BUFFER_COUNT - 1) of the frame being recorded</summary>
    internal static int RecordingSlot => _recordingSlot;

    /// <summary>Counts submitted frames: it changes once per frame</summary>
    internal static long FrameIndex => _frameIndex;

    /// <summary>
    ///     Waits until the last frame recorded in this frame's slot (BUFFER_COUNT frames ago) has finished on the GPU, so
    ///     what only that frame used, such as the slot's copy of a descriptor set, can be rewritten.
    /// </summary>
    internal static void WaitForRecordingSlot()
    {
        Device.WaitForFence(_drawFences[_recordingSlot]);
    }

    private static readonly List<(CommandList, Fence)> _postDrawCommandLists = new(2);

    public static VertexIndexBufferAllocator GeometryBufferAllocator { get; private set; }
    public static GPUBufferAllocator UniformBufferAllocator { get; private set; }

    /// <summary>
    /// Fixed budget for the per-instance data of grass. Only created once grass is displayed.
    /// </summary>
    public static Lazy<GPUBufferAllocator> GrassInstanceAllocator { get; private set; }

    public static GPUBufferAllocator MaterialBufferAllocator { get; private set; }
    public static GPUBufferAllocator BoneBufferAllocator { get; private set; }
    public static TexturePool GlobalTexturePool { get; private set; }
    public static TexturePool GlobalCubeTexturePool { get; private set; }

    /// <summary>
    /// 3D textures: the irradiance volumes of AC6, ER and NR maps. Binding 1 of the cube textures' set (set 3).
    /// </summary>
    public static TexturePool GlobalVolumeTexturePool { get; private set; }

    /// <summary>
    /// The irradiance volumes to light the Map Editor's models with, kept in the material buffer
    /// </summary>
    public static IrradianceVolumeTable IrradianceVolumes { get; private set; }

    /// <summary>The Map Editor's BTL lights near the camera, filled every frame, see <see cref="SceneLightTable" /></summary>
    public static SceneLightTable MapLights { get; private set; }

    /// <summary>DS3's lightmaps of the map pieces, see LightmapTable and DolLightmapBank</summary>
    public static LightmapTable Lightmaps { get; private set; }

    /// <summary>
    ///     The per-part lighting sets, set 1 first, alongside <see cref="MapLighting" />: Demon's Souls' parts lit by
    ///     their own LightBank rows (DrawParamLightingBank). Each view folds them into entries 1 onwards of its
    ///     <see cref="SceneRenderPipeline.SceneLightingBuffer" />. Empty for none. Set every frame by the Map Editor.
    /// </summary>
    public static IReadOnlyList<GparamLighting> MapLightSets { get; set; } = Array.Empty<GparamLighting>();

    /// <summary>
    ///     The lighting of the Map Editor's loaded maps from their GPARAMs, or null when it isn't used. Set every frame
    ///     by the Map Editor, and read by the pipelines with <see cref="SceneRenderPipeline.UseMapLighting" />.
    /// </summary>
    public static GparamLighting MapLighting { get; set; }
    private static int _nextBuffer => (_currentBuffer + 1) % BUFFER_COUNT;
    private static int _prevBuffer => (_currentBuffer - 1 + BUFFER_COUNT) % BUFFER_COUNT;

    public static ResourceFactory Factory => Device.ResourceFactory;

    public static unsafe void Initialize(GraphicsDevice device)
    {
        Device = device;
        _acceptsWork = true;
        BackgroundUploadQueue = new Queue<Action<GraphicsDevice, CommandList>>();
        LowPriorityBackgroundUploadQueue = new Queue<Action<GraphicsDevice, CommandList>>(100000);
        LowPriorityBackgroundUploadQueueBackfill = new Queue<Action<GraphicsDevice, CommandList>>(100000);
        _readbackFence = device.ResourceFactory.CreateFence(false);
        _readbackQueue = new Queue<(DeviceBuffer, DeviceBuffer, Action<GraphicsDevice>)>();
        _readbackPendingQueue = new Queue<(DeviceBuffer, DeviceBuffer, Action<GraphicsDevice>)>();
        RenderQueues = new List<RenderQueue>();

        _asyncTransfers = new List<(Fence, Action<GraphicsDevice>)>();
        _asyncTransfersPendingQueue =
            new ConcurrentQueue<(DeviceBuffer, DeviceBuffer, VkAccessFlags2, Action<GraphicsDevice>)>();
        _freeTransferFences = new Queue<Fence>();
        for (var i = 0; i < 3; i++)
        {
            _freeTransferFences.Enqueue(device.ResourceFactory.CreateFence(false));
        }

        for (var i = 0; i < BUFFER_COUNT; i++)
        {
            _drawFences.Add(device.ResourceFactory.CreateFence(true));
        }

        SamplerSet.Initialize(device);

        GeometryBufferAllocator = new VertexIndexBufferAllocator(Device, 256 * 1024 * 1024, 128 * 1024 * 1024);
        // Renderables keep the resource set of the buffer they were built with, so this has a fixed budget: if
        // it grew, they would go on reading the old buffer. It has room for about 699,000 instances (96 bytes each), where
        // the densest maps take around 40,000 each.
        UniformBufferAllocator = new GPUBufferAllocator(64 * 1024 * 1024, VkBufferUsageFlags.StorageBuffer,
            (uint)sizeof(InstanceData));
        GrassInstanceAllocator = new Lazy<GPUBufferAllocator>(() => new GPUBufferAllocator(64 * 1024 * 1024,
            VkBufferUsageFlags.StorageBuffer, (uint)sizeof(InstanceData)));

        // Materials take at least three 48 byte entries, see MaterialShading
        MaterialBufferAllocator = new GPUBufferAllocator("materials", 32 * 1024 * 1024,
            VkBufferUsageFlags.StorageBuffer, (uint)sizeof(Material),
            VkShaderStageFlags.Vertex | VkShaderStageFlags.Fragment);
        IrradianceVolumes = new IrradianceVolumeTable(MaterialBufferAllocator);
        MapLights = new SceneLightTable(MaterialBufferAllocator);
        Lightmaps = new LightmapTable(MaterialBufferAllocator);
        // The limit is typed freely in the preferences. A size of 0 is invalid for a Vulkan buffer, and a large
        // count would overflow the size, either of which fails startup and silently falls back to OpenGL.
        var boneLimit = Math.Clamp(RenderSettings.Viewport.Viewport_Limit_Buffer_Flver_Bone, MinBoneLimit, MaxBoneLimit);
        if (boneLimit != RenderSettings.Viewport.Viewport_Limit_Buffer_Flver_Bone)
        {
            Smithbox.LogWarning(typeof(SceneRenderer),
                $"The FLVER bone buffer limit of {RenderSettings.Viewport.Viewport_Limit_Buffer_Flver_Bone} is outside " +
                $"{MinBoneLimit} to {MaxBoneLimit}, so {boneLimit} is used.");
        }

        BoneBufferAllocator = new GPUBufferAllocator("bones", boneLimit * 64,
            VkBufferUsageFlags.StorageBuffer, 64, VkShaderStageFlags.Vertex);
        // Material texture indices are 16 bit, so this can go up to TexturePool.MaxTextureCount (65536).
        // Individual descriptors are updated in place, so a larger pool no longer makes texture loads costlier.
        GlobalTexturePool = new TexturePool(device, "globalTextures", TexturePoolSize);
        // The volumes share the cube textures' descriptor set, as binding 1, so the flver pipelines stay within
        // 8 descriptor sets, the most some GPUs allow. Each volume has four textures per bake, and ER maps have
        // around 130 volumes.
        GlobalCubeTexturePool = new TexturePool(device, "globalCubeTextures", CubeTexturePoolSize, "globalVolumeTextures",
            VolumeTexturePoolSize);
        GlobalVolumeTexturePool = GlobalCubeTexturePool.Secondary;

        GraphicsDevice.DeviceLostContext = DescribeLoad;

        // Initialize default 2D texture at 0
        TexturePool.TextureHandle handle = GlobalTexturePool.AllocateTextureDescriptor();
        handle.FillWithColor(device, Color.Gray, "Gray");

        // Default normal at 1: flat (x and y at the middle), and matte, as the Modern family reads the blue as gloss
        // (roughness 1 - b). It was R 0, G 127, B 127 (FromArgb takes alpha first), a normal lying along the tangent at
        // half gloss: every material without a normal map was shaded edge on, a white sheen in Editor mode (DS3's M[A],
        // GXFlver_ColDif, which the game draws with no reflectance at all; Claude/Documentation/Rendering.md (Per-game material and model fixes))
        handle = GlobalTexturePool.AllocateTextureDescriptor();
        handle.FillWithColor(device, Color.FromArgb(255, 127, 127, 0), "Normal");

        // Default spec at 2
        handle = GlobalTexturePool.AllocateTextureDescriptor();
        handle.FillWithColor(device, Color.Black, "Black");

        // Default for materials whose color comes from the material alone, at 3
        handle = GlobalTexturePool.AllocateTextureDescriptor();
        handle.FillWithColor(device, Color.White, "White");

        // Default GI envmap texture at 0
        handle = GlobalCubeTexturePool.AllocateTextureDescriptor();
        handle.FillWithColorCube(device, new Vector4(0.5f, 0.5f, 0.5f, 1.0f));

        // Default volume at 0: 0.5 in every channel decodes to no light
        handle = GlobalVolumeTexturePool.AllocateTextureDescriptor();
        handle.FillWithColorVolume(device, new Vector4(0.5f, 0.5f, 0.5f, 0.5f));

        // Initialize global debug primitives
        // TODO: Make vertex buffer allocation smarter so that we don't need to do this
        RenderableHelper.InitializeDebugMeshes();

        IsInitialized = true;
    }

    /// <summary>
    /// Puts the renderer back to its state before <see cref="Initialize" />. For the fallback to OpenGL when Vulkan
    /// fails after Initialize has run (in full or in part): everything it made belongs to the device that has been
    /// disposed, so it is let go of rather than disposed, and the queued work, which nothing would run, is dropped.
    /// </summary>
    public static void Reset()
    {
        IsInitialized = false;
        _acceptsWork = false;
        Device = null;

        lock (BackgroundUploadQueue)
        {
            BackgroundUploadQueue.Clear();
        }

        lock (LowPriorityQueueLock)
        {
            LowPriorityBackgroundUploadQueue.Clear();
            LowPriorityBackgroundUploadQueueBackfill.Clear();
        }

        lock (_readbackQueue)
        {
            _readbackQueue.Clear();
        }

        _readbackPendingQueue.Clear();
        _asyncTransfersPendingQueue.Clear();
        _asyncTransfers.Clear();
        _freeTransferFences.Clear();
        _drawFences.Clear();
        _postDrawCommandLists.Clear();
        RenderQueues.Clear();

        lock (PendingQueueRemovals)
        {
            PendingQueueAdds.Clear();
            PendingQueueRemovals.Clear();
        }

        _readbackFence = null;
        _readyForReadback = false;
        _readbackPendingFence = -1;
        _currentBuffer = 0;
        _recordingSlot = 0;
        _loadInProgress = false;
        SuspendSceneDraws = false;

        GeometryBufferAllocator = null;
        UniformBufferAllocator = null;
        GrassInstanceAllocator = null;
        MaterialBufferAllocator = null;
        BoneBufferAllocator = null;
        GlobalTexturePool = null;
        GlobalCubeTexturePool = null;
        GlobalVolumeTexturePool = null;
        IrradianceVolumes = null;
        MapLights = null;
        Lightmaps = null;
        MapLighting = null;
        MapLightSets = Array.Empty<GparamLighting>();
    }

    public static void RegisterRenderQueue(RenderQueue queue)
    {
        if (!_acceptsWork)
            return;

        // Added at the start of the frame's queue loop (ApplyQueueChanges), not here: viewports are created with
        // their editors, which can run on a pool thread during a project load while Frame iterates RenderQueues
        lock (PendingQueueRemovals)
        {
            PendingQueueAdds.Add(queue);
        }
    }

    // Queues to start running, added to RenderQueues at the start of the next frame's queue loop
    private static readonly List<RenderQueue> PendingQueueAdds = new();

    // Queues to stop running, taken out of RenderQueues at the start of the next frame's queue loop rather than
    // while it may be iterating. Its lock also guards PendingQueueAdds.
    private static readonly List<RenderQueue> PendingQueueRemovals = new();

    /// <summary>
    ///     Stops running the queue (from the next frame) and releases its buffers once frames in flight are done
    ///     with them. For a pipeline that is going away; see <see cref="SceneRenderPipeline.Dispose" />.
    /// </summary>
    public static void UnregisterRenderQueue(RenderQueue queue)
    {
        if (queue == null)
            return;

        lock (PendingQueueRemovals)
        {
            PendingQueueRemovals.Add(queue);
        }
    }

    private static void ApplyQueueChanges()
    {
        lock (PendingQueueRemovals)
        {
            // Adds first, so a queue registered and unregistered before this frame is removed again
            if (PendingQueueAdds.Count > 0)
            {
                RenderQueues.AddRange(PendingQueueAdds);
                PendingQueueAdds.Clear();
            }

            if (PendingQueueRemovals.Count == 0)
                return;

            foreach (var queue in PendingQueueRemovals)
            {
                RenderQueues.Remove(queue);
                queue.Dispose();
            }

            PendingQueueRemovals.Clear();
        }
    }

    /// <summary>
    ///     How many frames a buffer used by <see cref="AddAsyncReadback" /> is kept after it is released. A readback
    ///     can wait in the queue for one batch to finish, then for its copy to be recorded and its fence to signal,
    ///     each up to a cycle of the frames in flight.
    /// </summary>
    public const int ReadbackReleaseFrames = 4 * BUFFER_COUNT;

    /// <summary>
    ///     <see cref="DisposeAfterFramesInFlight" /> for each resource that isn't null. For tearing down everything a
    ///     pass or pipeline owns.
    /// </summary>
    public static void DisposeAllAfterFramesInFlight(params IDisposable[] resources)
    {
        foreach (var resource in resources)
        {
            if (resource != null)
            {
                DisposeAfterFramesInFlight(resource);
            }
        }
    }

    /// <summary>
    /// Gets the instance data of one renderable, or null if the budget has run out, in which case it isn't drawn.
    /// </summary>
    public static unsafe GPUBufferAllocator.GPUBufferHandle TryAllocateInstance()
    {
        GPUBufferAllocator.GPUBufferHandle handle =
            UniformBufferAllocator.TryAllocate((uint)sizeof(InstanceData), sizeof(InstanceData));

        if (handle == null && !_instanceBudgetReported)
        {
            _instanceBudgetReported = true;
            Smithbox.Log(typeof(SceneRenderer), "The instance budget has run out, so some models will not be drawn.");
        }

        return handle;
    }

    private static bool _instanceBudgetReported;

    /// <summary>
    /// Gives up a range of a shared buffer once nothing can still be drawing from it.
    /// If it were freed at once, it could be handed out and rewritten under a frame that is still executing.
    /// </summary>
    public static void DisposeAfterFramesInFlight(IDisposable range, int frames = BUFFER_COUNT + 1)
    {
        // With no frames running nothing can be drawing from it, and nothing would run the task below
        if (!_acceptsWork)
        {
            range?.Dispose();
            return;
        }

        AddBackgroundUploadTask((_, _) =>
        {
            if (frames <= 1)
            {
                range.Dispose();
            }
            else
            {
                DisposeAfterFramesInFlight(range, frames - 1);
            }
        });
    }

    /// <summary>
    /// How much is loaded, for the crash log if the device is lost
    /// </summary>
    /// <summary>
    ///     True while the scene's queues draw nothing, as the scene is still loading. See <see cref="IsLoading" />.
    /// </summary>
    public static bool SuspendSceneDraws { get; private set; }

    // Set once a load job starts, and kept until the work it leaves behind is done
    private static bool _loadInProgress;

    /// <summary>
    ///     Whether a load is in progress (see <see cref="IsLoading" />), as of the last frame. Read on the render thread
    ///     by work that can be deferred while the scene isn't drawn anyway, such as building pipelines.
    /// </summary>
    public static bool IsLoadInProgress => _loadInProgress;

    // Low priority upload tasks run each frame during a load even past the frame's time budget, so the load moves on
    private const int MinimumUploadsWhileLoading = 2;

    /// <summary>
    ///     Whether a load is in progress: from when a load job starts until its resources have been loaded,
    ///     uploaded and published to the texture pools. While it is, the scene isn't drawn: textures are allocated,
    ///     filled and written into the descriptor tables over many frames, and drawing part way through that has lost
    ///     the device (SDT, Hirada Estate). Only the jobs of an active reload start this: a session of
    ///     <see cref="ResourceLoadTracker" />, opened by loading a map, a prefab or a model as a whole. A resource
    ///     requested on its own, such as the new mesh or texture of a model whose name was changed, is drawn through
    ///     as before, as are the uploads and descriptor writes of selecting or changing a render filter, as those
    ///     would blank the viewport for a frame each time.
    /// </summary>
    private static bool IsLoading()
    {
        var jobsRunning = ResourceManager.ActiveJobProgress.Count > 0;

        if (jobsRunning && ResourceLoadTracker.HasActiveSession)
        {
            _loadInProgress = true;
            return true;
        }

        if (!_loadInProgress)
        {
            return false;
        }

        // The session has ended, but its jobs can still be finishing, and the device lost came after them, while
        // their uploads were still queued
        _loadInProgress = jobsRunning
                          || LowPriorityBackgroundUploadQueue.Count > 0
                          || LowPriorityBackgroundUploadQueueBackfill.Count > 0
                          || !_asyncTransfersPendingQueue.IsEmpty
                          || _asyncTransfers.Count > 0
                          || GlobalTexturePool.HasPendingDescriptorWrites
                          || GlobalCubeTexturePool.HasPendingDescriptorWrites;

        return _loadInProgress;
    }

    private static string DescribeLoad()
    {
        var materials = MaterialBufferAllocator.GetStats();
        var instances = UniformBufferAllocator.GetStats();
        var bones = BoneBufferAllocator.GetStats();

        return $"  Textures: {GlobalTexturePool.AllocatedTextureCount} of {GlobalTexturePool.TextureCount}\n" +
            $"  Materials: {materials.allocationCount}, {materials.usedSpace / 1024} KiB of {materials.totalSize / 1024} KiB\n" +
            $"  Instances: {instances.allocationCount}, {instances.usedSpace / 1024} KiB of {instances.totalSize / 1024} KiB (starts at 5120 KiB)\n" +
            $"  Bones: {bones.allocationCount}, {bones.usedSpace / 1024} KiB of {bones.totalSize / 1024} KiB\n" +
            $"  Geometry: {GeometryBufferAllocator.TotalVertexFootprint / (1024 * 1024)} MiB vertices, {GeometryBufferAllocator.TotalIndexFootprint / (1024 * 1024)} MiB indices\n" +
            $"  Upload tasks queued: {LowPriorityBackgroundUploadQueue.Count + LowPriorityBackgroundUploadQueueBackfill.Count}\n" +
            $"  Load jobs active: {ResourceManager.ActiveJobProgress.Count}";
    }

    /// <summary>
    ///     The upload tasks waiting to run. Also used to tell when loading has gone idle (ResourceManager).
    /// </summary>
    public static (int highPriority, int lowPriority) GetUploadQueueCounts()
    {
        int high;
        lock (BackgroundUploadQueue)
        {
            high = BackgroundUploadQueue.Count;
        }

        int low;
        lock (LowPriorityQueueLock)
        {
            low = LowPriorityBackgroundUploadQueue.Count + LowPriorityBackgroundUploadQueueBackfill.Count;
        }

        return (high, low);
    }

    // Without a renderer no frame runs these queues, so work added to them would only pile up; it is dropped instead

    public static void AddBackgroundUploadTask(Action<GraphicsDevice, CommandList> action)
    {
        if (!_acceptsWork)
            return;

        lock (BackgroundUploadQueue)
        {
            BackgroundUploadQueue.Enqueue(action);
        }
    }

    public static void AddLowPriorityBackgroundUploadTask(Action<GraphicsDevice, CommandList> action)
    {
        if (!_acceptsWork)
            return;

        lock (LowPriorityQueueLock)
        {
            LowPriorityBackgroundUploadQueueBackfill.Enqueue(action);
        }
    }

    public static void AddAsyncReadback(DeviceBuffer dest, DeviceBuffer source, Action<GraphicsDevice> onFinished)
    {
        if (!_acceptsWork)
            return;

        lock (_readbackQueue)
        {
            _readbackQueue.Enqueue((dest, source, onFinished));
        }
    }

    public static void AddAsyncTransfer(DeviceBuffer dest,
        DeviceBuffer source,
        VkAccessFlags2 dstAccessFlags,
        Action<GraphicsDevice> onFinished)
    {
        if (!_acceptsWork)
            return;

        _asyncTransfersPendingQueue.Enqueue((dest, source, dstAccessFlags, onFinished));
    }

    private static int _failedWorkItemsLogged;

    private static void RunWorkItem(Action<GraphicsDevice, CommandList> action, CommandList cl)
    {
        try
        {
            action?.Invoke(Device, cl);
        }
        catch (Exception e)
        {
            // Only the first few are logged, as a task that fails every frame would flood the log
            if (_failedWorkItemsLogged++ < 10)
            {
                Smithbox.LogError(typeof(SceneRenderer), $"Background render task failed: {action?.Method.DeclaringType?.FullName}.{action?.Method.Name}", e);
            }
        }
    }

    public static Fence Frame(CommandList drawCommandList, bool backgroundOnly)
    {
        if (!IsInitialized)
            return null;

        var sw = Stopwatch.StartNew();
        Profiler.___tracy_c_zone_context ctx = Profiler.TracyCZoneN(1, "RenderQueue::Frame");
        CommandList mainCommandList = Factory.CreateCommandList(QueueType.Graphics);
        mainCommandList.Name = "Render";

        Profiler.___tracy_c_zone_context ctx2 = Profiler.TracyCZoneN(1, "RenderQueue::Frame Background work");
        Queue<Action<GraphicsDevice, CommandList>> work;
        var cleanTexPool = false;
        var cleanCubeTexPool = false;
        var cleanVolumeTexPool = false;
        lock (BackgroundUploadQueue)
        {
            Profiler.___tracy_c_zone_context ctx3 = Profiler.TracyCZoneN(1, "Regenerate descriptor tables");
            if (GlobalTexturePool.DescriptorTableDirty)
            {
                GlobalTexturePool.RegenerateDescriptorTables();
                cleanTexPool = true;
            }

            if (GlobalCubeTexturePool.DescriptorTableDirty)
            {
                GlobalCubeTexturePool.RegenerateDescriptorTables();
                cleanCubeTexPool = true;
            }

            // Its descriptors are written by the cube pool's update above, which shares its set
            if (GlobalVolumeTexturePool.DescriptorTableDirty)
            {
                cleanVolumeTexPool = true;
            }

            Profiler.TracyCZoneEnd(ctx3);

            work = new Queue<Action<GraphicsDevice, CommandList>>(BackgroundUploadQueue);
            BackgroundUploadQueue.Clear();
        }

        var workitems = work.Count();
        Profiler.___tracy_c_zone_context ctx4 = Profiler.TracyCZoneN(1, $@"Perform {workitems} background work items");
        // The queue has already been cleared, so a task that throws must not stop the rest of it running,
        // or the uploads and descriptor updates after it are lost
        while (work.Count() > 0)
        {
            RunWorkItem(work.Dequeue(), mainCommandList);
            //work.Dequeue().Invoke(Device, drawCommandList);
        }

        Profiler.TracyCZoneEnd(ctx4);


        // If there's no work swap to the backfill queue to try and find work
        // Checked under the lock too: the backfill queue's count is changed by the producers
        lock (LowPriorityQueueLock)
        {
            if (LowPriorityBackgroundUploadQueue.Count == 0 ||
                LowPriorityBackgroundUploadQueueBackfill.Count > LowPriorityBackgroundUploadQueue.Count)
            {
                (LowPriorityBackgroundUploadQueue, LowPriorityBackgroundUploadQueueBackfill) = (
                    LowPriorityBackgroundUploadQueueBackfill, LowPriorityBackgroundUploadQueue);
            }
        }

        ctx4 = Profiler.TracyCZoneN(1,
            $@"Perform {Math.Min(1000, LowPriorityBackgroundUploadQueue.Count)} low priority background work items");
        var workdone = 0;
        // We will aim to complete the background work in 12 miliseconds to try and maintain at least 30-60 FPS when loading.
        // Outside a load a minimum of 500 items a frame keeps up with the features that queue work every frame. During a
        // load the items are model and texture uploads, hundreds of which took the UI thread for seconds a frame, so only
        // a few must run: the load takes longer, but the UI (another editor, the map list) stays responsive. The scene
        // isn't drawn until the queue is empty (IsLoading), so the slower uploads change nothing on screen.
        var minimumWork = _loadInProgress ? MinimumUploadsWhileLoading : 500;
        while (LowPriorityBackgroundUploadQueue.Count() > 0 && (workdone < minimumWork || sw.ElapsedMilliseconds <= 12))
        {
            RunWorkItem(LowPriorityBackgroundUploadQueue.Dequeue(), mainCommandList);
            workdone++;
        }

        sw.Stop();
        Profiler.TracyCZoneEnd(ctx4);


        ctx4 = Profiler.TracyCZoneN(1, @"Submit background work items");
        Device.SubmitCommands(mainCommandList);
        Profiler.TracyCZoneEnd(ctx4);
        Profiler.TracyCZoneEnd(ctx2);

        ctx2 = Profiler.TracyCZoneN(1, "RenderQueue::Frame Transfer work");
        // Notify finished transfers
        if (_asyncTransfers.Count > 0)
        {
            HashSet<Fence> done = new();
            for (var i = 0; i < _asyncTransfers.Count; i++)
            {
                if (_asyncTransfers[i].Item1.Signaled)
                {
                    done.Add(_asyncTransfers[i].Item1);
                    _asyncTransfers[i].Item2.Invoke(Device);
                    _asyncTransfers.RemoveAt(i);
                    i--;
                }
            }

            foreach (Fence f in done)
            {
                f.Reset();
                _freeTransferFences.Enqueue(f);
            }
        }

        // Initiate async transfers
        if (!_asyncTransfersPendingQueue.IsEmpty)
        {
            // Get a fence
            Fence fence;
            if (_freeTransferFences.Count > 0)
            {
                fence = _freeTransferFences.Dequeue();
            }
            else
            {
                fence = Device.ResourceFactory.CreateFence(false);
            }

            CommandList transferCommandList = Factory.CreateCommandList(QueueType.Transfer);
            transferCommandList.Name = "Transfer";
            var dstFlags = VkAccessFlags2.None;
            while (_asyncTransfersPendingQueue.TryDequeue(
                       out (DeviceBuffer, DeviceBuffer, VkAccessFlags2, Action<GraphicsDevice>) t))
            {
                dstFlags |= t.Item3;
                transferCommandList.CopyBuffer(t.Item2, 0, t.Item1, 0, t.Item1.SizeInBytes);
                _asyncTransfers.Add((fence, t.Item4));
            }

            Device.SubmitCommands(transferCommandList, fence);
        }

        Profiler.TracyCZoneEnd(ctx2);


        if (cleanTexPool)
        {
            GlobalTexturePool.CleanTexturePool();
        }

        if (cleanCubeTexPool)
        {
            GlobalCubeTexturePool.CleanTexturePool();
        }

        if (cleanVolumeTexPool)
        {
            GlobalVolumeTexturePool.CleanTexturePool();
        }

        if (backgroundOnly)
        {
            return null;
        }

        CommandList offscreenCommandList = null;

        SuspendSceneDraws = IsLoading();

        // The queues of pipelines created or disposed since the last frame
        ApplyQueueChanges();

        for (int i = 0; i < RenderQueues.Count; i++)
        {
            var curRq = RenderQueues[i];

            if (curRq.IsOffscreen)
            {
                offscreenCommandList ??= Factory.CreateCommandList(QueueType.Graphics);
                offscreenCommandList.Name = "Offscreen";
                curRq.Execute(offscreenCommandList, _drawFences[_nextBuffer]);
            }
            else
            {
                curRq.Execute(drawCommandList, _drawFences[_nextBuffer]);
            }

            curRq.Clear();
        }

        // Ahead of the draw list, so what was rendered here can be sampled by the UI this frame
        if (offscreenCommandList != null)
        {
            Device.SubmitCommands(offscreenCommandList);
        }

        // Handle readbacks
        ctx2 = Profiler.TracyCZoneN(1, "RenderQueue::Frame Readback work");
        if (_readbackFence.Signaled)
        {
            foreach ((DeviceBuffer, DeviceBuffer, Action<GraphicsDevice>) entry in _readbackPendingQueue)
            {
                entry.Item3.Invoke(Device);
            }

            _readbackPendingQueue.Clear();
            _readbackFence.Reset();
        }

        if (_readbackPendingQueue.Count == 0 && !_readyForReadback)
        {
            lock (_readbackQueue)
            {
                if (_readbackQueue.Count > 0)
                {
                    _readbackPendingQueue =
                        new Queue<(DeviceBuffer, DeviceBuffer, Action<GraphicsDevice>)>(_readbackQueue);
                    _readbackQueue.Clear();
                    if (_readbackPendingQueue.Count > 0)
                    {
                        _readbackPendingFence = _currentBuffer;
                    }

                    _readyForReadback = true;
                }
            }
        }
        else if (_readbackPendingQueue.Count > 0 && _readyForReadback && _readbackPendingFence == _currentBuffer)
        {
            CommandList readbackCommandList = Factory.CreateCommandList(QueueType.Graphics);
            readbackCommandList.Name = "Readback";
            foreach ((DeviceBuffer, DeviceBuffer, Action<GraphicsDevice>) entry in _readbackPendingQueue)
            {
                readbackCommandList.BufferBarrier(entry.Item2,
                    VkPipelineStageFlags2.AllGraphics,
                    VkAccessFlags2.MemoryWrite | VkAccessFlags2.ShaderWrite,
                    VkPipelineStageFlags2.Transfer,
                    VkAccessFlags2.TransferRead);
                readbackCommandList.CopyBuffer(entry.Item2, 0, entry.Item1, 0, entry.Item2.SizeInBytes);
                readbackCommandList.BufferBarrier(entry.Item1,
                    VkPipelineStageFlags2.Transfer,
                    VkAccessFlags2.TransferWrite,
                    VkPipelineStageFlags2.Host,
                    VkAccessFlags2.HostRead);
            }

            _postDrawCommandLists.Add((readbackCommandList, _readbackFence));
            _readyForReadback = false;
            _readbackPendingFence = -1;
        }

        Profiler.TracyCZoneEnd(ctx2);

        ctx2 = Profiler.TracyCZoneN(1, "RenderQueue::Frame Stall waiting for fence");
        _currentBuffer = _nextBuffer;
        Device.WaitForFence(_drawFences[_prevBuffer]);
        _drawFences[_prevBuffer].Reset();
        Profiler.TracyCZoneEnd(ctx2);
        Profiler.TracyCZoneEnd(ctx);
        return _drawFences[_prevBuffer];
    }

    public static void SubmitPostDrawCommandLists()
    {
        foreach ((CommandList, Fence) cl in _postDrawCommandLists)
        {
            if (cl.Item2 != null)
            {
                Device.SubmitCommands(cl.Item1, cl.Item2);
            }
            else
            {
                Device.SubmitCommands(cl.Item1);
            }
        }

        _postDrawCommandLists.Clear();

        // The frame is submitted: the next one records in the slot Frame moved on to
        _recordingSlot = _currentBuffer;
        _frameIndex++;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct IndirectDrawIndexedArgumentsPacked
    {
        public uint IndexCount;
        public uint InstanceCount;
        public uint FirstIndex;
        public int VertexOffset;
        public uint FirstInstance;
    }

    /// <summary>
    /// A class used to hold, encode, and dispatch indirect draw calls.
    /// </summary>
    public class IndirectDrawEncoder
    {
        private const int MAX_BATCH = 1000;
        private const uint INITIAL_CALL_COUNT = 10000;
        private const float GROWTH_FACTOR = 1.5f;

        // The bytes of one draw's arguments, as the buffers are sized (capacity x 20)
        private static readonly uint ArgumentsSize = (uint)Unsafe.SizeOf<IndirectDrawIndexedArgumentsPacked>();

        /// <summary>
        /// If set to true, a fallback that uses direct draw calls instead of
        /// indirect will be used
        /// </summary>
        public static readonly bool UseDirect = false;

        private readonly uint[] _batchCount;
        private readonly BatchInfo[] _batches;

        private IndirectDrawIndexedArgumentsPacked[] _directBuffer;
        private DeviceBuffer _indirectBuffer;
        private IndirectDrawIndexedArgumentsPacked[] _indirectStagingBuffer;

        private uint _currentCapacity;
        private int _renderSet = -1;
        private int _stagingSet;

        // The batch of each set that scene depth is captured ahead of, or -1
        private readonly int[] _depthCaptureBatch = [-1, -1];
        private readonly int[] _colorCaptureBatch = [-1, -1];
        private bool _startNewBatch;

        public IndirectDrawEncoder(uint initialCallCount)
        {
            _currentCapacity = Math.Max(initialCallCount, INITIAL_CALL_COUNT);

            CreateBuffers(_currentCapacity);

            _batches = new BatchInfo[2 * MAX_BATCH];
            _indirectDrawCount = new uint[2];
            _batchCount = new uint[2];
        }

        private void CreateBuffers(uint capacity)
        {
            BufferDescription desc = new(
                capacity * 20,
                VkBufferUsageFlags.IndirectBuffer | VkBufferUsageFlags.TransferDst,
                VmaMemoryUsage.Auto,
                0);
            _indirectBuffer = Factory.CreateBuffer(desc);
            _indirectStagingBuffer = new IndirectDrawIndexedArgumentsPacked[capacity];
            _directBuffer = new IndirectDrawIndexedArgumentsPacked[capacity];
        }

        /// <summary>Releases the GPU buffer once frames in flight are done with it</summary>
        public void Dispose()
        {
            SceneRenderer.DisposeAllAfterFramesInFlight(_indirectBuffer);
            _indirectBuffer = null;
        }

        private void ResizeBuffers(uint newCapacity)
        {
            //Console.WriteLine($"IndirectDrawEncoder: Resizing from {_currentCapacity} to {newCapacity} draw calls");

            var oldIndirectBuffer = _indirectBuffer;
            var oldStagingBuffer = _indirectStagingBuffer;
            var oldDirectBuffer = _directBuffer;

            // Create new larger buffers
            BufferDescription desc = new(
                newCapacity * 20,
                VkBufferUsageFlags.IndirectBuffer | VkBufferUsageFlags.TransferDst | VkBufferUsageFlags.TransferSrc,
                VmaMemoryUsage.Auto,
                0);
            _indirectBuffer = Factory.CreateBuffer(desc);
            _indirectStagingBuffer = new IndirectDrawIndexedArgumentsPacked[newCapacity];
            _directBuffer = new IndirectDrawIndexedArgumentsPacked[newCapacity];

            // Copy existing data from old staging buffer
            if (oldStagingBuffer != null)
            {
                uint copyCount = Math.Min((uint)oldStagingBuffer.Length, newCapacity);
                Array.Copy(oldStagingBuffer, _indirectStagingBuffer, copyCount);
            }

            if (oldDirectBuffer != null)
            {
                uint copyCount = Math.Min((uint)oldDirectBuffer.Length, newCapacity);
                Array.Copy(oldDirectBuffer, _directBuffer, copyCount);
            }

            // Copy GPU buffer contents if needed
            if (oldIndirectBuffer != null)
            {
                SceneRenderer.AddBackgroundUploadTask((device, cl) =>
                {
                    uint bytesToCopy = Math.Min(oldIndirectBuffer.SizeInBytes, _indirectBuffer.SizeInBytes);
                    cl.CopyBuffer(oldIndirectBuffer, 0, _indirectBuffer, 0, bytesToCopy);

                    cl.Barrier(
                        VkPipelineStageFlags2.Transfer,
                        VkAccessFlags2.TransferWrite,
                        VkPipelineStageFlags2.DrawIndirect,
                        VkAccessFlags2.IndirectCommandRead);

                    // Dispose old buffer after copy
                    SceneRenderer.AddBackgroundUploadTask((d, c) =>
                    {
                        oldIndirectBuffer.Dispose();
                    });
                });
            }

            _currentCapacity = newCapacity;
        }

        private readonly uint[] _indirectDrawCount;

        /// <summary>
        ///     Resets the buffer to prepare for a new frame
        /// </summary>
        public void Reset()
        {
            _stagingSet++;
            if (_stagingSet > 1)
            {
                _stagingSet = 0;
            }

            _renderSet++;
            if (_renderSet > 1)
            {
                _renderSet = 0;
            }

            _indirectDrawCount[_stagingSet] = 0;
            _batchCount[_stagingSet] = 0;
            _depthCaptureBatch[_stagingSet] = -1;
            _colorCaptureBatch[_stagingSet] = -1;
            _startNewBatch = false;
        }

        /// <summary>
        ///     Has scene depth captured before the next draw that is added
        /// </summary>
        public void CaptureDepthBeforeNextDraw()
        {
            _depthCaptureBatch[_stagingSet] = (int)_batchCount[_stagingSet];
            _startNewBatch = true;
        }

        /// <summary>
        ///     Has the scene colour copied before the next draw that is added: the first screen effect's
        ///     (<see cref="RenderKey.ScreenEffect" />), so it reads the translucent draws before it too
        /// </summary>
        public void CaptureColorBeforeNextDraw()
        {
            _colorCaptureBatch[_stagingSet] = (int)_batchCount[_stagingSet];
            _startNewBatch = true;
        }

        /// <summary>
        ///     Encodes an instanced draw with all the information needed to batch the calls. For best results,
        ///     draws should be presorted into batches before submission.
        /// </summary>
        /// <param name="args">Indexed draw parameters</param>
        /// <param name="p">The pipeline to use with rendering</param>
        /// <param name="instanceData">Per instance data resource set</param>
        /// <param name="indexf">Format of the indices (16 or 32-bit)</param>
        public void AddDraw(ref IndirectDrawIndexedArgumentsPacked args, int buffer, Pipeline p,
            ResourceSet instanceData, VkIndexType indexf)
        {
            // Check if we need to resize
            if (_indirectDrawCount[_stagingSet] >= _indirectStagingBuffer.Length)
            {
                uint newCapacity = (uint)(_currentCapacity * GROWTH_FACTOR);
                ResizeBuffers(newCapacity);
            }

            if (p == null)
            {
                throw new Exception(LOC.Get("REND_SceneRenderer_Null_Pipeline"));
            }

            if (buffer == -1)
            {
                throw new Exception(LOC.Get("REND_SceneRenderer_Invalid_Buffer_Index"));
            }

            _indirectStagingBuffer[_indirectDrawCount[_stagingSet]] = args;
            _indirectDrawCount[_stagingSet]++;

            // Determine if we need a new batch
            if (_batchCount[_stagingSet] == 0 ||
                _batches[(MAX_BATCH * _stagingSet) + _batchCount[_stagingSet] - 1]._pipeline != p ||
                _batches[(MAX_BATCH * _stagingSet) + _batchCount[_stagingSet] - 1]._objectRS != instanceData ||
                _batches[(MAX_BATCH * _stagingSet) + _batchCount[_stagingSet] - 1]._indexFormat != indexf ||
                _batches[(MAX_BATCH * _stagingSet) + _batchCount[_stagingSet] - 1]._bufferIndex != buffer)
            {
                if (_batchCount[_stagingSet] >= MAX_BATCH)
                {
                    // The draw is already in the buffer, and left there the last batch would draw it with the wrong
                    // pipeline and buffers, so it has to be taken back out
                    _indirectDrawCount[_stagingSet]--;
                    return;
                }

                // Add a new batch
                _batches[(MAX_BATCH * _stagingSet) + _batchCount[_stagingSet]]._bufferIndex = buffer;
                _batches[(MAX_BATCH * _stagingSet) + _batchCount[_stagingSet]]._pipeline = p;
                _batches[(MAX_BATCH * _stagingSet) + _batchCount[_stagingSet]]._objectRS = instanceData;
                _batches[(MAX_BATCH * _stagingSet) + _batchCount[_stagingSet]]._indexFormat = indexf;
                _batches[(MAX_BATCH * _stagingSet) + _batchCount[_stagingSet]]._batchStart =
                    _indirectDrawCount[_stagingSet] - 1;
                _batchCount[_stagingSet]++;
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void AddDraw(ref MeshDrawParametersComponent drawparams, Pipeline pipeline)
        {
            // Check if we need to resize
            if (_indirectDrawCount[_stagingSet] >= _indirectStagingBuffer.Length)
            {
                uint newCapacity = (uint)(_currentCapacity * GROWTH_FACTOR);
                ResizeBuffers(newCapacity);
            }

            if (pipeline == null)
            {
                throw new Exception(LOC.Get("REND_SceneRenderer_Null_Pipeline"));
            }

            if (drawparams._bufferIndex == -1)
            {
                throw new Exception(LOC.Get("REND_SceneRenderer_Invalid_Buffer_Index"));
            }

            ResourceSet objectRS = drawparams._objectBuffer.GetObjectResourceSet(drawparams._objectLayout);

            _indirectStagingBuffer[_indirectDrawCount[_stagingSet]] = drawparams._indirectArgs;
            _indirectDrawCount[_stagingSet]++;

            // Determine if we need a new batch
            if (_batchCount[_stagingSet] == 0 || _startNewBatch ||
                _batches[(MAX_BATCH * _stagingSet) + _batchCount[_stagingSet] - 1]._pipeline != pipeline ||
                _batches[(MAX_BATCH * _stagingSet) + _batchCount[_stagingSet] - 1]._objectRS != objectRS ||
                _batches[(MAX_BATCH * _stagingSet) + _batchCount[_stagingSet] - 1]._indexFormat !=
                drawparams._indexFormat ||
                _batches[(MAX_BATCH * _stagingSet) + _batchCount[_stagingSet] - 1]._bufferIndex !=
                drawparams._bufferIndex)
            {
                if (_batchCount[_stagingSet] >= MAX_BATCH)
                {
                    // The draw is already in the buffer, and left there the last batch would draw it with the wrong
                    // pipeline and buffers, so it has to be taken back out
                    _indirectDrawCount[_stagingSet]--;
                    return;
                }

                _startNewBatch = false;

                // Add a new batch
                _batches[(MAX_BATCH * _stagingSet) + _batchCount[_stagingSet]]._bufferIndex =
                    drawparams._bufferIndex;
                _batches[(MAX_BATCH * _stagingSet) + _batchCount[_stagingSet]]._pipeline = pipeline;
                _batches[(MAX_BATCH * _stagingSet) + _batchCount[_stagingSet]]._objectRS = objectRS;
                _batches[(MAX_BATCH * _stagingSet) + _batchCount[_stagingSet]]._indexFormat =
                    drawparams._indexFormat;
                _batches[(MAX_BATCH * _stagingSet) + _batchCount[_stagingSet]]._batchStart =
                    _indirectDrawCount[_stagingSet] - 1;
                _batchCount[_stagingSet]++;
            }
        }

        public void UpdateBuffer(CommandList cl)
        {
            if (UseDirect)
            {
                Array.Copy(_indirectStagingBuffer, 0, _directBuffer, 0, Math.Min(_directBuffer.Length, _indirectStagingBuffer.Length));
            }
            else
            {
                // Copy the indirect buffer to the gpu. Only the entries a draw can read: those of the set being staged
                // and of the set being drawn (render set -1 has drawn nothing yet). The whole array was copied before,
                // its full capacity (Viewport_Limit_Buffer_Indirect_Draw, 1 MB by default) for every queue every frame,
                // empty ones included. The entries past these keep what was copied before, which no batch reads.
                var count = _indirectDrawCount[_stagingSet];
                if (_renderSet >= 0)
                {
                    count = Math.Max(count, _indirectDrawCount[_renderSet]);
                }

                count = Math.Min(count, (uint)_indirectStagingBuffer.Length);
                var size = count * ArgumentsSize;

                if (size == 0 || _indirectBuffer == null || size > _indirectBuffer.SizeInBytes)
                {
                    return;
                }

                // The copy writes the buffer, so its writes are what the barrier makes visible to the draws; a
                // TransferRead source here let them read older arguments
                cl.UpdateBuffer(_indirectBuffer, 0, ref _indirectStagingBuffer[0], size);
                cl.Barrier(VkPipelineStageFlags2.Transfer,
                    VkAccessFlags2.TransferWrite,
                    VkPipelineStageFlags2.DrawIndirect,
                    VkAccessFlags2.IndirectCommandRead);
            }
        }

        /// <summary>
        ///     Submit the encoded batches as indirect draw calls
        /// </summary>
        /// <param name="cl"></param>
        /// <param name="sceneParams">The scene parameters to draw with, or null for the pipeline's own</param>
        /// <param name="capturesDepth">Whether the queue copies scene depth, which is then done after the last draw
        /// if no transparent draw came to have it done before</param>
        public void SubmitBatches(CommandList cl, SceneRenderPipeline pipeline, ResourceSet sceneParams,
            bool capturesDepth = false, string queueName = null)
        {
            // If renderset is -1, no work has actually been uploaded to the gpu yet
            if (_renderSet == -1)
            {
                return;
            }

            var captured = false;

            // Dispatch indirect calls for each batch
            var c = _batchCount[_renderSet] > 0 ? _batchCount[_renderSet] - 1 : 0;
            for (var i = 0; i < _batchCount[_renderSet]; i++)
            {
                if (i == _depthCaptureBatch[_renderSet])
                {
                    pipeline.CaptureSceneDepth(cl);
                    captured = true;
                }

                // Before the first screen effect (after the depth copy, which a lone screen effect also starts)
                if (i == _colorCaptureBatch[_renderSet])
                {
                    pipeline.CaptureSceneColor(cl);
                }

                cl.SetCheckpoint($"{queueName}: Draw batch {i + 1} of {_batchCount[_renderSet]}: {_batches[(MAX_BATCH * _renderSet) + i]._pipeline.Name}");
                cl.SetPipeline(_batches[(MAX_BATCH * _renderSet) + i]._pipeline);
                pipeline.BindResources(cl, sceneParams);
                cl.SetGraphicsResourceSet(1, _batches[(MAX_BATCH * _renderSet) + i]._objectRS);
                GlobalTexturePool.BindTexturePool(cl, 2);
                GlobalCubeTexturePool.BindTexturePool(cl, 3);
                MaterialBufferAllocator.BindAsResourceSet(cl, 4);
                BoneBufferAllocator.BindAsResourceSet(cl, 7);
                cl.SetGraphicsResourceSet(5, SamplerSet.SamplersSet);

                if (!GeometryBufferAllocator.BindAsVertexBuffer(cl,
                        _batches[(MAX_BATCH * _renderSet) + i]._bufferIndex))
                {
                    continue;
                }

                if (!GeometryBufferAllocator.BindAsIndexBuffer(cl,
                        _batches[(MAX_BATCH * _renderSet) + i]._bufferIndex,
                        _batches[(MAX_BATCH * _renderSet) + i]._indexFormat))
                {
                    continue;
                }

                var count = _indirectDrawCount[_renderSet] - _batches[(MAX_BATCH * _renderSet) + i]._batchStart;
                if (i < _batchCount[_renderSet] - 1)
                {
                    count = _batches[(MAX_BATCH * _renderSet) + i + 1]._batchStart -
                            _batches[(MAX_BATCH * _renderSet) + i]._batchStart;
                }

                if (UseDirect)
                {
                    var start = _batches[(MAX_BATCH * _renderSet) + i]._batchStart;
                    for (var d = start; d < start + count; d++)
                    {
                        cl.DrawIndexed(_directBuffer[d].IndexCount, _directBuffer[d].InstanceCount,
                            _directBuffer[d].FirstIndex,
                            _directBuffer[d].VertexOffset, _directBuffer[d].FirstInstance);
                    }
                }
                else
                {
                    cl.DrawIndexedIndirect(_indirectBuffer, _batches[(MAX_BATCH * _renderSet) + i]._batchStart * 20,
                        count, 20);
                }
            }

            // With nothing transparent the copy is still wanted, for the fog laid over the scene with it
            if (capturesDepth && !captured)
            {
                pipeline.CaptureSceneDepth(cl);
            }
        }

        /// <summary>
        /// Get statistics about the indirect draw encoder
        /// </summary>
        public (uint capacity, uint currentDrawCount, uint currentBatchCount) GetStats()
        {
            return (_currentCapacity, _indirectDrawCount[_stagingSet], _batchCount[_stagingSet]);
        }

        /// <summary>
        ///     All the unique parameters for a batched indirect draw call
        /// </summary>
        private struct BatchInfo
        {
            public Pipeline _pipeline;
            public ResourceSet _objectRS;
            public VkIndexType _indexFormat;
            public uint _batchStart;
            public int _bufferIndex;
        }
    }

    /// <summary>
    ///     Simple interface for various objects that may need to be updated by the renderer.
    ///     Note that the objects will need to be submitted to the renderer every time they
    ///     need to be constructed or updated.
    /// </summary>
    public interface IRendererUpdatable
    {
        /// <summary>
        ///     Called when this object is scheduled on the renderer to create GPU resources and renderables
        /// </summary>
        public void ConstructRenderables(GraphicsDevice gd, CommandList cl, SceneRenderPipeline sp);

        /// <summary>
        ///     Called when the object is scheduled to have renderables updated, but no new renderables
        ///     are added or deleted
        /// </summary>
        public void UpdateRenderables(GraphicsDevice gd, CommandList cl, SceneRenderPipeline sp);

        /// <summary>
        ///     Called when the object is scheduled to destroy renderables under its control
        /// </summary>
        public void DestroyRenderables();
    }

    public class RenderQueue
    {
        public bool PickingEnabled { get; set; }

        /// <summary>
        ///     Records into a command list of its own rather than the draw list. Leaving the swapchain framebuffer
        ///     part way through the draw list and returning to it would discard everything drawn so far, so a queue
        ///     that renders somewhere else has to use this.
        /// </summary>
        public bool IsOffscreen { get; set; }

        /// <summary>
        ///     Takes a copy of scene depth for its transparent draws, which come after all of its opaque ones.
        /// </summary>
        public bool CapturesSceneDepth { get; set; }

        /// <summary>
        ///     Builds its pipeline's light cluster grid before its draws, which read it, see <see cref="LightClusterPass" />
        /// </summary>
        public bool BuildsLightClusters { get; set; }

        /// <summary>
        ///     The scene parameters this queue draws with, in place of its pipeline's: a shadow cascade's view of the
        ///     scene from the sun. Null for the pipeline's own.
        /// </summary>
        public ResourceSet SceneParamSet { get; set; }

        // Number of frames in flight planned for this queue
        private readonly int _bufferCount = 3;

        //private IndirectDrawEncoder DrawEncoder;
        private readonly List<IndirectDrawEncoder> _drawEncoders = new();

        //private CommandList DrawCommandList;
        private readonly List<Fence> _resourcesUpdatedFence = new();
        private readonly GraphicsDevice Device;
        private readonly List<KeyIndex> Indices = new(1000);

        private readonly string Name;
        private readonly List<int> Renderables = new(1000);
        private int _currentBuffer;
        private List<Fence> _drawFence = new();

        private MeshDrawParametersComponent[] _drawParameters;

        private Pipeline[] _pipelines;

        // The wireframe view's pipelines, which take the place of _pipelines where they are set, and the renderables
        // it leaves out; both null while the view is off, see SetDrawParameters
        private Pipeline[] _wireframePipelines;
        private bool[] _hiddenInWireframe;

        private Action<GraphicsDevice, CommandList> PreDrawSetup;

        public RenderQueue(string name, GraphicsDevice device, SceneRenderPipeline pipeline)
        {
            Device = device;
            Pipeline = pipeline;
            _bufferCount = BUFFER_COUNT;
            //DrawCommandList = device.ResourceFactory.CreateCommandList();
            // Create per frame in flight resources
            for (var i = 0; i < _bufferCount; i++)
            {
                _drawEncoders.Add(new IndirectDrawEncoder(RenderSettings.Viewport.Viewport_Limit_Buffer_Indirect_Draw));
                _resourcesUpdatedFence.Add(device.ResourceFactory.CreateFence(i != 0));
            }

            Name = name;
        }

        private int _nextBuffer => (_currentBuffer + 1) % _bufferCount;
        private int _prevBuffer => (_currentBuffer - 1 + BUFFER_COUNT) % _bufferCount;

        public SceneRenderPipeline Pipeline { get; }

        public int Count => Renderables.Count;

        public float CPURenderTime { get; private set; }

        public void SetPredrawSetupAction(Action<GraphicsDevice, CommandList> setup)
        {
            PreDrawSetup = setup;
        }

        /// <summary>
        ///     Releases the queue's draw buffers and fences once frames in flight are done with them. Called by
        ///     <see cref="UnregisterRenderQueue" /> once the queue no longer runs. The scene param set is left to
        ///     whoever made it.
        /// </summary>
        public void Dispose()
        {
            foreach (var encoder in _drawEncoders)
            {
                encoder.Dispose();
            }

            foreach (var fence in _resourcesUpdatedFence)
            {
                SceneRenderer.DisposeAllAfterFramesInFlight(fence);
            }

            Indices.Clear();
            Renderables.Clear();
        }

        public void Clear()
        {
            Indices.Clear();
            Renderables.Clear();
            _drawEncoders[_nextBuffer].Reset();
            _resourcesUpdatedFence[_nextBuffer].Reset();

            _currentBuffer = _nextBuffer;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Add(int item, RenderKey key)
        {
            var index = Renderables.Count;
            Indices.Add(new KeyIndex(key, index));
            Renderables.Add(item);
        }

        /// <summary>
        ///     What the queued renderables are drawn with. In the wireframe view <paramref name="wireframePipelines" />
        ///     takes the place of <paramref name="pipelines" /> where it is set, and the renderables marked in
        ///     <paramref name="hiddenInWireframe" /> aren't drawn; both are null otherwise.
        /// </summary>
        public void SetDrawParameters(MeshDrawParametersComponent[] parameters, Pipeline[] pipelines,
            Pipeline[] wireframePipelines = null, bool[] hiddenInWireframe = null)
        {
            _drawParameters = parameters;
            _pipelines = pipelines;
            _wireframePipelines = wireframePipelines;
            _hiddenInWireframe = hiddenInWireframe;
        }

        private void Sort()
        {
            Indices.Sort();
        }

        public void Execute(CommandList drawCommandList, Fence lastOutstandingDrawFence)
        {
            if (_drawParameters == null)
            {
                return;
            }

            var watch = Stopwatch.StartNew();

            // Build draws for current frame and kick off a buffer update
            Profiler.___tracy_c_zone_context ctx = Profiler.TracyCZoneN(1, "RenderQueue::Execute Sort");
            Sort();
            Profiler.TracyCZoneEnd(ctx);

            ctx = Profiler.TracyCZoneN(1, "RenderQueue::Execute pre-draw");
            CommandList resourceUpdateCommandList = Factory.CreateCommandList(QueueType.Graphics);
            resourceUpdateCommandList.Name = "ResourceUpdate";
            // Ahead of the setup, which binds the framebuffer the draws go to: the build runs outside it
            if (BuildsLightClusters)
            {
                Pipeline?.LightClusters.Dispatch(Device, drawCommandList);
            }

            // The volumetric fog's fill, ahead of the setup too, so the depth copy after the opaque draws is all that
            // ends the scene's render pass; its draw stays there
            if (CapturesSceneDepth)
            {
                Pipeline?.Fog.Build(Device, drawCommandList, Pipeline);

                // What is encoded below is drawn the next frame, and what the last frame encoded is drawn now
                Pipeline?.AdvanceGlow(!SuspendSceneDraws);
            }

            resourceUpdateCommandList.PushDebugGroup($@"{Name}: Update resources");
            PreDrawSetup.Invoke(Device, drawCommandList);
            resourceUpdateCommandList.PopDebugGroup();
            Profiler.TracyCZoneEnd(ctx);

            ctx = Profiler.TracyCZoneN(1, "RenderQueue::Execute encode draws");
            var captureDepth = CapturesSceneDepth;
            var captureColor = CapturesSceneDepth;

            // While loading nothing is put in the queue, though its setup above still runs, so its targets are
            // cleared as usual. The draws are submitted a frame after they are encoded, so the first frame after
            // loading is still empty.
            if (SuspendSceneDraws)
            {
                Indices.Clear();
            }

            foreach (KeyIndex obj in Indices)
            {
                if (captureDepth && obj.Key.Value >= RenderKey.BackToFrontStart)
                {
                    captureDepth = false;
                    _drawEncoders[_nextBuffer].CaptureDepthBeforeNextDraw();
                }

                if (captureColor && obj.Key.Value == RenderKey.ScreenEffect)
                {
                    captureColor = false;
                    _drawEncoders[_nextBuffer].CaptureColorBeforeNextDraw();
                }

                var o = Renderables[obj.ItemIndex];
                Pipeline pipeline = _pipelines[o];

                if (_wireframePipelines != null)
                {
                    if (_hiddenInWireframe[o])
                    {
                        continue;
                    }

                    pipeline = _wireframePipelines[o] ?? pipeline;
                }

                // The renderables were put in the queue before this frame's upload tasks ran, and a construction among
                // them can free a slot and give it to another renderable. A mesh rebuilt with its selection outline
                // swaps slots with the outline, which has no shadow or depth pipeline, so a shadow or depth queue can
                // hold a slot whose pipeline is now null. It is left out for this frame; the next submission is right.
                if (pipeline == null)
                {
                    continue;
                }

                _drawEncoders[_nextBuffer].AddDraw(ref _drawParameters[o], pipeline);
            }

            Profiler.TracyCZoneEnd(ctx);

            ctx = Profiler.TracyCZoneN(1, "RenderQueue::Execute waiting for fence (stall)");
            Device.WaitForFence(lastOutstandingDrawFence);
            Profiler.TracyCZoneEnd(ctx);

            ctx = Profiler.TracyCZoneN(1, "RenderQueue::Execute update indirect buffer");
            resourceUpdateCommandList.PushDebugGroup($@"{Name}: Indirect buffer update");
            _drawEncoders[_currentBuffer].UpdateBuffer(resourceUpdateCommandList);
            resourceUpdateCommandList.PopDebugGroup();
            Device.SubmitCommands(resourceUpdateCommandList, _resourcesUpdatedFence[_currentBuffer]);
            Profiler.TracyCZoneEnd(ctx);

            // Wait on the last outstanding frame in flight and submit the draws
            //Device.WaitForFence(_resourcesUpdatedFence[_nextBuffer], ulong.MaxValue - 1);
            ctx = Profiler.TracyCZoneN(1, "RenderQueue::Execute submit draw");
            drawCommandList.PushDebugGroup($@"{Name}: Draw");
            // The draws encoded the frame before are dropped too while loading, so none is drawn part way through it
            if (!SuspendSceneDraws)
            {
                _drawEncoders[_currentBuffer].SubmitBatches(drawCommandList, Pipeline, SceneParamSet, CapturesSceneDepth, Name);
            }
            drawCommandList.PopDebugGroup();
            Profiler.TracyCZoneEnd(ctx);
            watch.Stop();
            CPURenderTime = (float)(watch.ElapsedTicks / (double)Stopwatch.Frequency * 1000.0);

            PickingEnabled = false;
        }
        public void RequestPicking()
        {
            PickingEnabled = true;
        }

        internal void ClearPicking()
        {
            PickingEnabled = false;
        }

        private struct KeyIndex : IComparable<KeyIndex>, IComparable
        {
            public RenderKey Key { get; }
            public int ItemIndex { get; }

            public KeyIndex(RenderKey key, int itemIndex)
            {
                Key = key;
                ItemIndex = itemIndex;
            }

            public int CompareTo(object obj)
            {
                return ((IComparable)Key).CompareTo(obj);
            }

            public int CompareTo(KeyIndex other)
            {
                return Key.CompareTo(other.Key);
            }

            public override string ToString()
            {
                return string.Format("Index:{0}, Key:{1}", ItemIndex, Key);
            }
        }
    }
}
