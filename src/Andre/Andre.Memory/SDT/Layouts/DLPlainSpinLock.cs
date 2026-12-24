using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>DLKR::DLPlainSpinLock. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLKR::DLPlainSpinLock", Vtable = 0x2DD0F70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x148)]
public unsafe struct DLPlainSpinLock
{
    [FieldOffset(0x0)]
    public DLNonCopyable Base;
}
