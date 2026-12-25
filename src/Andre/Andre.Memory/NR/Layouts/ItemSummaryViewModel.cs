using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ItemSummaryViewModel</summary>
[GameClass("CS::ItemSummaryViewModel", Vtable = 0x2C3B3B0, Size = 0x140)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x140)]
public unsafe struct ItemSummaryViewModel
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded CS::MenuViewItem, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint MenuViewItem;

    /// <summary>vtable of an embedded CS::MenuViewItem, whose own fields aren't traced</summary>
    [FieldOffset(0x20)]
    public nint MenuViewItem_20;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x80)]
    public nint DLNonCopyable;
}
