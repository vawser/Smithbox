using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXViewSpaceShadowVolume. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXViewSpaceShadowVolume", Vtable = 0x303CD58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct GXViewSpaceShadowVolume
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("constructor argument")]
    public nint Allocator;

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

    [FieldOffset(0x28)]
    public ulong Unk_28;
}
