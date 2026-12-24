using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::GetItemLogViewModel. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::GetItemLogViewModel", Vtable = 0x2AD24C8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1C38)]
public unsafe struct GetItemLogViewModel
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x40)] public CSFixedList_GetItemLogData_24 FixedList_GetItemLogData_24;
}
