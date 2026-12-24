using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::TextLogViewModel. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::TextLogViewModel", Vtable = 0x2C47760)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1130)]
public unsafe struct TextLogViewModel
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x40)]
    public CSFixedList_TextLogData_11 FixedList_TextLogData_11;
}
