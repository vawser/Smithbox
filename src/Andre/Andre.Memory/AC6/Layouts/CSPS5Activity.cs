using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSPS5Activity. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSPS5Activity")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA)]
public unsafe struct CSPS5Activity
{
    [FieldOffset(0x0)]
    public byte Unk_0;

    [FieldOffset(0x8)]
    public byte Unk_8;

    [FieldOffset(0x9)]
    public byte Unk_9;
}
