using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSMissionMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSMissionMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSMissionMan_2
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public byte Unk_8;

    [FieldOffset(0x9)]
    public byte Unk_9;

    [FieldOffset(0xA)]
    public byte Unk_A;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
