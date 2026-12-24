using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFixedList&lt;CS::GetItemLogData,24&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSFixedList<CS::GetItemLogData,24>", Vtable = 0x2AD24B8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1BF8)]
public unsafe struct CSFixedList_GetItemLogData_24
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x1BD8)] public MenuViewItem MenuViewItem;
}
