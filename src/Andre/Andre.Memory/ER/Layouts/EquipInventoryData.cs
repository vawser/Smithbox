using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::EquipInventoryData</summary>
[GameClass("CS::EquipInventoryData", Vtable = 0x29E7F28, Size = 0x128)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x128)]
public unsafe struct EquipInventoryData
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public uint Unk_8;
    [FieldOffset(0x1C)] public uint Unk_1C;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x50)] public ulong Unk_50;
    [FieldOffset(0x80)] public uint Unk_80;
    [FieldOffset(0x108)] public ulong Unk_108;
    [FieldOffset(0x110)] public ulong Unk_110;
    [FieldOffset(0x118)] public ulong Unk_118;
    [FieldOffset(0x120)] public byte Unk_120;
    [FieldOffset(0x121)] public byte Unk_121;
}
