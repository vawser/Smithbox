using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::MenuViewItemList&lt;CS::MenuGestureInfo&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::MenuViewItemList<CS::MenuGestureInfo>", Vtable = 0x2AB3508)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x918)]
public unsafe struct MenuViewItemList_MenuGestureInfo
{
    [FieldOffset(0x0)]
    public MenuViewItemListBase Base;
}
