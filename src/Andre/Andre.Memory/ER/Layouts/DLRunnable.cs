using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLKR::DLRunnable. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLKR::DLRunnable", Vtable = 0x29D40A8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct DLRunnable
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x20)] public ulong Unk_20;
}
