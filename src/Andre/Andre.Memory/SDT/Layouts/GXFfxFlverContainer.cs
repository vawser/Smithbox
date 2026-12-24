using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXFFX::GXFfxFlverContainer. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXFFX::GXFfxFlverContainer", Vtable = 0x326A070)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct GXFfxFlverContainer
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;
}
