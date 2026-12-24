using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::MenuGestureInfoList. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::MenuGestureInfoList", Vtable = 0x2C3EE38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1218)]
public unsafe struct MenuGestureInfoList
{
    [FieldOffset(0x0)]
    public MenuViewItemList_MenuGestureInfo Base;

    [FieldOffset(0x1210)]
    public ulong Unk_1210;
}
