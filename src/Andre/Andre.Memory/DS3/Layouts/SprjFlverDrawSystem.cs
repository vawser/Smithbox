using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjFlverDrawSystem</summary>
[GameClass("NS_SPRJ::SprjFlverDrawSystem", Vtable = 0x294D978, Size = 0x14A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x14A0)]
public unsafe struct SprjFlverDrawSystem
{
    [FieldOffset(0x0)]
    public GXFlverDrawSystem Base;

    [FieldOffset(0x1470)]
    public ulong Unk_1470;

    [FieldOffset(0x1478)]
    public ulong Unk_1478;

    [FieldOffset(0x1480)]
    public ulong Unk_1480;

    [FieldOffset(0x1488)]
    public ulong Unk_1488;

    [FieldOffset(0x1490)]
    public ulong Unk_1490;
}
