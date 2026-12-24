using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSPcKeyConfig. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSPcKeyConfig")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x277D)]
public unsafe struct CSPcKeyConfig
{
    [FieldOffset(0x0)]
    public byte Unk_0;

    [FieldOffset(0x4)]
    public byte Unk_4;

    [FieldOffset(0x276C)]
    public ulong Unk_276C;

    [FieldOffset(0x2774)]
    public ulong Unk_2774;

    [FieldOffset(0x277C)]
    public byte Unk_277C;
}
