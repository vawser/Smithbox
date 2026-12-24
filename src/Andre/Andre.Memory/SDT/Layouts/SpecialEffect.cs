using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SpecialEffect</summary>
[GameClass("NS_SPRJ::SpecialEffect", Vtable = 0x2A93230, Size = 0x128)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x128)]
public unsafe struct SpecialEffect
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public byte Unk_10;

    [FieldOffset(0x18)]
    public ChrIns* ChrIns;

    [FieldOffset(0x20)]
    public uint Unk_20;
}
