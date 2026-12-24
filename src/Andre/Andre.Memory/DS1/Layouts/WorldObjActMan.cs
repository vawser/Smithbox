using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::WorldObjActManImpl</summary>
[GameClass("NS_FRPG::WorldObjActManImpl", Vtable = 0xD8630C, Size = 0x700)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x700)]
public unsafe struct WorldObjActMan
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

    [FieldOffset(0x6E4)]
    public byte Unk_6E4;

    [FieldOffset(0x6E8)]
    public uint Unk_6E8;
}
