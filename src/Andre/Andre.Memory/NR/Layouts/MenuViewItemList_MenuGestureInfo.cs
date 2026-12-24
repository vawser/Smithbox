using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::MenuViewItemList&lt;CS::MenuGestureInfo&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::MenuViewItemList<CS::MenuGestureInfo>", Vtable = 0x2C3EE00)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct MenuViewItemList_MenuGestureInfo
{
    [FieldOffset(0x0)]
    public MenuViewItemListBase Base;
}
