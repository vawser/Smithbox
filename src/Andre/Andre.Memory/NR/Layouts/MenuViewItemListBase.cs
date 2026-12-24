using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::MenuViewItemListBase</summary>
[GameClass("CS::MenuViewItemListBase", Vtable = 0x2C3B620, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct MenuViewItemListBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public DLReferenceCountObject DLReferenceCountObject;

    /// <summary>vtable of an embedded CS::ParamViewItem, whose own fields aren't traced</summary>
    [FieldOffset(0x18)]
    public nint ParamViewItem;
}
