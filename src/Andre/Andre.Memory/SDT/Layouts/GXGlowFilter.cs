using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXBS::GXGlowFilter. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXGlowFilter", Vtable = 0x324D7F8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA1)]
public unsafe struct GXGlowFilter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x90)]
    public byte Unk_90;

    [FieldOffset(0xA0)]
    public byte Unk_A0;
}
