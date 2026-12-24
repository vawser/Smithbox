using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::TrophyEquipData</summary>
[GameClass("NS_SPRJ::TrophyEquipData", Vtable = 0x27C7DD0, Size = 0xC10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC10)]
public unsafe struct TrophyEquipData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public byte Unk_10;

    [FieldOffset(0x1C)]
    public uint Unk_1C;
}
