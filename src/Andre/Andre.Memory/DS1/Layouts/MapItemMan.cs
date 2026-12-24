using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::MapItemManImpl</summary>
[GameClass("NS_FRPG::MapItemManImpl", Vtable = 0xD93138, Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct MapItemMan
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    [FieldOffset(0x24)]
    public uint Unk_24;

    [FieldOffset(0x2C)]
    public uint Unk_2C;

    [FieldOffset(0x34)]
    public uint Unk_34;

    [FieldOffset(0x3C)]
    public uint Unk_3C;

    [FieldOffset(0x40)]
    public uint Unk_40;
}
