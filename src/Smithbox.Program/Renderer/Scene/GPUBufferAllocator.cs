using StudioCore.Memory;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using Tracy;
using Veldrid;
using Vortice.Vulkan;
using static Google.Protobuf.Reflection.SourceCodeInfo.Types;

namespace StudioCore.Renderer;

public class GPUBufferAllocator
{
    private const float GROWTH_FACTOR = 1.5f; // Grow by 50% each time
    private const uint MIN_GROWTH_SIZE = 10 * 1024 * 1024; // Minimum 10MB growth

    private readonly object _allocationLock = new();

    private readonly List<GPUBufferHandle> _allocations = new();

    private FreeListAllocator _allocator;

    private ResourceLayout _bufferLayout;
    private ResourceSet _bufferResourceSet;

    // Per-object resource set over the backing buffer, for renderables that read from it in their own layout.
    // Recreated when the backing buffer is replaced, so draws must ask for it each frame rather than keep it.
    private ResourceSet _objectResourceSet;
    private ResourceLayout _objectResourceLayout;

    private readonly VkAccessFlags2 _dstAccessFlags = VkAccessFlags2.None;

    private DeviceBuffer _stagingBuffer;
    private DeviceBuffer _backingBuffer;

    private readonly VkBufferUsageFlags _usage;
    private readonly uint _stride;
    private readonly string _name;
    private readonly VkShaderStageFlags _stages;
    private readonly bool _hasResourceSet;

    public GPUBufferAllocator(uint initialSize, VkBufferUsageFlags usage)
    {
        _usage = usage;
        _stride = 0;
        _hasResourceSet = false;

        CreateBuffers(initialSize);
        _dstAccessFlags = Util.AccessFlagsFromBufferUsageFlags(usage);
    }

    public GPUBufferAllocator(uint initialSize, VkBufferUsageFlags usage, uint stride)
    {
        _usage = usage;
        _stride = stride;
        _hasResourceSet = false;

        CreateBuffers(initialSize);
        _dstAccessFlags = Util.AccessFlagsFromBufferUsageFlags(usage);
    }

    public GPUBufferAllocator(string name, uint initialSize, VkBufferUsageFlags usage, uint stride,
        VkShaderStageFlags stages)
    {
        _usage = usage;
        _stride = stride;
        _name = name;
        _stages = stages;
        _hasResourceSet = true;

        CreateBuffers(initialSize);
        _dstAccessFlags = Util.AccessFlagsFromBufferUsageFlags(usage);

        CreateResourceSet();
    }

    public long BufferSize { get; private set; }

    public DeviceBuffer BackingBuffer => _backingBuffer;

    private void CreateBuffers(uint size)
    {
        BufferDescription desc = new(
            size,
            _usage | VkBufferUsageFlags.TransferDst | VkBufferUsageFlags.TransferSrc,
            VmaMemoryUsage.Auto,
            0,
            _stride);
        _backingBuffer = SceneRenderer.Factory.CreateBuffer(desc);
        _backingBuffer.Name = $"{_name} (pool buffer)"; // names it in the device lost report

        desc = new BufferDescription(
            size,
            VkBufferUsageFlags.TransferSrc | VkBufferUsageFlags.TransferDst,
            VmaMemoryUsage.Auto,
            VmaAllocationCreateFlags.Mapped);
        _stagingBuffer = SceneRenderer.Factory.CreateBuffer(desc);

        BufferSize = size;
        _allocator = new FreeListAllocator(size);
    }

    /// <summary>
    ///     Makes the resource set over the current backing buffer and returns the one it replaces, which the caller
    ///     disposes once no frame uses it. The layout is made once and kept: pipelines are built with it, and are
    ///     cached for the life of the program.
    /// </summary>
    private ResourceSet CreateResourceSet()
    {
        if (!_hasResourceSet)
            return null;

        if (_bufferLayout == null)
        {
            ResourceLayoutDescription layoutdesc = new(
                new ResourceLayoutElementDescription(_name, VkDescriptorType.StorageBuffer, _stages));
            _bufferLayout = SceneRenderer.Factory.CreateResourceLayout(layoutdesc);
        }

        ResourceSet old = _bufferResourceSet;
        ResourceSetDescription rsdesc = new(_bufferLayout, _backingBuffer);
        _bufferResourceSet = SceneRenderer.Factory.CreateResourceSet(rsdesc);
        return old;
    }

    // Set by a resize: the contents of the replaced buffer still have to be copied into the new one, and the
    // replaced objects disposed once that copy has run
    private DeviceBuffer _migrateFrom;
    private uint _migrateSize;
    private readonly List<IDisposable> _migrateDisposals = new();

    /// <summary>
    ///     Copies the replaced buffer's contents into the current one, if a resize left that to do. Every write to the
    ///     backing buffer calls this first on the command list it writes with, so the copy comes before any write to the
    ///     new buffer. Were it to come after, it would overwrite those writes with older data.
    /// </summary>
    private void MigrateIfPending(CommandList cl)
    {
        DeviceBuffer from;
        uint size;
        DeviceBuffer to;
        IDisposable[] disposals;

        lock (_allocationLock)
        {
            if (_migrateFrom == null)
            {
                return;
            }

            from = _migrateFrom;
            size = _migrateSize;
            to = _backingBuffer;
            disposals = _migrateDisposals.ToArray();
            _migrateFrom = null;
            _migrateDisposals.Clear();
        }

        cl.CopyBuffer(from, 0, to, 0, size);

        // Later writes are transfers too, so they wait on the copy as well as the shaders do
        cl.BufferBarrier(to,
            VkPipelineStageFlags2.Transfer,
            VkAccessFlags2.TransferWrite,
            VkPipelineStageFlags2.AllGraphics | VkPipelineStageFlags2.Transfer,
            _dstAccessFlags | VkAccessFlags2.TransferWrite | VkAccessFlags2.TransferRead);

        // Dispose the replaced objects after the copy has been submitted
        SceneRenderer.AddBackgroundUploadTask((d, c) =>
        {
            foreach (IDisposable obj in disposals)
            {
                obj.Dispose();
            }
        });
    }

    /// <summary>
    ///     Records work that writes the backing buffer from a shader (a compute dispatch), as the handles' fills do for
    ///     transfers: under the lock, after any pending migration copy, so the copy can't later overwrite what it
    ///     writes. <paramref name="record" /> gets the backing buffer to bind.
    /// </summary>
    public void RecordShaderWrite(CommandList cl, Action<DeviceBuffer> record)
    {
        lock (_allocationLock)
        {
            MigrateIfPending(cl);
            record(_backingBuffer);
        }
    }

    private void ResizeBuffer(uint newSize)
    {
        lock (_allocationLock)
        {
            // Create new larger buffers
            var oldBackingBuffer = _backingBuffer;
            var oldStagingBuffer = _stagingBuffer;
            var oldSize = (uint)BufferSize;

            BufferDescription desc = new(
                newSize,
                _usage | VkBufferUsageFlags.TransferDst | VkBufferUsageFlags.TransferSrc,
                VmaMemoryUsage.Auto,
                0,
                _stride);
            _backingBuffer = SceneRenderer.Factory.CreateBuffer(desc);
            _backingBuffer.Name = $"{_name} (pool buffer)"; // names it in the device lost report

            desc = new BufferDescription(
                newSize,
                VkBufferUsageFlags.TransferSrc | VkBufferUsageFlags.TransferDst,
                VmaMemoryUsage.Auto,
                VmaAllocationCreateFlags.Mapped);
            _stagingBuffer = SceneRenderer.Factory.CreateBuffer(desc);

            // Sets over the old buffer go with it; the next draw makes one over the new buffer
            if (_objectResourceSet != null)
            {
                _migrateDisposals.Add(_objectResourceSet);
                _objectResourceSet = null;
            }

            if (_migrateFrom == null)
            {
                // The old buffer holds the data, so it is copied into the new one
                _migrateFrom = oldBackingBuffer;
                _migrateSize = oldSize;
            }
            else
            {
                // Grown again before the last copy ran, so nothing was written to the buffer being replaced:
                // the data is still all in the one the pending copy reads from, which is now copied here instead
                _migrateDisposals.Add(oldBackingBuffer);
            }

            _migrateDisposals.Add(oldStagingBuffer);

            // Runs the copy if no write to the new buffer has already done so
            SceneRenderer.AddBackgroundUploadTask((device, cl) => MigrateIfPending(cl));

            // Update allocator
            var oldAllocator = _allocator;
            _allocator = new FreeListAllocator(newSize);

            // Copy allocations from old allocator
            foreach (var allocation in _allocations)
            {
                if (!_allocator.AllocAt(allocation.AllocationStart, allocation.AllocationSize))
                {
                    throw new Exception(
                        LOC.Get("REND_Buffer_Failed_Allocation_Migration", allocation.AllocationStart));
                }
            }

            BufferSize = newSize;

            // Recreate resource set if needed
            ResourceSet oldResourceSet = CreateResourceSet();
            if (oldResourceSet != null)
            {
                _migrateDisposals.Add(oldResourceSet);
            }
        }
    }

    public GPUBufferHandle Allocate(uint size, int alignment)
    {
        GPUBufferHandle handle;
        lock (_allocationLock)
        {
            uint addr;

            // Try to allocate
            if (!_allocator.AlignedAlloc(size, (uint)alignment, out addr))
            {
                // Calculate new size
                uint requiredSize = (uint)BufferSize + size;
                uint growthSize = Math.Max((uint)(BufferSize * GROWTH_FACTOR), requiredSize);
                growthSize = Math.Max(growthSize, (uint)BufferSize + MIN_GROWTH_SIZE);

                // Log the resize
                // Console.WriteLine($"GPUBufferAllocator: Resizing buffer from {BufferSize / (1024.0 * 1024.0):F2}MB to {growthSize / (1024.0 * 1024.0):F2}MB");
                // Resize and try again
                ResizeBuffer(growthSize);

                if (!_allocator.AlignedAlloc(size, (uint)alignment, out addr))
                {
                    throw new Exception(
                        LOC.Get("REND_Buffer_GPU_Allocation_Failed", size, BufferSize));
                }
            }

            handle = new GPUBufferHandle(this, addr, size);
            _allocations.Add(handle);
        }

        return handle;
    }

    /// <summary>
    /// Allocates without growing the buffer, for allocators with a fixed budget.
    /// </summary>
    public GPUBufferHandle TryAllocate(uint size, int alignment)
    {
        lock (_allocationLock)
        {
            if (!_allocator.AlignedAlloc(size, (uint)alignment, out var addr))
            {
                return null;
            }

            var handle = new GPUBufferHandle(this, addr, size);
            _allocations.Add(handle);
            return handle;
        }
    }

    private void Free(uint addr)
    {
        lock (_allocationLock)
        {
            _allocator.Free(addr);
        }
    }

    public void BindAsVertexBuffer(CommandList cl)
    {
        cl.SetVertexBuffer(0, _backingBuffer);
    }

    public void BindAsIndexBuffer(CommandList cl, VkIndexType indexformat)
    {
        cl.SetIndexBuffer(_backingBuffer, indexformat);
    }

    public ResourceLayout GetLayout()
    {
        return _bufferLayout;
    }

    /// <summary>
    ///     A resource set over the current backing buffer in the given layout. The buffer is replaced when it grows,
    ///     which also replaces this set, so it is looked up for each draw rather than stored.
    /// </summary>
    public ResourceSet GetObjectResourceSet(ResourceLayout layout)
    {
        lock (_allocationLock)
        {
            if (_objectResourceSet == null || _objectResourceLayout != layout)
            {
                _objectResourceSet?.Dispose();
                _objectResourceSet = SceneRenderer.Factory.CreateResourceSet(
                    new ResourceSetDescription(layout, _backingBuffer));
                _objectResourceLayout = layout;
            }

            return _objectResourceSet;
        }
    }

    public void BindAsResourceSet(CommandList cl, uint slot)
    {
        if (_bufferResourceSet != null)
        {
            cl.SetGraphicsResourceSet(slot, _bufferResourceSet);
        }
    }

    /// <summary>
    /// Get allocation statistics for monitoring
    /// </summary>
    public (long totalSize, int allocationCount, long usedSpace) GetStats()
    {
        lock (_allocationLock)
        {
            long usedSpace = 0;
            foreach (var allocation in _allocations)
            {
                usedSpace += allocation.AllocationSize;
            }
            return (BufferSize, _allocations.Count, usedSpace);
        }
    }

    public class GPUBufferHandle : IDisposable
    {
        private readonly GPUBufferAllocator _allocator;
        private bool disposedValue;

        public GPUBufferHandle(GPUBufferAllocator alloc, uint start, uint size)
        {
            _allocator = alloc;
            AllocationStart = start;
            AllocationSize = size;
        }

        public uint AllocationStart { get; }
        public uint AllocationSize { get; }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        // Every write below runs under the allocator's lock. The writes are recorded on the render thread, while
        // Allocate can resize the buffer from a loader thread at any moment (a map load allocates thousands of
        // materials). Unlocked, a resize landing between MigrateIfPending and the write sent the write to the new
        // buffer before the migration copy, which then overwrote it with the old buffer's contents: the material
        // kept its defaults (untextured BB map pieces, see Claude/Documentation/Materials and Textures.md (Material fidelity)).
        // Under the lock, the migration copy, the staging buffer and the backing buffer all belong to one size.

        public void FillBuffer<T>(T[] data, Action completionHandler = null) where T : struct
        {
            SceneRenderer.AddBackgroundUploadTask((device, cl) =>
            {
                lock (_allocator._allocationLock)
                {
                    _allocator.MigrateIfPending(cl);
                    device.UpdateBuffer(_allocator._stagingBuffer, AllocationStart, data);
                    cl.CopyBuffer(_allocator._stagingBuffer, AllocationStart, _allocator._backingBuffer,
                        AllocationStart, AllocationSize);
                }

                if (completionHandler != null)
                {
                    completionHandler.Invoke();
                }
            });
        }

        public void FillBuffer<T>(CommandList cl, T[] data) where T : struct
        {
            lock (_allocator._allocationLock)
            {
                _allocator.MigrateIfPending(cl);
                cl.UpdateBuffer(_allocator._backingBuffer, AllocationStart, data);
            }
        }

        public void FillBuffer<T>(T data, Action completionHandler = null) where T : struct
        {
            SceneRenderer.AddBackgroundUploadTask((device, cl) =>
            {
                lock (_allocator._allocationLock)
                {
                    _allocator.MigrateIfPending(cl);
                    cl.UpdateBuffer(_allocator._backingBuffer, AllocationStart, ref data);
                }

                if (completionHandler != null)
                {
                    completionHandler.Invoke();
                }
            });
        }

        public void FillBuffer<T>(GraphicsDevice d, CommandList cl, ref T data) where T : struct
        {
            lock (_allocator._allocationLock)
            {
                _allocator.MigrateIfPending(cl);
                d.UpdateBuffer(_allocator._stagingBuffer, AllocationStart, data);
                cl.CopyBuffer(_allocator._stagingBuffer,
                    AllocationStart,
                    _allocator._backingBuffer,
                    AllocationStart,
                    AllocationSize);
                cl.BufferBarrier(_allocator._backingBuffer,
                    VkPipelineStageFlags2.Transfer,
                    VkAccessFlags2.TransferWrite,
                    VkPipelineStageFlags2.AllGraphics,
                    _allocator._dstAccessFlags);
            }
        }

        public void FillBuffer<T>(GraphicsDevice d, CommandList cl, T[] data) where T : struct
        {
            lock (_allocator._allocationLock)
            {
                _allocator.MigrateIfPending(cl);
                d.UpdateBuffer(_allocator._stagingBuffer, AllocationStart, data);
                cl.CopyBuffer(_allocator._stagingBuffer,
                    AllocationStart,
                    _allocator._backingBuffer,
                    AllocationStart,
                    AllocationSize);
                cl.BufferBarrier(_allocator._backingBuffer,
                    VkPipelineStageFlags2.Transfer,
                    VkAccessFlags2.TransferWrite,
                    VkPipelineStageFlags2.AllGraphics,
                    _allocator._dstAccessFlags);
            }
        }

        public void FillBuffer(IntPtr data, uint size, Action completionHandler)
        {
            SceneRenderer.AddBackgroundUploadTask((device, cl) =>
            {
                lock (_allocator._allocationLock)
                {
                    _allocator.MigrateIfPending(cl);
                    cl.UpdateBuffer(_allocator._backingBuffer, AllocationStart, data, size);
                }

                completionHandler.Invoke();
            });
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    lock (_allocator._allocationLock)
                    {
                        _allocator._allocations.Remove(this);
                        _allocator.Free(AllocationStart);
                    }
                }

                disposedValue = true;
            }
        }
    }
}

/// <summary>
///     Allocator for vertex/index buffers. Maintains a set of smaller megabuffers
///     and tries to batch allocations together behind the scenes.
///     Now supports dynamic buffer sizing that grows as needed.
/// </summary>
public class VertexIndexBufferAllocator
{
    private const float GROWTH_FACTOR = 1.5f;
    private const uint MIN_VERTEX_SIZE = 64 * 1024 * 1024;   // 64MB minimum for vertex buffers
    private const uint MIN_INDEX_SIZE = 32 * 1024 * 1024;    // 32MB minimum for index buffers

    private readonly object _allocationLock = new();

    private readonly List<VertexIndexBufferHandle> _allocations = new();
    private readonly List<VertexIndexBuffer> _buffers = new();

    private readonly GraphicsDevice _device;
    private uint _maxIndicesSize;
    private uint _maxVertsSize;

    private VertexIndexBuffer _currentStaging;

    private ConcurrentQueue<VertexIndexBuffer> _pendingUpload = new();

    public VertexIndexBufferAllocator(GraphicsDevice gd, uint initialMaxVertsSize, uint initialMaxIndicesSize)
    {
        _device = gd;
        _maxVertsSize = Math.Max(initialMaxVertsSize, MIN_VERTEX_SIZE);
        _maxIndicesSize = Math.Max(initialMaxIndicesSize, MIN_INDEX_SIZE);

        _currentStaging = CreateNewStagingBuffer();
        _buffers.Add(_currentStaging);
    }

    public long TotalVertexFootprint
    {
        get
        {
            long total = 0;
            foreach (VertexIndexBuffer a in _buffers)
            {
                if (a != null)
                {
                    total += a._bufferSizeVert;
                }
            }

            return total;
        }
    }

    public long TotalIndexFootprint
    {
        get
        {
            long total = 0;
            foreach (VertexIndexBuffer a in _buffers)
            {
                if (a != null)
                {
                    total += a._bufferSizeIndex;
                }
            }

            return total;
        }
    }

    private VertexIndexBuffer CreateNewStagingBuffer()
    {
        var staging = new VertexIndexBuffer(_device);
        staging.BufferIndex = _buffers.Count;

        BufferDescription desc = new(
            _maxVertsSize,
            VkBufferUsageFlags.TransferSrc | VkBufferUsageFlags.TransferDst,
            VmaMemoryUsage.Auto,
            VmaAllocationCreateFlags.Mapped);
        staging._stagingBufferVerts = SceneRenderer.Factory.CreateBuffer(desc);
        staging._mappedStagingBufferVerts = _device.Map(staging._stagingBufferVerts, MapMode.Write);

        desc = new BufferDescription(
            _maxIndicesSize,
            VkBufferUsageFlags.TransferSrc | VkBufferUsageFlags.TransferDst,
            VmaMemoryUsage.Auto,
            VmaAllocationCreateFlags.Mapped);
        staging._stagingBufferIndices = SceneRenderer.Factory.CreateBuffer(desc);
        staging._mappedStagingBufferIndices = _device.Map(staging._stagingBufferIndices, MapMode.Write);

        return staging;
    }

    private void GrowStagingBuffers(uint requiredVertSize, uint requiredIndexSize)
    {
        // Calculate new sizes
        uint newVertSize = _maxVertsSize;
        uint newIndexSize = _maxIndicesSize;

        while (newVertSize < requiredVertSize)
        {
            newVertSize = Math.Max((uint)(newVertSize * GROWTH_FACTOR), newVertSize + MIN_VERTEX_SIZE);
        }

        while (newIndexSize < requiredIndexSize)
        {
            newIndexSize = Math.Max((uint)(newIndexSize * GROWTH_FACTOR), newIndexSize + MIN_INDEX_SIZE);
        }

        //Console.WriteLine($"VertexIndexBufferAllocator: Growing buffers");
        //Console.WriteLine($"  Vertex: {_maxVertsSize / (1024.0 * 1024.0):F2}MB → {newVertSize / (1024.0 * 1024.0):F2}MB");
        //Console.WriteLine($"  Index:  {_maxIndicesSize / (1024.0 * 1024.0):F2}MB → {newIndexSize / (1024.0 * 1024.0):F2}MB");

        _maxVertsSize = newVertSize;
        _maxIndicesSize = newIndexSize;
    }

    public VertexIndexBufferHandle Allocate(uint vsize, uint isize, int valignment, int ialignment,
        Action<VertexIndexBufferHandle> onStaging = null)
    {
        VertexIndexBufferHandle handle;
        var needsFlush = false;

        lock (_allocationLock)
        {
            long val = 0;
            long ial = 0;
            if (_currentStaging._stagingVertsSize % valignment != 0)
            {
                val += valignment - (_currentStaging._stagingVertsSize % valignment);
            }

            if (_currentStaging._stagingIndicesSize % ialignment != 0)
            {
                ial += ialignment - (_currentStaging._stagingIndicesSize % ialignment);
            }

            uint requiredVertSize = (uint)(_currentStaging._stagingVertsSize + vsize + val);
            uint requiredIndexSize = (uint)(_currentStaging._stagingIndicesSize + isize + ial);

            // Check if allocation exceeds current buffer capacity
            bool vertexOverflow = requiredVertSize > _maxVertsSize;
            bool indexOverflow = requiredIndexSize > _maxIndicesSize;

            // If a single allocation is too large for current max sizes, grow the max sizes
            if (vertexOverflow || indexOverflow)
            {
                // Check if this is because we need larger buffers overall
                if (vsize + val > _maxVertsSize || isize + ial > _maxIndicesSize)
                {
                    // Single allocation is bigger than max size - need to grow
                    GrowStagingBuffers(
                        Math.Max(vsize + (uint)val, _maxVertsSize),
                        Math.Max(isize + (uint)ial, _maxIndicesSize)
                    );
                }

                // Flush current staging buffer and create new one with new size
                _currentStaging._allocationsFull = true;
                _currentStaging.FlushIfNeeded();

                _currentStaging = CreateNewStagingBuffer();
                _buffers.Add(_currentStaging);

                // Recalculate alignment for new buffer
                val = 0;
                ial = 0;
                if (_currentStaging._stagingVertsSize % valignment != 0)
                {
                    val += valignment - (_currentStaging._stagingVertsSize % valignment);
                }
                if (_currentStaging._stagingIndicesSize % ialignment != 0)
                {
                    ial += ialignment - (_currentStaging._stagingIndicesSize % ialignment);
                }
            }
            else if (_currentStaging._stagingVertsSize + vsize + val > _maxVertsSize ||
                     _currentStaging._stagingIndicesSize + isize + ial > _maxIndicesSize)
            {
                // Buffer won't fit in current megabuffer, but it would fit in a new one
                _currentStaging._allocationsFull = true;
                _currentStaging.FlushIfNeeded();

                _currentStaging = CreateNewStagingBuffer();
                _buffers.Add(_currentStaging);

                // Reset alignment calculations
                val = 0;
                ial = 0;
            }

            // Add to currently staging megabuffer
            handle = new VertexIndexBufferHandle(this, _currentStaging,
                (uint)(_currentStaging._stagingVertsSize + val), vsize,
                (uint)(_currentStaging._stagingIndicesSize + ial), isize);
            _currentStaging._stagingVertsSize += vsize + val;
            _currentStaging._stagingIndicesSize += isize + ial;
            _allocations.Add(handle);

            if (onStaging != null)
            {
                onStaging.Invoke(handle);
            }

            _currentStaging._handleCount++;
            _lastAllocationMs = Environment.TickCount64;
        }

        if (needsFlush)
        {
            FlushStaging();
        }

        return handle;
    }

    public bool HasStagingOrPending()
    {
        if (_currentStaging._stagingVertsSize > 0)
        {
            return true;
        }

        return false;
    }

    public void FlushStaging(bool full = false)
    {
        lock (_allocationLock)
        {
            _currentStaging._allocationsFull = true;
            _currentStaging.FlushIfNeeded();

            _currentStaging = CreateNewStagingBuffer();
            _buffers.Add(_currentStaging);
        }
    }

    // When the last allocation was made (Environment.TickCount64)
    private long _lastAllocationMs = Environment.TickCount64;

    /// <summary>
    ///     Uploads the staging buffer if it holds anything and nothing has been allocated from it for
    ///     <paramref name="idleMs" />. Without this, a part filled buffer is only uploaded once loading stops
    ///     altogether, and a long load (a large map runs ~100 jobs at once) keeps the geometry in it off screen,
    ///     with its renderables waiting, until the very end. True if it was flushed.
    /// </summary>
    public bool FlushIfIdle(long idleMs)
    {
        lock (_allocationLock)
        {
            if (_currentStaging._stagingVertsSize == 0 && _currentStaging._stagingIndicesSize == 0)
            {
                return false;
            }

            var now = Environment.TickCount64;
            if (now - _lastAllocationMs < idleMs)
            {
                return false;
            }

            _lastAllocationMs = now;

            // Uploaded once the allocations still being filled are done (FlushIfNeeded runs again as each fills)
            _currentStaging._allocationsFull = true;
            _currentStaging.FlushIfNeeded();

            _currentStaging = CreateNewStagingBuffer();
            _buffers.Add(_currentStaging);
            return true;
        }
    }

    public bool BindAsVertexBuffer(CommandList cl, int index)
    {
        if (index < 0 || index >= _buffers.Count || _buffers[index] == null)
        {
            return false;
        }

        cl.SetVertexBuffer(0, _buffers[index]._backingVertBuffer);
        return true;
    }

    public bool BindAsIndexBuffer(CommandList cl, int index, VkIndexType indexformat)
    {
        if (index < 0 || index >= _buffers.Count || _buffers[index] == null)
        {
            return false;
        }

        cl.SetIndexBuffer(_buffers[index]._backingIndexBuffer, indexformat);
        return true;
    }

    /// <summary>
    /// Get statistics about buffer usage
    /// </summary>
    public (uint maxVertSize, uint maxIndexSize, int bufferCount, long totalVertFootprint, long totalIndexFootprint) GetStats()
    {
        lock (_allocationLock)
        {
            return (_maxVertsSize, _maxIndicesSize, _buffers.Count, TotalVertexFootprint, TotalIndexFootprint);
        }
    }

    public class VertexIndexBuffer
    {
        public enum Status
        {
            /// <summary>
            ///     The buffer is currently a staging buffer, and data will be
            ///     copied into the staging buffer
            /// </summary>
            Staging,

            /// <summary>
            ///     The buffer is currently being uploaded to the GPU, and cannot be mutated
            /// </summary>
            Uploading,

            /// <summary>
            ///     The allocation is resident in GPU memory, and data cannot be uploaded anymore.
            ///     The buffer is now usable for graphics purposes
            /// </summary>
            Resident
        }

        public List<VertexIndexBufferHandle> _allocations = new();
        internal bool _allocationsFull;
        public long _bufferSizeIndex;
        public long _bufferSizeVert;

        internal GraphicsDevice _device;

        internal int _flushLock;

        internal int _handleCount;
        internal int _ifillCount;
        public MappedResource _mappedStagingBufferIndices;
        public MappedResource _mappedStagingBufferVerts;
        internal bool _pendingUpload = false;
        public DeviceBuffer _stagingBufferIndices;

        public DeviceBuffer _stagingBufferVerts;
        public long _stagingIndicesSize;
        public long _stagingVertsSize;

        internal int _vfillCount;

        public VertexIndexBuffer(GraphicsDevice device)
        {
            _device = device;
            AllocStatus = Status.Staging;
        }

        // Run once the buffer is resident, e.g. renderables waiting for their geometry, rather than each of them
        // asking again on every pass of the upload queue until it is
        private readonly object _residentLock = new();
        private List<Action> _onResident;

        /// <summary>
        ///     Runs the action once the buffer is resident (on the render thread). False, and the action isn't kept,
        ///     if it already is.
        /// </summary>
        public bool RunWhenResident(Action action)
        {
            lock (_residentLock)
            {
                if (AllocStatus == Status.Resident)
                {
                    return false;
                }

                (_onResident ??= new List<Action>()).Add(action);
                return true;
            }
        }

        private void MarkResident()
        {
            List<Action> waiting;

            lock (_residentLock)
            {
                AllocStatus = Status.Resident;
                waiting = _onResident;
                _onResident = null;
            }

            if (waiting == null)
            {
                return;
            }

            foreach (Action action in waiting)
            {
                action();
            }
        }

        public Status AllocStatus { get; internal set; }

        public int BufferIndex { get; internal set; } = -1;

        public DeviceBuffer _backingVertBuffer { get; internal set; }
        public DeviceBuffer _backingIndexBuffer { get; internal set; }

        internal void FlushIfNeeded()
        {
            if (_allocationsFull && _handleCount == _vfillCount && _handleCount == _ifillCount)
            {
                // Ensure that only one thread is actually doing the flushing
                if (Interlocked.CompareExchange(ref _flushLock, 1, 0) != 0)
                {
                    return;
                }

                if (AllocStatus != Status.Staging)
                {
                    throw new Exception(LOC.Get("REND_Buffer_Not_Staging"));
                }

                AllocStatus = Status.Uploading;
                SceneRenderer.AddBackgroundUploadTask((d, cl) =>
                {
                    Profiler.___tracy_c_zone_context ctx = Profiler.TracyCZoneN(1,
                        $@"Buffer flush {BufferIndex}, v: {_stagingVertsSize}, i: {_stagingIndicesSize}");
                    _bufferSizeVert = _stagingVertsSize;
                    _bufferSizeIndex = _stagingIndicesSize;
                    BufferDescription vd = new(
                        (uint)_stagingVertsSize,
                        VkBufferUsageFlags.VertexBuffer | VkBufferUsageFlags.TransferDst,
                        VmaMemoryUsage.Auto,
                        0);
                    BufferDescription id = new(
                        (uint)_stagingIndicesSize,
                        VkBufferUsageFlags.IndexBuffer | VkBufferUsageFlags.TransferDst,
                        VmaMemoryUsage.Auto,
                        0);
                    _backingVertBuffer = d.ResourceFactory.CreateBuffer(ref vd);
                    _backingIndexBuffer = d.ResourceFactory.CreateBuffer(ref id);
                    _backingVertBuffer.Name = "Geometry vertices"; // names them in the device lost report
                    _backingIndexBuffer.Name = "Geometry indices";

                    _device.Unmap(_stagingBufferVerts);
                    _device.Unmap(_stagingBufferIndices);

                    SceneRenderer.AddAsyncTransfer(_backingVertBuffer,
                        _stagingBufferVerts,
                        VkAccessFlags2.VertexAttributeRead,
                        d =>
                        {
                            Profiler.___tracy_c_zone_context ctx2 =
                                Profiler.TracyCZoneN(1, $@"Buffer {BufferIndex} V transfer done");
                            _stagingBufferVerts.Dispose();
                            _stagingBufferVerts = null;
                            Profiler.TracyCZoneEnd(ctx2);
                        });
                    SceneRenderer.AddAsyncTransfer(_backingIndexBuffer,
                        _stagingBufferIndices,
                        VkAccessFlags2.IndexRead,
                        d =>
                        {
                            Profiler.___tracy_c_zone_context ctx2 =
                                Profiler.TracyCZoneN(1, $@"Buffer {BufferIndex} I transfer done");
                            _stagingVertsSize = 0;
                            _stagingIndicesSize = 0;
                            _stagingBufferIndices.Dispose();
                            _stagingBufferIndices = null;
                            MarkResident();
                            Profiler.TracyCZoneEnd(ctx2);
                        });
                    Profiler.TracyCZoneEnd(ctx);
                });
                Interlocked.CompareExchange(ref _flushLock, 0, 1);
            }
        }
    }

    public class VertexIndexBufferHandle : IDisposable
    {
        private VertexIndexBufferAllocator _allocator;
        internal VertexIndexBuffer _buffer;
        private bool _ifilled;

        internal Action<VertexIndexBufferHandle> _onStagedAction = null;

        private bool _vfilled;

        internal VertexIndexBufferHandle(VertexIndexBufferAllocator alloc, VertexIndexBuffer staging)
        {
            _allocator = alloc;
            _buffer = staging;
        }

        internal VertexIndexBufferHandle(VertexIndexBufferAllocator alloc, VertexIndexBuffer staging, uint vstart,
            uint vsize, uint istart, uint isize)
        {
            _allocator = alloc;
            _buffer = staging;
            VAllocationStart = vstart;
            VAllocationSize = vsize;
            IAllocationStart = istart;
            IAllocationSize = isize;
        }

        public uint VAllocationStart { get; internal set; }
        public uint VAllocationSize { get; internal set; }
        public uint IAllocationStart { get; internal set; }
        public uint IAllocationSize { get; internal set; }

        public VertexIndexBuffer.Status AllocStatus => _buffer.AllocStatus;

        /// <summary>
        ///     Runs the action once this allocation's buffer is resident. False if it already is, or the handle has
        ///     been disposed, in which case the action isn't kept.
        /// </summary>
        public bool RunWhenResident(Action action)
        {
            VertexIndexBuffer buffer = _buffer;
            return buffer != null && buffer.RunWhenResident(action);
        }

        public int BufferIndex => _buffer != null ? _buffer.BufferIndex : -1;

        public void SetVFilled()
        {
            _vfilled = true;
            Interlocked.Increment(ref _buffer._vfillCount);
            _buffer.FlushIfNeeded();
        }

        public void SetIFilled()
        {
            _ifilled = true;
            Interlocked.Increment(ref _buffer._ifillCount);
            _buffer.FlushIfNeeded();
        }

        public void FillVBuffer<T>(T[] vdata, Action completionHandler = null) where T : struct
        {
            SceneRenderer.AddLowPriorityBackgroundUploadTask((device, cl) =>
            {
                if (_buffer == null)
                {
                    return;
                }

                Profiler.___tracy_c_zone_context ctx = Profiler.TracyCZoneN(1, @"FillVBuffer");
                if (_buffer.AllocStatus == VertexIndexBuffer.Status.Staging)
                {
                    cl.UpdateBuffer(_buffer._stagingBufferVerts, VAllocationStart, vdata);
                }
                else
                {
                    throw new Exception(LOC.Get("REND_Buffer_Copy_To_Not_Staging"));
                }

                if (completionHandler != null)
                {
                    completionHandler.Invoke();
                }

                SetVFilled();
                Profiler.TracyCZoneEnd(ctx);
            });
        }

        public void FillIBuffer<T>(T[] idata, Action completionHandler = null) where T : struct
        {
            SceneRenderer.AddLowPriorityBackgroundUploadTask((device, cl) =>
            {
                if (_buffer == null)
                {
                    return;
                }

                Profiler.___tracy_c_zone_context ctx = Profiler.TracyCZoneN(1, @"FillIBuffer");
                if (_buffer.AllocStatus == VertexIndexBuffer.Status.Staging)
                {
                    cl.UpdateBuffer(_buffer._stagingBufferIndices, IAllocationStart, idata);
                }
                else
                {
                    throw new Exception(LOC.Get("REND_Buffer_Copy_To_Not_Staging"));
                }

                if (completionHandler != null)
                {
                    completionHandler.Invoke();
                }

                SetIFilled();
                Profiler.TracyCZoneEnd(ctx);
            });
        }

        /// <summary>
        ///     Rewrites this allocation's vertices once its buffer is on the GPU (resident): for meshes whose vertices
        ///     change after loading, such as the FaceGen Editor's morphed faces. <paramref name="data" /> is the whole
        ///     allocation. Done on the render thread; ignored if the buffer isn't resident, or the handle is gone.
        /// </summary>
        public void UpdateResidentVertices(byte[] data)
        {
            if (data.Length > VAllocationSize)
            {
                return;
            }

            SceneRenderer.AddBackgroundUploadTask((device, cl) =>
            {
                VertexIndexBuffer buffer = _buffer;

                if (buffer == null || buffer.AllocStatus != VertexIndexBuffer.Status.Resident ||
                    buffer._backingVertBuffer == null)
                {
                    return;
                }

                cl.UpdateBuffer(buffer._backingVertBuffer, VAllocationStart, data);
                cl.BufferBarrier(buffer._backingVertBuffer,
                    VkPipelineStageFlags2.Transfer,
                    VkAccessFlags2.TransferWrite,
                    VkPipelineStageFlags2.AllGraphics,
                    VkAccessFlags2.VertexAttributeRead);
            });
        }

        public unsafe IntPtr MapVBuffer()
        {
            if (_buffer == null || _buffer.AllocStatus != VertexIndexBuffer.Status.Staging)
            {
                throw new Exception(LOC.Get("REND_Buffer_Map_Vertex_Non_Staging"));
            }

            return new IntPtr((byte*)_buffer._mappedStagingBufferVerts.Data.ToPointer() + VAllocationStart);
        }

        public void UnmapVBuffer()
        {
            if (_buffer == null || _buffer.AllocStatus != VertexIndexBuffer.Status.Staging)
            {
                throw new Exception(LOC.Get("REND_Buffer_Unmap_Vertex_Non_Staging"));
            }

            SetVFilled();
        }

        public unsafe IntPtr MapIBuffer()
        {
            if (_buffer == null || _buffer.AllocStatus != VertexIndexBuffer.Status.Staging)
            {
                throw new Exception(LOC.Get("REND_Buffer_Map_Index_Non_Staging"));
            }

            return new IntPtr((byte*)_buffer._mappedStagingBufferIndices.Data.ToPointer() + IAllocationStart);
        }

        public void UnmapIBuffer()
        {
            if (_buffer == null || _buffer.AllocStatus != VertexIndexBuffer.Status.Staging)
            {
                throw new Exception(LOC.Get("Attempt to map vertex buffer that isn't staging"));
            }

            SetIFilled();
        }

        #region IDisposable Support

        private bool disposedValue;

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                VertexIndexBufferAllocator allocator = _allocator;
                VertexIndexBuffer buffer = _buffer;

                if (buffer != null)
                {
                    var flush = false;

                    // Handles are disposed on any thread, the finalizer's included, while others are being allocated,
                    // so the counts are changed under the allocation lock as they are in Allocate. A lost update would
                    // free a buffer that is still drawn from.
                    lock (allocator._allocationLock)
                    {
                        allocator._allocations.Remove(this);
                        buffer._handleCount--;

                        if (_vfilled)
                        {
                            Interlocked.Decrement(ref buffer._vfillCount);
                        }

                        if (_ifilled)
                        {
                            Interlocked.Decrement(ref buffer._ifillCount);
                        }

                        if (buffer._handleCount <= 0 && buffer.AllocStatus == VertexIndexBuffer.Status.Resident)
                        {
                            buffer._backingVertBuffer.Dispose();
                            buffer._backingIndexBuffer.Dispose();
                            allocator._buffers[buffer.BufferIndex] = null;
                        }
                        else if (buffer.AllocStatus == VertexIndexBuffer.Status.Staging)
                        {
                            flush = true;
                        }
                    }

                    // A staging buffer is uploaded once all of its handles are filled, so this handle going away
                    // unfilled may be what the upload was waiting for
                    if (flush)
                    {
                        buffer.FlushIfNeeded();
                    }

                    _buffer = null;
                    _allocator = null;
                }

                disposedValue = true;
            }
        }

        ~VertexIndexBufferHandle()
        {
            Dispose(false);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        #endregion
    }
}
