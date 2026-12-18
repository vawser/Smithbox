using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Vortice.Vulkan;
using static Vortice.Vulkan.Vulkan;
using static Veldrid.VulkanUtil;

namespace Veldrid
{
    public enum QueueType : int
    {
        Graphics = 0,
        Compute = 1,
        Transfer = 2,
        QueueTypeCount = 3,
    }
    
    /// <summary>
    /// Represents an abstract graphics device, capable of creating device resources and executing commands.
    /// </summary>
    public unsafe class GraphicsDevice : IDisposable
    {
        private static readonly FixedUtf8String s_name = "Smithbox";
        private static readonly Lazy<bool> s_isSupported = new Lazy<bool>(CheckIsSupported, isThreadSafe: true);
        
        private readonly object _deferredDisposalLock = new object();
        private readonly List<IDisposable> _disposables = new List<IDisposable>();
        private Sampler _aniso4xSampler;
        
        private VkInstance _instance;
        private VkPhysicalDevice _physicalDevice;
        private VmaAllocator _vmaAllocator;
        private VkPhysicalDeviceProperties _physicalDeviceProperties;
        private VkPhysicalDeviceFeatures _physicalDeviceFeatures;
        private VkPhysicalDeviceVulkan11Features _physicalDeviceFeatures11;
        private VkPhysicalDeviceVulkan12Features _physicalDeviceFeatures12;
        private VkPhysicalDeviceVulkan13Features _physicalDeviceFeatures13;
        // Vulkan 1.2 device (e.g. Mesa Dozen on WSL2): synchronization2 and dynamic rendering come from their KHR extensions,
        // the KHR entry points are used and maintenance4 (unused here) is not required
        internal static bool UseKhr13;
        private VkPhysicalDeviceMemoryProperties _physicalDeviceMemProperties;
        private VkDevice _device;
        
        private uint[] _queueFamilyIndices;
        private uint[] _queueIndices;
        private VkQueue[] _queues;
        
        private readonly object _submitLock = new object();
        private VkDebugUtilsMessengerEXT _debugMessengerHandle = VkDebugUtilsMessengerEXT.Null;
        // Address binding reports (VK_EXT_device_address_binding_report) for the device lost report, in every build
        private VkDebugUtilsMessengerEXT _addressBindingMessenger = VkDebugUtilsMessengerEXT.Null;
        private bool _debugUtilsAvailable;
        private bool _debugLabelEnabled;
        
        private readonly ConcurrentDictionary<VkFormat, VkFilter> _filters = new ConcurrentDictionary<VkFormat, VkFilter>();
        private readonly BackendInfoVulkan _vulkanInfo;

        private const int SharedCommandPoolCount = 4;
        private VkDescriptorPoolManager _descriptorPoolManager;
        private bool _standardValidationSupported;
        private bool _standardClipYDirection;
        private vkGetBufferMemoryRequirements2_t _getBufferMemoryRequirements2;
        private vkGetImageMemoryRequirements2_t _getImageMemoryRequirements2;
        private vkCreateMetalSurfaceEXT_t _createMetalSurfaceEXT;

        // Staging Resources
        private const uint MinStagingBufferSize = 64;
        private const uint MaxStagingBufferSize = 512;

        private readonly object _stagingResourcesLock = new object();

        // Object pools
        private readonly ObjectPool<CommandList> _commandListPool = new ObjectPool<CommandList>(20);

        // Resource pools
        private BufferPool _stagingPool;

        // Long running async transfers
        private object _asyncTransferCommandListLock = new object();
        private CommandBufferPool _asyncTransferCommandListPool;
        private int _activeAsyncTransferCommandListCount = 0;
        
        internal VkInstance Instance => _instance;
        internal VkDevice Device => _device;
        internal VkPhysicalDevice PhysicalDevice => _physicalDevice;
        internal VkPhysicalDeviceMemoryProperties PhysicalDeviceMemProperties => _physicalDeviceMemProperties;
        internal VmaAllocator Allocator => _vmaAllocator;
        internal VkDescriptorPoolManager DescriptorPoolManager => _descriptorPoolManager;
        internal bool DebugLabelsEnabled => _debugLabelEnabled;

        private DeviceLostDiagnostics _deviceLostDiagnostics;
        internal DeviceLostDiagnostics DeviceLostDiagnostics => _deviceLostDiagnostics;

        /// <summary>
        /// Waits for each submission to finish before returning. Very slow, for pinning a device lost to the submission that
        /// caused it: the crash then happens inside that submission, and the checkpoints are exact.
        /// </summary>
        public static bool WaitAfterEachSubmit { get; set; }

        private long _frameNumber;

        /// <summary>The number of frames begun so far</summary>
        internal long FrameNumber => Interlocked.Read(ref _frameNumber);

        /// <summary>
        /// Describes what the application was doing, for the report of a lost device.
        /// </summary>
        public static Func<string> DeviceLostContext { get; set; }
        public vkCreateMetalSurfaceEXT_t CreateMetalSurfaceEXT => _createMetalSurfaceEXT;

        private readonly object _submittedFencesLock = new();
        private readonly ConcurrentQueue<VkFence> _availableSubmissionFences = new();
        private readonly Swapchain _mainSwapchain;

        private readonly List<FixedUtf8String> _surfaceExtensions = new();
        

        internal record struct BufferInfo(VkBuffer Buffer, VmaAllocation Allocation);
        internal record struct ImageInfo(VkImage Image, VmaAllocation Allocation);
        internal record struct DescriptorSetInfo(DescriptorAllocationToken Token, DescriptorResourceCounts Counts);
        
        internal struct PerFrameData
        {
            // Command pools are externally synchronized in Vulkan (allocation and recording both draw on the pool),
            // and command lists are taken from any thread (e.g. UpdateBuffer while a viewport is built in the
            // background), so each thread gets its own set of pools for each frame, one per queue type
            public ConcurrentDictionary<int, CommandBufferPool[]> CommandBufferPools;
            public List<BufferPool.Block> StagingBlocks;
            public BufferPool.Block DeviceStagingBlock;
            
            // Resource destruction lists
            public List<BufferInfo> DestroyedBuffers;
            public List<ImageInfo> DestroyedImages;
            public List<VkImageView> DestroyedImageViews;
            public List<DescriptorSetInfo> DestroyedDescriptorSets;
            public List<VkPipeline> DestroyedPipelines;

            public List<VkFence> WaitFences;

            public PerFrameData(GraphicsDevice device, int index)
            {
                CommandBufferPools = new ConcurrentDictionary<int, CommandBufferPool[]>();
                StagingBlocks = new List<BufferPool.Block>();
                DeviceStagingBlock = null;

                DestroyedBuffers = new List<BufferInfo>();
                DestroyedImages = new List<ImageInfo>();
                DestroyedImageViews = new List<VkImageView>();
                DestroyedDescriptorSets = new List<DescriptorSetInfo>();
                DestroyedPipelines = new List<VkPipeline>();

                WaitFences = new List<VkFence>();
            }

            public void Reset(GraphicsDevice device)
            {
                // Wait for all command lists associated with this frame index to have finished
                if (WaitFences.Count > 0)
                {
                    VkFence* fences = stackalloc VkFence[WaitFences.Count];
                    for (int i = 0; i < WaitFences.Count; i++)
                        fences[i] = WaitFences[i];
                    CheckDeviceLost(vkWaitForFences(device._device, (uint)WaitFences.Count, fences, VkBool32.True, UInt64.MaxValue));
                    vkResetFences(device._device, (uint)WaitFences.Count, fences);
                    foreach (var fence in WaitFences)
                        device._availableSubmissionFences.Enqueue(fence);
                    WaitFences.Clear();
                }

                foreach (var pools in CommandBufferPools.Values)
                {
                    foreach (var pool in pools)
                        pool.Reset();
                }

                foreach (var block in StagingBlocks)
                {
                    device._stagingPool.RecycleBlock(block);
                }
                StagingBlocks.Clear();
                DeviceStagingBlock = null;
                
                foreach (var b in DestroyedBuffers)
                    Vma.vmaDestroyBuffer(device._vmaAllocator, b.Buffer, b.Allocation);
                DestroyedBuffers.Clear();
                foreach (var i in DestroyedImages)
                    Vma.vmaDestroyImage(device._vmaAllocator, i.Image, i.Allocation);
                DestroyedImages.Clear();
                foreach (var i in DestroyedImageViews)
                    vkDestroyImageView(device._device, i);
                DestroyedImageViews.Clear();
                foreach (var s in DestroyedDescriptorSets)
                    device._descriptorPoolManager.Free(s.Token, s.Counts);
                DestroyedDescriptorSets.Clear();
                foreach (var p in DestroyedPipelines)
                    vkDestroyPipeline(device._device, p);
                DestroyedPipelines.Clear();
            }

            public void Destroy(GraphicsDevice device)
            {
                foreach (var pools in CommandBufferPools.Values)
                {
                    foreach (var pool in pools)
                        pool.Dispose();
                }
                CommandBufferPools.Clear();
            }

            public CommandBufferPool GetThreadPool(GraphicsDevice device, QueueType type)
            {
                var pools = CommandBufferPools.GetOrAdd(Environment.CurrentManagedThreadId, static (_, d) =>
                {
                    var created = new CommandBufferPool[(int)QueueType.QueueTypeCount];
                    for (int i = 0; i < created.Length; i++)
                        created[i] = new CommandBufferPool(d, d._queueFamilyIndices[i]);
                    return created;
                }, device);
                return pools[(int)type];
            }
        }

        private const int MaxFramesInFlight = 3;
        private readonly List<PerFrameData> _perFrameData = new();
        private int _currentFrame = 0;
        
        internal GraphicsDevice(GraphicsDeviceOptions options, SwapchainDescription? scDesc)
            : this(options, scDesc, new VulkanDeviceOptions()) { }

        internal GraphicsDevice(GraphicsDeviceOptions options, SwapchainDescription? scDesc, VulkanDeviceOptions vkOptions)
        {
            CreateInstance(options.Debug, vkOptions);

            VkSurfaceKHR surface = VkSurfaceKHR.Null;
            if (scDesc != null)
            {
                surface = VkSurfaceUtil.CreateSurface(this, _instance, scDesc.Value.Source);
            }

            CreatePhysicalDevice(surface);
            CreateLogicalDevice(surface, options.PreferStandardClipSpaceYDirection, vkOptions);

            var allocatorInfo = new VmaAllocatorCreateInfo
            {
                physicalDevice = _physicalDevice,
                device = _device,
                instance = _instance,
                vulkanApiVersion = UseKhr13 ? VkVersion.Version_1_2 : VkVersion.Version_1_3
            };
            var result = Vma.vmaCreateAllocator(&allocatorInfo, out _vmaAllocator);
            CheckResult(result);

            Features = new GraphicsDeviceFeatures(
                computeShader: true,
                geometryShader: _physicalDeviceFeatures.geometryShader,
                tessellationShaders: _physicalDeviceFeatures.tessellationShader,
                multipleViewports: _physicalDeviceFeatures.multiViewport,
                samplerLodBias: true,
                drawBaseVertex: true,
                drawBaseInstance: true,
                drawIndirect: true,
                drawIndirectBaseInstance: _physicalDeviceFeatures.drawIndirectFirstInstance,
                fillModeWireframe: _physicalDeviceFeatures.fillModeNonSolid,
                samplerAnisotropy: _physicalDeviceFeatures.samplerAnisotropy,
                depthClipDisable: _physicalDeviceFeatures.depthClamp,
                texture1D: true,
                independentBlend: _physicalDeviceFeatures.independentBlend,
                structuredBuffer: true,
                subsetTextureView: true,
                commandListDebugMarkers: _debugLabelEnabled,
                bufferRangeBinding: true);

            // Internal resources and allocators
            _asyncTransferCommandListPool = new CommandBufferPool(this, _queueFamilyIndices[(int)QueueType.Transfer]);
            _stagingPool = new BufferPool(this, 16 * 1024, 16, VkBufferUsageFlags.TransferSrc, false);
            for (int i = 0; i < MaxFramesInFlight; i++)
            {
                _perFrameData.Add(new PerFrameData(this, i));
            }
            
            ResourceFactory = new ResourceFactory(this);

            if (scDesc != null)
            {
                SwapchainDescription desc = scDesc.Value;
                _mainSwapchain = new Swapchain(this, ref desc, surface);
            }

            CreateDescriptorPool();

            _vulkanInfo = new BackendInfoVulkan(this);

            PostDeviceCreated();
        }
        
        internal GraphicsDevice() { }

        /// <summary>
        /// Gets a value identifying whether texture coordinates begin in the top left corner of a Texture.
        /// If true, (0, 0) refers to the top-left texel of a Texture. If false, (0, 0) refers to the bottom-left 
        /// texel of a Texture. This property is useful for determining how the output of a Framebuffer should be sampled.
        /// </summary>
        public bool IsUvOriginTopLeft => true;

        /// <summary>
        /// Gets a value indicating whether this device's depth values range from 0 to 1.
        /// If false, depth values instead range from -1 to 1.
        /// </summary>
        public bool IsDepthRangeZeroToOne => true;

        /// <summary>
        /// Gets a value indicating whether this device's clip space Y values increase from top (-1) to bottom (1).
        /// If false, clip space Y values instead increase from bottom (-1) to top (1).
        /// </summary>
        public bool IsClipSpaceYInverted => !_standardClipYDirection;

        /// <summary>
        /// Gets the <see cref="ResourceFactory"/> controlled by this instance.
        /// </summary>
        public ResourceFactory ResourceFactory { get; }

        /// <summary>
        /// Retrieves the main Swapchain for this device. This property is only valid if the device was created with a main
        /// Swapchain, and will return null otherwise.
        /// </summary>
        public Swapchain MainSwapchain => _mainSwapchain;

        /// <summary>
        /// Gets a <see cref="GraphicsDeviceFeatures"/> which enumerates the optional features supported by this instance.
        /// </summary>
        public GraphicsDeviceFeatures Features { get; }

        /// <summary>
        /// Gets or sets whether the main Swapchain's <see cref="SwapBuffers()"/> should be synchronized to the window system's
        /// vertical refresh rate.
        /// This is equivalent to <see cref="MainSwapchain"/>.<see cref="Swapchain.SyncToVerticalBlank"/>.
        /// This property cannot be set if this GraphicsDevice was created without a main Swapchain.
        /// </summary>
        public virtual bool SyncToVerticalBlank
        {
            get => MainSwapchain?.SyncToVerticalBlank ?? false;
            set
            {
                if (MainSwapchain == null)
                {
                    throw new VeldridException($"This GraphicsDevice was created without a main Swapchain. This property cannot be set.");
                }

                MainSwapchain.SyncToVerticalBlank = value;
            }
        }

        /// <summary>
        /// The required alignment, in bytes, for uniform buffer offsets. <see cref="DeviceBufferRange.Offset"/> must be a
        /// multiple of this value. When binding a <see cref="ResourceSet"/> to a <see cref="CommandList"/> with an overload
        /// accepting dynamic offsets, each offset must be a multiple of this value.
        /// </summary>
        public uint UniformBufferMinOffsetAlignment => GetUniformBufferMinOffsetAlignmentCore();

        /// <summary>
        /// The required alignment, in bytes, for structured buffer offsets. <see cref="DeviceBufferRange.Offset"/> must be a
        /// multiple of this value. When binding a <see cref="ResourceSet"/> to a <see cref="CommandList"/> with an overload
        /// accepting dynamic offsets, each offset must be a multiple of this value.
        /// </summary>
        public uint StructuredBufferMinOffsetAlignment => GetStructuredBufferMinOffsetAlignmentCore();

        /// <summary>
        /// The largest width or height of a 2D texture this device can create.
        /// </summary>
        public uint MaxTextureDimension2D => _physicalDeviceProperties.limits.maxImageDimension2D;

        internal uint GetUniformBufferMinOffsetAlignmentCore()
            => (uint)_physicalDeviceProperties.limits.minUniformBufferOffsetAlignment;
        internal uint GetStructuredBufferMinOffsetAlignmentCore()
            => (uint)_physicalDeviceProperties.limits.minStorageBufferOffsetAlignment;

        internal BufferPool.Block GetBlock(ulong size, 
            BufferPool pool, 
            List<BufferPool.Block> transfers,
            List<BufferPool.Block> recycle)
        {
            if (size == 0)
                return null;
            
            var block = pool.GetBlock(size);
            block.Reset();
            
            // If block requires staging we need to schedule a transfer
            if (block.RequiresStaging)
                transfers.Add(block);
            
            // Block needs to be scheduled for recycling when the associated frame has been completed
            recycle.Add(block);
            
            return block;
        }

        private object _stagingBlockLock = new object();
        internal BufferPool.Block GetStagingBlock(ulong size)
        {
            lock (_stagingBlockLock)
            {
                return GetBlock(size, _stagingPool, null, _perFrameData[_currentFrame].StagingBlocks);
            }
        }

        private object _destroyBufferLock = new object();
        internal void DestroyBuffer(VkBuffer buffer, VmaAllocation allocation)
        {
            _deviceLostDiagnostics?.NoteDestroy("Buffer", buffer.Handle);
            lock (_destroyBufferLock)
            {
                _perFrameData[_currentFrame].DestroyedBuffers.Add(new BufferInfo(buffer, allocation));
            }
        }

        private object _destroyImageLock = new object();
        internal void DestroyImage(VkImage image, VmaAllocation allocation)
        {
            _deviceLostDiagnostics?.NoteDestroy("Image", image.Handle);
            lock (_destroyImageLock)
            {
                _perFrameData[_currentFrame].DestroyedImages.Add(new ImageInfo(image, allocation));
            }
        }
        
        private object _destroyImageViewLock = new object();
        internal void DestroyImageView(VkImageView view)
        {
            lock (_destroyImageViewLock)
            {
                _perFrameData[_currentFrame].DestroyedImageViews.Add(view);
            }
        }
        
        private object _destroyDescriptorSetLock = new object();
        internal void DestroyDescriptorSet(DescriptorAllocationToken token, DescriptorResourceCounts counts)
        {
            lock (_destroyDescriptorSetLock)
            {
                _perFrameData[_currentFrame].DestroyedDescriptorSets.Add(new DescriptorSetInfo(token, counts));
            }
        }
        
        private object _destroyPipelineLock = new object();
        internal void DestroyPipeline(VkPipeline pipeline)
        {
            lock (_destroyPipelineLock)
            {
                _perFrameData[_currentFrame].DestroyedPipelines.Add(pipeline);
            }
        }
        
        /// <summary>
        /// Begins a new frame, freeing any retired per-frame resources.
        /// </summary>
        public void NextFrame()
        {
            // The next frame's slot is reset before it becomes current. Other threads retire resources into the
            // current slot at any time, and the reset frees everything in its lists straight away, as the work that
            // used them has finished. Were the slot made current first, a resource retired during the reset would
            // be freed at once, while the frame before, which may still be drawing with it, is in flight.
            int next = _currentFrame + 1;
            if (next >= MaxFramesInFlight)
                next = 0;
            _perFrameData[next].Reset(this);
            Volatile.Write(ref _currentFrame, next);
            Interlocked.Increment(ref _frameNumber);
        }
        
        /// <summary>
        /// Submits the given <see cref="CommandList"/> for execution by this device.
        /// Commands submitted in this way may not be completed when this method returns.
        /// Use <see cref="WaitForIdle"/> to wait for all submitted commands to complete.
        /// <see cref="CommandList.End"/> must have been called on <paramref name="commandList"/> for this method to succeed.
        /// </summary>
        /// <param name="commandList">The completed <see cref="CommandList"/> to execute. <see cref="CommandList.End"/> must have
        /// been previously called on this object.</param>
        public void SubmitCommands(CommandList commandList) => SubmitCommandsCore(commandList, null);

        /// <summary>
        /// Submits the given <see cref="CommandList"/> for execution by this device.
        /// Commands submitted in this way may not be completed when this method returns.
        /// Use <see cref="WaitForIdle"/> to wait for all submitted commands to complete.
        /// <see cref="CommandList.End"/> must have been called on <paramref name="commandList"/> for this method to succeed.
        /// </summary>
        /// <param name="commandList">The completed <see cref="CommandList"/> to execute. <see cref="CommandList.End"/> must have
        /// been previously called on this object.</param>
        /// <param name="fence">A <see cref="Fence"/> which will become signaled after this submission fully completes
        /// execution.</param>
        public void SubmitCommands(CommandList commandList, Fence fence) => SubmitCommandsCore(commandList, fence);

        private void SubmitCommandsCore(CommandList cl, Fence fence)
        {
            SubmitCommandList(cl, 0, null, 0, null, fence);
        }

        /// <summary>
        /// Blocks the calling thread until the given <see cref="Fence"/> becomes signaled.
        /// </summary>
        /// <param name="fence">The <see cref="Fence"/> instance to wait on.</param>
        public void WaitForFence(Fence fence)
        {
            if (!WaitForFence(fence, ulong.MaxValue))
            {
                // An unbounded wait that times out means the GPU hung (a driver timeout, as in #567): report it like a lost device
                throw new VeldridException("The operation timed out before the Fence was signaled.\n\n" + DeviceLostReport?.Invoke());
            }
        }

        /// <summary>
        /// Blocks the calling thread until the given <see cref="Fence"/> becomes signaled, or until a time greater than the
        /// given TimeSpan has elapsed.
        /// </summary>
        /// <param name="fence">The <see cref="Fence"/> instance to wait on.</param>
        /// <param name="timeout">A TimeSpan indicating the maximum time to wait on the Fence.</param>
        /// <returns>True if the Fence was signaled. False if the timeout was reached instead.</returns>
        public bool WaitForFence(Fence fence, TimeSpan timeout)
            => WaitForFence(fence, (ulong)timeout.TotalMilliseconds * 1_000_000);
        /// <summary>
        /// Blocks the calling thread until the given <see cref="Fence"/> becomes signaled, or until a time greater than the
        /// given TimeSpan has elapsed.
        /// </summary>
        /// <param name="fence">The <see cref="Fence"/> instance to wait on.</param>
        /// <param name="nanosecondTimeout">A value in nanoseconds, indicating the maximum time to wait on the Fence.</param>
        /// <returns>True if the Fence was signaled. False if the timeout was reached instead.</returns>
        public bool WaitForFence(Fence fence, ulong nanosecondTimeout)
        {
            Vortice.Vulkan.VkFence vkFence = fence.DeviceFence;
            VkResult result = vkWaitForFences(_device, 1, &vkFence, true, nanosecondTimeout);
            CheckDeviceLost(result);
            return result == VkResult.Success;
        }

        /// <summary>
        /// Blocks the calling thread until one or all of the given <see cref="Fence"/> instances have become signaled.
        /// </summary>
        /// <param name="fences">An array of <see cref="Fence"/> objects to wait on.</param>
        /// <param name="waitAll">If true, then this method blocks until all of the given Fences become signaled.
        /// If false, then this method only waits until one of the Fences become signaled.</param>
        public void WaitForFences(Fence[] fences, bool waitAll)
        {
            if (!WaitForFences(fences, waitAll, ulong.MaxValue))
            {
                throw new VeldridException("The operation timed out before the Fence(s) were signaled.\n\n" + DeviceLostReport?.Invoke());
            }
        }

        /// <summary>
        /// Blocks the calling thread until one or all of the given <see cref="Fence"/> instances have become signaled,
        /// or until the given timeout has been reached.
        /// </summary>
        /// <param name="fences">An array of <see cref="Fence"/> objects to wait on.</param>
        /// <param name="waitAll">If true, then this method blocks until all of the given Fences become signaled.
        /// If false, then this method only waits until one of the Fences become signaled.</param>
        /// <param name="timeout">A TimeSpan indicating the maximum time to wait on the Fences.</param>
        /// <returns>True if the Fence was signaled. False if the timeout was reached instead.</returns>
        public bool WaitForFences(Fence[] fences, bool waitAll, TimeSpan timeout)
            => WaitForFences(fences, waitAll, (ulong)timeout.TotalMilliseconds * 1_000_000);

        /// <summary>
        /// Blocks the calling thread until one or all of the given <see cref="Fence"/> instances have become signaled,
        /// or until the given timeout has been reached.
        /// </summary>
        /// <param name="fences">An array of <see cref="Fence"/> objects to wait on.</param>
        /// <param name="waitAll">If true, then this method blocks until all of the given Fences become signaled.
        /// If false, then this method only waits until one of the Fences become signaled.</param>
        /// <param name="nanosecondTimeout">A value in nanoseconds, indicating the maximum time to wait on the Fence.</param>
        /// <returns>True if the Fence was signaled. False if the timeout was reached instead.</returns>
        public bool WaitForFences(Fence[] fences, bool waitAll, ulong nanosecondTimeout)
        {
            int fenceCount = fences.Length;
            VkFence* fencesPtr = stackalloc VkFence[fenceCount];
            for (int i = 0; i < fenceCount; i++)
            {
                fencesPtr[i] = fences[i].DeviceFence;
            }

            VkResult result = vkWaitForFences(_device, (uint)fenceCount, fencesPtr, waitAll, nanosecondTimeout);
            CheckDeviceLost(result);
            return result == VkResult.Success;
        }

        /// <summary>
        /// Resets the given <see cref="Fence"/> to the unsignaled state.
        /// </summary>
        /// <param name="fence">The <see cref="Fence"/> instance to reset.</param>
        public void ResetFence(Fence fence)
        {
            VkFence vkFence = fence.DeviceFence;
            vkResetFences(_device, 1, &vkFence);
        }

        /// <summary>
        /// Swaps the buffers of the main swapchain and presents the rendered image to the screen.
        /// This is equivalent to passing <see cref="MainSwapchain"/> to <see cref="SwapBuffers(Swapchain)"/>.
        /// This method can only be called if this GraphicsDevice was created with a main Swapchain.
        /// </summary>
        public void SwapBuffers()
        {
            if (MainSwapchain == null)
            {
                throw new VeldridException("This GraphicsDevice was created without a main Swapchain, so the requested operation cannot be performed.");
            }

            SwapBuffers(MainSwapchain);
        }

        /// <summary>
        /// Swaps the buffers of the given swapchain.
        /// </summary>
        /// <param name="swapchain">The <see cref="Swapchain"/> to swap and present.</param>
        public void SwapBuffers(Swapchain swapchain) => SwapBuffersCore(swapchain);

        private void SwapBuffersCore(Swapchain swapchain)
        {
            var vkSC = swapchain;
            VkSwapchainKHR deviceSwapchain = vkSC.DeviceSwapchain;
            uint imageIndex = vkSC.ImageIndex;
            var presentInfo = new VkPresentInfoKHR
            {
                swapchainCount = 1,
                pSwapchains = &deviceSwapchain,
                pImageIndices = &imageIndex
            };

            object presentLock = _submitLock;
            lock (presentLock)
            {
                CheckDeviceLost(vkQueuePresentKHR(_queues[(int)QueueType.Graphics], &presentInfo));
                if (vkSC.AcquireNextImage(_device, VkSemaphore.Null, vkSC.ImageAvailableFence))
                {
                    VkFence fence = vkSC.ImageAvailableFence;
                    CheckDeviceLost(vkWaitForFences(_device, 1, &fence, true, ulong.MaxValue));
                    vkResetFences(_device, 1, &fence);
                }
            }
        }

        /// <summary>
        /// Gets a <see cref="Framebuffer"/> object representing the render targets of the main swapchain.
        /// This is equivalent to <see cref="MainSwapchain"/>.<see cref="Swapchain.Framebuffer"/>.
        /// If this GraphicsDevice was created without a main Swapchain, then this returns null.
        /// </summary>
        public Framebuffer SwapchainFramebuffer => MainSwapchain?.Framebuffer;

        /// <summary>
        /// Notifies this instance that the main window has been resized. This causes the <see cref="SwapchainFramebuffer"/> to
        /// be appropriately resized and recreated.
        /// This is equivalent to calling <see cref="MainSwapchain"/>.<see cref="Swapchain.Resize(uint, uint)"/>.
        /// This method can only be called if this GraphicsDevice was created with a main Swapchain.
        /// </summary>
        /// <param name="width">The new width of the main window.</param>
        /// <param name="height">The new height of the main window.</param>
        public void ResizeMainWindow(uint width, uint height)
        {
            if (MainSwapchain == null)
            {
                throw new VeldridException("This GraphicsDevice was created without a main Swapchain, so the requested operation cannot be performed.");
            }

            MainSwapchain.Resize(width, height);
        }

        /// <summary>
        /// A blocking method that returns when all submitted <see cref="CommandList"/> objects have fully completed.
        /// </summary>
        public void WaitForIdle()
        {
            WaitForIdleCore();
            FlushDeferredDisposals();
        }

        private void WaitForIdleCore()
        {
            lock (_submitLock)
            {
                for (int i = 0; i < _perFrameData.Count; i++)
                {
                    NextFrame();
                }
                CheckDeviceLost(vkDeviceWaitIdle(_device));
            }
        }

        /// <summary>
        /// Gets the maximum sample count supported by the given <see cref="PixelFormat"/>.
        /// </summary>
        /// <param name="format">The format to query.</param>
        /// <param name="depthFormat">Whether the format will be used in a depth texture.</param>
        /// <returns>A <see cref="TextureSampleCount"/> value representing the maximum count that a <see cref="Texture"/> of that
        /// format can be created with.</returns>
        public VkSampleCountFlags GetSampleCountLimit(VkFormat format, bool depthFormat)
        {
            VkImageUsageFlags usageFlags = VkImageUsageFlags.Sampled;
            usageFlags |= depthFormat ? VkImageUsageFlags.DepthStencilAttachment : VkImageUsageFlags.ColorAttachment;

            vkGetPhysicalDeviceImageFormatProperties(
                _physicalDevice,
                format,
                VkImageType.Image2D,
                VkImageTiling.Optimal,
                usageFlags,
                VkImageCreateFlags.None,
                out VkImageFormatProperties formatProperties);

            VkSampleCountFlags vkSampleCounts = formatProperties.sampleCounts;
            if ((vkSampleCounts & VkSampleCountFlags.Count32) == VkSampleCountFlags.Count32)
            {
                return VkSampleCountFlags.Count32;
            }
            else if ((vkSampleCounts & VkSampleCountFlags.Count16) == VkSampleCountFlags.Count16)
            {
                return VkSampleCountFlags.Count16;
            }
            else if ((vkSampleCounts & VkSampleCountFlags.Count8) == VkSampleCountFlags.Count8)
            {
                return VkSampleCountFlags.Count8;
            }
            else if ((vkSampleCounts & VkSampleCountFlags.Count4) == VkSampleCountFlags.Count4)
            {
                return VkSampleCountFlags.Count4;
            }
            else if ((vkSampleCounts & VkSampleCountFlags.Count2) == VkSampleCountFlags.Count2)
            {
                return VkSampleCountFlags.Count2;
            }

            return VkSampleCountFlags.Count1;
        }

        /// <summary>
        /// Maps a <see cref="DeviceBuffer"/> or <see cref="Texture"/> into a CPU-accessible data region. For Texture resources, this
        /// overload maps the first subresource.
        /// </summary>
        /// <param name="resource">The <see cref="DeviceBuffer"/> or <see cref="Texture"/> resource to map.</param>
        /// <param name="mode">The <see cref="MapMode"/> to use.</param>
        /// <returns>A <see cref="MappedResource"/> structure describing the mapped data region.</returns>
        public MappedResource Map(MappableResource resource, MapMode mode) => Map(resource, mode, 0);
        /// <summary>
        /// Maps a <see cref="DeviceBuffer"/> or <see cref="Texture"/> into a CPU-accessible data region.
        /// </summary>
        /// <param name="resource">The <see cref="DeviceBuffer"/> or <see cref="Texture"/> resource to map.</param>
        /// <param name="mode">The <see cref="MapMode"/> to use.</param>
        /// <param name="subresource">The subresource to map. Subresources are indexed first by mip slice, then by array layer.
        /// For <see cref="DeviceBuffer"/> resources, this parameter must be 0.</param>
        /// <returns>A <see cref="MappedResource"/> structure describing the mapped data region.</returns>
        public MappedResource Map(MappableResource resource, MapMode mode, uint subresource)
        {
#if VALIDATE_USAGE
            if (resource is DeviceBuffer buffer)
            {
                if ((buffer.MemoryFlags & VkMemoryPropertyFlags.HostVisible) == 0)
                {
                    throw new VeldridException("Buffers must be host visible to be mapped.");
                }
                if (subresource != 0)
                {
                    throw new VeldridException("Subresource must be 0 for Buffer resources.");
                }
                if ((mode == MapMode.Read || mode == MapMode.ReadWrite) && 
                    (buffer.MemoryFlags & VkMemoryPropertyFlags.HostVisible) == 0)
                {
                    throw new VeldridException(
                        $"{nameof(MapMode)}.{nameof(MapMode.Read)} and {nameof(MapMode)}.{nameof(MapMode.ReadWrite)} can only be used on buffers created with host visible mapping");
                }
            }
            else if (resource is Texture tex)
            {
                if ((tex.Tiling & VkImageTiling.Linear) == 0)
                {
                    throw new VeldridException("Texture must have the Staging usage flag to be mapped.");
                }
                if (subresource >= tex.ArrayLayers * tex.MipLevels)
                {
                    throw new VeldridException(
                        "Subresource must be less than the number of subresources in the Texture being mapped.");
                }
            }
#endif

            return MapCore(resource, mode, subresource);
        }

        /// <summary>
        /// </summary>
        /// <param name="resource"></param>
        /// <param name="mode"></param>
        /// <param name="subresource"></param>
        /// <returns></returns>
        protected MappedResource MapCore(MappableResource resource, MapMode mode, uint subresource)
        {
            VmaAllocation allocation = default(VmaAllocation);
            VmaAllocationInfo info = default(VmaAllocationInfo);
            IntPtr mappedPtr = IntPtr.Zero;
            uint sizeInBytes;
            uint offset = 0;
            uint rowPitch = 0;
            uint depthPitch = 0;
            if (resource is DeviceBuffer buffer)
            {
                allocation = buffer.Allocation;
                info = buffer.AllocationInfo;
                sizeInBytes = buffer.SizeInBytes;
            }
            else
            {
                Texture texture = Util.AssertSubtype<MappableResource, Texture>(resource);
                VkSubresourceLayout layout = texture.GetSubresourceLayout(subresource);
                allocation = texture.Allocation;
                info = texture.AllocationInfo;
                sizeInBytes = (uint)layout.size;
                offset = (uint)layout.offset;
                rowPitch = (uint)layout.rowPitch;
                depthPitch = (uint)layout.depthPitch;
            }
            
            if (info.pMappedData != null)
            {
                mappedPtr = (IntPtr)info.pMappedData;
            }
            else
            {
                void* ptr;
                VkResult result = Vma.vmaMapMemory(Allocator, allocation, &ptr);
                CheckResult(result);
                mappedPtr = (IntPtr)ptr;
            }

            byte* dataPtr = (byte*)mappedPtr.ToPointer() + offset;
            return new MappedResource(
                resource,
                mode,
                (IntPtr)dataPtr,
                sizeInBytes,
                subresource,
                rowPitch,
                depthPitch);
        }

        /// <summary>
        /// Maps a <see cref="DeviceBuffer"/> or <see cref="Texture"/> into a CPU-accessible data region, and returns a structured
        /// view over that region. For Texture resources, this overload maps the first subresource.
        /// </summary>
        /// <param name="resource">The <see cref="DeviceBuffer"/> or <see cref="Texture"/> resource to map.</param>
        /// <param name="mode">The <see cref="MapMode"/> to use.</param>
        /// <typeparam name="T">The blittable value type which mapped data is viewed as.</typeparam>
        /// <returns>A <see cref="MappedResource"/> structure describing the mapped data region.</returns>
        public MappedResourceView<T> Map<T>(MappableResource resource, MapMode mode) where T : struct
            => Map<T>(resource, mode, 0);
        /// <summary>
        /// Maps a <see cref="DeviceBuffer"/> or <see cref="Texture"/> into a CPU-accessible data region, and returns a structured
        /// view over that region.
        /// </summary>
        /// <param name="resource">The <see cref="DeviceBuffer"/> or <see cref="Texture"/> resource to map.</param>
        /// <param name="mode">The <see cref="MapMode"/> to use.</param>
        /// <param name="subresource">The subresource to map. Subresources are indexed first by mip slice, then by array layer.</param>
        /// <typeparam name="T">The blittable value type which mapped data is viewed as.</typeparam>
        /// <returns>A <see cref="MappedResource"/> structure describing the mapped data region.</returns>
        public MappedResourceView<T> Map<T>(MappableResource resource, MapMode mode, uint subresource) where T : struct
        {
            MappedResource mappedResource = Map(resource, mode, subresource);
            return new MappedResourceView<T>(mappedResource);
        }

        /// <summary>
        /// Invalidates a previously-mapped data region for the given <see cref="DeviceBuffer"/> or <see cref="Texture"/>.
        /// For <see cref="Texture"/> resources, this unmaps the first subresource.
        /// </summary>
        /// <param name="resource">The resource to unmap.</param>
        public void Unmap(MappableResource resource) => Unmap(resource, 0);
        /// <summary>
        /// Invalidates a previously-mapped data region for the given <see cref="DeviceBuffer"/> or <see cref="Texture"/>.
        /// </summary>
        /// <param name="resource">The resource to unmap.</param>
        /// <param name="subresource">The subresource to unmap. Subresources are indexed first by mip slice, then by array layer.
        /// For <see cref="DeviceBuffer"/> resources, this parameter must be 0.</param>
        public void Unmap(MappableResource resource, uint subresource)
        {
            UnmapCore(resource, subresource);
        }

        /// <summary>
        /// </summary>
        /// <param name="resource"></param>
        /// <param name="subresource"></param>
        protected void UnmapCore(MappableResource resource, uint subresource)
        {
            VmaAllocation allocation = default(VmaAllocation);
            VmaAllocationInfo info = default(VmaAllocationInfo);
            if (resource is DeviceBuffer buffer)
            {
                allocation = buffer.Allocation;
                info = buffer.AllocationInfo;
            }
            else
            {
                Texture tex = Util.AssertSubtype<MappableResource, Texture>(resource);
                allocation = tex.Allocation;
                info = tex.AllocationInfo;
            }

            if (info.pMappedData == null)
            {
                Vma.vmaUnmapMemory(Allocator, allocation);
            }
        }

        /// <summary>
        /// Updates a portion of a <see cref="Texture"/> resource with new data.
        /// </summary>
        /// <param name="texture">The resource to update.</param>
        /// <param name="source">A pointer to the start of the data to upload. This must point to tightly-packed pixel data for
        /// the region specified.</param>
        /// <param name="sizeInBytes">The number of bytes to upload. This value must match the total size of the texture region
        /// specified.</param>
        /// <param name="x">The minimum X value of the updated region.</param>
        /// <param name="y">The minimum Y value of the updated region.</param>
        /// <param name="z">The minimum Z value of the updated region.</param>
        /// <param name="width">The width of the updated region, in texels.</param>
        /// <param name="height">The height of the updated region, in texels.</param>
        /// <param name="depth">The depth of the updated region, in texels.</param>
        /// <param name="mipLevel">The mipmap level to update. Must be less than the total number of mipmaps contained in the
        /// <see cref="Texture"/>.</param>
        /// <param name="arrayLayer">The array layer to update. Must be less than the total array layer count contained in the
        /// <see cref="Texture"/>.</param>
        public void UpdateTexture(
            Texture texture,
            IntPtr source,
            uint sizeInBytes,
            uint x, uint y, uint z,
            uint width, uint height, uint depth,
            uint mipLevel, uint arrayLayer)
        {
#if VALIDATE_USAGE
            ValidateUpdateTextureParameters(texture, sizeInBytes, x, y, z, width, height, depth, mipLevel, arrayLayer);
#endif
            UpdateTextureCore(texture, source, sizeInBytes, x, y, z, width, height, depth, mipLevel, arrayLayer);
        }

        /// <summary>
        /// Updates a portion of a <see cref="Texture"/> resource with new data contained in an array
        /// </summary>
        /// <param name="texture">The resource to update.</param>
        /// <param name="source">An array containing the data to upload. This must contain tightly-packed pixel data for the
        /// region specified.</param>
        /// <param name="x">The minimum X value of the updated region.</param>
        /// <param name="y">The minimum Y value of the updated region.</param>
        /// <param name="z">The minimum Z value of the updated region.</param>
        /// <param name="width">The width of the updated region, in texels.</param>
        /// <param name="height">The height of the updated region, in texels.</param>
        /// <param name="depth">The depth of the updated region, in texels.</param>
        /// <param name="mipLevel">The mipmap level to update. Must be less than the total number of mipmaps contained in the
        /// <see cref="Texture"/>.</param>
        /// <param name="arrayLayer">The array layer to update. Must be less than the total array layer count contained in the
        /// <see cref="Texture"/>.</param>
        public void UpdateTexture<T>(
            Texture texture,
            T[] source,
            uint x, uint y, uint z,
            uint width, uint height, uint depth,
            uint mipLevel, uint arrayLayer) where T : struct
        {
            uint sizeInBytes = (uint)(Unsafe.SizeOf<T>() * source.Length);
#if VALIDATE_USAGE
            ValidateUpdateTextureParameters(texture, sizeInBytes, x, y, z, width, height, depth, mipLevel, arrayLayer);
#endif
            GCHandle gch = GCHandle.Alloc(source, GCHandleType.Pinned);
            UpdateTextureCore(
                texture,
                gch.AddrOfPinnedObject(),
                sizeInBytes,
                x, y, z,
                width, height, depth,
                mipLevel, arrayLayer);
            gch.Free();
        }

        private protected void UpdateTextureCore(
            Texture texture,
            IntPtr source,
            uint sizeInBytes,
            uint x,
            uint y,
            uint z,
            uint width,
            uint height,
            uint depth,
            uint mipLevel,
            uint arrayLayer)
        {
            var vkTex = texture;
            bool isStaging = vkTex.Tiling == VkImageTiling.Linear;
            if (isStaging)
            {
                uint subresource = texture.CalculateSubresource(mipLevel, arrayLayer);
                VkSubresourceLayout layout = vkTex.GetSubresourceLayout(subresource);
                byte* imageBasePtr = (byte*)vkTex.AllocationInfo.pMappedData + layout.offset;

                uint srcRowPitch = FormatHelpers.GetRowPitch(width, texture.Format);
                uint srcDepthPitch = FormatHelpers.GetDepthPitch(srcRowPitch, height, texture.Format);
                Util.CopyTextureRegion(
                    source.ToPointer(),
                    0, 0, 0,
                    srcRowPitch, srcDepthPitch,
                    imageBasePtr,
                    x, y, z,
                    (uint)layout.rowPitch, (uint)layout.depthPitch,
                    width, height, depth,
                    texture.Format);
            }
            else
            {
                Texture stagingTex = GetFreeStagingTexture(width, height, depth, texture.Format);
                UpdateTexture(stagingTex, source, sizeInBytes, 0, 0, 0, width, height, depth, 0, 0);
                var cb = GetCommandList(QueueType.Graphics);
                cb.Name = "TextureUpdate";
                CommandList.CopyTextureCore_VkCommandBuffer(
                    cb.CommandBuffer,
                    stagingTex, 0, 0, 0, 0, 0,
                    texture, x, y, z, mipLevel, arrayLayer,
                    width, height, depth, 1);
                stagingTex.Dispose();
                SubmitCommandsCore(cb, null);
            }
        }

        [Conditional("VALIDATE_USAGE")]
        private static void ValidateUpdateTextureParameters(
            Texture texture,
            uint sizeInBytes,
            uint x, uint y, uint z,
            uint width, uint height, uint depth,
            uint mipLevel, uint arrayLayer)
        {
            if (FormatHelpers.IsCompressedFormat(texture.Format))
            {
                if (x % 4 != 0 || y % 4 != 0 || height % 4 != 0 || width % 4 != 0)
                {
                    Util.GetMipDimensions(texture, mipLevel, out uint mipWidth, out uint mipHeight, out _);
                    if (width != mipWidth && height != mipHeight)
                    {
                        throw new VeldridException($"Updates to block-compressed textures must use a region that is block-size aligned and sized.");
                    }
                }
            }
            uint expectedSize = FormatHelpers.GetRegionSize(width, height, depth, texture.Format);
            if (sizeInBytes < expectedSize)
            {
                throw new VeldridException(
                    $"The data size is less than expected for the given update region. At least {expectedSize} bytes must be provided, but only {sizeInBytes} were.");
            }

            // Compressed textures don't necessarily need to have a Texture.Width and Texture.Height that are a multiple of 4.
            // But the mipdata width and height *does* need to be a multiple of 4.
            uint roundedTextureWidth, roundedTextureHeight;
            if (FormatHelpers.IsCompressedFormat(texture.Format))
            {
                roundedTextureWidth = (texture.Width + 3) / 4 * 4;
                roundedTextureHeight = (texture.Height + 3) / 4 * 4;
            }
            else
            {
                roundedTextureWidth = texture.Width;
                roundedTextureHeight = texture.Height;
            }

            if (x + width > roundedTextureWidth || y + height > roundedTextureHeight || z + depth > texture.Depth)
            {
                throw new VeldridException($"The given region does not fit into the Texture.");
            }

            if (mipLevel >= texture.MipLevels)
            {
                throw new VeldridException(
                    $"{nameof(mipLevel)} ({mipLevel}) must be less than the Texture's mip level count ({texture.MipLevels}).");
            }

            uint effectiveArrayLayers = texture.ArrayLayers;
            if ((texture.CreateFlags & VkImageCreateFlags.CubeCompatible) != 0)
            {
                effectiveArrayLayers *= 6;
            }
            if (arrayLayer >= effectiveArrayLayers)
            {
                throw new VeldridException(
                    $"{nameof(arrayLayer)} ({arrayLayer}) must be less than the Texture's effective array layer count ({effectiveArrayLayers}).");
            }
        }

        internal DeviceBuffer CreateBuffer(uint sizeInBytes, 
            VkBufferUsageFlags usage, 
            VmaMemoryUsage memUsage, 
            VmaAllocationCreateFlags allocationFlags)
        {
            if ((allocationFlags & VmaAllocationCreateFlags.Mapped) != 0 &&
                (allocationFlags & VmaAllocationCreateFlags.HostAccessSequentialWrite) == 0)
                allocationFlags |= VmaAllocationCreateFlags.HostAccessRandom;
            
            var bufferCI = new VkBufferCreateInfo
            {
                size = sizeInBytes,
                usage = usage
            };

            var allocationCI = new VmaAllocationCreateInfo
            {
                flags = allocationFlags,
                usage = memUsage
            };

            VkBuffer buffer;
            VmaAllocation allocation;
            VmaAllocationInfo allocationInfo;
            VkResult result = Vma.vmaCreateBuffer(Allocator, &bufferCI, &allocationCI, out buffer,
                out allocation, &allocationInfo);
            CheckResult(result);

            return new DeviceBuffer(this, usage, buffer, sizeInBytes, allocation, allocationInfo);
        }
        
        /// <summary>
        /// Updates a <see cref="DeviceBuffer"/> region with new data.
        /// This function must be used with a blittable value type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The type of data to upload.</typeparam>
        /// <param name="buffer">The resource to update.</param>
        /// <param name="bufferOffsetInBytes">An offset, in bytes, from the beginning of the <see cref="DeviceBuffer"/> storage, at
        /// which new data will be uploaded.</param>
        /// <param name="source">The value to upload.</param>
        public unsafe void UpdateBuffer<T>(
            DeviceBuffer buffer,
            uint bufferOffsetInBytes,
            T source) where T : struct
        {
            ref byte sourceByteRef = ref Unsafe.AsRef<byte>(Unsafe.AsPointer(ref source));
            fixed (byte* ptr = &sourceByteRef)
            {
                UpdateBuffer(buffer, bufferOffsetInBytes, (IntPtr)ptr, (uint)Unsafe.SizeOf<T>());
            }
        }

        /// <summary>
        /// Updates a <see cref="DeviceBuffer"/> region with new data.
        /// This function must be used with a blittable value type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The type of data to upload.</typeparam>
        /// <param name="buffer">The resource to update.</param>
        /// <param name="bufferOffsetInBytes">An offset, in bytes, from the beginning of the <see cref="DeviceBuffer"/>'s storage, at
        /// which new data will be uploaded.</param>
        /// <param name="source">A reference to the single value to upload.</param>
        public unsafe void UpdateBuffer<T>(
            DeviceBuffer buffer,
            uint bufferOffsetInBytes,
            ref T source) where T : struct
        {
            ref byte sourceByteRef = ref Unsafe.AsRef<byte>(Unsafe.AsPointer(ref source));
            fixed (byte* ptr = &sourceByteRef)
            {
                UpdateBuffer(buffer, bufferOffsetInBytes, (IntPtr)ptr, Util.USizeOf<T>());
            }
        }

        /// <summary>
        /// Updates a <see cref="DeviceBuffer"/> region with new data.
        /// This function must be used with a blittable value type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The type of data to upload.</typeparam>
        /// <param name="buffer">The resource to update.</param>
        /// <param name="bufferOffsetInBytes">An offset, in bytes, from the beginning of the <see cref="DeviceBuffer"/>'s storage, at
        /// which new data will be uploaded.</param>
        /// <param name="source">A reference to the first of a series of values to upload.</param>
        /// <param name="sizeInBytes">The total size of the uploaded data, in bytes.</param>
        public unsafe void UpdateBuffer<T>(
            DeviceBuffer buffer,
            uint bufferOffsetInBytes,
            ref T source,
            uint sizeInBytes) where T : struct
        {
            ref byte sourceByteRef = ref Unsafe.AsRef<byte>(Unsafe.AsPointer(ref source));
            fixed (byte* ptr = &sourceByteRef)
            {
                UpdateBuffer(buffer, bufferOffsetInBytes, (IntPtr)ptr, sizeInBytes);
            }
        }

        /// <summary>
        /// Updates a <see cref="DeviceBuffer"/> region with new data.
        /// This function must be used with a blittable value type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The type of data to upload.</typeparam>
        /// <param name="buffer">The resource to update.</param>
        /// <param name="bufferOffsetInBytes">An offset, in bytes, from the beginning of the <see cref="DeviceBuffer"/>'s storage, at
        /// which new data will be uploaded.</param>
        /// <param name="source">An array containing the data to upload.</param>
        public unsafe void UpdateBuffer<T>(
            DeviceBuffer buffer,
            uint bufferOffsetInBytes,
            T[] source) where T : struct
        {
            GCHandle gch = GCHandle.Alloc(source, GCHandleType.Pinned);
            UpdateBuffer(buffer, bufferOffsetInBytes, gch.AddrOfPinnedObject(), (uint)(Unsafe.SizeOf<T>() * source.Length));
            gch.Free();
        }

        /// <summary>
        /// Updates a <see cref="DeviceBuffer"/> region with new data.
        /// </summary>
        /// <param name="buffer">The resource to update.</param>
        /// <param name="bufferOffsetInBytes">An offset, in bytes, from the beginning of the <see cref="DeviceBuffer"/>'s storage, at
        /// which new data will be uploaded.</param>
        /// <param name="source">A pointer to the start of the data to upload.</param>
        /// <param name="sizeInBytes">The total size of the uploaded data, in bytes.</param>
        public void UpdateBuffer(
            DeviceBuffer buffer,
            uint bufferOffsetInBytes,
            IntPtr source,
            uint sizeInBytes)
        {
            if (bufferOffsetInBytes + sizeInBytes > buffer.SizeInBytes)
            {
                throw new VeldridException(
                    $"The data size given to UpdateBuffer is too large. The given buffer can only hold {buffer.SizeInBytes} total bytes. The requested update would require {bufferOffsetInBytes + sizeInBytes} bytes.");
            }
            UpdateBufferCore(buffer, bufferOffsetInBytes, source, sizeInBytes);
        }

        private void UpdateBufferCore(DeviceBuffer buffer, uint bufferOffsetInBytes, IntPtr source, uint sizeInBytes)
        {
            var vkBuffer = buffer;
            DeviceBuffer copySrcVkBuffer = null;
            IntPtr mappedPtr;
            byte* destPtr;
            ulong srcOffset = 0;
            bool isPersistentMapped = vkBuffer.AllocationInfo.pMappedData != null;
            if (isPersistentMapped)
            {
                mappedPtr = (IntPtr)vkBuffer.AllocationInfo.pMappedData;
                destPtr = (byte*)mappedPtr + bufferOffsetInBytes;
            }
            else
            {
                var allocation = GetStagingAllocation(sizeInBytes);
                copySrcVkBuffer = allocation.Buffer;
                mappedPtr = allocation.Mapped;
                destPtr = (byte*)mappedPtr;
                srcOffset = allocation.Offset;
            }

            Unsafe.CopyBlock(destPtr, source.ToPointer(), sizeInBytes);

            if (!isPersistentMapped)
            {
                // On the graphics queue, between barriers: on the transfer queue (a separate DMA engine on AMD) the copy
                // ran alongside frames reading the buffer, with nothing ordering the two, and the buffer is Exclusive to
                // the graphics family. Here it waits for earlier reads of the range, and later submissions wait for it.
                // See Claude/Documentation/AMD GPU Crash Plan.md §3.4.
                var cb = GetCommandList(QueueType.Graphics);
                cb.Name = "BufferUpdate";

                cb.BufferBarrier(vkBuffer,
                    VkPipelineStageFlags2.AllCommands, VkAccessFlags2.MemoryRead | VkAccessFlags2.MemoryWrite,
                    VkPipelineStageFlags2.Transfer, VkAccessFlags2.TransferWrite,
                    bufferOffsetInBytes, sizeInBytes);

                VkBufferCopy copyRegion = new VkBufferCopy
                {
                    srcOffset = srcOffset,
                    dstOffset = bufferOffsetInBytes,
                    size = sizeInBytes
                };
                vkCmdCopyBuffer(cb.CommandBuffer, copySrcVkBuffer.Buffer, vkBuffer.Buffer, 1, &copyRegion);

                cb.BufferBarrier(vkBuffer,
                    VkPipelineStageFlags2.Transfer, VkAccessFlags2.TransferWrite,
                    VkPipelineStageFlags2.AllCommands, VkAccessFlags2.MemoryRead | VkAccessFlags2.MemoryWrite,
                    bufferOffsetInBytes, sizeInBytes);

                SubmitCommandsCore(cb, null);
            }
        }

        /// <summary>
        /// Gets whether or not the given <see cref="PixelFormat"/>, <see cref="TextureType"/>, and <see cref="TextureUsage"/>
        /// combination is supported by this instance.
        /// </summary>
        /// <param name="format">The PixelFormat to query.</param>
        /// <param name="type">The TextureType to query.</param>
        /// <param name="usage">The TextureUsage to query.</param>
        /// <returns>True if the given combination is supported; false otherwise.</returns>
        public bool GetPixelFormatSupport(
            VkFormat format,
            VkImageType type,
            VkImageUsageFlags usage,
            VkImageTiling tiling)
        {
            return GetPixelFormatSupportCore(format, type, usage, tiling, out _);
        }

        /// <summary>
        /// Gets whether or not the given <see cref="PixelFormat"/>, <see cref="TextureType"/>, and <see cref="TextureUsage"/>
        /// combination is supported by this instance, and also gets the device-specific properties supported by this instance.
        /// </summary>
        /// <param name="format">The PixelFormat to query.</param>
        /// <param name="type">The TextureType to query.</param>
        /// <param name="usage">The TextureUsage to query.</param>
        /// <param name="properties">If the combination is supported, then this parameter describes the limits of a Texture
        /// created using the given combination of attributes.</param>
        /// <returns>True if the given combination is supported; false otherwise. If the combination is supported,
        /// then <paramref name="properties"/> contains the limits supported by this instance.</returns>
        public bool GetPixelFormatSupport(
            VkFormat format,
            VkImageType type,
            VkImageUsageFlags usage,
            VkImageTiling tiling,
            out PixelFormatProperties properties)
        {
            return GetPixelFormatSupportCore(format, type, usage, tiling, out properties);
        }

        private bool GetPixelFormatSupportCore(
            VkFormat format,
            VkImageType type,
            VkImageUsageFlags usage,
            VkImageTiling tiling,
            out PixelFormatProperties properties)
        {
            VkFormat vkFormat = format;
            VkImageType vkType = type;
            VkImageUsageFlags vkUsage = usage;

            VkResult result = vkGetPhysicalDeviceImageFormatProperties(
                _physicalDevice,
                vkFormat,
                vkType,
                tiling,
                vkUsage,
                VkImageCreateFlags.None,
                out VkImageFormatProperties vkProps);

            if (result == VkResult.ErrorFormatNotSupported)
            {
                properties = default(PixelFormatProperties);
                return false;
            }
            CheckResult(result);

            properties = new PixelFormatProperties(
                vkProps.maxExtent.width,
                vkProps.maxExtent.height,
                vkProps.maxExtent.depth,
                vkProps.maxMipLevels,
                vkProps.maxArrayLayers,
                (uint)vkProps.sampleCounts);
            return true;
        }

        /// <summary>
        /// Adds the given object to a deferred disposal list, which will be processed when this GraphicsDevice becomes idle.
        /// This method can be used to safely dispose a device resource which may be in use at the time this method is called,
        /// but which will no longer be in use when the device is idle.
        /// </summary>
        /// <param name="disposable">An object to dispose when this instance becomes idle.</param>
        public void DisposeWhenIdle(IDisposable disposable)
        {
            lock (_deferredDisposalLock)
            {
                _disposables.Add(disposable);
            }
        }

        private void FlushDeferredDisposals()
        {
            lock (_deferredDisposalLock)
            {
                foreach (IDisposable disposable in _disposables)
                {
                    disposable.Dispose();
                }
                _disposables.Clear();
            }
        }

        /// <summary>
        /// Performs API-specific disposal of resources controlled by this instance.
        /// </summary>
        protected void PlatformDispose()
        {
            WaitForIdle();

            _mainSwapchain?.Dispose();
            _stagingPool?.Dispose();

            // Buffers and images are only queued for destruction by Dispose, and freed when their frame comes round
            // again. The wait cycles through every frame, so what the swapchain and staging pool gave up is freed
            // here, before the allocator and the device that own it are destroyed.
            WaitForIdle();

            foreach (PerFrameData frame in _perFrameData)
            {
                frame.Destroy(this);
            }

            _asyncTransferCommandListPool?.Dispose();

            foreach (VkFence fence in _availableSubmissionFences)
            {
                vkDestroyFence(_device, fence, null);
            }

            if (_debugMessengerHandle != VkDebugUtilsMessengerEXT.Null)
            {
                vkDestroyDebugUtilsMessengerEXT(_instance, _debugMessengerHandle, null);
            }

            if (_addressBindingMessenger != VkDebugUtilsMessengerEXT.Null)
            {
                vkDestroyDebugUtilsMessengerEXT(_instance, _addressBindingMessenger, null);
            }

            _deviceLostDiagnostics?.DestroyMarkerBuffer();

            _descriptorPoolManager.DestroyAll();

            Vma.vmaDestroyAllocator(_vmaAllocator);

            VkResult result = vkDeviceWaitIdle(_device);
            CheckResult(result);
            vkDestroyDevice(_device, null);
            vkDestroyInstance(_instance, null);
        }

        /// <summary>
        /// Creates and caches common device resources after device creation completes.
        /// </summary>
        protected void PostDeviceCreated()
        {
            PointSampler = ResourceFactory.CreateSampler(SamplerDescription.Point);
            LinearSampler = ResourceFactory.CreateSampler(SamplerDescription.Linear);
            if (Features.SamplerAnisotropy)
            {
                _aniso4xSampler = ResourceFactory.CreateSampler(SamplerDescription.Aniso4x);
            }
        }

        /// <summary>
        /// Gets a simple point-filtered <see cref="Sampler"/> object owned by this instance.
        /// This object is created with <see cref="SamplerDescription.Point"/>.
        /// </summary>
        public Sampler PointSampler { get; private set; }

        /// <summary>
        /// Gets a simple linear-filtered <see cref="Sampler"/> object owned by this instance.
        /// This object is created with <see cref="SamplerDescription.Linear"/>.
        /// </summary>
        public Sampler LinearSampler { get; private set; }

        /// <summary>
        /// Gets a simple 4x anisotropic-filtered <see cref="Sampler"/> object owned by this instance.
        /// This object is created with <see cref="SamplerDescription.Aniso4x"/>.
        /// This property can only be used when <see cref="GraphicsDeviceFeatures.SamplerAnisotropy"/> is supported.
        /// </summary>
        public Sampler Aniso4xSampler
        {
            get
            {
                if (!Features.SamplerAnisotropy)
                {
                    throw new VeldridException(
                        "GraphicsDevice.Aniso4xSampler cannot be used unless GraphicsDeviceFeatures.SamplerAnisotropy is supported.");
                }

                Debug.Assert(_aniso4xSampler != null);
                return _aniso4xSampler;
            }
        }

        internal CommandList GetCommandList(QueueType type)
        {
            var buffer = _perFrameData[Volatile.Read(ref _currentFrame)].GetThreadPool(this, type).GetCommandBuffer();
            
            var ret = _commandListPool.Get();
            ret.Initialize(this, buffer, type);
            return ret;
        }

        /// <summary>
        /// Gets a command list not tied to a frame's lifetime for async transfers that may last a while
        /// and the user code is responsible for checking for completion.
        /// </summary>
        /// <returns></returns>
        internal CommandList GetAsyncTransferCommandList()
        {
            VkCommandBuffer buffer;
            lock (_asyncTransferCommandListLock)
            {
                buffer = _asyncTransferCommandListPool.GetCommandBuffer();
                _activeAsyncTransferCommandListCount++;
            }

            var ret = _commandListPool.Get();
            ret.Initialize(this, buffer, QueueType.Transfer, true);
            return ret;
        }
        
        private void SubmitCommandList(
            CommandList cl,
            uint waitSemaphoreCount,
            VkSemaphore* waitSemaphoresPtr,
            uint signalSemaphoreCount,
            VkSemaphore* signalSemaphoresPtr,
            Fence fence)
        {
            VkCommandBuffer vkCB = cl.CommandBuffer;
            cl.End();

            bool useExtraFence = fence != null;
            var cbSubmitInfo = new VkCommandBufferSubmitInfo
            {
                commandBuffer = vkCB,
                deviceMask = 0,
            };
            var si = new VkSubmitInfo2
            {
                flags = VkSubmitFlags.None,
                commandBufferInfoCount = 1,
                pCommandBufferInfos = &cbSubmitInfo,
            };

            var queue = _queues[(int)cl.SubmissionQueue];
            var vkFence = VkFence.Null;
            var submissionFence = VkFence.Null;
            if (useExtraFence)
            {
                vkFence = fence.DeviceFence;
                submissionFence = GetFreeSubmissionFence();
            }
            else
            {
                vkFence = GetFreeSubmissionFence();
                submissionFence = vkFence;
            }
            
            lock (_submitLock)
            {
                VkResult result = UseKhr13 ? vkQueueSubmit2KHR(queue, 1, &si, vkFence) : vkQueueSubmit2(queue, 1, &si, vkFence);
                CheckDeviceLost(result);
                CheckResult(result);
                if (WaitAfterEachSubmit)
                {
                    // The device lost then surfaces here, at the submission that caused it
                    CheckDeviceLost(vkQueueWaitIdle(queue));
                }
                if (useExtraFence)
                {
                    result = UseKhr13 ? vkQueueSubmit2KHR(queue, 0, null, submissionFence) : vkQueueSubmit2(queue, 0, null, submissionFence);
                    CheckResult(result);
                }
                _commandListPool.Recycle(cl);
            }

            lock (_submittedFencesLock)
            {
                _perFrameData[_currentFrame].WaitFences.Add(submissionFence);
            }
        }

        private VkFence GetFreeSubmissionFence()
        {
            if (_availableSubmissionFences.TryDequeue(out VkFence availableFence))
            {
                return availableFence;
            }

            VkFenceCreateInfo fenceCI = new VkFenceCreateInfo
            {
            };
            VkFence newFence;
            VkResult result = vkCreateFence(_device, &fenceCI, null, out newFence);
            CheckResult(result);
            return newFence;
        }

        internal void SetResourceName(DeviceResource resource, string name)
        {
            // Kept in every build, to name buffers and images in the device lost report
            if (resource is DeviceBuffer namedBuffer)
                _deviceLostDiagnostics?.NoteName(namedBuffer.Buffer.Handle, name);
            else if (resource is Texture namedTexture)
                _deviceLostDiagnostics?.NoteName(namedTexture.OptimalDeviceImage.Handle, name);

            if (_debugLabelEnabled)
            {
                switch (resource)
                {
                    case DeviceBuffer buffer:
                        SetDebugMarkerName(VkObjectType.Buffer, buffer.Buffer.Handle, name);
                        break;
                    case CommandList commandList:
                        SetDebugMarkerName(
                            VkObjectType.CommandBuffer,
                            (ulong)commandList.CommandBuffer.Handle,
                            string.Format("{0}_CommandBuffer", name));
                        break;
                    case Framebuffer framebuffer:
                        var vkFramebuffer = Util.AssertSubtype<Framebuffer, VkFramebuffer>(framebuffer);
                        SetDebugMarkerName(
                            VkObjectType.Framebuffer,
                            vkFramebuffer.CurrentFramebuffer.Handle,
                            name);
                        break;
                    case Pipeline pipeline:
                        SetDebugMarkerName(VkObjectType.Pipeline, pipeline.DevicePipeline.Handle, name);
                        SetDebugMarkerName(VkObjectType.PipelineLayout, pipeline.PipelineLayout.Handle, name);
                        break;
                    case ResourceLayout resourceLayout:
                        SetDebugMarkerName(
                            VkObjectType.DescriptorSetLayout,
                            resourceLayout.DescriptorSetLayout.Handle,
                            name);
                        break;
                    case ResourceSet resourceSet:
                        SetDebugMarkerName(VkObjectType.DescriptorSet, resourceSet.DescriptorSet.Handle, name);
                        break;
                    case Sampler sampler:
                        SetDebugMarkerName(VkObjectType.Sampler, sampler.DeviceSampler.Handle, name);
                        break;
                    case Shader shader:
                        SetDebugMarkerName(VkObjectType.ShaderModule, shader.ShaderModule.Handle, name);
                        break;
                    case Texture tex:
                        SetDebugMarkerName(VkObjectType.Image, tex.OptimalDeviceImage.Handle, name);
                        break;
                    case TextureView texView:
                        SetDebugMarkerName(VkObjectType.ImageView, texView.ImageView.Handle, name);
                        break;
                    case Fence fence:
                        SetDebugMarkerName(VkObjectType.Fence, fence.DeviceFence.Handle, name);
                        break;
                    case Swapchain sc:
                        SetDebugMarkerName(VkObjectType.SwapchainKHR, sc.DeviceSwapchain.Handle, name);
                        break;
                    default:
                        break;
                }
            }
        }

        private void SetDebugMarkerName(VkObjectType type, ulong handle, string name)
        {
            int byteCount = Encoding.UTF8.GetByteCount(name);
            sbyte* utf8Ptr = stackalloc sbyte[byteCount + 1];
            fixed (char* namePtr = name)
            {
                Encoding.UTF8.GetBytes(namePtr, name.Length, (byte*)utf8Ptr, byteCount);
            }
            utf8Ptr[byteCount] = 0;
            
            var nameInfo = new VkDebugUtilsObjectNameInfoEXT()
            {
                objectType = type,
                objectHandle = handle,
                pObjectName = utf8Ptr
            };
            VkResult result = vkSetDebugUtilsObjectNameEXT(_device, &nameInfo);
            CheckResult(result);
        }

        private void CreateInstance(bool debug, VulkanDeviceOptions options)
        {
            VkResult result = vkInitialize();
            CheckResult(result);
            if (result != VkResult.Success)
            {
                throw new VeldridException(
                    "Vulkan initialization failed. Your GPU may not support Vulkan or you may not have a recent driver.");
            }

            HashSet<string> availableInstanceLayers = new HashSet<string>(EnumerateInstanceLayers());
            HashSet<string> availableInstanceExtensions = new HashSet<string>(GetInstanceExtensions());
            
            var applicationInfo = new VkApplicationInfo
            {
                apiVersion = new VkVersion(1, 3, 0),
                applicationVersion = new VkVersion(1, 0, 0),
                engineVersion = new VkVersion(1, 0, 0),
                pApplicationName = s_name.StringPtr,
                pEngineName = s_name.StringPtr
            };

            var instanceExtensions = new StackList<IntPtr, Size64Bytes>();
            var instanceLayers = new StackList<IntPtr, Size64Bytes>();

            if (availableInstanceExtensions.Contains(CommonStrings.VK_KHR_SURFACE_EXTENSION_NAME))
            {
                _surfaceExtensions.Add(CommonStrings.VK_KHR_SURFACE_EXTENSION_NAME);
            }

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                if (availableInstanceExtensions.Contains(CommonStrings.VK_KHR_WIN32_SURFACE_EXTENSION_NAME))
                {
                    _surfaceExtensions.Add(CommonStrings.VK_KHR_WIN32_SURFACE_EXTENSION_NAME);
                }
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                if (availableInstanceExtensions.Contains(CommonStrings.VK_KHR_ANDROID_SURFACE_EXTENSION_NAME))
                {
                    _surfaceExtensions.Add(CommonStrings.VK_KHR_ANDROID_SURFACE_EXTENSION_NAME);
                }
                if (availableInstanceExtensions.Contains(CommonStrings.VK_KHR_XLIB_SURFACE_EXTENSION_NAME))
                {
                    _surfaceExtensions.Add(CommonStrings.VK_KHR_XLIB_SURFACE_EXTENSION_NAME);
                }
                if (availableInstanceExtensions.Contains(CommonStrings.VK_KHR_WAYLAND_SURFACE_EXTENSION_NAME))
                {
                    _surfaceExtensions.Add(CommonStrings.VK_KHR_WAYLAND_SURFACE_EXTENSION_NAME);
                }
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            {
                if (availableInstanceExtensions.Contains(CommonStrings.VK_EXT_METAL_SURFACE_EXTENSION_NAME))
                {
                    _surfaceExtensions.Add(CommonStrings.VK_EXT_METAL_SURFACE_EXTENSION_NAME);
                }
                else //! Legacy MoltenVK extensions
                {
                    _surfaceExtensions.Add(CommonStrings.VK_MVK_IOS_SURFACE_EXTENSION_NAME);
                    if (availableInstanceExtensions.Contains(CommonStrings.VK_MVK_MACOS_SURFACE_EXTENSION_NAME))
                    {
                        _surfaceExtensions.Add(CommonStrings.VK_MVK_MACOS_SURFACE_EXTENSION_NAME);
                    }
                    if (availableInstanceExtensions.Contains(CommonStrings.VK_MVK_IOS_SURFACE_EXTENSION_NAME))
                    {
                        _surfaceExtensions.Add(CommonStrings.VK_MVK_IOS_SURFACE_EXTENSION_NAME);
                    }
                }
            }

            foreach (var ext in _surfaceExtensions)
            {
                instanceExtensions.Add(ext);
            }

            string[] requestedInstanceExtensions = options.InstanceExtensions ?? Array.Empty<string>();
            List<FixedUtf8String> tempStrings = new List<FixedUtf8String>();
            foreach (string requiredExt in requestedInstanceExtensions)
            {
                if (!availableInstanceExtensions.Contains(requiredExt))
                {
                    throw new VeldridException($"The required instance extension was not available: {requiredExt}");
                }

                FixedUtf8String utf8Str = new FixedUtf8String(requiredExt);
                instanceExtensions.Add(utf8Str);
                tempStrings.Add(utf8Str);
            }

            bool debugUtilsExtensionAvailable = false;
            // Enabled in every build: the device lost report uses its address binding reports
            if (availableInstanceExtensions.Contains(CommonStrings.VK_EXT_DEBUG_UTILS_EXTENSION_NAME))
            {
                debugUtilsExtensionAvailable = true;
                _debugUtilsAvailable = true;
                instanceExtensions.Add(CommonStrings.VK_EXT_DEBUG_UTILS_EXTENSION_NAME);
            }

            if (debug)
            {
                if (availableInstanceLayers.Contains(CommonStrings.StandardValidationLayerName))
                {
                    _standardValidationSupported = true;
                    instanceLayers.Add(CommonStrings.StandardValidationLayerName);
                }
            }

            var instanceCI = new VkInstanceCreateInfo
            {
                pApplicationInfo = &applicationInfo,
                enabledExtensionCount = instanceExtensions.Count,
                ppEnabledExtensionNames = (sbyte**)instanceExtensions.Data,
                enabledLayerCount = instanceLayers.Count,
                ppEnabledLayerNames = (instanceLayers.Count > 0) ? (sbyte**)instanceLayers.Data : null
            };

            VkDebugUtilsMessengerCreateInfoEXT debugCallbackCI;
            if (debug && debugUtilsExtensionAvailable)
            {
                debugCallbackCI = new VkDebugUtilsMessengerCreateInfoEXT()
                {
                    messageSeverity = VkDebugUtilsMessageSeverityFlagsEXT.Warning | VkDebugUtilsMessageSeverityFlagsEXT.Error,
                    messageType = VkDebugUtilsMessageTypeFlagsEXT.Validation,
                    pfnUserCallback = &DebugCallback
                };
                instanceCI.pNext = &debugCallbackCI;
            }

            result = vkCreateInstance(&instanceCI, null, out _instance);
            CheckResult(result);
            if (result != VkResult.Success)
            {
                throw new VeldridException("Failed to create Vulkan instance.");
            }

            if (HasSurfaceExtension(CommonStrings.VK_EXT_METAL_SURFACE_EXTENSION_NAME))
            {
                _createMetalSurfaceEXT = GetInstanceProcAddr<vkCreateMetalSurfaceEXT_t>("vkCreateMetalSurfaceEXT");
            }

            vkLoadInstanceOnly(_instance);

            if (debugUtilsExtensionAvailable)
            {
                // Only address binding messages; nothing arrives unless the device enables reportAddressBinding
                var bindingCI = new VkDebugUtilsMessengerCreateInfoEXT
                {
                    messageSeverity = VkDebugUtilsMessageSeverityFlagsEXT.Verbose | VkDebugUtilsMessageSeverityFlagsEXT.Info |
                                      VkDebugUtilsMessageSeverityFlagsEXT.Warning | VkDebugUtilsMessageSeverityFlagsEXT.Error,
                    messageType = VkDebugUtilsMessageTypeFlagsEXT.DeviceAddressBinding,
                    pfnUserCallback = &DeviceLostDiagnostics.AddressBindingCallback
                };
                if (vkCreateDebugUtilsMessengerEXT(_instance, &bindingCI, null, out _addressBindingMessenger) != VkResult.Success)
                    _addressBindingMessenger = VkDebugUtilsMessengerEXT.Null;
            }

            if (debug && debugUtilsExtensionAvailable)
            {
                _debugLabelEnabled = true;
                Debug.WriteLine("Enabling Vulkan Debug callbacks.");
                result = vkCreateDebugUtilsMessengerEXT(_instance, &debugCallbackCI, null, out _debugMessengerHandle);
                CheckResult(result);
            }

            foreach (FixedUtf8String tempStr in tempStrings)
            {
                tempStr.Dispose();
            }
        }

        internal bool HasSurfaceExtension(FixedUtf8String extension)
        {
            return _surfaceExtensions.Contains(extension);
        }

        [UnmanagedCallersOnly]
        private static uint DebugCallback(VkDebugUtilsMessageSeverityFlagsEXT severity, 
            VkDebugUtilsMessageTypeFlagsEXT type,
            VkDebugUtilsMessengerCallbackDataEXT *data, 
            void* pUserData)
        {
            string name = Util.GetString((byte*)data->pMessageIdName);
            string message = Util.GetString((byte*)data->pMessage);
            VkDebugUtilsMessageSeverityFlagsEXT debugReportFlags = severity;

#if DEBUG
            if (Debugger.IsAttached)
            {
                Debugger.Break();
            }
#endif

            string fullMessage = $"[{debugReportFlags}] ({type}) {name}: {message}";

            // This is called from inside the Vulkan driver. An exception can't unwind through an
            // UnmanagedCallersOnly frame, and throwing here ends the process at once with no crash log, so the
            // error is only reported. The latest one is kept for the device lost report.
            if (debugReportFlags == VkDebugUtilsMessageSeverityFlagsEXT.Error)
            {
                LastValidationError = fullMessage;
                Interlocked.Increment(ref _validationErrorCount);
                Console.WriteLine("A Vulkan validation error was encountered: " + fullMessage);
                Debug.WriteLine("A Vulkan validation error was encountered: " + fullMessage);
                return 0;
            }

            Console.WriteLine(fullMessage);
            return 0;
        }

        private static int _validationErrorCount;

        /// <summary>
        /// The latest Vulkan validation error, or null if there has been none. Only reported in debug builds.
        /// </summary>
        public static string LastValidationError { get; private set; }

        /// <summary>
        /// The number of Vulkan validation errors reported so far. Only reported in debug builds.
        /// </summary>
        public static int ValidationErrorCount => Volatile.Read(ref _validationErrorCount);

        /// <summary>
        /// Whether a GPU offers the given device extension.
        /// </summary>
        private static bool HasDeviceExtension(VkPhysicalDevice device, string name)
        {
            uint extensionCount = 0;
            vkEnumerateDeviceExtensionProperties(device, null, &extensionCount, null);
            VkExtensionProperties* extensions = stackalloc VkExtensionProperties[(int)extensionCount];
            vkEnumerateDeviceExtensionProperties(device, null, &extensionCount, extensions);

            for (int i = 0; i < extensionCount; i++)
            {
                if (Util.GetString((byte*)extensions[i].extensionName) == name)
                    return true;
            }
            return false;
        }

        /// <summary>
        /// Whether a GPU can show images in the window: it has VK_KHR_swapchain, and a graphics and compute queue
        /// family that can present to the surface, which is the queue CreateLogicalDevice needs.
        /// </summary>
        private static bool CanPresent(VkPhysicalDevice device, VkSurfaceKHR surface, out string reason)
        {
            if (!HasDeviceExtension(device, "VK_KHR_swapchain"))
            {
                reason = "no VK_KHR_swapchain";
                return false;
            }

            uint familyCount = 0;
            vkGetPhysicalDeviceQueueFamilyProperties2(device, &familyCount, null);
            VkQueueFamilyProperties2* families = stackalloc VkQueueFamilyProperties2[(int)familyCount];
            for (uint i = 0; i < familyCount; i++)
            {
                families[i] = new VkQueueFamilyProperties2();
            }
            vkGetPhysicalDeviceQueueFamilyProperties2(device, &familyCount, families);

            const VkQueueFlags required = VkQueueFlags.Graphics | VkQueueFlags.Compute;
            for (uint i = 0; i < familyCount; i++)
            {
                VkQueueFamilyProperties props = families[i].queueFamilyProperties;
                if (props.queueCount == 0 || (props.queueFlags & required) != required)
                    continue;

                if (vkGetPhysicalDeviceSurfaceSupportKHR(device, i, surface, out VkBool32 supported) == VkResult.Success
                    && supported)
                {
                    reason = null;
                    return true;
                }
            }

            reason = "no graphics queue can present to the window";
            return false;
        }

        private void CreatePhysicalDevice(VkSurfaceKHR surface)
        {
            var skipped = new List<string>();

            uint deviceCount = 0;
            vkEnumeratePhysicalDevices(_instance, &deviceCount, null);
            if (deviceCount == 0)
            {
                throw new InvalidOperationException("No physical devices exist.");
            }

            VkPhysicalDevice[] physicalDevices = new VkPhysicalDevice[deviceCount];
            fixed (VkPhysicalDevice* pPhysicalDevice = &physicalDevices[0])
                vkEnumeratePhysicalDevices(_instance, &deviceCount, pPhysicalDevice);
            
            // Sort the list of devices such that discrete devices have priority over integrated ones
            int discreteCount = 0;
            for (int i = 0; i < deviceCount; i++)
            {
                vkGetPhysicalDeviceProperties(physicalDevices[i], out var props);
                if (props.deviceType == VkPhysicalDeviceType.DiscreteGpu)
                {
                    // Push discrete GPUs to the top
                    (physicalDevices[discreteCount], physicalDevices[i]) = (physicalDevices[i], physicalDevices[discreteCount]);
                    discreteCount++;
                }
            }

            // Search for a GPU that supports required features
            foreach (var device in physicalDevices)
            {
                vkGetPhysicalDeviceProperties(device, out var physicalDeviceProperties);
                string deviceName;
                sbyte* utf8NamePtr = physicalDeviceProperties.deviceName;
                deviceName = Encoding.UTF8.GetString((byte*)utf8NamePtr, (int)VK_MAX_PHYSICAL_DEVICE_NAME_SIZE).TrimEnd('\0');

                var deviceVulkan13Features = new VkPhysicalDeviceVulkan13Features
                {
                };
                var deviceVulkan12Features = new VkPhysicalDeviceVulkan12Features
                {
                    pNext = &deviceVulkan13Features,
                };
                var deviceVulkan11Features = new VkPhysicalDeviceVulkan11Features
                {
                    pNext = &deviceVulkan12Features,
                };
                var deviceFeatures = new VkPhysicalDeviceFeatures2
                {
                    pNext = &deviceVulkan11Features,
                };

                vkGetPhysicalDeviceFeatures2(device, &deviceFeatures);
                bool khr13 = (uint)physicalDeviceProperties.apiVersion < (uint)VkVersion.Version_1_3;
                if (khr13)
                {
                    // Only chain the feature structs of extensions the device offers
                    var sync2 = new VkPhysicalDeviceSynchronization2Features();
                    var dynRendering = new VkPhysicalDeviceDynamicRenderingFeatures();
                    var imageRobustness = new VkPhysicalDeviceImageRobustnessFeatures();
                    var features2 = new VkPhysicalDeviceFeatures2();
                    void** chainEnd = &features2.pNext;
                    if (HasDeviceExtension(device, "VK_KHR_synchronization2"))
                    {
                        *chainEnd = &sync2;
                        chainEnd = &sync2.pNext;
                    }
                    if (HasDeviceExtension(device, "VK_KHR_dynamic_rendering"))
                    {
                        *chainEnd = &dynRendering;
                        chainEnd = &dynRendering.pNext;
                    }
                    if (HasDeviceExtension(device, "VK_EXT_image_robustness"))
                    {
                        *chainEnd = &imageRobustness;
                        chainEnd = &imageRobustness.pNext;
                    }
                    vkGetPhysicalDeviceFeatures2(device, &features2);
                    deviceVulkan13Features.synchronization2 = sync2.synchronization2;
                    deviceVulkan13Features.dynamicRendering = dynRendering.dynamicRendering;
                    deviceVulkan13Features.maintenance4 = VkBool32.True;
                    // From VK_EXT_image_robustness when offered, enabled in CreateLogicalDevice
                    deviceVulkan13Features.robustImageAccess = imageRobustness.robustImageAccess;
                }
                vkGetPhysicalDeviceMemoryProperties(device, out var physicalDeviceMemProperties);
                
                // Check for required features
                if (deviceFeatures.features.multiDrawIndirect != VkBool32.True ||
                    deviceFeatures.features.drawIndirectFirstInstance != VkBool32.True ||
                    deviceFeatures.features.shaderInt64 != VkBool32.True ||
                    deviceFeatures.features.fragmentStoresAndAtomics != VkBool32.True)
                {
                    skipped.Add($"{deviceName}: missing core features");
                    continue;
                }
                if (deviceVulkan11Features.storageBuffer16BitAccess != VkBool32.True ||
                    deviceVulkan11Features.uniformAndStorageBuffer16BitAccess != VkBool32.True)
                {
                    skipped.Add($"{deviceName}: missing Vulkan 1.1 features");
                    continue;
                }
                if (
#if !OSX
                    deviceVulkan12Features.drawIndirectCount != VkBool32.True || //! not supported by metal
#endif
                    deviceVulkan12Features.descriptorIndexing != VkBool32.True ||
                    deviceVulkan12Features.descriptorBindingVariableDescriptorCount != VkBool32.True ||
                    deviceVulkan12Features.runtimeDescriptorArray != VkBool32.True ||
                    deviceVulkan12Features.descriptorBindingSampledImageUpdateAfterBind != VkBool32.True ||
                    deviceVulkan12Features.descriptorBindingUpdateUnusedWhilePending != VkBool32.True ||
                    deviceVulkan12Features.shaderSampledImageArrayNonUniformIndexing != VkBool32.True)
                {
                    skipped.Add($"{deviceName}: missing Vulkan 1.2 features");
                    continue;
                }
                if (deviceVulkan13Features.synchronization2 != VkBool32.True ||
                    deviceVulkan13Features.dynamicRendering != VkBool32.True ||
                    deviceVulkan13Features.maintenance4 != VkBool32.True)
                {
                    skipped.Add($"{deviceName}: missing Vulkan 1.3 features");
                    continue;
                }

                // A GPU that can't show images in the window would fail later in CreateLogicalDevice, where the
                // next GPU would no longer be tried
                if (surface != VkSurfaceKHR.Null && !CanPresent(device, surface, out string presentReason))
                {
                    skipped.Add($"{deviceName}: {presentReason}");
                    continue;
                }

                // We found a physical device with the required features
                _physicalDevice = device;
                UseKhr13 = khr13;
                _physicalDeviceProperties = physicalDeviceProperties;
                _physicalDeviceMemProperties = physicalDeviceMemProperties;
                _physicalDeviceFeatures = deviceFeatures.features;
                _physicalDeviceFeatures11 = deviceVulkan11Features;
                _physicalDeviceFeatures12 = deviceVulkan12Features;
                _physicalDeviceFeatures13 = deviceVulkan13Features;
                return;
            }

            throw new VeldridException(
                "Could not find a supported GPU. Your GPU may be too old or your drivers may be out of date.\n" +
                string.Join("\n", skipped));
        }

        private void CreateLogicalDevice(VkSurfaceKHR surface, bool preferStandardClipY, VulkanDeviceOptions options)
        {
            // Queue selection logic is largely taken from granite
            uint count = 0;
            vkGetPhysicalDeviceQueueFamilyProperties2(_physicalDevice, &count, null);
            VkQueueFamilyProperties2* props = stackalloc VkQueueFamilyProperties2[(int)count];
            for (uint i = 0; i < count; i++)
            {
                props[i] = new VkQueueFamilyProperties2();
            }
            vkGetPhysicalDeviceQueueFamilyProperties2(_physicalDevice, &count, props);
            uint queueFamilyCount = count;

            _queueFamilyIndices = new uint[(int)QueueType.QueueTypeCount];
            _queueIndices = new uint[(int)QueueType.QueueTypeCount];
            _queues = new VkQueue[(int)QueueType.QueueTypeCount];

            var offsets = stackalloc uint[(int)queueFamilyCount];
            var priorities = stackalloc float[(int)queueFamilyCount * (int)QueueType.QueueTypeCount];
            bool FindQueue(VkQueueFlags required, VkQueueFlags ignored, float priority, ref uint family, ref uint index)
            {
                for (uint i = 0; i < queueFamilyCount; i++)
                {
                    // Skip queues with undesired flags
                    if ((props[i].queueFamilyProperties.queueFlags & ignored) != 0)
                        continue;
                    
                    // Check for present on graphics queues
                    if ((required & VkQueueFlags.Graphics) != 0 && surface != VkSurfaceKHR.Null)
                    {
                        var success = vkGetPhysicalDeviceSurfaceSupportKHR(_physicalDevice, i, surface,
                            out VkBool32 presentSupported);
                        if (success != VkResult.Success || !presentSupported)
                            continue;
                    }

                    if (props[i].queueFamilyProperties.queueCount > 0 &&
                        (props[i].queueFamilyProperties.queueFlags & required) == required)
                    {
                        family = i;
                        props[i].queueFamilyProperties.queueCount--;
                        index = offsets[i]++;
                        priorities[i * (int)QueueType.QueueTypeCount + index] = priority;
                        return true;
                    }
                }
                return false;
            }

            // Find graphics queue
            if (!FindQueue(VkQueueFlags.Graphics | VkQueueFlags.Compute,
                    VkQueueFlags.None, 0.5f,
                    ref _queueFamilyIndices[(int)QueueType.Graphics],
                    ref _queueIndices[(int)QueueType.Graphics]))
            {
                throw new VeldridException("Could not find graphics queue with compute and present");
            }
            
            // Find async compute queue, falling back to a secondary or primary graphics queue
            if (!FindQueue(VkQueueFlags.Graphics | VkQueueFlags.Compute, VkQueueFlags.None, 1.0f,
                    ref _queueFamilyIndices[(int)QueueType.Compute], ref _queueIndices[(int)QueueType.Compute]) &&
                !FindQueue(VkQueueFlags.Compute, VkQueueFlags.None, 1.0f,
                    ref _queueFamilyIndices[(int)QueueType.Compute], ref _queueIndices[(int)QueueType.Compute]))
            {
                _queueFamilyIndices[(int)QueueType.Compute] = _queueFamilyIndices[(int)QueueType.Graphics];
                _queueIndices[(int)QueueType.Compute] = _queueIndices[(int)QueueType.Graphics];
            }
            
            // Try to find a dedicated transfer queue falling back to compute queue
            if (!FindQueue(VkQueueFlags.Transfer, VkQueueFlags.Graphics | VkQueueFlags.Compute, 0.5f,
                    ref _queueFamilyIndices[(int)QueueType.Transfer], ref _queueIndices[(int)QueueType.Transfer]) &&
                !FindQueue(VkQueueFlags.Compute, VkQueueFlags.Graphics, 0.5f,
                    ref _queueFamilyIndices[(int)QueueType.Transfer], ref _queueIndices[(int)QueueType.Transfer]))
            {
                _queueFamilyIndices[(int)QueueType.Transfer] = _queueFamilyIndices[(int)QueueType.Compute];
                _queueIndices[(int)QueueType.Transfer] = _queueIndices[(int)QueueType.Compute];
            }

            var queueCreateInfos = stackalloc VkDeviceQueueCreateInfo[(int)queueFamilyCount];
            
            uint queueCreateInfosCount = 0;
            for (uint i = 0; i < queueFamilyCount; i++)
            {
                if (offsets[i] == 0)
                    continue;
                
                var queueCreateInfo = new VkDeviceQueueCreateInfo
                {
                    queueFamilyIndex = i,
                    queueCount = offsets[i],
                    pQueuePriorities = &priorities[i * (int)QueueType.QueueTypeCount]
                };
                queueCreateInfos[queueCreateInfosCount] = queueCreateInfo;
                queueCreateInfosCount++;
            }

            var deviceFeatures = new VkPhysicalDeviceFeatures
            {
                // Out of range vertex fetches and storage buffer reads give back zeros or in-range data, rather than
                // reading past the buffer and losing the device. A stray index or stale instance can then only draw wrong.
                robustBufferAccess = _physicalDeviceFeatures.robustBufferAccess,
                samplerAnisotropy = _physicalDeviceFeatures.samplerAnisotropy,
                fillModeNonSolid = _physicalDeviceFeatures.fillModeNonSolid,
                geometryShader = _physicalDeviceFeatures.geometryShader,
                depthClamp = _physicalDeviceFeatures.depthClamp,
                multiViewport = _physicalDeviceFeatures.multiViewport,
                // The scene passes that write the surface target blend each attachment differently
                // (SceneTarget.WithSurface); without this their pipelines are invalid (#558)
                independentBlend = _physicalDeviceFeatures.independentBlend,
                textureCompressionBC = _physicalDeviceFeatures.textureCompressionBC,
                textureCompressionETC2 = _physicalDeviceFeatures.textureCompressionETC2,
                multiDrawIndirect = _physicalDeviceFeatures.multiDrawIndirect,
                drawIndirectFirstInstance = _physicalDeviceFeatures.drawIndirectFirstInstance,
                shaderStorageImageMultisample = _physicalDeviceFeatures.shaderStorageImageMultisample,
                shaderInt64 = VkBool32.True,
                fragmentStoresAndAtomics = VkBool32.True
            };

            var deviceFeatures11 = new VkPhysicalDeviceVulkan11Features
            {
                storageBuffer16BitAccess = VkBool32.True,
                uniformAndStorageBuffer16BitAccess = VkBool32.True
            };

            var deviceFeatures12 = new VkPhysicalDeviceVulkan12Features
            {
#if OSX
                drawIndirectCount = VkBool32.False, //! not supported by metal
#else
                drawIndirectCount = VkBool32.True,
#endif
                descriptorIndexing = VkBool32.True,
                descriptorBindingVariableDescriptorCount = VkBool32.True,
                descriptorBindingSampledImageUpdateAfterBind = VkBool32.True,
                descriptorBindingUpdateUnusedWhilePending = VkBool32.True,
                runtimeDescriptorArray = VkBool32.True,
                shaderSampledImageArrayNonUniformIndexing = VkBool32.True
            };
            
            var deviceFeatures13 = new VkPhysicalDeviceVulkan13Features
            {
                synchronization2 = VkBool32.True,
                dynamicRendering = VkBool32.True,
                maintenance4 = VkBool32.True,
                // robustBufferAccess doesn't cover images. With this a texelFetch outside the image gives back
                // zeros rather than reading past it and losing the device, as a pool slot can briefly hold a
                // smaller texture (the 1x1 default) than the shader expects while its descriptor is written.
                robustImageAccess = _physicalDeviceFeatures13.robustImageAccess
            };
            deviceFeatures11.pNext = &deviceFeatures12;
            var sync2Features = new VkPhysicalDeviceSynchronization2Features { synchronization2 = VkBool32.True };
            var dynRenderingFeatures = new VkPhysicalDeviceDynamicRenderingFeatures { dynamicRendering = VkBool32.True, pNext = &sync2Features };
            var imageRobustnessFeatures = new VkPhysicalDeviceImageRobustnessFeatures { robustImageAccess = VkBool32.True };
            // The pNext of the last struct in the chain, where optional feature structs are added
            void** featureChainEnd;
            if (UseKhr13)
            {
                deviceFeatures12.pNext = &dynRenderingFeatures;
                featureChainEnd = &sync2Features.pNext;
                // On a Vulkan 1.2 device robustImageAccess comes from VK_EXT_image_robustness
                if (_physicalDeviceFeatures13.robustImageAccess)
                {
                    *featureChainEnd = &imageRobustnessFeatures;
                    featureChainEnd = &imageRobustnessFeatures.pNext;
                }
            }
            else
            {
                deviceFeatures12.pNext = &deviceFeatures13;
                featureChainEnd = &deviceFeatures13.pNext;
            }

            uint propertyCount = 0;
            VkResult result = vkEnumerateDeviceExtensionProperties(_physicalDevice, null, &propertyCount, null);
            CheckResult(result);
            VkExtensionProperties* properties = stackalloc VkExtensionProperties[(int)propertyCount];
            result = vkEnumerateDeviceExtensionProperties(_physicalDevice, null, &propertyCount, properties);
            CheckResult(result);

            HashSet<string> requiredInstanceExtensions = new HashSet<string>(options.DeviceExtensions ?? Array.Empty<string>());

            bool hasMemReqs2 = false;
            bool hasDedicatedAllocation = false;
            bool hasCheckpoints = false;
            bool hasDeviceFault = false;
            bool hasMemoryBudget = false;
            bool hasBufferMarker = false;
            bool hasCoherentMemory = false;
            bool hasAddressBinding = false;
            var extensionNames = new StackList<IntPtr>();
            for (int property = 0; property < propertyCount; property++)
            {
                string extensionName = Util.GetString((byte*)properties[property].extensionName);
                if (extensionName == "VK_KHR_swapchain")
                {
                    extensionNames.Add((IntPtr)properties[property].extensionName);
                    requiredInstanceExtensions.Remove(extensionName);
                }
                else if (UseKhr13 && (extensionName == "VK_KHR_synchronization2" || extensionName == "VK_KHR_dynamic_rendering" ||
                    (extensionName == "VK_EXT_image_robustness" && _physicalDeviceFeatures13.robustImageAccess)))
                {
                    extensionNames.Add((IntPtr)properties[property].extensionName);
                }
                else if (preferStandardClipY && extensionName == "VK_KHR_maintenance1")
                {
                    extensionNames.Add((IntPtr)properties[property].extensionName);
                    requiredInstanceExtensions.Remove(extensionName);
                    _standardClipYDirection = true;
                }
                else if (extensionName == "VK_KHR_get_memory_requirements2")
                {
                    extensionNames.Add((IntPtr)properties[property].extensionName);
                    requiredInstanceExtensions.Remove(extensionName);
                    hasMemReqs2 = true;
                }
                else if (extensionName == "VK_KHR_dedicated_allocation")
                {
                    extensionNames.Add((IntPtr)properties[property].extensionName);
                    requiredInstanceExtensions.Remove(extensionName);
                    hasDedicatedAllocation = true;
                }
                else if (extensionName == "VK_NV_device_diagnostic_checkpoints")
                {
                    extensionNames.Add((IntPtr)properties[property].extensionName);
                    requiredInstanceExtensions.Remove(extensionName);
                    hasCheckpoints = true;
                }
                else if (extensionName == "VK_AMD_buffer_marker")
                {
                    extensionNames.Add((IntPtr)properties[property].extensionName);
                    requiredInstanceExtensions.Remove(extensionName);
                    hasBufferMarker = true;
                }
                else if (extensionName == "VK_AMD_device_coherent_memory")
                {
                    extensionNames.Add((IntPtr)properties[property].extensionName);
                    requiredInstanceExtensions.Remove(extensionName);
                    hasCoherentMemory = true;
                }
                else if (extensionName == "VK_EXT_device_address_binding_report" && _debugUtilsAvailable)
                {
                    extensionNames.Add((IntPtr)properties[property].extensionName);
                    requiredInstanceExtensions.Remove(extensionName);
                    hasAddressBinding = true;
                }
                else if (extensionName == "VK_EXT_device_fault")
                {
                    extensionNames.Add((IntPtr)properties[property].extensionName);
                    requiredInstanceExtensions.Remove(extensionName);
                    hasDeviceFault = true;
                }
                else if (extensionName == "VK_EXT_memory_budget")
                {
                    extensionNames.Add((IntPtr)properties[property].extensionName);
                    requiredInstanceExtensions.Remove(extensionName);
                    hasMemoryBudget = true;
                }
                else if (requiredInstanceExtensions.Remove(extensionName))
                {
                    extensionNames.Add((IntPtr)properties[property].extensionName);
                }
            }

            if (requiredInstanceExtensions.Count != 0)
            {
                string missingList = string.Join(", ", requiredInstanceExtensions);
                throw new VeldridException(
                    $"The following Vulkan device extensions were not available: {missingList}");
            }

            var layerNames = new StackList<IntPtr>();
            if (_standardValidationSupported)
            {
                layerNames.Add(CommonStrings.StandardValidationLayerName);
            }

            var deviceFaultFeatures = new VkPhysicalDeviceFaultFeaturesEXT();
            if (hasDeviceFault)
            {
                var queriedFeatures = new VkPhysicalDeviceFeatures2 { pNext = &deviceFaultFeatures };
                vkGetPhysicalDeviceFeatures2(_physicalDevice, &queriedFeatures);

                hasDeviceFault = deviceFaultFeatures.deviceFault;
                deviceFaultFeatures.deviceFaultVendorBinary = VkBool32.False;

                if (hasDeviceFault)
                {
                    *featureChainEnd = &deviceFaultFeatures;
                    featureChainEnd = &deviceFaultFeatures.pNext;
                }
            }

            // Device coherent memory for the buffer markers, so they survive a hang (DeviceLostDiagnostics)
            var coherentMemoryFeatures = new VkPhysicalDeviceCoherentMemoryFeaturesAMD();
            if (hasCoherentMemory)
            {
                var queriedFeatures = new VkPhysicalDeviceFeatures2 { pNext = &coherentMemoryFeatures };
                vkGetPhysicalDeviceFeatures2(_physicalDevice, &queriedFeatures);

                hasCoherentMemory = coherentMemoryFeatures.deviceCoherentMemory;
                if (hasCoherentMemory)
                {
                    *featureChainEnd = &coherentMemoryFeatures;
                    featureChainEnd = &coherentMemoryFeatures.pNext;
                }
            }

            var addressBindingFeatures = new VkPhysicalDeviceAddressBindingReportFeaturesEXT();
            if (hasAddressBinding)
            {
                var queriedFeatures = new VkPhysicalDeviceFeatures2 { pNext = &addressBindingFeatures };
                vkGetPhysicalDeviceFeatures2(_physicalDevice, &queriedFeatures);

                hasAddressBinding = addressBindingFeatures.reportAddressBinding;
                if (hasAddressBinding)
                {
                    *featureChainEnd = &addressBindingFeatures;
                    featureChainEnd = &addressBindingFeatures.pNext;
                }
            }

            var physicalDeviceFeatures2 = new VkPhysicalDeviceFeatures2
            {
                features = deviceFeatures,
                pNext = &deviceFeatures11
            };
            
            // TODO: no support for device layers?
            var deviceCreateInfo = new VkDeviceCreateInfo
            {
                queueCreateInfoCount = queueCreateInfosCount,
                pQueueCreateInfos = queueCreateInfos,
                pEnabledFeatures = null,
                enabledLayerCount = layerNames.Count,
                ppEnabledLayerNames = (sbyte**)layerNames.Data,
                enabledExtensionCount = extensionNames.Count,
                ppEnabledExtensionNames = (sbyte**)extensionNames.Data,
                pNext = &physicalDeviceFeatures2
            };

            result = vkCreateDevice(_physicalDevice, &deviceCreateInfo, null, out _device);
            CheckResult(result);
            vkLoadDevice(_device);

            for (uint i = 0; i < (int)QueueType.QueueTypeCount; i++)
            {
                vkGetDeviceQueue(_device, _queueFamilyIndices[i], _queueIndices[i], out _queues[i]);
            }

            _deviceLostDiagnostics = new DeviceLostDiagnostics(this, _queues, hasCheckpoints, hasBufferMarker,
                hasCoherentMemory, hasDeviceFault, hasMemoryBudget, hasAddressBinding);
            DeviceLostReport = _deviceLostDiagnostics.GetReport;

            if (_debugLabelEnabled)
            {
                SetDebugMarkerName(VkObjectType.Queue, (ulong)_queues[(int)QueueType.Graphics].Handle, "GraphicsQueue");
                SetDebugMarkerName(VkObjectType.Queue, (ulong)_queues[(int)QueueType.Compute].Handle, "ComputeQueue");
                SetDebugMarkerName(VkObjectType.Queue, (ulong)_queues[(int)QueueType.Transfer].Handle, "TransferQueue");
            }

            if (hasDedicatedAllocation && hasMemReqs2)
            {
                _getBufferMemoryRequirements2 = GetDeviceProcAddr<vkGetBufferMemoryRequirements2_t>("vkGetBufferMemoryRequirements2")
                    ?? GetDeviceProcAddr<vkGetBufferMemoryRequirements2_t>("vkGetBufferMemoryRequirements2KHR");
                _getImageMemoryRequirements2 = GetDeviceProcAddr<vkGetImageMemoryRequirements2_t>("vkGetImageMemoryRequirements2")
                    ?? GetDeviceProcAddr<vkGetImageMemoryRequirements2_t>("vkGetImageMemoryRequirements2KHR");
            }
        }

        private IntPtr GetInstanceProcAddr(string name)
        {
            int byteCount = Encoding.UTF8.GetByteCount(name);
            sbyte* utf8Ptr = stackalloc sbyte[byteCount + 1];

            fixed (char* namePtr = name)
            {
                Encoding.UTF8.GetBytes(namePtr, name.Length, (byte*)utf8Ptr, byteCount);
            }
            utf8Ptr[byteCount] = 0;

            return (IntPtr)vkGetInstanceProcAddr(_instance, new ReadOnlySpan<sbyte>(utf8Ptr, byteCount + 1));
        }

        private T GetInstanceProcAddr<T>(string name)
        {
            IntPtr funcPtr = GetInstanceProcAddr(name);
            if (funcPtr != IntPtr.Zero)
            {
                return Marshal.GetDelegateForFunctionPointer<T>(funcPtr);
            }
            return default;
        }

        private IntPtr GetDeviceProcAddr(string name)
        {
            int byteCount = Encoding.UTF8.GetByteCount(name);
            sbyte* utf8Ptr = stackalloc sbyte[byteCount + 1];

            fixed (char* namePtr = name)
            {
                Encoding.UTF8.GetBytes(namePtr, name.Length, (byte*)utf8Ptr, byteCount);
            }
            utf8Ptr[byteCount] = 0;

            return (IntPtr)vkGetDeviceProcAddr(_device, utf8Ptr);
        }

        private T GetDeviceProcAddr<T>(string name)
        {
            IntPtr funcPtr = GetDeviceProcAddr(name);
            if (funcPtr != IntPtr.Zero) { return Marshal.GetDelegateForFunctionPointer<T>(funcPtr); }
            else { return default; }
        }

        private void CreateDescriptorPool()
        {
            _descriptorPoolManager = new VkDescriptorPoolManager(this);
        }

        internal VkFilter GetFormatFilter(VkFormat format)
        {
            if (!_filters.TryGetValue(format, out VkFilter filter))
            {
                vkGetPhysicalDeviceFormatProperties(_physicalDevice, format, out VkFormatProperties vkFormatProps);
                filter = (vkFormatProps.optimalTilingFeatures & VkFormatFeatureFlags.SampledImageFilterLinear) != 0
                    ? VkFilter.Linear
                    : VkFilter.Nearest;
                _filters.TryAdd(format, filter);
            }

            return filter;
        }

        private IntPtr MapBuffer(DeviceBuffer buffer, uint numBytes)
        {
            if (buffer.AllocationInfo.pMappedData != null)
            {
                return (IntPtr)buffer.AllocationInfo.pMappedData;
            }
            else
            {
                void* mappedPtr;
                VkResult result = Vma.vmaMapMemory(Allocator, buffer.Allocation, &mappedPtr);
                CheckResult(result);
                return (IntPtr)mappedPtr;
            }
        }

        private void UnmapBuffer(DeviceBuffer buffer)
        {
            if (buffer.AllocationInfo.pMappedData == null)
            {
                Vma.vmaUnmapMemory(Allocator, buffer.Allocation);
            }
        }
        
        private Texture GetFreeStagingTexture(uint width, uint height, uint depth, VkFormat format)
        {
            uint texWidth = Math.Max(256, width);
            uint texHeight = Math.Max(256, height);
            var newTex = ResourceFactory.CreateTexture(TextureDescription.Texture3D(
                texWidth, texHeight, depth, 1, format, 
                VkImageUsageFlags.None, 
                VkImageCreateFlags.None, 
                VkImageTiling.Linear));
            newTex.SetStagingDimensions(width, height, depth, format);

            return newTex;
        }

        private BufferPool.Allocation GetStagingAllocation(uint size)
        {
            if (size == 0)
                throw new VeldridException("Use size > 0");
            var frame = _perFrameData[_currentFrame];
            lock (_stagingResourcesLock)
            {
                frame.DeviceStagingBlock ??= GetStagingBlock(size);
                var allocation = frame.DeviceStagingBlock.Allocate(size);
                if (allocation.Mapped == IntPtr.Zero)
                {
                    frame.DeviceStagingBlock = GetStagingBlock(size);
                    allocation = frame.DeviceStagingBlock.Allocate(size);
                }

                return allocation;
            }
        }

        internal static bool IsSupported()
        {
            return s_isSupported.Value;
        }

        private static bool CheckIsSupported()
        {
            if (!IsVulkanLoaded())
            {
                return false;
            }
            
            var applicationInfo = new VkApplicationInfo
            {
                apiVersion = new VkVersion(1, 3, 0),
                applicationVersion = new VkVersion(1, 0, 0),
                engineVersion = new VkVersion(1, 0, 0),
                pApplicationName = (sbyte*)s_name.StringPtr,
                pEngineName = (sbyte*)s_name.StringPtr
            };

            var instanceCI = new VkInstanceCreateInfo
            {
                pApplicationInfo = &applicationInfo
            };
            VkResult result = vkCreateInstance(&instanceCI, null, out VkInstance testInstance);
            if (result != VkResult.Success)
            {
                return false;
            }
            vkLoadInstanceOnly(testInstance);

            uint physicalDeviceCount = 0;
            result = vkEnumeratePhysicalDevices(testInstance, &physicalDeviceCount, null);
            if (result != VkResult.Success || physicalDeviceCount == 0)
            {
                vkDestroyInstance(testInstance, null);
                return false;
            }

            vkDestroyInstance(testInstance, null);

            HashSet<string> instanceExtensions = new HashSet<string>(GetInstanceExtensions());
            if (!instanceExtensions.Contains(CommonStrings.VK_KHR_SURFACE_EXTENSION_NAME))
            {
                return false;
            }
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                return instanceExtensions.Contains(CommonStrings.VK_KHR_WIN32_SURFACE_EXTENSION_NAME);
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                if (RuntimeInformation.OSDescription.Contains("Unix")) // Android
                {
                    return instanceExtensions.Contains(CommonStrings.VK_KHR_ANDROID_SURFACE_EXTENSION_NAME);
                }
                else
                {
                    return instanceExtensions.Contains(CommonStrings.VK_KHR_XLIB_SURFACE_EXTENSION_NAME);
                }
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            {
                if (RuntimeInformation.OSDescription.Contains("Darwin")) // macOS
                {
                    return instanceExtensions.Contains(CommonStrings.VK_MVK_MACOS_SURFACE_EXTENSION_NAME);
                }
                else // iOS
                {
                    return instanceExtensions.Contains(CommonStrings.VK_MVK_IOS_SURFACE_EXTENSION_NAME);
                }
            }

            return false;
        }

        internal void ClearColorTexture(Texture texture, VkClearColorValue color)
        {
            VkImageSubresourceRange range = new VkImageSubresourceRange(
                 VkImageAspectFlags.Color,
                 0,
                 texture.MipLevels,
                 0,
                 texture.ArrayLayers);
            var cb = GetCommandList(QueueType.Graphics);
            cb.Name = "ClearTexture";
            texture.TransitionImageLayout(cb.CommandBuffer, 0, texture.MipLevels, 0, texture.ArrayLayers, VkImageLayout.TransferDstOptimal);
            vkCmdClearColorImage(cb.CommandBuffer, texture.OptimalDeviceImage, VkImageLayout.TransferDstOptimal, &color, 1, &range);
            texture.TransitionImageLayout(cb.CommandBuffer, 0, texture.MipLevels, 0, texture.ArrayLayers, VkImageLayout.ColorAttachmentOptimal);
            SubmitCommandsCore(cb, null);
        }

        internal void ClearDepthTexture(Texture texture, VkClearDepthStencilValue clearValue)
        {
            VkImageAspectFlags aspect = FormatHelpers.IsStencilFormat(texture.Format)
                ? VkImageAspectFlags.Depth | VkImageAspectFlags.Stencil
                : VkImageAspectFlags.Depth;
            VkImageSubresourceRange range = new VkImageSubresourceRange(
                aspect,
                0,
                texture.MipLevels,
                0,
                texture.ArrayLayers);
            var cb = GetCommandList(QueueType.Graphics);
            cb.Name = "ClearDepthTexture";
            texture.TransitionImageLayout(cb.CommandBuffer, 0, texture.MipLevels, 0, texture.ArrayLayers, VkImageLayout.TransferDstOptimal);
            vkCmdClearDepthStencilImage(
                cb.CommandBuffer,
                texture.OptimalDeviceImage,
                VkImageLayout.TransferDstOptimal,
                &clearValue,
                1,
                &range);
            texture.TransitionImageLayout(cb.CommandBuffer, 0, texture.MipLevels, 0, texture.ArrayLayers, VkImageLayout.DepthStencilAttachmentOptimal);
            SubmitCommandsCore(cb, null);
        }

        internal void TransitionImageLayout(Texture texture, VkImageLayout layout)
        {
            var cb = GetCommandList(QueueType.Graphics);
            cb.Name = "TransitionLayout";
            texture.TransitionImageLayout(cb.CommandBuffer, 0, texture.MipLevels, 0, texture.ArrayLayers, layout);
            SubmitCommandsCore(cb, null);
        }

        private struct FenceSubmissionInfo
        {
            public VkFence Fence;
            public CommandList CommandList;
            public VkCommandBuffer CommandBuffer;
            public FenceSubmissionInfo(VkFence fence, CommandList commandList, VkCommandBuffer commandBuffer)
            {
                Fence = fence;
                CommandList = commandList;
                CommandBuffer = commandBuffer;
            }
        }

        /// <summary>
        /// Frees unmanaged resources controlled by this device.
        /// All created child resources must be Disposed prior to calling this method.
        /// </summary>
        public void Dispose()
        {
            WaitForIdle();
            PointSampler.Dispose();
            LinearSampler.Dispose();
            Aniso4xSampler.Dispose();
            PlatformDispose();
        }

        /// <summary>
        /// Tries to get a <see cref="BackendInfoVulkan"/> for this instance. This method will only succeed if this is a Vulkan
        /// GraphicsDevice.
        /// </summary>
        /// <param name="info">If successful, this will contain the <see cref="BackendInfoVulkan"/> for this instance.</param>
        /// <returns>True if this is a Vulkan GraphicsDevice and the operation was successful. False otherwise.</returns>
        public bool GetVulkanInfo(out BackendInfoVulkan info)
        {
            info = _vulkanInfo;
            return true;
        }

        /// <summary>
        /// Gets a <see cref="BackendInfoVulkan"/> for this instance. This method will only succeed if this is a Vulkan
        /// GraphicsDevice. Otherwise, this method will throw an exception.
        /// </summary>
        /// <returns>The <see cref="BackendInfoVulkan"/> for this instance.</returns>
        public BackendInfoVulkan GetVulkanInfo()
        {
            if (!GetVulkanInfo(out BackendInfoVulkan info))
            {
                throw new VeldridException($"{nameof(GetVulkanInfo)} can only be used on a Vulkan GraphicsDevice.");
            }

            return info;
        }

        /// <summary>
        /// Creates a new <see cref="GraphicsDevice"/> using Vulkan.
        /// </summary>
        /// <param name="options">Describes several common properties of the GraphicsDevice.</param>
        /// <returns>A new <see cref="GraphicsDevice"/> using the Vulkan API.</returns>
        public static GraphicsDevice CreateVulkan(GraphicsDeviceOptions options)
        {
            return new GraphicsDevice(options, null);
        }

        /// <summary>
        /// Creates a new <see cref="GraphicsDevice"/> using Vulkan.
        /// </summary>
        /// <param name="options">Describes several common properties of the GraphicsDevice.</param>
        /// <param name="vkOptions">The Vulkan-specific options used to create the device.</param>
        /// <returns>A new <see cref="GraphicsDevice"/> using the Vulkan API.</returns>
        public static GraphicsDevice CreateVulkan(GraphicsDeviceOptions options, VulkanDeviceOptions vkOptions)
        {
            return new GraphicsDevice(options, null, vkOptions);
        }

        /// <summary>
        /// Creates a new <see cref="GraphicsDevice"/> using Vulkan, with a main Swapchain.
        /// </summary>
        /// <param name="options">Describes several common properties of the GraphicsDevice.</param>
        /// <param name="swapchainDescription">A description of the main Swapchain to create.</param>
        /// <returns>A new <see cref="GraphicsDevice"/> using the Vulkan API.</returns>
        public static GraphicsDevice CreateVulkan(GraphicsDeviceOptions options, SwapchainDescription swapchainDescription)
        {
            return new GraphicsDevice(options, swapchainDescription);
        }

        /// <summary>
        /// Creates a new <see cref="GraphicsDevice"/> using Vulkan, with a main Swapchain.
        /// </summary>
        /// <param name="options">Describes several common properties of the GraphicsDevice.</param>
        /// <param name="vkOptions">The Vulkan-specific options used to create the device.</param>
        /// <param name="swapchainDescription">A description of the main Swapchain to create.</param>
        /// <returns>A new <see cref="GraphicsDevice"/> using the Vulkan API.</returns>
        public static GraphicsDevice CreateVulkan(
            GraphicsDeviceOptions options,
            SwapchainDescription swapchainDescription,
            VulkanDeviceOptions vkOptions)
        {
            return new GraphicsDevice(options, swapchainDescription, vkOptions);
        }

        /// <summary>
        /// Creates a new <see cref="GraphicsDevice"/> using Vulkan, with a main Swapchain.
        /// </summary>
        /// <param name="options">Describes several common properties of the GraphicsDevice.</param>
        /// <param name="surfaceSource">The source from which a Vulkan surface can be created.</param>
        /// <param name="width">The initial width of the window.</param>
        /// <param name="height">The initial height of the window.</param>
        /// <returns>A new <see cref="GraphicsDevice"/> using the Vulkan API.</returns>
        public static GraphicsDevice CreateVulkan(GraphicsDeviceOptions options, VkSurfaceSource surfaceSource, uint width, uint height)
        {
            SwapchainDescription scDesc = new SwapchainDescription(
                surfaceSource.GetSurfaceSource(),
                width, height,
                options.SwapchainDepthFormat,
                options.SyncToVerticalBlank,
                options.SwapchainSrgbFormat);

            return new GraphicsDevice(options, scDesc);
        }
    }
    
    internal unsafe delegate VkResult vkCreateDebugReportCallbackEXT_d(
        VkInstance instance,
        VkDebugReportCallbackCreateInfoEXT* createInfo,
        IntPtr allocatorPtr,
        out VkDebugReportCallbackEXT ret);

    internal unsafe delegate void vkDestroyDebugReportCallbackEXT_d(
        VkInstance instance,
        VkDebugReportCallbackEXT callback,
        VkAllocationCallbacks* pAllocator);

    internal unsafe delegate VkResult vkDebugMarkerSetObjectNameEXT_t(VkDevice device, VkDebugMarkerObjectNameInfoEXT* pNameInfo);
    internal unsafe delegate void vkCmdDebugMarkerBeginEXT_t(VkCommandBuffer commandBuffer, VkDebugMarkerMarkerInfoEXT* pMarkerInfo);
    internal unsafe delegate void vkCmdDebugMarkerEndEXT_t(VkCommandBuffer commandBuffer);
    internal unsafe delegate void vkCmdDebugMarkerInsertEXT_t(VkCommandBuffer commandBuffer, VkDebugMarkerMarkerInfoEXT* pMarkerInfo);

    internal unsafe delegate void vkGetBufferMemoryRequirements2_t(VkDevice device, VkBufferMemoryRequirementsInfo2* pInfo, VkMemoryRequirements2* pMemoryRequirements);
    internal unsafe delegate void vkGetImageMemoryRequirements2_t(VkDevice device, VkImageMemoryRequirementsInfo2* pInfo, VkMemoryRequirements2* pMemoryRequirements);

    // VK_EXT_metal_surface
    //! made public

    public unsafe delegate VkResult vkCreateMetalSurfaceEXT_t(
        VkInstance instance,
        VkMetalSurfaceCreateInfoEXT* pCreateInfo,
        VkAllocationCallbacks* pAllocator,
        VkSurfaceKHR* pSurface);

    public unsafe struct VkMetalSurfaceCreateInfoEXT
    {
        public const VkStructureType VK_STRUCTURE_TYPE_METAL_SURFACE_CREATE_INFO_EXT = (VkStructureType)1000217000;

        public VkStructureType sType;
        public void* pNext;
        public uint flags;
        public void* pLayer;
    }
}
