using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSPlaygo. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSPlaygo")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct CSPlaygo
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x5A)]
    public byte Unk_5A;

    [FieldOffset(0x5B)]
    public byte Unk_5B;

    [FieldOffset(0x60)]
    public ulong Unk_60;
}
