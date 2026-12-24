using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::EquipInventoryData</summary>
[GameClass("NS_SPRJ::EquipInventoryData", Vtable = 0x27BF918, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct EquipInventoryData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x24)]
    public uint Unk_24;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x88)]
    public uint Unk_88;

    [FieldOffset(0x8C)]
    public byte Unk_8C;
}
