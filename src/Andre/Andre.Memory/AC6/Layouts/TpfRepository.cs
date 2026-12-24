using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>TpfRepository. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("TpfRepository")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct TpfRepository
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;
}
