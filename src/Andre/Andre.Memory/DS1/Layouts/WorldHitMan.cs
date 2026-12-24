using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::WorldHitManImp</summary>
[GameClass("NS_FRPG::WorldHitManImp", Vtable = 0xD928EC, Size = 0xBF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xBF0)]
public unsafe struct WorldHitMan
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x24)]
    public uint Unk_24;

    [FieldOffset(0xBB8)]
    public uint Unk_BB8;

    [FieldOffset(0xBD0)]
    public uint Unk_BD0;

    [FieldOffset(0xBDC)]
    public uint Unk_BDC;
}
