using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLKRD::PlainAdaptiveMutexImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLKRD::PlainAdaptiveMutexImpl", Vtable = 0x30B9740)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x138)]
public unsafe struct PlainAdaptiveMutexImpl
{
    [FieldOffset(0x0)] public DLNonCopyable Base;
}
