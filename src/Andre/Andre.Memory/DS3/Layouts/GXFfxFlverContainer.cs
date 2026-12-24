using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>GXFFX::GXFfxFlverContainer. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXFFX::GXFfxFlverContainer", Vtable = 0x3D64B00)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct GXFfxFlverContainer
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;
}
