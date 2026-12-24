using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrDamageModule. Its size isn't known: the struct ends at the last field found. Takes hits and works out their damage</summary>
[GameClass("CS::CSChrDamageModule", Vtable = 0x2A3BA90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct CSChrDamageModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x3C)]
    [Source("state machine 1119 攻撃方向取得")]
    public sbyte AttackDirection;

    [FieldOffset(0x40)]
    [Source("state machine 1120 部位グループ取得")]
    public uint HitPartsGroup;

    /// <summary>Share of the maximum HP the last damage took, 0 to 1.</summary>
    [FieldOffset(0x44)]
    [Source("function 44A740 divides the damage by MaxHp and caps it at 1; the play log calls it damage_rate")]
    public float LastDamageRate;

    /// <summary>Direction of the last hit.</summary>
    [FieldOffset(0x50)]
    [Source("function 446160 copies it from the hit")]
    public Vector4 HitDirection;

    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;
}
