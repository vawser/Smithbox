using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>FD4::FD4TaskThreadLocalProcess. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4::FD4TaskThreadLocalProcess", Vtable = 0x2971910)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct FD4TaskThreadLocalProcess
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public DLNonCopyable DLNonCopyable;
}
