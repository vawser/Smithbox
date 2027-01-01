using SoulsFormats;
using StudioCore.Developer;
using StudioCore.Editors.MapEditor;
using StudioCore.Editors.ParamEditor;
using StudioCore.Editors.TextureViewer;
using StudioCore.Memory;
using StudioCore.Utilities;
using System.Drawing;
using System.Numerics;
using System.Runtime.CompilerServices;
using Veldrid;
using Vortice.Vulkan;

namespace StudioCore.Renderer;

/// <summary>
///     Low level texture pool that maintains an array of descriptor sets that can
///     be bound to a shader.
/// </summary>
public class TexturePool
{
    /// <summary>
    ///     Hard upper bound for a pool. Texture indices are packed into 16 bit values in the material
    ///     buffer (see <c>Material</c> and the flver shaders), so indices past this can't be addressed.
    /// </summary>
    public const uint MaxTextureCount = ushort.MaxValue + 1;

    /// <summary>The TPF format of BC1 textures that hold data rather than color</summary>
    private const byte LinearBC1Format = 108;

    /// <summary>
    ///     The TPF format of BC7 textures that hold color (diffuse, specular, lightmaps, skies) although their DDS header
    ///     says UNORM. Only DS1R uses it, where it is the BC7 counterpart of its DXT1 color textures (formats 0 and 1),
    ///     which are read as sRGB: both are authored to the same values (c1200's BC7 mane and DXT1 body). Read as UNORM,
    ///     the color is about four times too bright once linear, and stacked alpha layers come out white.
    /// </summary>
    public const byte SrgbBC7Format = 38;

    /// <summary>
    ///     Number of Frame() ticks a freed slot / replaced texture is kept before its descriptors are reset. It
    ///     is then released once every copy of the set has been rewritten without it (ReleaseDue).
    /// </summary>
    private const int RetireDelayFrames = 5;

    private readonly object _allocationLock = new();

    private readonly FreeListAllocator _allocator;

    // Guards _retired
    private readonly object _disposalLock = new();
    private readonly List<RetiredEntry> _retired = new();

    // Retired entries whose descriptors are being pointed back at the fallback, one copy of the set at a time
    // (render thread only)
    private readonly List<RetiredEntry> _resetting = new();

    // The descriptor set has one copy per frame in flight (SceneRenderer.BUFFER_COUNT), and a frame binds the copy of
    // its slot (SceneRenderer.RecordingSlot). A copy is only written once the last frame that used it has finished, so
    // no descriptor is ever rewritten while a pending frame may read it, which UpdateUnusedWhilePending doesn't allow
    // and which AMD GPUs fault on (a half-written descriptor; Claude/Documentation/AMD GPU Crash Plan.md §3.1).
    private const int CopyCount = SceneRenderer.BUFFER_COUNT;

    // Guards _dirtySlots: per copy, the slots whose descriptor that copy has yet to be given
    private readonly object _stateLock = new();
    private readonly HashSet<uint>[] _dirtySlots = Enumerable.Range(0, CopyCount).Select(_ => new HashSet<uint>()).ToArray();

    private readonly List<TextureHandle> _handles = new();

    private readonly ResourceLayout _poolLayout;
    private readonly string _resourceName;

    // The owner's copies of the set, null until first built
    private readonly ResourceSet[] _poolResourceSets = new ResourceSet[CopyCount];
    private long _lastUpdateFrame = -1;

    // A pool can share its descriptor set with a second pool, as binding 1, so another kind of texture array
    // doesn't need a descriptor set of its own. The owner keeps the set; the secondary only has slots.
    private readonly TexturePool _owner;

    /// <summary>
    ///     The pool sharing this pool's descriptor set as binding 1, if any
    /// </summary>
    public TexturePool Secondary { get; }

    // Scratch buffers for in-place descriptor updates (only touched from the render thread)
    private uint[] _updateIndices = new uint[256];
    private BindableResource[] _updateResources = new BindableResource[256];

    private sealed class RetiredEntry
    {
        public readonly int Slot; // -1 if only a texture (no pool slot) is being retired
        public readonly Texture Texture;
        public int Age;

        // Once due: the copies (bits) still to be rewritten without it, then the updates since all were
        public int PendingCopies = (1 << CopyCount) - 1;
        public int Settled;

        public RetiredEntry(int slot, Texture texture)
        {
            Slot = slot;
            Texture = texture;
        }
    }

    /// <param name="secondaryName">If set, a second pool is made that shares this pool's descriptor set as binding 1</param>
    public TexturePool(GraphicsDevice d, string name, uint poolsize, string secondaryName = null, uint secondarySize = 0)
        : this(name, poolsize, null)
    {
        if (secondaryName != null)
        {
            Secondary = new TexturePool(secondaryName, secondarySize, this);
        }

        var elements = Secondary == null
            ? new[] { LayoutElement(_resourceName, TextureCount) }
            : new[] { LayoutElement(_resourceName, TextureCount), LayoutElement(Secondary._resourceName, Secondary.TextureCount) };

        _poolLayout = d.ResourceFactory.CreateResourceLayout(new ResourceLayoutDescription(elements));
    }

    private TexturePool(string name, uint poolsize, TexturePool owner)
    {
        poolsize = Math.Min(poolsize, MaxTextureCount);
        _resourceName = name;
        _owner = owner;
        TextureCount = poolsize;
        _allocator = new FreeListAllocator(poolsize);
        for (var i = 0; i < poolsize; i++)
        {
            _handles.Add(null);
        }
    }

    private static ResourceLayoutElementDescription LayoutElement(string name, uint count)
    {
        return new ResourceLayoutElementDescription(
            name,
            VkDescriptorType.SampledImage,
            VkShaderStageFlags.Vertex | VkShaderStageFlags.Fragment,
            // UpdateAfterBind lets us rewrite descriptors after the set is bound; UpdateUnusedWhilePending
            // additionally lets us do so while earlier frames are still executing, provided they don't
            // sample the element being rewritten.
            VkDescriptorBindingFlags.UpdateAfterBind | VkDescriptorBindingFlags.UpdateUnusedWhilePending,
            count);
    }

    public uint TextureCount { get; }

    /// <summary>
    ///     How many of the pool's slots are in use.
    /// </summary>
    public int AllocatedTextureCount
    {
        get
        {
            lock (_stateLock)
            {
                return _handles.Count(h => h != null);
            }
        }
    }

    /// <summary>
    ///     True while the pool has outstanding work: descriptors to write, or retired slots/textures that
    ///     still need to age out. SceneRenderer polls this once per frame.
    /// </summary>
    public bool DescriptorTableDirty
    {
        get
        {
            if (Secondary != null && Secondary.DescriptorTableDirty)
            {
                return true;
            }

            if (HasOwnPendingWrites())
            {
                return true;
            }

            if (_resetting.Count > 0)
            {
                return true;
            }

            lock (_disposalLock)
            {
                return _retired.Count > 0;
            }
        }
    }

    // A copy of the set not yet built, or a descriptor some copy has yet to be given
    private bool HasOwnPendingWrites()
    {
        if (_owner == null && _poolResourceSets.Any(s => s == null))
        {
            return true;
        }

        lock (_stateLock)
        {
            return _dirtySlots.Any(s => s.Count > 0);
        }
    }

    /// <summary>
    ///     True while textures that have been filled are still to be written into the descriptor set. Unlike
    ///     <see cref="DescriptorTableDirty" />, retired textures ageing out don't count, as that is no loading.
    /// </summary>
    public bool HasPendingDescriptorWrites
    {
        get
        {
            if (Secondary != null && Secondary.HasPendingDescriptorWrites)
            {
                return true;
            }

            return HasOwnPendingWrites();
        }
    }

    /// <summary>
    ///     Queue a single descriptor to be rewritten, in each copy of the set when its frame slot comes round.
    /// </summary>
    internal void MarkSlotDirty(uint slot)
    {
        lock (_stateLock)
        {
            foreach (var dirty in _dirtySlots)
            {
                dirty.Add(slot);
            }
        }
    }

    private void RetireSlot(uint slot, Texture texture)
    {
        lock (_disposalLock)
        {
            _retired.Add(new RetiredEntry((int)slot, texture));
        }
    }

    private void RetireTexture(Texture texture)
    {
        lock (_disposalLock)
        {
            _retired.Add(new RetiredEntry(-1, texture));
        }
    }

    private static VkFormat GetPixelFormatFromFourCC(string str)
    {
        switch (str)
        {
            case "DXT1":
                return VkFormat.Bc1RgbaSrgbBlock;
            case "DXT3":
                return VkFormat.Bc2SrgbBlock;
            case "DXT5":
                return VkFormat.Bc3SrgbBlock;
            case "ATI1":
            case "BC4U":
                return VkFormat.Bc4UnormBlock; // Monogame workaround :fatcat:
            case "ATI2":
                return VkFormat.Bc5UnormBlock;
            // From wtf
            case "q\0\0\0":
                return VkFormat.R16G16B16A16Sfloat;
            default:
                throw new Exception(
                    LOC.Get("REND_Unknown_DDS_Type", str));
        }
    }

    private static VkFormat GetPixelFormatFromDXGI(DDS.DXGI_FORMAT fmt)
    {
        switch (fmt)
        {
            case DDS.DXGI_FORMAT.B5G5R5A1_UNORM:
                return VkFormat.B5G5R5A1UnormPack16;
            case DDS.DXGI_FORMAT.B8G8R8A8_TYPELESS:
            case DDS.DXGI_FORMAT.B8G8R8A8_UNORM:
            case DDS.DXGI_FORMAT.B8G8R8X8_TYPELESS:
            case DDS.DXGI_FORMAT.B8G8R8X8_UNORM:
                return VkFormat.B8G8R8A8Unorm;
            case DDS.DXGI_FORMAT.B8G8R8A8_UNORM_SRGB:
            case DDS.DXGI_FORMAT.B8G8R8X8_UNORM_SRGB:
                return VkFormat.B8G8R8A8Srgb;
            case DDS.DXGI_FORMAT.R8G8B8A8_UNORM_SRGB:
                return VkFormat.R8G8B8A8Srgb;
            case DDS.DXGI_FORMAT.R8G8B8A8_UNORM:
            case DDS.DXGI_FORMAT.R8G8B8A8_TYPELESS:
                return VkFormat.R8G8B8A8Unorm;
            case DDS.DXGI_FORMAT.BC1_TYPELESS:
            case DDS.DXGI_FORMAT.BC1_UNORM:
                return VkFormat.Bc1RgbaUnormBlock;
            case DDS.DXGI_FORMAT.BC1_UNORM_SRGB:
                return VkFormat.Bc1RgbaSrgbBlock;
            case DDS.DXGI_FORMAT.BC2_TYPELESS:
            case DDS.DXGI_FORMAT.BC2_UNORM:
                return VkFormat.Bc2UnormBlock;
            case DDS.DXGI_FORMAT.BC2_UNORM_SRGB:
                return VkFormat.Bc2SrgbBlock;
            case DDS.DXGI_FORMAT.BC3_TYPELESS:
            case DDS.DXGI_FORMAT.BC3_UNORM:
                return VkFormat.Bc3UnormBlock;
            case DDS.DXGI_FORMAT.BC3_UNORM_SRGB:
                return VkFormat.Bc3SrgbBlock;
            case DDS.DXGI_FORMAT.BC4_TYPELESS:
            case DDS.DXGI_FORMAT.BC4_UNORM:
                return VkFormat.Bc4UnormBlock;
            case DDS.DXGI_FORMAT.BC4_SNORM:
                return VkFormat.Bc4SnormBlock;
            case DDS.DXGI_FORMAT.BC5_TYPELESS:
            case DDS.DXGI_FORMAT.BC5_UNORM:
                return VkFormat.Bc5UnormBlock;
            case DDS.DXGI_FORMAT.BC5_SNORM:
                return VkFormat.Bc5SnormBlock;
            case DDS.DXGI_FORMAT.BC6H_TYPELESS:
            case DDS.DXGI_FORMAT.BC6H_UF16:
                return VkFormat.Bc6hUfloatBlock;
            case DDS.DXGI_FORMAT.BC6H_SF16:
                return VkFormat.Bc6hSfloatBlock;
            case DDS.DXGI_FORMAT.BC7_TYPELESS:
            case DDS.DXGI_FORMAT.BC7_UNORM:
                return VkFormat.Bc7UnormBlock;
            case DDS.DXGI_FORMAT.BC7_UNORM_SRGB:
                return VkFormat.Bc7SrgbBlock;
            case DDS.DXGI_FORMAT.R16G16B16A16_FLOAT:
                return VkFormat.R16G16B16A16Sfloat;
            default:
                throw new Exception(
                    LOC.Get("REND_Unimplemented_DXGI_Type", fmt.ToString()));
        }
    }

    /// <summary>
    /// Byte size of one mip level of a 2D surface. Each mip halves the dimensions, down to 1.
    /// Block-compressed formats store whole blocks, so a partial block at the edge still takes a full block.
    /// </summary>
    private static int GetMipByteSize(VkFormat format, int width, int height, int mip)
    {
        var mipWidth = Math.Max(width >> mip, 1);
        var mipHeight = Math.Max(height >> mip, 1);

        if (!FormatHelpers.IsCompressedFormat(format))
        {
            return mipWidth * mipHeight * (int)FormatHelpers.GetSizeInBytes(format);
        }

        FormatHelpers.GetBlockDimensions(format, out var blockWidth, out var blockHeight);

        var blocksAcross = (mipWidth + blockWidth - 1) / blockWidth;
        var blocksDown = (mipHeight + blockHeight - 1) / blockHeight;

        return blocksAcross * blocksDown * (int)FormatHelpers.GetBlockSizeInBytes(format);
    }

    internal static int GetBlockSize(byte tpfTexFormat)
    {
        // BC1-7 encode fixed-size blocks of 4×4 pixels to a fixed-size output: 64 bits (8 bytes) per block for BC1 and BC4, 128 bits (16 bytes) for all the other formats.
        switch (tpfTexFormat)
        {
            case 105:
                return 4;
            case 0:
            case 1:
            case 22:
            case 25:
            case 103:
            case 108:
            case 109:
                return 8;
            case 5:
            case 100:
            case 102:
            case 104:
            case 106:
            case 107:
            case 110:
                return 16;
            default:
                throw new NotImplementedException(
                    LOC.Get("REND_Invalid_TPF_Texture_BlockSize", tpfTexFormat));
        }
    }

    public static uint GetTexelSize(VkFormat surfaceFormat)
    {
        if (FormatHelpers.IsCompressedFormat(surfaceFormat))
        {
            return FormatHelpers.GetBlockSizeInBytes(surfaceFormat);
        }

        return FormatHelpers.GetSizeInBytes(surfaceFormat);
    }

    public TextureHandle AllocateTextureDescriptor()
    {
        TextureHandle handle;
        lock (_allocationLock)
        {
            uint id;
            var alloc = _allocator.AlignedAlloc(1, 1, out id);
            if (!alloc)
            {
                return null;
            }

            handle = new TextureHandle(this, id);
            _handles[(int)id] = handle;
            //TextureCount++;
        }

        return handle;
    }

    /// <summary>
    ///     Schedules the pool's descriptors to be brought up to date: the copy of the set for the frame being
    ///     recorded is given the descriptors that changed since that copy was last written. The copies are only
    ///     created from scratch the first time.
    /// </summary>
    public void RegenerateDescriptorTables()
    {
        // A secondary pool's descriptors live in its owner's set, which updates both
        if (_owner != null)
        {
            _owner.RegenerateDescriptorTables();
            return;
        }

        SceneRenderer.AddBackgroundUploadTask((d, cl) => UpdateDescriptorTable(d));
    }

    /// <summary>
    ///     The descriptor work a pool has queued up for one copy of the set, taken in one go so it can be applied to a
    ///     shared set
    /// </summary>
    private sealed class PendingWork
    {
        public HashSet<uint> Dirty;
        public Texture Fallback;
    }

    /// <summary>
    ///     The pool's default texture (handle 0), which every unused or not yet uploaded slot points at
    /// </summary>
    private Texture GetFallback()
    {
        lock (_allocationLock)
        {
            return _handles[0]?._texture;
        }
    }

    private PendingWork TakeWork(Texture fallback, int copy)
    {
        // Retired slots and textures whose grace period is over: every copy's descriptor goes back to the fallback
        // (a texture only retired was replaced, and its slot already has the new one queued), then they are released
        // once no copy, and no frame that used one, can reach them (ReleaseDue)
        List<RetiredEntry> due = null;
        lock (_disposalLock)
        {
            for (var i = _retired.Count - 1; i >= 0; i--)
            {
                if (_retired[i].Age >= RetireDelayFrames)
                {
                    due ??= new List<RetiredEntry>();
                    due.Add(_retired[i]);
                    _retired.RemoveAt(i);
                }
            }
        }

        if (due != null)
        {
            foreach (RetiredEntry e in due)
            {
                if (e.Slot >= 0)
                {
                    MarkSlotDirty((uint)e.Slot);
                }
            }

            _resetting.AddRange(due);
        }

        var work = new PendingWork { Fallback = fallback };

        lock (_stateLock)
        {
            work.Dirty = _dirtySlots[copy];
            _dirtySlots[copy] = new HashSet<uint>();
        }

        return work;
    }

    /// <summary>
    ///     Called once a copy of the set has been brought up to date. A retired slot or texture is released once every
    ///     copy has been written without it, and then CopyCount more updates have passed: each update first waits for
    ///     the frame BUFFER_COUNT before it, so by then no frame that used an older copy can still be running.
    /// </summary>
    private void ReleaseDue(int copy)
    {
        for (var i = _resetting.Count - 1; i >= 0; i--)
        {
            RetiredEntry e = _resetting[i];

            if (e.PendingCopies != 0)
            {
                e.PendingCopies &= ~(1 << copy);
                continue;
            }

            if (++e.Settled < CopyCount)
            {
                continue;
            }

            _resetting.RemoveAt(i);
            e.Texture?.Dispose();
            if (e.Slot >= 0)
            {
                lock (_allocationLock)
                {
                    _allocator.Free((uint)e.Slot);
                }
            }
        }
    }

    private void UpdateDescriptorTable(GraphicsDevice d)
    {
        if (TextureCount == 0)
        {
            return;
        }

        // Once per frame: ReleaseDue counts updates as frames
        if (_lastUpdateFrame == SceneRenderer.FrameIndex)
        {
            return;
        }

        // The set can only be filled once every pool in it has its default texture. Until then nothing is
        // consumed, so we stay dirty and retry.
        Texture fallback = GetFallback();
        Texture secondaryFallback = Secondary?.GetFallback();

        if (fallback == null || (Secondary != null && secondaryFallback == null))
        {
            return;
        }

        _lastUpdateFrame = SceneRenderer.FrameIndex;
        var copy = SceneRenderer.RecordingSlot;

        // This frame's copy was last bound by the frame BUFFER_COUNT before it: wait for that to finish before
        // writing the copy. Frame waits for it at its end anyway, so this rarely stalls.
        SceneRenderer.WaitForRecordingSlot();

        PendingWork work = TakeWork(fallback, copy);
        PendingWork secondaryWork = Secondary?.TakeWork(secondaryFallback, copy);

        if (_poolResourceSets[copy] == null)
        {
            // First use: a copy that was never built was never bound, so all of them can be built now
            for (var c = 0; c < CopyCount; c++)
            {
                if (_poolResourceSets[c] == null)
                {
                    _poolResourceSets[c] = BuildResourceSet(d, fallback, secondaryFallback);
                }
            }
        }
        else
        {
            WriteDirtyDescriptors(_poolResourceSets[copy], 0, work);

            if (secondaryWork != null)
            {
                Secondary.WriteDirtyDescriptors(_poolResourceSets[copy], 1, secondaryWork);
            }
        }

        ReleaseDue(copy);
        Secondary?.ReleaseDue(copy);
    }

    private void FillResources(BindableResource[] resources, int start, Texture fallback)
    {
        lock (_allocationLock)
        {
            for (var i = 0; i < TextureCount; i++)
            {
                resources[start + i] = _handles[i]?._texture ?? fallback;
            }
        }
    }

    private ResourceSet BuildResourceSet(GraphicsDevice d, Texture fallback, Texture secondaryFallback)
    {
        // The resources of each binding, one after another
        var resources = new BindableResource[TextureCount + (Secondary?.TextureCount ?? 0)];

        FillResources(resources, 0, fallback);
        Secondary?.FillResources(resources, (int)TextureCount, secondaryFallback);

        ResourceSet set = d.ResourceFactory.CreateResourceSet(new ResourceSetDescription(_poolLayout, resources));
        set.Name = _resourceName;
        return set;
    }

    private void WriteDirtyDescriptors(ResourceSet set, uint binding, PendingWork work)
    {
        var dirty = work.Dirty;
        var fallback = work.Fallback;

        if (dirty.Count == 0)
        {
            return;
        }

        if (_updateIndices.Length < dirty.Count)
        {
            var size = Math.Max(dirty.Count, _updateIndices.Length * 2);
            _updateIndices = new uint[size];
            _updateResources = new BindableResource[size];
        }

        var count = 0;
        lock (_allocationLock)
        {
            foreach (var slot in dirty)
            {
                _updateIndices[count] = slot;
                _updateResources[count] = _handles[(int)slot]?._texture ?? fallback;
                count++;
            }
        }

        set.UpdateSampledImages(binding, _updateIndices, _updateResources, count);

        // Don't hold on to textures through the scratch buffer
        Array.Clear(_updateResources, 0, count);
    }

    public ResourceLayout GetLayout()
    {
        return _owner?.GetLayout() ?? _poolLayout;
    }

    /// <summary>
    ///     Binds the copy of the set for the frame being recorded
    /// </summary>
    public void BindTexturePool(CommandList cl, uint slot)
    {
        // A secondary pool is bound with its owner's set
        if (_owner != null)
        {
            _owner.BindTexturePool(cl, slot);
            return;
        }

        ResourceSet set = _poolResourceSets[SceneRenderer.RecordingSlot];
        if (set != null)
        {
            cl.SetGraphicsResourceSet(slot, set);
        }
    }

    public void CleanTexturePool()
    {
        // Age retired slots/textures. They are released by UpdateDescriptorTable once old enough.
        lock (_disposalLock)
        {
            foreach (RetiredEntry e in _retired)
            {
                e.Age++;
            }
        }

        lock (_allocationLock)
        {
            foreach (TextureHandle t in _handles)
            {
                if (t != null)
                {
                    t.Clean();
                }
            }
        }
    }

    public class TextureHandle : IDisposable
    {
        private readonly TexturePool _pool;
        internal Texture _staging;
        internal Texture _texture;

        public TextureHandle(TexturePool pool, uint handle)
        {
            _pool = pool;
            TexHandle = handle;
        }

        public uint TexHandle { get; }

        public bool Resident { get; private set; }

        // Information
        public uint Width { get; set; }
        public uint Height { get; set; }

        /// <summary>The depth of a volume, 1 for other textures</summary>
        public uint Depth { get; set; } = 1;

        public TexturePool Pool => _pool;
        public VkFormat Format { get; set; }

        public TPF.Texture TpfTexture { get; set; }

        /// <summary>
        /// Whether a texture is the position (_vat) or normal (_van) half of a vertex animation
        /// </summary>
        private static bool IsVertexAnimationTexture(string name)
        {
            return name.EndsWith("_vat", StringComparison.OrdinalIgnoreCase)
                || name.EndsWith("_van", StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsTPFCube(TPF.Texture tex, TPF.TPFPlatform platform)
        {
            if (platform == TPF.TPFPlatform.PC)
            {
                DDS dds = new(tex.Bytes);
                return (dds.dwCaps2 & DDS.DDSCAPS2.CUBEMAP) > 0;
            }

            return tex.Type == TPF.TexType.Cubemap;
        }

        /// <summary>
        /// Whether a texture is a 3D volume, such as the GIIV irradiance volumes of the AC6, ER and NR envmaps
        /// </summary>
        public static bool IsTPFVolume(TPF.Texture tex, TPF.TPFPlatform platform)
        {
            if (platform == TPF.TPFPlatform.PC)
            {
                return IsDDSVolume(new DDS(tex.Bytes));
            }

            return tex.Type == TPF.TexType.Volume;
        }

        private static bool IsDDSVolume(DDS dds)
        {
            return dds.header10?.resourceDimension == DDS.DIMENSION.TEXTURE3D
                || (dds.dwCaps2 & DDS.DDSCAPS2.VOLUME) > 0;
        }

        /// <summary>
        /// A TPF texture read and copied into a staging image, ready for <see cref="CommitPrepared"/>. Staging is null
        /// when the texture can't be uploaded; its size and source are still given to the handle, as before.
        /// </summary>
        public sealed class PreparedTexture
        {
            internal TPF.Texture Tpf;
            internal string Name;
            internal uint Width, Height, Depth;
            internal VkFormat? Format;
            internal Texture Staging;
            internal Texture Final;
            internal TextureDescription Desc;
            internal uint PaddedWidth, PaddedHeight;
            internal bool IsCubemap;
            internal int SourceLength;

            /// <summary>Frees the staging image of an upload that won't be committed</summary>
            public void Discard()
            {
                Staging?.Dispose();
                Staging = null;
                Final?.Dispose();
                Final = null;
            }
        }

        public void FillWithTPF(GraphicsDevice d, CommandList cl, TPF.TPFPlatform platform, TPF.Texture tex,
            string name)
        {
            CommitPrepared(d, cl, PrepareTPF(d, platform, tex, name));
        }

        /// <summary>
        /// The render thread's part of an upload: records the copy from the staging image to the GPU image and publishes
        /// it. Cheap, unlike <see cref="PrepareTPF"/>, which reads the texture, copies its data and creates both images.
        /// </summary>
        public void CommitPrepared(GraphicsDevice d, CommandList cl, PreparedTexture prepared)
        {
            if (prepared == null)
                return;

            if (CFG.Current.Developer.Developer_Enable_Tools)
            {
                ResourceViewer.ProcessedTextures.Add(prepared.Name);
                ResourceViewer.TexConsumptionSize += prepared.SourceLength;
            }

            TpfTexture = prepared.Tpf;
            Width = prepared.Width;
            Height = prepared.Height;
            Depth = prepared.Depth;

            if (prepared.Format is { } preparedFormat)
            {
                Format = preparedFormat;
            }

            if (prepared.Staging == null)
                return;

            var previousTexture = _texture;
            _texture = prepared.Final;
            prepared.Final = null;
            cl.SetCheckpoint($"Upload texture {prepared.Name} ({prepared.PaddedWidth}x{prepared.PaddedHeight}, {_texture.Format})");
            cl.CopyTexture(prepared.Staging, _texture);

            prepared.Staging.Dispose();
            prepared.Staging = null;

            Resident = true;
            PublishTexture(previousTexture);
        }

        /// <summary>
        /// The costly part of an upload, safe on any thread: reads the DDS, copies its mips into a new staging
        /// image and creates the GPU image (the GPU allocator is thread-safe, as for the geometry staging buffers filled by the loaders).
        /// Nothing of the handle changes until <see cref="CommitPrepared"/>.
        /// </summary>
        public unsafe PreparedTexture PrepareTPF(GraphicsDevice d, TPF.TPFPlatform platform, TPF.Texture tex, string name)
        {
            var prepared = new PreparedTexture { Tpf = tex, Name = name, SourceLength = tex.Bytes.Length };

            DDS dds;

            Memory<byte> bytes = tex.Bytes;
            if (platform != TPF.TPFPlatform.PC)
            {
                bytes = tex.Headerize();
                dds = new DDS(bytes.ToArray());
            }
            else
            {
                dds = new DDS(tex.Bytes);
            }

            // PS3 TPF format 10 (Demon's Souls' A8R8G8B8, e.g. its env cubemaps): the Headerizer's DDS header calls it
            // 24-bit RGB, but the deswizzled data is 4 bytes a pixel in A, R, G, B order. Reordered to R, G, B, A
            // here, as the 24-bit branch below would otherwise drop it.
            var ps3Argb = platform == TPF.TPFPlatform.PS3 && tex.Format == 10 &&
                          dds.ddspf.dwFlags.HasFlag(DDS.DDPF.RGB) && dds.ddspf.dwRGBBitCount == 24;

            if (ps3Argb)
            {
                bytes = Ps3ArgbToRgba(bytes.Span, dds.DataOffset);
            }

            var width = (uint)dds.dwWidth;
            var height = (uint)dds.dwHeight;

            prepared.Width = width;
            prepared.Height = height;

            var isVertexAnimation = IsVertexAnimationTexture(tex.Name);

            // Volumes in the volume pool are uploaded as 3D images, with each mip's depth slices stored one after
            // another. In the 2D pool, e.g. for the texture viewer, only the first slice is uploaded, as before.
            var isVolume = IsDDSVolume(dds) && _pool == SceneRenderer.GlobalVolumeTexturePool;
            var depth = isVolume ? (uint)Math.Max(1, dds.dwDepth) : 1u;
            prepared.Depth = depth;

            VkFormat format;

            try
            {
                if (dds.header10 != null)
                {
                    // BB HACK: Ignore this texture
                    // Reason: DeswizzleDDSBytesPS4RGBA throws index error when processing this DDS format
                    if (dds.header10.dxgiFormat == DDS.DXGI_FORMAT.R16G16B16A16_FLOAT)
                    {
                        return prepared;
                    }

                    format = GetPixelFormatFromDXGI(dds.header10.dxgiFormat);

                    // The TPF knows this BC7 texture is color, which its DDS header doesn't say
                    if (format == VkFormat.Bc7UnormBlock && tex.Format == SrgbBC7Format)
                    {
                        format = VkFormat.Bc7SrgbBlock;
                    }

                    //Smithbox.Log(this, $"header10 - {name}: {format}");
                }
                else if (ps3Argb)
                {
                    format = VkFormat.R8G8B8A8Srgb;
                }
                else
                {
                    if (dds.ddspf.dwFlags.HasFlag(DDS.DDPF.RGB) && dds.ddspf.dwRGBBitCount == 32)
                    {
                        // The red mask gives the byte order: 0xFF is R, G, B, A, 0x00FF0000 is B, G, R, A (DS3's
                        // systex CGrading0010 is the latter, X8R8G8B8 with no alpha)
                        var bgra = dds.ddspf.dwRBitMask == 0x00FF0000;

                        // Without ALPHAPIXELS the fourth byte is padding, so it is made opaque
                        if (!dds.ddspf.dwFlags.HasFlag(DDS.DDPF.ALPHAPIXELS) || dds.ddspf.dwABitMask == 0)
                        {
                            bytes = WithOpaqueAlpha(bytes.Span, dds.DataOffset);
                        }

                        // Vertex animation textures hold data rather than color
                        format = bgra
                            ? (isVertexAnimation ? VkFormat.B8G8R8A8Unorm : VkFormat.B8G8R8A8Srgb)
                            : (isVertexAnimation ? VkFormat.R8G8B8A8Unorm : VkFormat.R8G8B8A8Srgb);
                    }
                    else if (dds.ddspf.dwFlags == DDS.DDPF.RGB && dds.ddspf.dwRGBBitCount == 24)
                    {
                        format = VkFormat.R8G8B8A8Srgb;
                        // 24-bit formats are annoying for now
                        return prepared;
                    }
                    else
                    {
                        format = GetPixelFormatFromFourCC(dds.ddspf.dwFourCC);

                        // DDS can't say if BC1 is color data, so only the TPF knows this is a normal map
                        if (format == VkFormat.Bc1RgbaSrgbBlock && tex.Format == LinearBC1Format)
                        {
                            format = VkFormat.Bc1RgbaUnormBlock;
                        }
                    }

                    //Smithbox.Log(this, $"{name}: {format}");
                }
            }
            catch (Exception e)
            {
                Smithbox.LogError(this,
                    LOC.Get("REND_Texture_Load_Error", tex.Name, tex.Format), e);

                return prepared;
            }

            prepared.Format = format;

            var curProject = Smithbox.Orchestrator.SelectedProject;

            if (curProject != null && curProject.Handler != null)
            {
                var checkPow = true;

                // Their size is the vertex and frame count of the animation
                if (isVertexAnimation)
                {
                    checkPow = false;
                }

                // Their size is the voxel count of the volume's box, a multiple of 4
                if (isVolume)
                {
                    checkPow = false;
                }

                if (tex.Name.Contains("compass"))
                {
                    checkPow = false;
                }

                // Ignore for Icon Preview
                if (curProject.Handler.ShownEditor<ParamEditorScreen>() != null)
                {
                    checkPow = false;
                }

                // Ignore for Texture Viewer
                if (curProject.Handler.ShownEditor<TextureViewerScreen>() != null)
                {
                    checkPow = false;
                }

                // A size that isn't a power of two is fine as long as a block-compressed one is whole blocks: the image
                // is padded to whole blocks below, but each mip's data is sized from the unpadded header, so the two
                // only agree when the base size is a multiple of 4. Rejecting every other size left DS3's o389041
                // (1120x840, 560x420 and 280x210 BC textures in its own TPF) untextured
                if (checkPow && (!Utils.IsPowerTwo(width) || !Utils.IsPowerTwo(height)) &&
                    FormatHelpers.IsCompressedFormat(format) && (width % 4 != 0 || height % 4 != 0))
                {
                    return prepared;
                }
            }

            var isCompressed = FormatHelpers.IsCompressedFormat(format);

            width = isCompressed ? (uint)((width + 3) & ~0x3) : width;
            height = isCompressed ? (uint)((height + 3) & ~0x3) : height;

            var isCubemap = (dds.dwCaps2 & DDS.DDSCAPS2.CUBEMAP) > 0;
            var arrayCount = isCubemap ? 6u : 1;

            // The header's mip count can't be trusted: the game's volumes and DDS files saved by image editors leave
            // it as 0, and some files end before their mip chain does. A count of 0 is an invalid Vulkan image, and
            // reading past the data throws mid-upload; both crashed the icon preview on DXT5 icons
            var mipCount = GetUploadableMipCount(dds, format, depth, arrayCount, bytes.Length);

            if (mipCount == 0)
            {
                Smithbox.LogError(this, $"Texture {name} has less data than its first mip needs, so it is not loaded.");
                return prepared;
            }

            TextureDescription desc = new();
            desc.Width = width;
            desc.Height = height;
            desc.MipLevels = mipCount;
            desc.SampleCount = VkSampleCountFlags.Count1;
            desc.ArrayLayers = arrayCount;
            desc.Depth = depth;
            desc.Type = isVolume ? VkImageType.Image3D : VkImageType.Image2D;
            desc.Usage = VkImageUsageFlags.None;
            desc.CreateFlags = VkImageCreateFlags.None;
            desc.Tiling = VkImageTiling.Linear;
            desc.Format = format;

            var staging = d.ResourceFactory.CreateTexture(desc);

            //var paddedWidth = 0;
            //var paddedHeight = 0;
            var paddedSize = 0;
            var copyOffset = dds.DataOffset;

            try
            {
            for (var slice = 0; slice < arrayCount; slice++)
            {
                for (uint level = 0; level < mipCount; level++)
                {
                    MappedResource map = d.Map(staging, MapMode.Write,
                        ((uint)slice * mipCount) + level);
                    var mipInfo = GetMipByteSize(format, dds.dwWidth, dds.dwHeight, (int)level);

                    // A volume's mip is its depth slices one after another, as in the staging buffer
                    var mipDepth = (int)Math.Max(1u, depth >> (int)level);
                    paddedSize = mipInfo * mipDepth;

                    var mipHeight = (int)Math.Max(1u, height >> (int)level);
                    var rowSize = mipInfo / mipHeight;

                    if (!isCompressed && map.RowPitch != rowSize)
                    {
                        // Rows of a linear image are padded unless their width happens to line up
                        for (var row = 0; row < mipHeight * mipDepth; row++)
                        {
                            Span<byte> destRow = new((byte*)map.Data.ToPointer() + (row * map.RowPitch), rowSize);
                            bytes.Span.Slice(copyOffset + (row * rowSize), rowSize).CopyTo(destRow);
                        }
                    }
                    else
                    {
                        Span<byte> dest = new(map.Data.ToPointer(), paddedSize);
                        bytes.Span.Slice(copyOffset, paddedSize).CopyTo(dest);
                    }

                    copyOffset += paddedSize;
                }
            }
            }
            catch
            {
                staging.Dispose();
                throw;
            }

            // The GPU image too: creating it can wait on the allocator, which the loaders' staging images keep busy
            var finalDesc = desc;
            finalDesc.Usage = VkImageUsageFlags.Sampled;
            finalDesc.CreateFlags = isCubemap ? VkImageCreateFlags.CubeCompatible : VkImageCreateFlags.None;
            finalDesc.Tiling = VkImageTiling.Optimal;
            finalDesc.ArrayLayers = 1;

            try
            {
                prepared.Final = d.ResourceFactory.CreateTexture(finalDesc);
                prepared.Final.Name = name;
            }
            catch
            {
                staging.Dispose();
                throw;
            }

            prepared.Staging = staging;
            prepared.Desc = desc;
            prepared.IsCubemap = isCubemap;
            prepared.PaddedWidth = width;
            prepared.PaddedHeight = height;

            return prepared;
        }

        /// <summary>
        /// How many mips of a DDS can be uploaded: at least 1, no more than the full chain for its size, and only the
        /// levels its data holds in full (laid out slice by slice, each slice's mips in order, as the upload reads
        /// them). 0 when not even the first mip is there.
        /// </summary>
        private static uint GetUploadableMipCount(DDS dds, VkFormat format, uint depth, uint arrayCount, int dataLength)
        {
            var declared = Math.Max(1, dds.dwMipMapCount);
            var largest = Math.Max(Math.Max(dds.dwWidth, dds.dwHeight), (int)depth);
            var fullChain = 1 + (int)Math.Floor(Math.Log2(Math.Max(1, largest)));
            var count = Math.Min(declared, fullChain);

            long available = dataLength - dds.DataOffset;
            long perSlice = 0;

            for (var level = 0; level < count; level++)
            {
                var mipDepth = Math.Max(1L, depth >> level);
                var next = perSlice + GetMipByteSize(format, dds.dwWidth, dds.dwHeight, level) * mipDepth;

                if (next * arrayCount > available)
                {
                    return (uint)level;
                }

                perSlice = next;
            }

            return (uint)count;
        }

        /// <summary>
        /// A headerized PS3 format 10 texture's data, 4 bytes a pixel in A, R, G, B order, as R, G, B, A. The DDS
        /// header before <paramref name="dataOffset" /> is copied as it is.
        /// </summary>
        private static byte[] Ps3ArgbToRgba(ReadOnlySpan<byte> source, int dataOffset)
        {
            var result = source.ToArray();

            for (var i = dataOffset; i + 3 < result.Length; i += 4)
            {
                var a = source[i];
                result[i] = source[i + 1];
                result[i + 1] = source[i + 2];
                result[i + 2] = source[i + 3];
                result[i + 3] = a;
            }

            return result;
        }

        /// <summary>
        /// A 32-bit DDS's data with the fourth byte of every pixel set to 255, for formats whose fourth byte is
        /// padding (X8R8G8B8 and the like). The DDS header before <paramref name="dataOffset" /> is copied as it is.
        /// </summary>
        private static byte[] WithOpaqueAlpha(ReadOnlySpan<byte> source, int dataOffset)
        {
            var result = source.ToArray();

            for (var i = dataOffset + 3; i < result.Length; i += 4)
            {
                result[i] = 0xFF;
            }

            return result;
        }

        public static void DeswizzleDDSBytesPS4(int width, int height, int offset, int offsetFactor, int Format,
            int BlockSize, int DDSWidth, Span<byte> InputBytes, Span<byte> OutputBytes, ref int WriteOffset)
        {
            if (width * height > 16)
            {
                DeswizzleDDSBytesPS4(width / 2, height / 2, offset, offsetFactor * 2, Format, BlockSize, DDSWidth,
                    InputBytes, OutputBytes, ref WriteOffset);
                DeswizzleDDSBytesPS4(width / 2, height / 2, offset + (width / 8 * BlockSize), offsetFactor * 2,
                    Format, BlockSize, DDSWidth, InputBytes, OutputBytes, ref WriteOffset);
                DeswizzleDDSBytesPS4(width / 2, height / 2, offset + (DDSWidth / 8 * (height / 4) * BlockSize),
                    offsetFactor * 2, Format, BlockSize, DDSWidth, InputBytes, OutputBytes, ref WriteOffset);
                DeswizzleDDSBytesPS4(width / 2, height / 2,
                    offset + (DDSWidth / 8 * (height / 4) * BlockSize) + (width / 8 * BlockSize), offsetFactor * 2,
                    Format, BlockSize, DDSWidth, InputBytes, OutputBytes, ref WriteOffset);
            }
            else
            {
                for (var i = 0; i < BlockSize; i++)
                {
                    if (offset + i < OutputBytes.Length)
                    {
                        OutputBytes[offset + i] = InputBytes[WriteOffset];
                    }

                    WriteOffset += 1;
                }
            }
        }

        public static void DeswizzleDDSBytesPS4(int width, int height, int Format, int BlockSize, int DDSWidth,
            Span<byte> InputBytes, Span<byte> OutputBytes)
        {
            ////[Hork Comment]
            //if (Format != 22 && width <= 4 && height <= 4)
            //{
            //    for (int i = 0; i < BlockSize; i++)
            //    {
            //        OutputBytes[i] = InputBytes[i];
            //    }
            //    return;
            //}

            ////[Hork Comment]
            //if (Format != 22 && width <= 2 && height == 1)
            //{
            //    for (int i = 0; i < width * 8; i++)
            //    {
            //        OutputBytes[i] = InputBytes[i];
            //    }
            //    return;
            //}

            var WriteOffset = 0;
            var swizzleBlockSize = 0;
            var blocksH = 0;
            var blocksV = 0;

            if (Format == 22)
            {
                blocksH = (width + 7) / 8;
                blocksV = (height + 7) / 8;
                swizzleBlockSize = 8;
            }
            else if (Format == 105)
            {
                blocksH = (width + 15) / 16;
                blocksV = (height + 15) / 16;
                swizzleBlockSize = 16;
            }
            else
            {
                blocksH = (width + 31) / 32;
                blocksV = (height + 31) / 32;
                swizzleBlockSize = 32;
            }

            if (Format == 22)
            {
                DeswizzleDDSBytesPS4RGBA(width, height, 0, 2, Format, BlockSize, DDSWidth, InputBytes, OutputBytes,
                    ref WriteOffset);
                return;
            }
            ////[Hork Comment]
            //else if (Format == 105)
            //{
            //    DeswizzleDDSBytesPS4RGBA8(width, height, 0, 2);
            //    WriteOffset = 0;
            //    return;
            //}

            var h = 0;
            var v = 0;
            var offset = 0;

            for (var i = 0; i < blocksV; i++)
            {
                h = 0;
                for (var j = 0; j < blocksH; j++)
                {
                    offset = h + v;

                    if (Format == 105)
                    {
                        DeswizzleDDSBytesPS4RGBA8(16, 16, offset, 2, Format, BlockSize, DDSWidth, InputBytes,
                            OutputBytes, ref WriteOffset);
                    }
                    else
                    {
                        DeswizzleDDSBytesPS4(32, 32, offset, 2, Format, BlockSize, DDSWidth, InputBytes,
                            OutputBytes, ref WriteOffset);
                    }

                    h += swizzleBlockSize / 4 * BlockSize;
                    ////[Hork Comment]
                    // swizzleBlockSize = 32
                }

                if (Format == 105)
                {
                    v += swizzleBlockSize * swizzleBlockSize;
                }
                else
                {
                    if (BlockSize == 8)
                    {
                        v += swizzleBlockSize * width / 2;
                    }
                    else
                    {
                        v += swizzleBlockSize * width;
                    }
                }
            }
        }

        public static void DeswizzleDDSBytesPS4RGBA(int width, int height, int offset, int offsetFactor, int Format,
            int BlockSize, int DDSWidth, Span<byte> InputBytes, Span<byte> OutputBytes, ref int WriteOffset)
        {
            if (width * height > 4)
            {
                DeswizzleDDSBytesPS4RGBA(width / 2, height / 2, offset, offsetFactor * 2, Format, BlockSize,
                    DDSWidth, InputBytes, OutputBytes, ref WriteOffset);
                DeswizzleDDSBytesPS4RGBA(width / 2, height / 2, offset + (width / 2), offsetFactor * 2, Format,
                    BlockSize, DDSWidth, InputBytes, OutputBytes, ref WriteOffset);
                DeswizzleDDSBytesPS4RGBA(width / 2, height / 2, offset + (width / 2 * (height / 2) * offsetFactor),
                    offsetFactor * 2, Format, BlockSize, DDSWidth, InputBytes, OutputBytes, ref WriteOffset);
                DeswizzleDDSBytesPS4RGBA(width / 2, height / 2,
                    offset + (width / 2 * (height / 2) * offsetFactor) + (width / 2), offsetFactor * 2, Format,
                    BlockSize, DDSWidth, InputBytes, OutputBytes, ref WriteOffset);
            }
            else
            {
                for (var i = 0; i < 16; i++)
                {
                    OutputBytes[(offset * 8) + i] = InputBytes[WriteOffset + i];
                }

                WriteOffset += 16;

                for (var i = 0; i < 16; i++)
                {
                    OutputBytes[(offset * 8) + (DDSWidth * 8) + i] = InputBytes[WriteOffset + i];
                }

                WriteOffset += 16;
            }
        }

        public static void DeswizzleDDSBytesPS4RGBA8(int width, int height, int offset, int offsetFactor,
            int Format, int BlockSize, int DDSWidth, Span<byte> InputBytes, Span<byte> OutputBytes,
            ref int WriteOffset)
        {
            if (width * height > 4)
            {
                DeswizzleDDSBytesPS4RGBA8(width / 2, height / 2, offset, offsetFactor * 2, Format, BlockSize,
                    DDSWidth, InputBytes, OutputBytes, ref WriteOffset);
                DeswizzleDDSBytesPS4RGBA8(width / 2, height / 2, offset + (width / 2), offsetFactor * 2, Format,
                    BlockSize, DDSWidth, InputBytes, OutputBytes, ref WriteOffset);
                DeswizzleDDSBytesPS4RGBA8(width / 2, height / 2, offset + (width / 2 * (height / 2) * offsetFactor),
                    offsetFactor * 2, Format, BlockSize, DDSWidth, InputBytes, OutputBytes, ref WriteOffset);
                DeswizzleDDSBytesPS4RGBA8(width / 2, height / 2,
                    offset + (width / 2 * (height / 2) * offsetFactor) + (width / 2), offsetFactor * 2, Format,
                    BlockSize, DDSWidth, InputBytes, OutputBytes, ref WriteOffset);
            }
            else
            {
                for (var i = 0; i < 8; i++)
                {
                    OutputBytes[(offset * 4) + i] = InputBytes[WriteOffset + i];
                }

                WriteOffset += 8;

                for (var i = 0; i < 8; i++)
                {
                    OutputBytes[(offset * 4) + (DDSWidth * 4) + i] = InputBytes[WriteOffset + i];
                }

                WriteOffset += 8;
            }
        }

        /// <summary>
        /// A PS4 mip's stored size in one direction: whole 32 pixel tiles, rounded up to 32, or to the next power of two
        /// (at least 32) for a texture whose size isn't one (see FillWithPS4TPF)
        /// </summary>
        private static uint PS4PaddedSize(uint size, bool pow2)
        {
            return pow2
                ? Math.Max(32u, System.Numerics.BitOperations.RoundUpToPowerOf2(Math.Max(1u, size)))
                : (uint)(Math.Ceiling(size / 32f) * 32f);
        }

        public unsafe void FillWithPS4TPF(GraphicsDevice d, CommandList cl, TPF.TPFPlatform platform,
            TPF.Texture tex, string name)
        {
            if (platform != TPF.TPFPlatform.PS4)
            {
                return;
            }

            var width = (uint)tex.Header.Width;
            var height = (uint)tex.Header.Height;
            uint mipCount = tex.Mipmaps;
            VkFormat format;
            format = GetPixelFormatFromDXGI((DDS.DXGI_FORMAT)tex.Header.DXGIFormat);

            // BB HACK: Ignore this texture
            // Reason: DeswizzleDDSBytesPS4RGBA throws index error when processing this DDS format
            if ((DDS.DXGI_FORMAT)tex.Header.DXGIFormat == DDS.DXGI_FORMAT.R16G16B16A16_FLOAT)
            {
                return;
            }

            width = (uint)(Math.Ceiling(width / 4f) * 4f);
            height = (uint)(Math.Ceiling(height / 4f) * 4f);
            if (mipCount == 0)
            {
                mipCount = (uint)(1 + Math.Floor(Math.Log(Math.Max(width, height), 2)));
            }

            var isCubemap = tex.Type == TPF.TexType.Cubemap;
            var arrayCount = isCubemap ? 6u : 1;

            TextureDescription desc = new();
            desc.Width = width;
            desc.Height = height;
            desc.MipLevels = mipCount;
            desc.SampleCount = VkSampleCountFlags.Count1;
            desc.ArrayLayers = arrayCount;
            desc.Depth = 1;
            desc.Type = VkImageType.Image2D;
            desc.Usage = VkImageUsageFlags.None;
            desc.CreateFlags = VkImageCreateFlags.None;
            desc.Tiling = VkImageTiling.Linear;
            desc.Format = format;

            _staging = d.ResourceFactory.CreateTexture(desc);

            var blockSize = (uint)GetBlockSize(tex.Format);
            uint paddedWidth = 0;
            uint paddedHeight = 0;
            uint paddedSize = 0;
            uint copyOffset = 0;
            var isCompressed = FormatHelpers.IsCompressedFormat(format);
            byte[] deswizzled = null;

            // Each mip is stored as whole 32x32 tiles, row-major over a padded width. For a power of two texture that is
            // the size rounded to 32, but one that isn't (m25_carpet_621_a, 680x677) is padded to the next power of two
            // in both directions (1024x1024: its data is that chain, byte for byte). Rounded to 32 instead, its tiles
            // were read at the wrong pitch, a scramble of blocks that changed with the mip. The layout whose chain the
            // data holds is used, the rounding to 32 where both fit or neither does
            var pow2Layout = false;
            if (isCompressed && tex.Format != 105)
            {
                long ChainSize(bool pow2)
                {
                    long total = 0;
                    uint w = width, h = height;
                    for (uint level = 0; level < mipCount; level++)
                    {
                        total += PS4PaddedSize(w, pow2) / 4 * (PS4PaddedSize(h, pow2) / 4) * blockSize;
                        w = Math.Max(1u, w / 2);
                        h = Math.Max(1u, h / 2);
                    }

                    return total * arrayCount;
                }

                var rounded = ChainSize(false);
                var powered = ChainSize(true);
                pow2Layout = rounded != tex.Bytes.Length && powered != rounded && powered <= tex.Bytes.Length;
            }

            for (var slice = 0; slice < arrayCount; slice++)
            {
                var currentWidth = width;
                var currentHeight = height;
                for (uint level = 0; level < mipCount; level++)
                {
                    if (tex.Format == 105)
                    {
                        paddedWidth = currentWidth;
                        paddedHeight = currentHeight;
                        paddedSize = paddedWidth * paddedHeight * blockSize;
                    }
                    else
                    {
                        paddedWidth = PS4PaddedSize(currentWidth, pow2Layout);
                        paddedHeight = PS4PaddedSize(currentHeight, pow2Layout);
                        paddedSize = (uint)(Math.Ceiling(paddedWidth / 4f) * Math.Ceiling(paddedHeight / 4f) *
                                            blockSize);
                    }

                    var mipInfo = GetMipByteSize(format, tex.Header.Width, tex.Header.Height, (int)level);

                    MappedResource map = d.Map(_staging, MapMode.Write, ((uint)slice * mipCount) + level);

                    var texBytes = (Memory<byte>)tex.Bytes;
                    var input = texBytes.Span.Slice((int)copyOffset, (int)paddedSize);

                    if (isCompressed && tex.Format != 105)
                    {
                        // The deswizzle lays rows out at the padded (32 pixel) width, but a mip narrower than that
                        // has fewer blocks a row: written straight to the mip, its rows interleaved with padding and
                        // drew stripes on distant surfaces. Deswizzle to the padded layout, then copy out the mip
                        var paddedRowBytes = (int)(paddedWidth / 4 * blockSize);
                        var paddedRows = (int)(paddedHeight / 4);
                        var paddedBytes = paddedRowBytes * paddedRows;

                        if (deswizzled == null || deswizzled.Length < paddedBytes)
                        {
                            deswizzled = new byte[paddedBytes];
                        }

                        // At the padded size, so the tiles of a row are as many as the padded width holds
                        var padded = deswizzled.AsSpan(0, paddedBytes);
                        DeswizzleDDSBytesPS4((int)paddedWidth, (int)paddedHeight, tex.Format, (int)blockSize,
                            (int)paddedWidth, input, padded);

                        var mipWidth = Math.Max(1u, width >> (int)level);
                        var mipHeight = Math.Max(1u, height >> (int)level);
                        var rowBytes = (int)(((mipWidth + 3) / 4) * blockSize);
                        var rows = (int)((mipHeight + 3) / 4);
                        var destPitch = map.RowPitch >= rowBytes ? (int)map.RowPitch : rowBytes;
                        var dest = (byte*)map.Data.ToPointer();

                        for (var row = 0; row < rows && row < paddedRows; row++)
                        {
                            padded.Slice(row * paddedRowBytes, Math.Min(rowBytes, paddedRowBytes))
                                .CopyTo(new Span<byte>(dest + (row * destPitch), rowBytes));
                        }
                    }
                    else
                    {
                        DeswizzleDDSBytesPS4((int)currentWidth, (int)currentHeight, tex.Format, (int)blockSize,
                            (int)paddedWidth, input, new Span<byte>(map.Data.ToPointer(), mipInfo));
                    }

                    copyOffset += paddedSize;

                    if (currentWidth > 1)
                    {
                        currentWidth /= 2;
                    }

                    if (currentHeight > 1)
                    {
                        currentHeight /= 2;
                    }
                }
            }

            desc.Usage = VkImageUsageFlags.Sampled;
            desc.CreateFlags = isCubemap ? VkImageCreateFlags.CubeCompatible : VkImageCreateFlags.None;
            desc.Tiling = VkImageTiling.Optimal;
            desc.ArrayLayers = 1;
            var previousTexture = _texture;
            _texture = d.ResourceFactory.CreateTexture(desc);
            _texture.Name = name;
            cl.CopyTexture(_staging, _texture);

            _staging.Dispose();
            _staging = null;

            Resident = true;
            PublishTexture(previousTexture);
        }

        public unsafe void FillWithColor(GraphicsDevice d, Color c, string name)
        {
            TextureDescription desc = new();
            desc.Width = 1;
            desc.Height = 1;
            desc.MipLevels = 1;
            desc.SampleCount = VkSampleCountFlags.Count1;
            desc.ArrayLayers = 1;
            desc.Depth = 1;
            desc.Type = VkImageType.Image2D;
            desc.Usage = VkImageUsageFlags.None;
            desc.CreateFlags = VkImageCreateFlags.None;
            desc.Tiling = VkImageTiling.Linear;
            desc.Format = VkFormat.R8G8B8A8Unorm;
            _staging = d.ResourceFactory.CreateTexture(desc);

            var col = new byte[4];
            col[0] = c.R;
            col[1] = c.G;
            col[2] = c.B;
            col[3] = c.A;
            MappedResource map = d.Map(_staging, MapMode.Write, 0);
            fixed (void* data = col)
            {
                Unsafe.CopyBlock(map.Data.ToPointer(), data, 4);
            }

            SceneRenderer.AddBackgroundUploadTask((gd, cl) =>
            {
                desc.Usage = VkImageUsageFlags.Sampled;
                desc.Tiling = VkImageTiling.Optimal;
                var previousTexture = _texture;
                _texture = d.ResourceFactory.CreateTexture(desc);
                _texture.Name = name;
                cl.CopyTexture(_staging, _texture);

                // Dispose staging immediately after the copy is issued.
                _staging.Dispose();
                _staging = null;

                Resident = true;
                PublishTexture(previousTexture);
            });
        }

        public unsafe void FillWithColorCube(GraphicsDevice d, Vector4 c)
        {
            TextureDescription desc = new();
            desc.Width = 1;
            desc.Height = 1;
            desc.MipLevels = 1;
            desc.SampleCount = VkSampleCountFlags.Count1;
            desc.ArrayLayers = 6;
            desc.Depth = 1;
            desc.Type = VkImageType.Image2D;
            desc.Usage = VkImageUsageFlags.None;
            desc.CreateFlags = VkImageCreateFlags.None;
            desc.Tiling = VkImageTiling.Linear;
            desc.Format = VkFormat.R32G32B32A32Sfloat;
            _staging = d.ResourceFactory.CreateTexture(desc);

            var col = new float[4];
            col[0] = c.X;
            col[1] = c.Y;
            col[2] = c.Z;
            col[3] = c.W;
            for (uint i = 0; i < 6; i++)
            {
                MappedResource map = d.Map(_staging, MapMode.Write, i);
                fixed (void* data = col)
                {
                    Unsafe.CopyBlock(map.Data.ToPointer(), data, 16);
                }
            }

            SceneRenderer.AddBackgroundUploadTask((gd, cl) =>
            {
                desc.ArrayLayers = 1;
                desc.Usage = VkImageUsageFlags.Sampled;
                desc.CreateFlags = VkImageCreateFlags.CubeCompatible;
                desc.Tiling = VkImageTiling.Optimal;
                var previousTexture = _texture;
                _texture = d.ResourceFactory.CreateTexture(desc);
                cl.CopyTexture(_staging, _texture);

                // Dispose staging immediately after the copy is issued.
                _staging.Dispose();
                _staging = null;

                Resident = true;
                PublishTexture(previousTexture);
            });
        }

        /// <summary>
        /// A 1x1x1 volume of one color, for the default of the volume pool
        /// </summary>
        public unsafe void FillWithColorVolume(GraphicsDevice d, Vector4 c)
        {
            TextureDescription desc = new();
            desc.Width = 1;
            desc.Height = 1;
            desc.MipLevels = 1;
            desc.SampleCount = VkSampleCountFlags.Count1;
            desc.ArrayLayers = 1;
            desc.Depth = 1;
            desc.Type = VkImageType.Image3D;
            desc.Usage = VkImageUsageFlags.None;
            desc.CreateFlags = VkImageCreateFlags.None;
            desc.Tiling = VkImageTiling.Linear;
            desc.Format = VkFormat.R32G32B32A32Sfloat;
            _staging = d.ResourceFactory.CreateTexture(desc);

            var col = new float[] { c.X, c.Y, c.Z, c.W };
            MappedResource map = d.Map(_staging, MapMode.Write, 0);
            fixed (void* data = col)
            {
                Unsafe.CopyBlock(map.Data.ToPointer(), data, 16);
            }

            SceneRenderer.AddBackgroundUploadTask((gd, cl) =>
            {
                desc.Usage = VkImageUsageFlags.Sampled;
                desc.Tiling = VkImageTiling.Optimal;
                var previousTexture = _texture;
                _texture = d.ResourceFactory.CreateTexture(desc);
                cl.CopyTexture(_staging, _texture);

                _staging.Dispose();
                _staging = null;

                Resident = true;
                PublishTexture(previousTexture);
            });
        }

        public void FillWithGPUTexture(Texture texture)
        {
            var previousTexture = _texture;
            _texture = texture;
            Resident = true;
            PublishTexture(previousTexture);
        }

        public void CreateRenderTarget(GraphicsDevice d, uint width, uint height, uint mips, uint layes,
            VkFormat format, VkImageUsageFlags usage)
        {
            var previousTexture = _texture;
            _texture = d.ResourceFactory.CreateTexture(
                TextureDescription.Texture2D(
                    width, height, mips, layes, format,
                    usage | VkImageUsageFlags.ColorAttachment,
                    VkImageCreateFlags.None,
                    VkImageTiling.Optimal));
            Resident = true;
            PublishTexture(previousTexture);
        }

        /// <summary>
        ///     Tells the pool this handle's texture changed: each copy of the set is given the new descriptor when
        ///     its frame slot comes round. A texture it replaces may still be sampled by running frames, or through
        ///     copies not yet rewritten, so it is destroyed only after a grace period, once no copy can reach it.
        /// </summary>
        private void PublishTexture(Texture previousTexture)
        {
            if (previousTexture != null && !ReferenceEquals(previousTexture, _texture))
            {
                _pool.RetireTexture(previousTexture);
            }

            _pool.MarkSlotDirty(TexHandle);
        }

        public void Clean()
        {
            if (Resident && _staging != null)
            {
                _staging.Dispose();
                _staging = null;
            }
        }

        #region IDisposable Support

        private bool disposedValue; // To detect redundant calls

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    // TODO: dispose managed state (managed objects).
                }

                if (_staging != null)
                {
                    _staging.Dispose();
                    _staging = null;
                }

                Texture texture = _texture;
                _texture = null;

                lock (_pool._allocationLock)
                {
                    _pool._handles[(int)TexHandle] = null;
                }

                // The slot and texture are kept alive until frames that may still sample them have finished.
                // The pool then points the descriptor back at the fallback, destroys the texture and frees the slot.
                _pool.RetireSlot(TexHandle, texture);

                disposedValue = true;
            }
        }

        ~TextureHandle()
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