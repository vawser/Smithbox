using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSFD4Location. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSFD4Location")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x9D8)]
public unsafe struct CSFD4Location
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x9D0)]
    public ulong Unk_9D0;
}
