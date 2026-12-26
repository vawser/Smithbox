using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXFlverDrawSystem</summary>
[GameClass("GXSR::GXFlverDrawSystem", Vtable = 0x32430D8, Size = 0xE80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE80)]
public unsafe struct GXFlverDrawSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("constructor 1BDAC0 sets up a list here; destructor 1BDFA0 frees it through it")]
    public nint ReloadListenersAllocator;

    /// <summary>Objects told when the FLVER shaders are loaded again, as pointers.</summary>
    [FieldOffset(0x18)]
    [Source("1C3550 adds a GXFlverShaderReloadListener; 27D800 takes the one of the screen space shadow out again")]
    public nint ReloadListenersBegin;

    [FieldOffset(0x20)]
    [Source("1C3550 adds at the end")]
    public nint ReloadListenersEnd;

    [FieldOffset(0x28)]
    [Source("1C3550 grows the list when the end reaches it")]
    public nint ReloadListenersCapacityEnd;

    /// <summary>vtable of an embedded GXBS::GXNonAtomicReferenceCountObject, whose own fields aren't traced</summary>
    [FieldOffset(0x30)]
    public nint GXNonAtomicReferenceCountObject;

    /// <summary>vtable of an embedded GXBS::GXNonAtomicReferenceCountObject, whose own fields aren't traced</summary>
    [FieldOffset(0xA0)]
    public nint GXNonAtomicReferenceCountObject_A0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; points to an object: reads its +8 (UInt32).</summary>
    [FieldOffset(0x110)]
    public ulong Unk_110;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; points to an object: reads its +8 (UInt32).</summary>
    [FieldOffset(0x118)]
    public ulong Unk_118;

    /// <summary>Constant buffer with values of the model that is drawn.</summary>
    [FieldOffset(0x178)]
    [Source("356550 writes values of the model draw context into it and binds it to vertex shader slot 11")]
    public nint ModelParamBuffer;

    /// <summary>Constant buffer with the model's values for the pixel shader.</summary>
    [FieldOffset(0x1C8)]
    [Source("357310 fills its 260h bytes for a model draw context and binds it to pixel shader slot 7")]
    public nint ModelPixelBuffer;

    /// <summary>Constant buffer with values of the scene.</summary>
    [FieldOffset(0x1D0)]
    [Source("1C1C00 fills its 470h bytes with camera, shadow and picture values; pixel shader slot 8")]
    public nint PerSceneBuffer;

    /// <summary>Constant buffer with values that stay the same for the whole frame.</summary>
    [FieldOffset(0x1D8)]
    [Source("15C410 fills its 1C0h bytes when the drawing of a scene begins, among others with WrappedWorldShift and TimeOfDay of the scene context and the renderer's TotalTime; 273020 and 361560 bind it to slot 9")]
    public nint PerFrameBuffer;

    /// <summary>Constant buffer for painted models.</summary>
    [FieldOffset(0x1F8)]
    [Source("inferred: 1BE130 makes it with 30h bytes; it is the entry for pixel shader slot 13")]
    public nint PaintBuffer;

    /// <summary>Values of the scene used while billboards are captured.</summary>
    [FieldOffset(0x218)]
    [Source("made like PerSceneBuffer (1BE130); 19A690 binds it in its place while the SLOD data maker is in state 1 or 2")]
    public nint SlodSceneBuffer;

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes; passed as rcx to 1F7ED0; tested for 0.</summary>
    [FieldOffset(0x220)]
    public nint Unk_220;

    /// <summary>Blend state that replaces the picture.</summary>
    [FieldOffset(0x228)]
    [Source("1BE130 makes it without blending; 356550 picks one of the six states here by the draw mode")]
    public nint OpaqueBlend;

    /// <summary>Blend state that mixes by the alpha.</summary>
    [FieldOffset(0x230)]
    [Source("made with source alpha and inverse source alpha (1BE130), draw mode 1")]
    public nint AlphaBlend;

    /// <summary>Blend state that multiplies the picture.</summary>
    [FieldOffset(0x238)]
    [Source("made with target colour and zero (1BE130), draw mode 2")]
    public nint MultiplyBlend;

    /// <summary>Blend state that adds to the picture by the alpha.</summary>
    [FieldOffset(0x240)]
    [Source("made with source alpha and one (1BE130), draw mode 3")]
    public nint AdditiveBlend;

    /// <summary>Blend state that replaces the picture by the source times its alpha.</summary>
    [FieldOffset(0x248)]
    [Source("made with source alpha and zero (1BE130), draw mode 4")]
    public nint AlphaScaledBlend;

    /// <summary>Blend state that writes no colour.</summary>
    [FieldOffset(0x250)]
    [Source("made with an empty write mask (1BE130), draw mode 5")]
    public nint NoColourBlend;

    /// <summary>Blend states by which render targets are written.</summary>
    [FieldOffset(0x258)]
    [Source("1BE130 makes one for every value of a five-bit number, of which bits 0 to 3 switch targets on; 1A27F0 picks one")]
    public fixed ulong TargetMaskBlends[32];

    /// <summary>Constant buffer with the cameras of the six sides of a local light's shadow.</summary>
    [FieldOffset(0x370)]
    [Source("2736F0 works out the matrices of a local light's shadow with six views; 274E30 fills all 480h bytes with them; 274B00 binds it for the draw")]
    public nint CubeCameraBuffer;

    /// <summary>Constant buffers with values of the scene, one for each of up to six views.</summary>
    [FieldOffset(0x380)]
    [Source("1BE130 makes six buffers with the size of PerSceneBuffer; 357AB0 binds one by index to slot 8")]
    public fixed ulong SceneViewBuffers[6];

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes; passed as rcx to 1F7ED0; tested for 0.</summary>
    [FieldOffset(0x3B0)]
    public nint Unk_3B0;

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes; passed as rcx to 1F7ED0; tested for 0.</summary>
    [FieldOffset(0x3B8)]
    public nint Unk_3B8;

    /// <summary>Numbers of the instances to draw.</summary>
    [FieldOffset(0x3C0)]
    [Source("made with AAA00h bytes (1BE130); 19EEF0 writes the numbers of the instances to draw into it")]
    public nint InstanceIndexBuffer;

    [FieldOffset(0x3C8)]
    [Source("read view of InstanceIndexBuffer (1BE130); 19EEF0 binds it to vertex shader texture slot 20")]
    public nint InstanceIndexView;

    /// <summary>Buffer in which each entry holds its own index.</summary>
    [FieldOffset(0x3D0)]
    [Source("1BE130 fills it with 0, 1, 2 and so on up to 1364")]
    public nint IdentityIndexBuffer;

    [FieldOffset(0x3D8)]
    [Source("1BE130 makes a read view of IdentityIndexBuffer")]
    public nint IdentityIndexView;

    /// <summary>Constant buffers with bone matrices, by size.</summary>
    [FieldOffset(0x3E0)]
    [Source("3575D0 picks one by 1C28C0 and binds it to vertex shader slot 5; the n-th holds 2 to the power n+1 matrices of 3x4 (1BE130)")]
    public fixed ulong BoneBuffers[11];

    /// <summary>Second set of bone matrices, by size.</summary>
    [FieldOffset(0x438)]
    [Source("same as BoneBuffers, picked by 3576A0 and bound to vertex shader slot 6")]
    public fixed ulong BoneBuffers2[11];

    /// <summary>Constant buffers with the values of each instance, by size.</summary>
    [FieldOffset(0x490)]
    [Source("made for 2, 4, 16, 64, 128 or 240 instances of 110h bytes (1BE130); 199B80 and 19D9C0 bind the first to vertex shader slot 4")]
    public fixed ulong InstanceBuffers[6];

    /// <summary>Larger values of each instance, by size.</summary>
    [FieldOffset(0x4C0)]
    [Source("made for 2, 4, 16, 64, 128 or 240 instances of 1A0h bytes (1BE130); 19D9C0 binds the first to vertex shader slot 6 and pixel shader slot 12")]
    public fixed ulong InstancePixelBuffers[6];

    [FieldOffset(0x4F0)]
    [Source("same sizes as BoneBuffers, picked by 19D9C0 for instanced models, vertex shader slot 5")]
    public fixed ulong BoneBuffers3[11];

    [FieldOffset(0x548)]
    [Source("same sizes as BoneBuffers, picked by 19D9C0 and 19EEF0 for instanced models, vertex shader slot 6")]
    public fixed ulong BoneBuffers4[11];

    [FieldOffset(0x5A0)]
    [Source("same sizes as BoneBuffers, picked and filled by 19D9C0 and 19EEF0 for instanced models")]
    public fixed ulong BoneBuffers5[11];

    [FieldOffset(0x5F8)]
    [Source("same sizes as BoneBuffers, picked and filled by 19D9C0 and 19EEF0 for instanced models")]
    public fixed ulong BoneBuffers6[11];

    [FieldOffset(0x650)]
    [Source("same sizes as BoneBuffers, picked by 19D9C0 and 19EEF0 for instanced models, vertex shader slot 12")]
    public fixed ulong BoneBuffers7[11];

    [FieldOffset(0x6A8)]
    [Source("same sizes as BoneBuffers, picked by 19D9C0 and 19EEF0 for instanced models, vertex shader slot 13")]
    public fixed ulong BoneBuffers8[11];

    /// <summary>Buffers read as textures with further values of each instance, by size.</summary>
    [FieldOffset(0x700)]
    [Source("1BE130 makes them for 2, 4, 16, 64, 128 or 240 entries of 310h bytes; 19D9C0 fills the first for some materials")]
    public fixed ulong InstanceDataBuffers[6];

    [FieldOffset(0x730)]
    [Source("1BE130 makes one read view for each of InstanceDataBuffers; 19D9C0 binds the first to vertex shader texture slot 4")]
    public fixed ulong InstanceDataViews[6];

    /// <summary>Memory allocator of the constant buffers kept by size.</summary>
    [FieldOffset(0x760)]
    [Source("first member of the search tree at 768h; 1C2940 adds through it")]
    public nint BufferPoolAllocator;

    /// <summary>Constant buffers for materials, one for each size.</summary>
    [FieldOffset(0x768)]
    [Source("search tree with the size as key; 1C2940 returns the constant buffer of a size and makes it when there is none")]
    public nint BufferPool;

    [FieldOffset(0x770)]
    [Source("count of the search tree at 768h, cleared by constructor 1BDAC0")]
    public long BufferPoolCount;

    /// <summary>Array of pointers to work memory used while material parameters are filled in.</summary>
    [FieldOffset(0x778)]
    [Source("1BE130 makes an array of pointers to blocks of 400h bytes; 3006E0 hands them to a material's parameter buffers")]
    public nint MaterialScratch;

    /// <summary>Width of the picture size that shaders compare the real one with.</summary>
    [FieldOffset(0x848)]
    [Source("1C1C00 divides the size of the picture by this times ReferenceHeight; starts at 1920")]
    public float ReferenceWidth;

    /// <summary>Height of the picture size that shaders compare the real one with.</summary>
    [FieldOffset(0x84C)]
    [Source("1C1C00, starts at 1080")]
    public float ReferenceHeight;

    /// <summary>Shaders are told how large the picture is compared with the reference size, at most 1.</summary>
    [FieldOffset(0x858)]
    [Source("1C1C00 gives the shaders 1 instead of the ratio when it is 0; starts at 1")]
    public bool UsesPictureSizeRatio;

    /// <summary>Matrices of the up to four cascades of the sun shadow, 16 numbers each.</summary>
    [FieldOffset(0x900)]
    [Source("205BF0, which updates the cascaded shadow scene, copies its matrices here; 1C1C00 puts them into PerSceneBuffer")]
    public fixed float CascadeMatrices[64];

    [FieldOffset(0xE10)]
    [Source("1BE130 makes it through 1BD9A0; 1C02D0 and the like ask it for shaders")]
    public GXFlverShaderStore* ShaderStore;

    /// <summary>Debug window of the FLVER draw system.</summary>
    [FieldOffset(0xE18)]
    [Source("1C2F20 makes a dialog titled \"FlverDrawSystem\" and stores it here")]
    public GUITweakerDialog* DebugDialog;

    [FieldOffset(0xE28)]
    [Source("destructor 1BDFA0 frees the list after it through it")]
    public nint TempDepthBuffersAllocator;

    /// <summary>Depth buffers that are lent out for a while, as pointers to entries of size and buffer.</summary>
    [FieldOffset(0xE30)]
    [Source("1C2A40 searches it for a free entry of the wanted size and makes one when there is none")]
    public nint TempDepthBuffersBegin;

    [FieldOffset(0xE38)]
    [Source("end of the same list")]
    public nint TempDepthBuffersEnd;

    [FieldOffset(0xE40)]
    [Source("third pointer of the same list, cleared by destructor 1BDFA0")]
    public nint TempDepthBuffersCapacityEnd;

    [FieldOffset(0xE48)]
    [Source("destructor 1BDFA0 frees the list after it through it")]
    public nint TempDepthArraysAllocator;

    /// <summary>Layered depth buffers that are lent out for a while.</summary>
    [FieldOffset(0xE50)]
    [Source("1C2CB0 searches it for a free entry with the same width, height and third size and makes one when there is none")]
    public nint TempDepthArraysBegin;

    [FieldOffset(0xE58)]
    [Source("end of the same list")]
    public nint TempDepthArraysEnd;

    [FieldOffset(0xE60)]
    [Source("third pointer of the same list, cleared by destructor 1BDFA0")]
    public nint TempDepthArraysCapacityEnd;

    [FieldOffset(0xE68)]
    [Source("1BE130 makes it, 1BF5D0 releases it; class known from its constructor")]
    public GXDepthStencilBuffer* DepthBuffer;
}
