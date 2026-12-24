using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>What NS_SPRJ::ChrIns points to at 0x1A20. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::ChrIns+1A20")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x39)]
public unsafe struct ChrIns_1A20
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public byte Unk_38;
}
