using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>FD4PerformanceManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4PerformanceManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1D78)]
public unsafe struct FD4PerformanceManager
{
    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x1D48)]
    public ulong Unk_1D48;

    [FieldOffset(0x1D58)]
    public ulong Unk_1D58;

    [FieldOffset(0x1D60)]
    public DLNonCopyable DLNonCopyable;
}
