using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::WorldPointManImp</summary>
[GameClass("NS_FRPG::WorldPointManImp", Vtable = 0xD94FA4, Size = 0x5E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5E0)]
public unsafe struct WorldPointMan
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x14)]
    public uint Unk_14;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x5D4)]
    public uint Unk_5D4;
}
