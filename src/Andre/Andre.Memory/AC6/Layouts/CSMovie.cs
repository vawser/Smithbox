using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSMovie. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSMovie")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x13A)]
public unsafe struct CSMovie
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    [FieldOffset(0x110)]
    public ulong Unk_110;

    [FieldOffset(0x118)]
    public ulong Unk_118;

    [FieldOffset(0x138)]
    public byte Unk_138;

    [FieldOffset(0x139)]
    public byte Unk_139;
}
