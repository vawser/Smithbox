using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjFlverDrawSystem</summary>
[GameClass("NS_SPRJ::SprjFlverDrawSystem", Vtable = 0x2B528D8, Size = 0xEB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xEB0)]
public unsafe struct SprjFlverDrawSystem
{
    [FieldOffset(0x0)]
    public GXFlverDrawSystem Base;

    [FieldOffset(0xE80)]
    public ulong Unk_E80;

    [FieldOffset(0xE88)]
    public ulong Unk_E88;

    [FieldOffset(0xE90)]
    public ulong Unk_E90;

    [FieldOffset(0xE98)]
    public ulong Unk_E98;

    [FieldOffset(0xEA0)]
    public ulong Unk_EA0;
}
