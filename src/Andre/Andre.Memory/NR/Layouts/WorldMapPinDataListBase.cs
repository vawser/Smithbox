using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WorldMapPinDataListBase. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::WorldMapPinDataListBase", Vtable = 0x2C3B680)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct WorldMapPinDataListBase
{
    [FieldOffset(0x0)]
    public MenuViewItemList_WorldMapPinDataBase Base;
}
