using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXSR::GXFlverDrawSystem. Draws the FLVER models of a scene.</summary>
[GameClass("GXSR::GXFlverDrawSystem", Size = 0x1080)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1080)]
public unsafe struct GXFlverDrawSystem
{
    /// <summary>Constant buffer with the material's parameters.</summary>
    [FieldOffset(0x1B0)]
    [Source("function 1C11BA0 makes it with 60h bytes and calls it \"CB:CB_SLOT_MTD_PARAM\"")]
    public nint MaterialParamBuffer;

    /// <summary>Constant buffer with values of the scene.</summary>
    [FieldOffset(0x1D8)]
    [Source("function 1C11BA0 makes it and calls it \"CB:CB_SLOT_PER_SCENE\"")]
    public nint PerSceneBuffer;

    /// <summary>Constant buffer with values of the frame.</summary>
    [FieldOffset(0x1E0)]
    [Source("function 1C11BA0 makes it and its moved part at 289381B calls it \"CB:CB_SLOT_PER_FRAME\"")]
    public nint PerFrameBuffer;

    /// <summary>Constant buffer for painted models.</summary>
    [FieldOffset(0x200)]
    [Source("function 1C11BA0 calls it \"CB:PaintConstantBuffer\" (1C11F87)")]
    public nint PaintBuffer;

    /// <summary>Constant buffer with the cube map cameras.</summary>
    [FieldOffset(0x450)]
    [Source("function 1C11BA0 calls it \"CubeCameraCB\" (1C12043)")]
    public nint CubeCameraBuffer;

    /// <summary>Buffer in which each entry holds its own index.</summary>
    [FieldOffset(0x4B0)]
    [Source("function 1C11BA0 fills its 1365 entries with 0, 1, 2 and so on (1C12776 to 1C12843)")]
    public nint IdentityIndexBuffer;

    [FieldOffset(0x4B8)]
    [Source("function 1C11BA0 makes it as the read view of IdentityIndexBuffer (1C128A1)")]
    public nint IdentityIndexView;

    /// <summary>Wind and force settings for the shaders.</summary>
    [FieldOffset(0x740)]
    [Source("function 1C11BA0 makes 256 entries of 60h bytes and calls it \"Force Param Buffer\" (1C129A6); class known from its vtable")]
    public TGXStructuredBuffer_GXRC_TB_WIND* ForceParamBuffer;

    /// <summary>Small object that holds the constant buffer for animation.</summary>
    [FieldOffset(0x748)]
    [Source("function 1C11BA0 makes it with A0h bytes and calls it \"Animation Constant Buffer\" (1C12A15)")]
    public nint AnimationBuffer;

    /// <summary>Which instances are visible, written by the GPU.</summary>
    [FieldOffset(0x7A0)]
    [Source("function 1C12FA0 calls it \"VisibleBuffer\"")]
    public nint VisibleBuffer;

    [FieldOffset(0x7A8)]
    [Source("function 1C12FA0 makes it as the write view of VisibleBuffer")]
    public nint VisibleWriteView;

    [FieldOffset(0x7B0)]
    [Source("function 1C12FA0 makes it as the read view of VisibleBuffer")]
    public nint VisibleView;

    /// <summary>One-entry stand-in for VisibleBuffer.</summary>
    [FieldOffset(0x7B8)]
    [Source("function 1C12FA0 calls it \"DummyVisibleBuffer\"; holds a single 4-byte entry")]
    public nint DummyVisibleBuffer;

    /// <summary>CameraFadeParam rows given to the renderer: an id and five numbers each.</summary>
    [FieldOffset(0xEA8)]
    [Source("function 1C0EB60 walks it in steps of 18h and compares the id at the start of each entry")]
    public nint CameraFadeRowsBegin;

    [FieldOffset(0xEB0)]
    [Source("functions 1C0EB60 and 1C13BC0 stop there")]
    public nint CameraFadeRowsEnd;

    [FieldOffset(0xEB8)]
    [Source("function 1C13BC0 lets the list grow when the end reaches it")]
    public nint CameraFadeRowsCapacityEnd;

    [FieldOffset(0xEC8)]
    [Source("function 1C12FA0 sets it after the GPU-driven buffers are made and makes nothing when it is already set")]
    public bool HasIndirectDrawResources;

    /// <summary>Draw arguments written by the GPU, first set.</summary>
    [FieldOffset(0xEF0)]
    [Source("function 1C12FA0 calls it \"VsIndirectArgsBuffer0\"; first of two sets, 38h bytes apart")]
    public nint IndirectArgsBuffer0;

    [FieldOffset(0xEF8)]
    [Source("function 1C12FA0 makes it as the write view of IndirectArgsBuffer0")]
    public nint IndirectArgsWriteView0;

    /// <summary>Draw count written by the GPU, first set.</summary>
    [FieldOffset(0xF00)]
    [Source("function 1C12FA0 calls it \"VsCountBuffer\"")]
    public nint DrawCountBuffer0;

    [FieldOffset(0xF08)]
    [Source("function 1C12FA0 makes it as the write view of DrawCountBuffer0")]
    public nint DrawCountWriteView0;

    /// <summary>Indices of the instances to draw, first set.</summary>
    [FieldOffset(0xF10)]
    [Source("function 1C12FA0 calls it \"InstanceIdxBuffer0\"; its moved part at 1E66267 starts the two sets here")]
    public nint InstanceIndexBuffer0;

    [FieldOffset(0xF18)]
    [Source("function 1C12FA0 makes it as the read view of InstanceIndexBuffer0")]
    public nint InstanceIndexView0;

    [FieldOffset(0xF20)]
    [Source("function 1C12FA0 makes it as the write view of InstanceIndexBuffer0")]
    public nint InstanceIndexWriteView0;

    /// <summary>Draw arguments written by the GPU, second set.</summary>
    [FieldOffset(0xF28)]
    [Source("function 1C12FA0 calls it \"VsIndirectArgsBuffer1\", 38h bytes after the first")]
    public nint IndirectArgsBuffer1;

    [FieldOffset(0xF30)]
    [Source("function 1C12FA0 makes it as the write view of IndirectArgsBuffer1")]
    public nint IndirectArgsWriteView1;

    /// <summary>Draw count written by the GPU, second set.</summary>
    [FieldOffset(0xF38)]
    [Source("function 1C12FA0 makes it as the second \"VsCountBuffer\"")]
    public nint DrawCountBuffer1;

    [FieldOffset(0xF40)]
    [Source("function 1C12FA0 makes it as the write view of DrawCountBuffer1")]
    public nint DrawCountWriteView1;

    /// <summary>Indices of the instances to draw, second set.</summary>
    [FieldOffset(0xF48)]
    [Source("function 1C12FA0 calls it \"InstanceIdxBuffer1\"")]
    public nint InstanceIndexBuffer1;

    [FieldOffset(0xF50)]
    [Source("function 1C12FA0 makes it as the read view of InstanceIndexBuffer1")]
    public nint InstanceIndexView1;

    [FieldOffset(0xF58)]
    [Source("function 1C12FA0 makes it as the write view of InstanceIndexBuffer1")]
    public nint InstanceIndexWriteView1;

    /// <summary>One-pixel stand-in for a depth texture.</summary>
    [FieldOffset(0xFD8)]
    [Source("function 1C11BA0 makes it with the constructor 1CA2AF0 of that class and a size of 1 by 1 (1C12EA7 to 1C12EF3)")]
    public GXDepthStencilBuffer* DummyDepthBuffer;
}
