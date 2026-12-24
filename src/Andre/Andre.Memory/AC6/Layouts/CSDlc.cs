using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSDlc. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSDlc")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x47)]
public unsafe struct CSDlc
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public byte Unk_10;

    [FieldOffset(0x43)]
    public byte Unk_43;

    [FieldOffset(0x45)]
    public byte Unk_45;

    [FieldOffset(0x46)]
    public byte Unk_46;
}
