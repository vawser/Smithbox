using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSBudgetMonitor. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSBudgetMonitor")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSBudgetMonitor
{
    /// <summary>Not named yet. Seen: compared with CSBudgetMonitor+18; points to an object: reads its +0 (UInt64); add 8.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: compared with a calculation with CSBudgetMonitor+10; compared with CSBudgetMonitor+10.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x28)]
    public byte Unk_28;

    /// <summary>Not named yet. Seen: compared with 5; compared with -1.</summary>
    [FieldOffset(0x2C)]
    public uint Unk_2C;
}
