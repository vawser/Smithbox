using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrAutoHomingModule</summary>
[GameClass("CS::CSChrAutoHomingModule", Vtable = 0x2C0CB88, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct CSChrAutoHomingModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Distance in metres up to which lock-on points are collected as homing targets.</summary>
    [FieldOffset(0x2C)]
    [Source("function 3F2910 adds LockOnPoint RangeBonus to it and compares it with the distance to the point")]
    public float SearchDistance;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    public ushort Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0xA0)]
    public byte Unk_A0;
}
