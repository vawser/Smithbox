using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::MenuViewItemList&lt;CS::WorldMapPinDataBase&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::MenuViewItemList<CS::WorldMapPinDataBase>", Vtable = 0x2C3B648)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct MenuViewItemList_WorldMapPinDataBase
{
    [FieldOffset(0x0)]
    public MenuViewItemListBase Base;
}
