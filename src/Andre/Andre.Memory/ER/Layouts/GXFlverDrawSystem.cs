using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXFlverDrawSystem. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXFlverDrawSystem", Vtable = 0x2F1B680)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1108)]
public unsafe struct GXFlverDrawSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x30)]
    public GXTexture2D GXTexture2D;

    [FieldOffset(0xA0)]
    public GXTexture2D GXTexture2D_A0;

    [FieldOffset(0x110)]
    public ulong Unk_110;

    [FieldOffset(0x118)]
    public ulong Unk_118;

    [FieldOffset(0x120)]
    public ulong Unk_120;

    [FieldOffset(0x128)]
    public ulong Unk_128;

    [FieldOffset(0x198)]
    public ulong Unk_198;

    /// <summary>Constant buffer with the material's parameters.</summary>
    [FieldOffset(0x1B0)]
    [Source("named \"CB:CB_SLOT_MTD_PARAM\"")]
    public nint MaterialParamBuffer;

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

    [FieldOffset(0x208)]
    public ulong Unk_208;

    [FieldOffset(0x210)]
    public ulong Unk_210;

    [FieldOffset(0x218)]
    public ulong Unk_218;

    [FieldOffset(0x220)]
    public ulong Unk_220;

    [FieldOffset(0x250)]
    public ulong Unk_250;

    [FieldOffset(0x350)]
    public ulong Unk_350;

    /// <summary>Constant buffer with the cube map cameras.</summary>
    [FieldOffset(0x450)]
    [Source("named \"CubeCameraCB\"")]
    public nint CubeCameraBuffer;

    [FieldOffset(0x458)]
    public GXFlverDrawSystem_458* Unk_458;

    [FieldOffset(0x488)]
    public ulong Unk_488;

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

    [FieldOffset(0x4A8)]
    public ulong Unk_4A8;

    [FieldOffset(0x4B0)]
    public nint Unk_4B0;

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

    [FieldOffset(0x4E8)]
    public ulong Unk_4E8;

    [FieldOffset(0x518)]
    public ulong Unk_518;

    [FieldOffset(0x548)]
    public ulong Unk_548;

    [FieldOffset(0x5A0)]
    public ulong Unk_5A0;

    [FieldOffset(0x5F8)]
    public ulong Unk_5F8;

    [FieldOffset(0x650)]
    public ulong Unk_650;

    [FieldOffset(0x6A8)]
    public ulong Unk_6A8;

    [FieldOffset(0x700)]
    public ulong Unk_700;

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

    [FieldOffset(0x7F8)]
    public nint Unk_7F8;

    [FieldOffset(0x828)]
    public nint Unk_828;

    [FieldOffset(0x858)]
    public ulong Unk_858;

    [FieldOffset(0x860)]
    public ulong Unk_860;

    [FieldOffset(0x870)]
    public ulong Unk_870;

    [FieldOffset(0xC58)]
    public ulong Unk_C58;

    [FieldOffset(0x1058)]
    public ulong Unk_1058;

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

    [FieldOffset(0x1078)]
    public GXFlverDrawSystem_1078* Unk_1078;

    [FieldOffset(0x1080)]
    [Source("set after the GPU-driven buffers are made, cleared when they are released")]
    public bool HasIndirectDrawResources;

    [FieldOffset(0x1088)]
    public ulong Unk_1088;

    [FieldOffset(0x1090)]
    public ulong Unk_1090;

    [FieldOffset(0x1098)]
    public ulong Unk_1098;

    [FieldOffset(0x10C0)]
    public ulong Unk_10C0;

    [FieldOffset(0x10C8)]
    public ulong Unk_10C8;

    [FieldOffset(0x10D0)]
    public ulong Unk_10D0;

    [FieldOffset(0x10E0)]
    public ulong Unk_10E0;

    [FieldOffset(0x10E8)]
    public ulong Unk_10E8;

    [FieldOffset(0x10F0)]
    public ulong Unk_10F0;

    [FieldOffset(0x1100)]
    [Source("class known from its constructor")]
    public GXDepthStencilBuffer* DepthBuffer;
}
