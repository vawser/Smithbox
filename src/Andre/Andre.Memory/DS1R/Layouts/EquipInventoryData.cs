using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::EquipInventoryData. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_FRPG::EquipInventoryData", Vtable = 0x13DB2D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x64)]
public unsafe struct EquipInventoryData
{
    [FieldOffset(0x0)]
    public IGameDataElem Base;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x60)]
    public uint Unk_60;
}
