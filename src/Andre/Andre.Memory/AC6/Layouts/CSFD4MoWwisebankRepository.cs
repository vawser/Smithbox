using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSFD4MoWwisebankRepository. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSFD4MoWwisebankRepository")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct CSFD4MoWwisebankRepository
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;
}
