using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::MenuViewItem</summary>
[GameClass("CS::MenuViewItem", Vtable = 0x2BE49B0, Size = 0x100)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x100)]
public unsafe struct MenuViewItem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public DLReferenceCountObject DLReferenceCountObject;

    [FieldOffset(0x18)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x60)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_60;
}
