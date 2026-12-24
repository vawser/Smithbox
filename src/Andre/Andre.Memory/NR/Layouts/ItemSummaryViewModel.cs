using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ItemSummaryViewModel</summary>
[GameClass("CS::ItemSummaryViewModel", Vtable = 0x2C3B3B0, Size = 0x140)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x140)]
public unsafe struct ItemSummaryViewModel
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public MenuViewItem MenuViewItem;
}
