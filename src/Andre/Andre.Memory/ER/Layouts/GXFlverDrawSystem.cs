using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXFlverDrawSystem</summary>
[GameClass("GXSR::GXFlverDrawSystem", Vtable = 0x2F1B680, Size = 0x1110)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1110)]
public unsafe struct GXFlverDrawSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x30)]
    public GXTexture2D GXTexture2D;

    [FieldOffset(0xA0)]
    public GXTexture2D GXTexture2D_A0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; tested for 0.</summary>
    [FieldOffset(0x110)]
    public ulong Unk_110;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; tested for 0.</summary>
    [FieldOffset(0x118)]
    public ulong Unk_118;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; tested for 0.</summary>
    [FieldOffset(0x120)]
    public ulong Unk_120;

    /// <summary>Constant buffer with values of the model that is drawn.</summary>
    [FieldOffset(0x180)]
    [Source("1C2B9D0 writes four vectors of the model draw context (320h to 35Fh) into it and binds it to constant buffer slot 11")]
    public nint ModelParamBuffer;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; tested for 0.</summary>
    [FieldOffset(0x198)]
    public ulong Unk_198;

    /// <summary>Constant buffer with the material's parameters.</summary>
    [FieldOffset(0x1B0)]
    [Source("named \"CB:CB_SLOT_MTD_PARAM\"")]
    public nint MaterialParamBuffer;

    /// <summary>Constant buffer with the model's values for the pixel shader.</summary>
    [FieldOffset(0x1D0)]
    [Source("function 1C2CC90 fills its 2A0h bytes for a model draw context and binds it to pixel shader slot 7")]
    public nint ModelPixelBuffer;

    /// <summary>Constant buffer with values of the scene.</summary>
    [FieldOffset(0x1D8)]
    [Source("named \"CB:CB_SLOT_PER_SCENE\"")]
    public nint PerSceneBuffer;

    /// <summary>Constant buffer with values of the frame.</summary>
    [FieldOffset(0x1E0)]
    [Source("named \"CB:CB_SLOT_PER_FRAME\"")]
    public nint PerFrameBuffer;

    /// <summary>Constant buffer for painted models.</summary>
    [FieldOffset(0x200)]
    [Source("named \"CB:PaintConstantBuffer\"")]
    public nint PaintBuffer;

    /// <summary>Second constant buffer with values of the scene, for drawing decal receivers.</summary>
    [FieldOffset(0x208)]
    [Source("same size as PerSceneBuffer (function 1A6D170); 1C44610, called by the REX decal receiver renderer, binds it")]
    public nint DecalSceneBuffer;

    /// <summary>Blend state that replaces the picture.</summary>
    [FieldOffset(0x220)]
    [Source("function 1A6D170 makes it without blending; 1C2B9D0 picks one of the six states here by the draw mode")]
    public nint OpaqueBlend;

    /// <summary>Blend state that mixes by the alpha.</summary>
    [FieldOffset(0x228)]
    [Source("made with source alpha and inverse source alpha (function 1A6D170), draw mode 1")]
    public nint AlphaBlend;

    /// <summary>Blend state that multiplies the picture.</summary>
    [FieldOffset(0x230)]
    [Source("made with target colour and zero (function 1A6D170), draw mode 2")]
    public nint MultiplyBlend;

    /// <summary>Blend state that adds to the picture by the alpha.</summary>
    [FieldOffset(0x238)]
    [Source("made with source alpha and one (function 1A6D170), draw mode 3")]
    public nint AdditiveBlend;

    /// <summary>Blend state that writes no colour.</summary>
    [FieldOffset(0x248)]
    [Source("made with an empty write mask (function 1A6D170), draw mode 5")]
    public nint NoColourBlend;

    /// <summary>Blend states by which render targets are written.</summary>
    [FieldOffset(0x250)]
    [Source("function 1A6D170 makes one for every value of a five-bit number, of which bits 0 to 3 switch targets on; 1ABF330 picks one")]
    public fixed ulong TargetMaskBlends[32];

    [FieldOffset(0x350)]
    [Source("second table of the same kind, made by function 1A6D170 and read by 1A6C400")]
    public fixed ulong TargetMaskBlends2[32];

    /// <summary>Constant buffer with the cube map cameras.</summary>
    [FieldOffset(0x450)]
    [Source("named \"CubeCameraCB\"")]
    public nint CubeCameraBuffer;

    /// <summary>Constant buffers with values of the scene, one for each of up to six views.</summary>
    [FieldOffset(0x458)]
    [Source("first of six buffers with the size of PerSceneBuffer, made by function 1A6D170; 1C2CB00 binds one by index")]
    public GXSizedConstantBuffer* SceneViewBuffers;

    /// <summary>Per-mesh information for GPU-driven drawing.</summary>
    [FieldOffset(0x490)]
    [Source("named \"MeshDrawIndirectInfo\"")]
    public nint MeshDrawInfoBuffer;

    [FieldOffset(0x498)]
    [Source("read view of MeshDrawInfoBuffer")]
    public nint MeshDrawInfoView;

    [FieldOffset(0x4A0)]
    [Source("same size as MeshDrawInfoBuffer, written by the CPU")]
    public nint MeshDrawInfoUpload;

    /// <summary>Constant buffer with the settings of a GPU-driven draw.</summary>
    [FieldOffset(0x4A8)]
    [Source("function 1A6E3F0 makes it with 20h bytes; 1AAAD30 and 1AAA7D0 bind it for GPU-driven drawing")]
    public nint IndirectDrawBuffer;

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes; passed as rcx to 1AD07C0; tested for 0.</summary>
    [FieldOffset(0x4B0)]
    public nint Unk_4B0;

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes; passed as rcx to 1AD07C0; tested for 0.</summary>
    [FieldOffset(0x4B8)]
    public nint Unk_4B8;

    [FieldOffset(0x4C0)]
    [Source("named \"InstanceIdxBuffer\"")]
    public nint InstanceIndexBuffer;

    [FieldOffset(0x4C8)]
    [Source("read view of InstanceIndexBuffer")]
    public nint InstanceIndexView;

    [FieldOffset(0x4D0)]
    [Source("write view of InstanceIndexBuffer")]
    public nint InstanceIndexWriteView;

    /// <summary>Buffer in which each entry holds its own index.</summary>
    [FieldOffset(0x4D8)]
    [Source("filled with 0, 1, 2 and so on")]
    public nint IdentityIndexBuffer;

    [FieldOffset(0x4E0)]
    [Source("read view of IdentityIndexBuffer")]
    public nint IdentityIndexView;

    /// <summary>Constant buffers with the values of each instance, by size.</summary>
    [FieldOffset(0x4E8)]
    [Source("function 1A6C280 picks one for 2, 4, 16, 64, 128 or 315 instances of D0h bytes")]
    public fixed ulong InstanceBuffers[6];

    /// <summary>Larger values of each instance, by size.</summary>
    [FieldOffset(0x518)]
    [Source("function 1A6C370 picks one for 2, 4, 16, 64, 128 or 315 instances of 1A0h bytes; 1AB5AC0 binds it to slot 12 of both the vertex and the pixel shader")]
    public fixed ulong InstancePixelBuffers[6];

    /// <summary>Constant buffers with bone matrices, by size.</summary>
    [FieldOffset(0x548)]
    [Source("function 1A6C250 picks one by instances times bones; the n-th holds 2 to the power n+1 matrices of 3x4; bound to vertex shader slot 5")]
    public fixed ulong BoneBuffers[11];

    /// <summary>Second set of bone matrices, by size.</summary>
    [FieldOffset(0x5A0)]
    [Source("same as BoneBuffers, picked by function 1A6C340 and bound to vertex shader slot 6")]
    public fixed ulong BoneBuffers2[11];

    [FieldOffset(0x5F8)]
    [Source("same as BoneBuffers, picked by function 1A6C1C0 for instanced models")]
    public fixed ulong BoneBuffers3[11];

    [FieldOffset(0x650)]
    [Source("same as BoneBuffers, picked by function 1A6C310 for instanced models")]
    public fixed ulong BoneBuffers4[11];

    [FieldOffset(0x6A8)]
    [Source("same as BoneBuffers, picked by function 1A6C190 for instanced models")]
    public fixed ulong BoneBuffers5[11];

    [FieldOffset(0x700)]
    [Source("same as BoneBuffers, picked by function 1A6C2E0 for instanced models")]
    public fixed ulong BoneBuffers6[11];

    /// <summary>Wind settings for the shaders.</summary>
    [FieldOffset(0x768)]
    [Source("class known from its vtable; made with 256 entries of 60h bytes")]
    public TGXStructuredBuffer_GXRC_TB_WIND* WindBuffer;

    /// <summary>Draw arguments written by the GPU.</summary>
    [FieldOffset(0x7A0)]
    [Source("named \"VsIndirectArgsBuffer\"")]
    public nint IndirectArgsBuffer;

    [FieldOffset(0x7A8)]
    [Source("write view of IndirectArgsBuffer")]
    public nint IndirectArgsWriteView;

    /// <summary>Draw count written by the GPU.</summary>
    [FieldOffset(0x7B0)]
    [Source("named \"VsCountBuffer\"")]
    public nint DrawCountBuffer;

    [FieldOffset(0x7B8)]
    [Source("write view of DrawCountBuffer")]
    public nint DrawCountWriteView;

    /// <summary>Which instances are visible, written by the GPU.</summary>
    [FieldOffset(0x7C0)]
    [Source("named \"VisibleBuffer\"")]
    public nint VisibleBuffer;

    [FieldOffset(0x7C8)]
    [Source("write view of VisibleBuffer")]
    public nint VisibleWriteView;

    [FieldOffset(0x7D0)]
    [Source("read view of VisibleBuffer")]
    public nint VisibleView;

    /// <summary>One-entry stand-in for VisibleBuffer.</summary>
    [FieldOffset(0x7D8)]
    [Source("named \"DummyVisibleBuffer\", holds a single 4-byte entry")]
    public nint DummyVisibleBuffer;

    [FieldOffset(0x7E0)]
    [Source("read view of DummyVisibleBuffer")]
    public nint DummyVisibleView;

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes; passed as rcx to 1AD07C0; tested for 0.</summary>
    [FieldOffset(0x7F8)]
    public nint Unk_7F8;

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes; passed as rcx to 1AD07C0; tested for 0.</summary>
    [FieldOffset(0x828)]
    public nint Unk_828;

    /// <summary>Memory allocator of the constant buffers kept by size.</summary>
    [FieldOffset(0x858)]
    [Source("first member of the search tree at 860h")]
    public nint BufferPoolAllocator;

    /// <summary>Constant buffers for materials, one for each size.</summary>
    [FieldOffset(0x860)]
    [Source("search tree with the size as key; function 1A6B800 returns the constant buffer of a size and makes it when there is none")]
    public nint BufferPool;

    [FieldOffset(0x868)]
    [Source("count of the search tree at 860h, cleared by constructor 1A67CA0")]
    public long BufferPoolCount;

    /// <summary>Work memory used while material parameters are filled in.</summary>
    [FieldOffset(0x870)]
    [Source("function 1A6D170 allocates 400h bytes; 1B66170 hands it to a material's parameter buffer")]
    public nint MaterialScratch;

    /// <summary>Memory allocator of the CameraFadeParam rows.</summary>
    [FieldOffset(0x1058)]
    [Source("function 1A71EA0 lets the list of rows after it grow through it")]
    public nint CameraFadeRowsAllocator;

    /// <summary>CameraFadeParam rows given to the renderer.</summary>
    [FieldOffset(0x1060)]
    [Source("rows of an id and five numbers from CameraFadeParam")]
    public nint CameraFadeRowsBegin;

    [FieldOffset(0x1068)]
    [Source("end of the same list")]
    public nint CameraFadeRowsEnd;

    [FieldOffset(0x1070)]
    [Source("the list grows when the end reaches it")]
    public nint CameraFadeRowsCapacityEnd;

    /// <summary>Not named yet. Seen: set to a new object of B8h bytes; points to an object: reads its +8 (UInt64); points to an object: reads its +10 (UInt64).</summary>
    [FieldOffset(0x1078)]
    public GXFlverDrawSystem_1078* Unk_1078;

    [FieldOffset(0x1080)]
    [Source("set after the GPU-driven buffers are made, cleared when they are released")]
    public bool HasIndirectDrawResources;

    /// <summary>Not named yet. Seen: passed as rcx to 13B4E0; tested for 0; set to 0.</summary>
    [FieldOffset(0x1088)]
    public ulong Unk_1088;

    /// <summary>Not named yet. Seen: passed as rcx to 13B4E0; tested for 0; set to 0.</summary>
    [FieldOffset(0x1090)]
    public ulong Unk_1090;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt32); passed as rcx to 13B4E0; passed as rcx to 1D863F0.</summary>
    [FieldOffset(0x1098)]
    public ulong Unk_1098;

    [FieldOffset(0x10C0)]
    [Source("destructor 1A688F0 frees the list after it through it")]
    public nint TempDepthBuffersAllocator;

    /// <summary>Depth buffers that are lent out for a while, as pointers to entries of size and buffer.</summary>
    [FieldOffset(0x10C8)]
    [Source("function 1A6C8B0 searches it for a free entry of the wanted size and makes a \"TmpDepthStencil:%dx%d\" when there is none")]
    public nint TempDepthBuffersBegin;

    [FieldOffset(0x10D0)]
    [Source("end of the same list")]
    public nint TempDepthBuffersEnd;

    [FieldOffset(0x10D8)]
    [Source("third pointer of the same list, cleared by destructor 1A688F0")]
    public nint TempDepthBuffersCapacityEnd;

    [FieldOffset(0x10E0)]
    [Source("destructor 1A688F0 frees the list after it through it")]
    public nint TempDepthArraysAllocator;

    /// <summary>Layered depth buffers that are lent out for a while.</summary>
    [FieldOffset(0x10E8)]
    [Source("function 1A6CB20 searches it for a free entry with the same width, height and third size and makes one when there is none")]
    public nint TempDepthArraysBegin;

    [FieldOffset(0x10F0)]
    [Source("end of the same list")]
    public nint TempDepthArraysEnd;

    [FieldOffset(0x10F8)]
    [Source("third pointer of the same list, cleared by destructor 1A688F0")]
    public nint TempDepthArraysCapacityEnd;

    [FieldOffset(0x1100)]
    [Source("class known from its constructor")]
    public GXDepthStencilBuffer* DepthBuffer;
}
