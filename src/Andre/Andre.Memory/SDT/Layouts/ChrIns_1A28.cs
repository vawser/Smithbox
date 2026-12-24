using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::ChrIns points to at 0x1A28. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::ChrIns+1A28")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x39)]
public unsafe struct ChrIns_1A28
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x38)]
    public byte Unk_38;
}
