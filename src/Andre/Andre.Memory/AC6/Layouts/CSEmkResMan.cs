using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSEmkResMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSEmkResMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4E0)]
public unsafe struct CSEmkResMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x490)]
    public ulong Unk_490;

    [FieldOffset(0x498)]
    public ulong Unk_498;

    [FieldOffset(0x4A0)]
    public ulong Unk_4A0;

    [FieldOffset(0x4A8)]
    public ulong Unk_4A8;

    [FieldOffset(0x4B0)]
    public ulong Unk_4B0;

    [FieldOffset(0x4C0)]
    public ulong Unk_4C0;

    [FieldOffset(0x4D8)]
    public ulong Unk_4D8;
}
