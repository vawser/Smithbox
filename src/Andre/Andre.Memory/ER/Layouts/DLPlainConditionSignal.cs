using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLKR::DLPlainConditionSignal. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLKR::DLPlainConditionSignal", Vtable = 0x30B9CA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x138)]
public unsafe struct DLPlainConditionSignal
{
    [FieldOffset(0x0)] public DLNonCopyable Base;
}
