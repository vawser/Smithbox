using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSGoalBase. Its size isn't known: the struct ends at the last field found. Code of one kind of goal, shared by all AIs.</summary>
[GameClass("CS::CSGoalBase", Vtable = 0x2A1C2B8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x120)]
public unsafe struct CSGoalBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    /// <summary>Shortest time between two updates of the goal, in seconds.</summary>
    [FieldOffset(0x100)]
    [Source("31F1B0 picks a time between it and UpdateIntervalMax")]
    public float UpdateIntervalMin;

    /// <summary>Longest time between two updates of the goal, in seconds.</summary>
    [FieldOffset(0x104)]
    [Source("31F1B0 picks a time between UpdateIntervalMin and it")]
    public float UpdateIntervalMax;

    [FieldOffset(0x110)]
    public ulong Unk_110;

    [FieldOffset(0x118)]
    public ulong Unk_118;
}
