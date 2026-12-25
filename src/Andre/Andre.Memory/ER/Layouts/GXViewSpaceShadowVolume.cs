using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXViewSpaceShadowVolume</summary>
[GameClass("GXSR::GXViewSpaceShadowVolume", Vtable = 0x303CD58, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct GXViewSpaceShadowVolume
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("constructor argument")]
    public nint Allocator;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 1C80790.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Cells of the volume across the picture.</summary>
    [FieldOffset(0x18)]
    [Source("set to 128")]
    public uint Width;

    /// <summary>Cells of the volume down the picture.</summary>
    [FieldOffset(0x1C)]
    [Source("set to 64")]
    public uint Height;

    /// <summary>Cells of the volume away from the camera.</summary>
    [FieldOffset(0x20)]
    [Source("set to 64")]
    public uint Depth;

    [FieldOffset(0x24)]
    [Source("inferred: tested before the volume is drawn, cleared by the constructor and when its texture is released; nothing was seen that sets it")]
    public bool IsCreated;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 1A98AF0.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;
}
