using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::WorldSfxManImp</summary>
[GameClass("NS_SPRJ::WorldSfxManImp", Vtable = 0x27E6B60, Size = 0x14D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x14D0)]
public unsafe struct WorldSfxMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public int Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x14B0)]
    public ulong Unk_14B0;
}
