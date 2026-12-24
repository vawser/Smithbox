using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLKR::DLPlainReadWriteLock. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLKR::DLPlainReadWriteLock", Vtable = 0x30B9FF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct DLPlainReadWriteLock
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;
}
