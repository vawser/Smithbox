using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjChrDamageModule. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::SprjChrDamageModule", Vtable = 0x28968F8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct SprjChrDamageModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x60)]
    [Source("state machine 1119 攻撃方向取得")]
    public uint AttackDirection;

    [FieldOffset(0x64)]
    [Source("state machine 1120 部位グループ取得")]
    public uint HitPartsGroup;
}
