using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::MenuGestureInfoList. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::MenuGestureInfoList", Vtable = 0x2AB3540)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1018)]
public unsafe struct MenuGestureInfoList
{
    [FieldOffset(0x0)]
    public MenuViewItemList_MenuGestureInfo Base;

    [FieldOffset(0x1010)]
    public ulong Unk_1010;
}
