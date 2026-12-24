using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::MenuViewItem. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::MenuViewItem", Vtable = 0x29E78A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct MenuViewItem
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
}
