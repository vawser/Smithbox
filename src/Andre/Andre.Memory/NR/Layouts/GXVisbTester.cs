using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXSG::GXVisbTester. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSG::GXVisbTester")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA9)]
public unsafe struct GXVisbTester
{
    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0xA8)]
    public byte Unk_A8;
}
