using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSGoalBase. Its size isn't known: the struct ends at the last field found. Code of one kind of goal, shared by all AIs.</summary>
[GameClass("CS::CSGoalBase", Vtable = 0x2C029E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x120)]
public unsafe struct CSGoalBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Shortest time between two updates of the goal, in seconds.</summary>
    [FieldOffset(0x100)]
    [Source("2D4FB0 picks a time between it and UpdateIntervalMax")]
    public float UpdateIntervalMin;

    /// <summary>Longest time between two updates of the goal, in seconds.</summary>
    [FieldOffset(0x104)]
    [Source("2D4FB0 picks a time between UpdateIntervalMin and it")]
    public float UpdateIntervalMax;

    [FieldOffset(0x110)]
    public ulong Unk_110;

    [FieldOffset(0x118)]
    public ulong Unk_118;
}
