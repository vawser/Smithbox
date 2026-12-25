using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSR::GXFlverDrawSystem. Draws the FLVER models of a scene.</summary>
[GameClass("GXSR::GXFlverDrawSystem", Vtable = 0x3E5CEC8, Size = 0x1190)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1190)]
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

    /// <summary>Not named yet. Seen: compared with the result of 22D8290; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0.</summary>
    [FieldOffset(0x118)]
    public ulong Unk_118;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; tested for 0.</summary>
    [FieldOffset(0x120)]
    public ulong Unk_120;

    /// <summary>Constant buffer with values of the model that is drawn.</summary>
    [FieldOffset(0x180)]
    [Source("26349E0 writes four vectors of the model draw context (340h to 37Fh) into it and binds it to constant buffer slot 11")]
    public nint ModelParamBuffer;

    /// <summary>Constant buffer with the material's parameters.</summary>
    [FieldOffset(0x1B0)]
    [Source("function 23C76D0 calls it \"CB:CB_SLOT_MTD_PARAM\"")]
    public nint MaterialParamBuffer;

    /// <summary>Constant buffer with the model's values for the pixel shader.</summary>
    [FieldOffset(0x1D0)]
    [Source("function 2635B00 fills it for a model draw context; 23C76D0 makes it with 290h bytes")]
    public nint ModelPixelBuffer;

    /// <summary>Constant buffer with values of the scene.</summary>
    [FieldOffset(0x1D8)]
    [Source("function 23C76D0 calls it \"CB:CB_SLOT_PER_SCENE\"")]
    public nint PerSceneBuffer;

    /// <summary>Constant buffer with values of the frame.</summary>
    [FieldOffset(0x1E0)]
    [Source("function 23C76D0 calls it \"CB:CB_SLOT_PER_FRAME\"")]
    public nint PerFrameBuffer;

    /// <summary>Constant buffer for painted models.</summary>
    [FieldOffset(0x200)]
    [Source("function 23C76D0 calls it \"CB:PaintConstantBuffer\"")]
    public nint PaintBuffer;

    /// <summary>Second constant buffer with values of the scene, for drawing decal receivers.</summary>
    [FieldOffset(0x208)]
    [Source("same size as PerSceneBuffer (function 23C76D0); 264AD80, called by the REX decal receiver renderer, binds it")]
    public nint DecalSceneBuffer;

    /// <summary>Blend state that replaces the picture.</summary>
    [FieldOffset(0x220)]
    [Source("function 23C76D0 makes it with one, zero, add; 26349E0 picks one of the six states here by the draw mode")]
    public nint OpaqueBlend;

    /// <summary>Blend state that mixes by the alpha.</summary>
    [FieldOffset(0x228)]
    [Source("function 23C76D0 makes it with alpha, one minus alpha, add (50401h)")]
    public nint AlphaBlend;

    /// <summary>Blend state that multiplies the picture.</summary>
    [FieldOffset(0x230)]
    [Source("function 23C76D0 makes it with target colour, zero, add (801h)")]
    public nint MultiplyBlend;

    /// <summary>Blend state that adds to the picture by the alpha.</summary>
    [FieldOffset(0x238)]
    [Source("function 23C76D0 makes it with alpha, one, add (10401h)")]
    public nint AdditiveBlend;

    /// <summary>Blend state of the reverse subtraction. The picture behind counts as zero, so the result is black or below and not a darker picture.</summary>
    [FieldOffset(0x240)]
    [Source("function 23C76D0 makes it with source alpha, destination zero and operation 2 (2000401h); the exe's own list of blend settings (22B8700) calls operation 2 CG_BLEND_OP_REV_SUBTRACT; 26349E0 picks it for draw mode 4")]
    public nint ReverseSubtractBlend;

    /// <summary>Blend state that writes no colour.</summary>
    [FieldOffset(0x248)]
    [Source("function 23C76D0 makes it with the write mask 0")]
    public nint NoColourBlend;

    /// <summary>Blend states by which render targets are written.</summary>
    [FieldOffset(0x250)]
    [Source("function 23C76D0 makes one for every value of a five-bit number: bits 0 to 3 switch targets on, bit 4 adds the third colour channel of the second target; 2452750 picks one")]
    public fixed ulong TargetMaskBlends[32];

    [FieldOffset(0x350)]
    [Source("function 23C76D0 makes 32 of them in a second loop like that of TargetMaskBlends")]
    public fixed ulong TargetMaskBlends2[32];

    /// <summary>Constant buffer with the cube map cameras.</summary>
    [FieldOffset(0x450)]
    [Source("function 23C76D0 calls it \"CubeCameraCB\"")]
    public nint CubeCameraBuffer;

    /// <summary>Constant buffers with values of the scene, one for each of up to six views.</summary>
    [FieldOffset(0x458)]
    [Source("first of six buffers with the size of PerSceneBuffer, made by function 23C76D0; 2635970 binds one by index")]
    public nint SceneViewBuffers;

    /// <summary>Constant buffer with the settings of the GPU's visibility work.</summary>
    [FieldOffset(0x488)]
    [Source("function 243BA50 fills its 30h bytes and binds it to the compute stage together with the mesh information and the visibility buffer")]
    public nint GpuCullBuffer;

    /// <summary>Constant buffer with the information of each draw for GPU-driven drawing.</summary>
    [FieldOffset(0x490)]
    [Source("function 23C8780 makes it with 20h bytes per indirect draw; 243BA50 and 243B820 fill it and bind it to slot 10 of the compute stage")]
    public nint MeshDrawInfoBuffer;

    /// <summary>Constant buffer with the values of one step of the GPU's visibility work.</summary>
    [FieldOffset(0x498)]
    [Source("function 23C8780 makes it with 20h bytes; 243BA50 fills it before each dispatch and binds it to slot 11 of the compute stage")]
    public nint GpuCullDispatchBuffer;

    /// <summary>Constant buffer that is filled anew for every model drawn.</summary>
    [FieldOffset(0x4A0)]
    [Source("function 23C76D0 makes it with 190h bytes; the model draw context returns it from its virtual 2635590 and 2455850 fills a part of it per draw")]
    public nint ModelInstanceBuffer;

    /// <summary>Constant buffer with the settings of a GPU-driven draw.</summary>
    [FieldOffset(0x4A8)]
    [Source("function 24483B0 puts four numbers into it and binds it to slot 10 of the vertex and pixel shader")]
    public nint IndirectDrawBuffer;

    /// <summary>Buffer in which each entry holds its own index.</summary>
    [FieldOffset(0x4B0)]
    [Source("function 23C76D0 fills 1554h bytes with the numbers from 0 on")]
    public nint IdentityIndexBuffer;

    [FieldOffset(0x4B8)]
    [Source("function 23C76D0 makes it as the read view of IdentityIndexBuffer; 24483B0 binds it when a draw isn't GPU-driven")]
    public nint IdentityIndexView;

    /// <summary>Constant buffers with the values of each instance, by size.</summary>
    [FieldOffset(0x4C0)]
    [Source("function 23C6710 picks one for 2, 4, 16, 64, 128 or 315 instances of D0h bytes; 24483B0 binds it to slot 4 of the vertex and pixel shader")]
    public fixed ulong InstanceBuffers[6];

    /// <summary>Larger values of each instance, by size. The last one has room for 157 instances only.</summary>
    [FieldOffset(0x4F0)]
    [Source("function 23C6800 picks one for 2, 4, 16, 64, 128 or 315 instances of 1A0h bytes; 23C76D0 limits each to 10000h bytes; 24483B0 binds it to slot 12 of both the vertex and the pixel shader")]
    public fixed ulong InstancePixelBuffers[6];

    /// <summary>Constant buffers with bone matrices, by size.</summary>
    [FieldOffset(0x520)]
    [Source("function 23C66E0 picks one by instances times bones; the n-th holds 2 to the power n+1 matrices of 3x4")]
    public fixed ulong BoneBuffers[11];

    /// <summary>Second set of bone matrices, by size.</summary>
    [FieldOffset(0x578)]
    [Source("function 23C67D0 picks one by instances times bones; 24483B0 binds it after BoneBuffers")]
    public fixed ulong BoneBuffers2[11];

    /// <summary>Third set of bone matrices, by size.</summary>
    [FieldOffset(0x5D0)]
    [Source("function 23C6620 picks one by instances times bones, as for BoneBuffers")]
    public fixed ulong BoneBuffers3[11];

    /// <summary>Fourth set of bone matrices, by size.</summary>
    [FieldOffset(0x628)]
    [Source("function 23C67A0 picks one by instances times bones, as for BoneBuffers")]
    public fixed ulong BoneBuffers4[11];

    /// <summary>Fifth set of bone matrices, by size.</summary>
    [FieldOffset(0x680)]
    [Source("function 23C65F0 picks one by instances times bones, as for BoneBuffers")]
    public fixed ulong BoneBuffers5[11];

    /// <summary>Sixth set of bone matrices, by size.</summary>
    [FieldOffset(0x6D8)]
    [Source("function 23C6770 picks one by instances times bones, as for BoneBuffers")]
    public fixed ulong BoneBuffers6[11];

    /// <summary>Wind and force settings for the shaders.</summary>
    [FieldOffset(0x730)]
    [Source("function 23C76D0 makes it with 256 entries; 24568F0 binds it to slot 26 of the compute stage")]
    public TGXStructuredBuffer_GXRC_TB_WIND* ForceParamBuffer;

    /// <summary>Which instances are visible, written by the GPU.</summary>
    [FieldOffset(0x788)]
    [Source("function 23C8780 calls it \"VisibleBuffer\"")]
    public nint VisibleBuffer;

    [FieldOffset(0x790)]
    [Source("function 23C8780 makes it as the write view of VisibleBuffer")]
    public nint VisibleWriteView;

    [FieldOffset(0x798)]
    [Source("function 23C8780 makes it as the read view of VisibleBuffer; 243BA50 binds it")]
    public nint VisibleView;

    /// <summary>One-entry stand-in for VisibleBuffer.</summary>
    [FieldOffset(0x7A0)]
    [Source("function 23C8780 calls it \"DummyVisibleBuffer\"")]
    public nint DummyVisibleBuffer;

    [FieldOffset(0x7A8)]
    [Source("function 23C8780 makes it as the read view of DummyVisibleBuffer")]
    public nint DummyVisibleView;

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes; passed as rcx to 2462300; tested for 0.</summary>
    [FieldOffset(0x7C0)]
    public nint Unk_7C0;

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes; passed as rcx to 2462300; tested for 0.</summary>
    [FieldOffset(0x808)]
    public nint Unk_808;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 23CC830.</summary>
    [FieldOffset(0x848)]
    public ulong Unk_848;

    /// <summary>Constant buffers for material parameters, by size.</summary>
    [FieldOffset(0x850)]
    [Source("function 23C5C40 looks up a constant buffer by its size here and makes one when there is none; 23C76D0 adds fourteen sizes from 10h to 400h")]
    public nint MaterialBuffersTree;

    [FieldOffset(0x858)]
    [Source("23C44C0 sets it to 0 when it empties MaterialBuffersTree")]
    public ulong MaterialBufferCount;

    /// <summary>Work memory used while material parameters are filled in.</summary>
    [FieldOffset(0x860)]
    [Source("function 23C76D0 allocates 400h bytes; 2523090 hands it to a material's parameter buffer")]
    public nint MaterialScratch;

    /// <summary>Memory allocator of the CameraFadeParam rows.</summary>
    [FieldOffset(0x1048)]
    [Source("function 23C9F20 adds a row through the list that starts here")]
    public nint CameraFadeRowsAllocator;

    /// <summary>CameraFadeParam rows given to the renderer.</summary>
    [FieldOffset(0x1050)]
    [Source("function 23C9F20 looks for a row with the same id, entries of 18h bytes with an id and five numbers")]
    public nint CameraFadeRowsBegin;

    [FieldOffset(0x1058)]
    [Source("function 23C9F20 stops its search here; 23C44C0 empties the list by setting it to the start")]
    public nint CameraFadeRowsEnd;

    [FieldOffset(0x1060)]
    [Source("third pointer of the same list, cleared by destructor 23C0BB0")]
    public nint CameraFadeRowsCapacityEnd;

    /// <summary>Not named yet. Seen: set to a new object of B8h bytes; points to an object: reads its +8 (UInt64); points to an object: reads its +10 (UInt64).</summary>
    [FieldOffset(0x1068)]
    public GXFlverDrawSystem_1068* Unk_1068;

    [FieldOffset(0x1070)]
    [Source("function 23C8780 sets it after the GPU-driven buffers are made, 23C4E60 clears it when they are released")]
    public bool HasIndirectDrawResources;

    /// <summary>Draw arguments written by the GPU, first set.</summary>
    [FieldOffset(0x1098)]
    [Source("function 23C8780 calls it \"VsIndirectArgsBuffer0\"; first of two sets, 38h bytes apart")]
    public nint IndirectArgsBuffer0;

    [FieldOffset(0x10A0)]
    [Source("function 23C8780 makes it as the write view of IndirectArgsBuffer0")]
    public nint IndirectArgsWriteView0;

    /// <summary>Draw count written by the GPU, first set.</summary>
    [FieldOffset(0x10A8)]
    [Source("function 23C8780 calls it \"VsCountBuffer\"")]
    public nint DrawCountBuffer0;

    [FieldOffset(0x10B0)]
    [Source("function 23C8780 makes it as the write view of DrawCountBuffer0")]
    public nint DrawCountWriteView0;

    /// <summary>Indices of the instances to draw, first set.</summary>
    [FieldOffset(0x10B8)]
    [Source("function 23C8780 calls it \"InstanceIdxBuffer0\"")]
    public nint InstanceIndexBuffer0;

    [FieldOffset(0x10C0)]
    [Source("function 23C8780 makes it as the read view of InstanceIndexBuffer0; 24483B0 binds that of either set for a GPU-driven draw")]
    public nint InstanceIndexView0;

    [FieldOffset(0x10C8)]
    [Source("function 23C8780 makes it as the write view of InstanceIndexBuffer0")]
    public nint InstanceIndexWriteView0;

    /// <summary>Draw arguments written by the GPU, second set.</summary>
    [FieldOffset(0x10D0)]
    [Source("function 23C8780 calls it \"VsIndirectArgsBuffer1\", second round of the loop over 1098h")]
    public nint IndirectArgsBuffer1;

    [FieldOffset(0x10D8)]
    [Source("function 23C8780 makes it as the write view of IndirectArgsBuffer1")]
    public nint IndirectArgsWriteView1;

    /// <summary>Draw count written by the GPU, second set.</summary>
    [FieldOffset(0x10E0)]
    [Source("function 23C8780 makes it in the second round of the loop over 10A8h")]
    public nint DrawCountBuffer1;

    [FieldOffset(0x10E8)]
    [Source("function 23C8780 makes it as the write view of DrawCountBuffer1")]
    public nint DrawCountWriteView1;

    /// <summary>Indices of the instances to draw, second set.</summary>
    [FieldOffset(0x10F0)]
    [Source("function 23C8780 calls it \"InstanceIdxBuffer1\"")]
    public nint InstanceIndexBuffer1;

    [FieldOffset(0x10F8)]
    [Source("function 23C8780 makes it as the read view of InstanceIndexBuffer1")]
    public nint InstanceIndexView1;

    [FieldOffset(0x1100)]
    [Source("function 23C8780 makes it as the write view of InstanceIndexBuffer1")]
    public nint InstanceIndexWriteView1;

    /// <summary>Not named yet. Seen: passed as rcx to 290DE0; tested for 0; set to 0.</summary>
    [FieldOffset(0x1108)]
    public ulong Unk_1108;

    /// <summary>Not named yet. Seen: passed as rcx to 290DE0; tested for 0; set to 0.</summary>
    [FieldOffset(0x1110)]
    public ulong Unk_1110;

    /// <summary>Debug list of the camera fade rows.</summary>
    [FieldOffset(0x1118)]
    [Source("function 23C9F20 adds a list item for each row, with its id as the text")]
    public GUIListView* CameraFadeDebugList;

    [FieldOffset(0x1140)]
    [Source("destructor 23C0BB0 frees the list after it through it")]
    public nint TempDepthBuffersAllocator;

    /// <summary>Depth buffers that are lent out for a while, as pointers to entries of size and buffer.</summary>
    [FieldOffset(0x1148)]
    [Source("function 23C44C0 releases every buffer from here to the end")]
    public nint TempDepthBuffersBegin;

    [FieldOffset(0x1150)]
    [Source("end of the same list")]
    public nint TempDepthBuffersEnd;

    [FieldOffset(0x1158)]
    [Source("third pointer of the same list, cleared by destructor 23C0BB0")]
    public nint TempDepthBuffersCapacityEnd;

    [FieldOffset(0x1160)]
    [Source("destructor 23C0BB0 frees the list after it through it")]
    public nint TempDepthArraysAllocator;

    /// <summary>Layered depth buffers that are lent out for a while.</summary>
    [FieldOffset(0x1168)]
    [Source("function 23C7070 searches it for a free entry with the same width, height and third size and makes one when there is none")]
    public nint TempDepthArraysBegin;

    [FieldOffset(0x1170)]
    [Source("end of the same list")]
    public nint TempDepthArraysEnd;

    [FieldOffset(0x1178)]
    [Source("third pointer of the same list, cleared by destructor 23C0BB0")]
    public nint TempDepthArraysCapacityEnd;

    /// <summary>One-pixel stand-in for a depth texture.</summary>
    [FieldOffset(0x1180)]
    [Source("function 23C76D0 makes it with a width and height of 1")]
    public GXDepthStencilBuffer* DummyDepthBuffer;
}
