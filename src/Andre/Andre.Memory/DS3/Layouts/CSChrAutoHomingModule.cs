using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::CSChrAutoHomingModule</summary>
[GameClass("NS_SPRJ::CSChrAutoHomingModule", Vtable = 0x288F4B0, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct CSChrAutoHomingModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x98)]
    public ulong Unk_98;
}
