using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::FrpgPhysWorld</summary>
[GameClass("NS_SPRJ::FrpgPhysWorld", Vtable = 0x2834D60, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct FrpgPhysWorld
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x40)]
    public ulong Unk_40;
}
