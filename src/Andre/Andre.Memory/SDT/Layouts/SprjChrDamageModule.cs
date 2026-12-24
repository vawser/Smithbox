using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjChrDamageModule</summary>
[GameClass("NS_SPRJ::SprjChrDamageModule", Vtable = 0x2A7CD70, Size = 0x170)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x170)]
public unsafe struct SprjChrDamageModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x60)]
    [Source("state machine 1119 攻撃方向取得")]
    public uint AttackDirection;

    [FieldOffset(0x64)]
    [Source("state machine 1120 部位グループ取得")]
    public uint HitPartsGroup;

    [FieldOffset(0x78)]
    public CSDamagePriorityCtrl DamagePriorityCtrl;

    [FieldOffset(0xA0)]
    public CSDamageCoverCtrl DamageCoverCtrl;
}
