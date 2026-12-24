using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::TrophyEquipData</summary>
[GameClass("NS_FRPG::TrophyEquipData", Vtable = 0xDD5DA4, Size = 0xBF4)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xBF4)]
public unsafe struct TrophyEquipData
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x4)]
    public uint Unk_4;

    [FieldOffset(0x8)]
    public byte Unk_8;

    [FieldOffset(0xC)]
    public uint Unk_C;

    [FieldOffset(0x20)]
    public uint Unk_20;
}
