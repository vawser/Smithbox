using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjChrDataModule</summary>
[GameClass("NS_SPRJ::SprjChrDataModule", Vtable = 0x2A8BE18, Size = 0x260)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x260)]
public unsafe struct SprjChrDataModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded NS_SPRJ::SprjMsbPartsEne, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint MsbPartsEne;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x6C)]
    public uint Unk_6C;

    [FieldOffset(0x130)]
    [Source("state machine 1000 HP取得")]
    public int Hp;

    [FieldOffset(0x134)]
    [Source("inferred from its place between HP and FP; not traced")]
    public int MaxHp;

    [FieldOffset(0x138)]
    public uint Unk_138;

    [FieldOffset(0x13C)]
    [Source("state machine 2016 MP取得")]
    public int Fp;

    [FieldOffset(0x144)]
    public uint Unk_144;

    [FieldOffset(0x148)]
    [Source("state machine 1001 スタミナ取得")]
    public int Stamina;

    [FieldOffset(0x14C)]
    [Source("state machine 2010 最大スタミナ取得")]
    public int MaxStamina;

    [FieldOffset(0x150)]
    public uint Unk_150;

    [FieldOffset(0x15C)]
    public float Unk_15C;

    [FieldOffset(0x200)]
    public ulong Unk_200;

    [FieldOffset(0x218)]
    public ulong Unk_218;
}
