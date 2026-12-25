using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSMissionFlagMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSMissionFlagMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSMissionFlagMan_2
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0xC)]
    public uint Unk_C;
}
