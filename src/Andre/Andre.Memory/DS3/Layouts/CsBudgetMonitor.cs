using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>CsBudgetMonitor. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CsBudgetMonitor")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CsBudgetMonitor
{
    [FieldOffset(0x2C)] public uint Unk_2C;
}
