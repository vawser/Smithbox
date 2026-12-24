using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSBudgetMonitorImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSBudgetMonitorImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x74)]
public unsafe struct CSBudgetMonitorImpl
{
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x28)] public byte Unk_28;
    [FieldOffset(0x2C)] public uint Unk_2C;
    [FieldOffset(0x30)] public float Unk_30;
    [FieldOffset(0x34)] public float Unk_34;
    [FieldOffset(0x40)] public byte Unk_40;
    [FieldOffset(0x70)] public uint Unk_70;
}
