using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSHavokMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSHavokMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1F8)]
public unsafe struct CSHavokMan
{
    [FieldOffset(0x0)]
    public uint Unk_0;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public CSHavokMan_20* Unk_20;

    /// <summary>Points to a hkDefaultTaskQueue</summary>
    [FieldOffset(0x28)]
    public nint hkDefaultTaskQueue;

    /// <summary>Points to a hkCpuThreadPool</summary>
    [FieldOffset(0x30)]
    public nint hkCpuThreadPool;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public sbyte Unk_40;

    [FieldOffset(0x42)]
    public byte Unk_42;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>Points to a hknpConstraintCollisionFilter</summary>
    [FieldOffset(0x88)]
    public nint hknpConstraintCollisionFilter;

    /// <summary>Points to a hknpCollisionFilter</summary>
    [FieldOffset(0x90)]
    public nint hknpCollisionFilter;

    /// <summary>Points to a hknpProcessContext</summary>
    [FieldOffset(0x98)]
    public nint hknpProcessContext;

    /// <summary>Points to a hkTaskGraph</summary>
    [FieldOffset(0xA0)]
    public nint hkTaskGraph;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xB0)]
    public uint Unk_B0;

    [FieldOffset(0xB4)]
    public uint Unk_B4;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xC0)]
    public int Unk_C0;

    [FieldOffset(0xC4)]
    public uint Unk_C4;

    /// <summary>Points to a hkTaskGraph</summary>
    [FieldOffset(0xC8)]
    public nint hkTaskGraph_C8;

    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    [FieldOffset(0xD8)]
    public uint Unk_D8;

    [FieldOffset(0xDC)]
    public uint Unk_DC;

    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    [FieldOffset(0xE8)]
    public int Unk_E8;

    [FieldOffset(0xEC)]
    public uint Unk_EC;

    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    [FieldOffset(0xF8)]
    public uint Unk_F8;

    [FieldOffset(0xFC)]
    public uint Unk_FC;

    [FieldOffset(0x100)]
    public ulong Unk_100;

    [FieldOffset(0x128)]
    public ulong Unk_128;

    [FieldOffset(0x150)]
    public ulong Unk_150;

    [FieldOffset(0x178)]
    public ulong Unk_178;

    [FieldOffset(0x1A0)]
    public ulong Unk_1A0;

    [FieldOffset(0x1C8)]
    public ulong Unk_1C8;

    [FieldOffset(0x1F0)]
    public ulong Unk_1F0;
}
