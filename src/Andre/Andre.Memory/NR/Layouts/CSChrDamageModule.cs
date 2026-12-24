using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrDamageModule. Its size isn't known: the struct ends at the last field found. Takes hits and works out their damage</summary>
[GameClass("CS::CSChrDamageModule", Vtable = 0x2C11710)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct CSChrDamageModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x48)]
    [Source("state machine 1119 攻撃方向取得")]
    public sbyte AttackDirection;

    [FieldOffset(0x4C)]
    [Source("state machine 1120 部位グループ取得")]
    public uint HitPartsGroup;

    /// <summary>Share of the maximum HP the last damage took, 0 to 1.</summary>
    [FieldOffset(0x50)]
    [Source("same use as in ER, function 4408E0")]
    public float LastDamageRate;

    /// <summary>Direction of the last hit.</summary>
    [FieldOffset(0x60)]
    [Source("function 4381F0 copies it from the hit")]
    public Vector4 HitDirection;

    /// <summary>
    /// Bit 2: JamaisVuDamage (state machine 397 ジャメヴュダメージが発生したか)<br/>
    /// Bit 3: LinkDamage (state machine 1013 リンクダメージが発生したか)<br/>
    /// </summary>
    [FieldOffset(0x78)]
    public byte Flags_78;
    public readonly bool JamaisVuDamage => (Flags_78 >> 2 & 1) != 0;
    public readonly bool LinkDamage => (Flags_78 >> 3 & 1) != 0;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;
}
