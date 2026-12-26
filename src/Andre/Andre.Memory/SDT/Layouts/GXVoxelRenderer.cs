using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXVoxelRenderer</summary>
[GameClass("GXSR::GXVoxelRenderer", Vtable = 0x3264C90, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct GXVoxelRenderer
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: set to GXSR::GXGiVolumeRenderer+8 Allocator; copied to another object.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes; passed as rcx to 1F7ED0; tested for 0.</summary>
    [FieldOffset(0x50)]
    public nint Unk_50;

    /// <summary>Points to a GXSR::GXBoxRenderer</summary>
    [FieldOffset(0x58)]
    public nint GXBoxRenderer;
}
