using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSSound. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSSound")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x414C)]
public unsafe struct CSSound
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x84)]
    public uint Unk_84;

    [FieldOffset(0xC8)]
    public byte Unk_C8;

    [FieldOffset(0x100)]
    public byte Unk_100;

    [FieldOffset(0x138)]
    public byte Unk_138;

    [FieldOffset(0x170)]
    public byte Unk_170;

    [FieldOffset(0xE9C)]
    public uint Unk_E9C;

    [FieldOffset(0xEA0)]
    public ulong Unk_EA0;

    [FieldOffset(0xEC8)]
    public ulong Unk_EC8;

    [FieldOffset(0xEE0)]
    public ulong Unk_EE0;

    [FieldOffset(0xEEC)]
    public uint Unk_EEC;

    [FieldOffset(0x1788)]
    public ulong Unk_1788;

    [FieldOffset(0x1F88)]
    public ulong Unk_1F88;

    [FieldOffset(0x3FA8)]
    public uint Unk_3FA8;

    [FieldOffset(0x3FAC)]
    public byte Unk_3FAC;

    [FieldOffset(0x3FAD)]
    public byte Unk_3FAD;

    [FieldOffset(0x3FAE)]
    public byte Unk_3FAE;

    [FieldOffset(0x3FAF)]
    public byte Unk_3FAF;

    [FieldOffset(0x3FB1)]
    public byte Unk_3FB1;

    [FieldOffset(0x3FB3)]
    public byte Unk_3FB3;

    [FieldOffset(0x3FB4)]
    public byte Unk_3FB4;

    [FieldOffset(0x3FB6)]
    public byte Unk_3FB6;

    [FieldOffset(0x3FB7)]
    public byte Unk_3FB7;

    [FieldOffset(0x3FB8)]
    public byte Unk_3FB8;

    [FieldOffset(0x3FB9)]
    public byte Unk_3FB9;

    [FieldOffset(0x3FBA)]
    public byte Unk_3FBA;

    [FieldOffset(0x3FBB)]
    public byte Unk_3FBB;

    [FieldOffset(0x3FBC)]
    public float Unk_3FBC;

    [FieldOffset(0x3FC0)]
    public float Unk_3FC0;

    [FieldOffset(0x3FC4)]
    public float Unk_3FC4;

    [FieldOffset(0x3FD4)]
    public uint Unk_3FD4;

    [FieldOffset(0x3FE0)]
    public ulong Unk_3FE0;

    [FieldOffset(0x3FE8)]
    public ulong Unk_3FE8;

    [FieldOffset(0x3FF0)]
    public ulong Unk_3FF0;

    [FieldOffset(0x4000)]
    public ulong Unk_4000;

    [FieldOffset(0x4010)]
    public ulong Unk_4010;

    [FieldOffset(0x4018)]
    public ulong Unk_4018;

    [FieldOffset(0x4020)]
    public ulong Unk_4020;

    [FieldOffset(0x4028)]
    public CSSound_4028* Unk_4028;

    [FieldOffset(0x4040)]
    public Vector4 Unk_4040;

    [FieldOffset(0x4060)]
    public float Unk_4060;

    [FieldOffset(0x4064)]
    public float Unk_4064;

    [FieldOffset(0x40C0)]
    public uint Unk_40C0;

    [FieldOffset(0x40C4)]
    public float Unk_40C4;

    [FieldOffset(0x40C8)]
    public float Unk_40C8;

    [FieldOffset(0x40CC)]
    public float Unk_40CC;

    [FieldOffset(0x40D0)]
    public float Unk_40D0;

    [FieldOffset(0x40D4)]
    public float Unk_40D4;

    [FieldOffset(0x40D8)]
    public ulong Unk_40D8;

    [FieldOffset(0x40E0)]
    public ulong Unk_40E0;

    [FieldOffset(0x40E8)]
    public ulong Unk_40E8;

    [FieldOffset(0x4138)]
    public ulong Unk_4138;

    [FieldOffset(0x4143)]
    public byte Unk_4143;

    [FieldOffset(0x4145)]
    public byte Unk_4145;

    [FieldOffset(0x4146)]
    public byte Unk_4146;

    [FieldOffset(0x4148)]
    public byte Unk_4148;

    [FieldOffset(0x4149)]
    public byte Unk_4149;

    [FieldOffset(0x414A)]
    public byte Unk_414A;

    [FieldOffset(0x414B)]
    public byte Unk_414B;
}
