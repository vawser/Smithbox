using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrDataModule</summary>
[GameClass("CS::CSChrDataModule", Vtable = 0x2C10B88, Size = 0x270)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x270)]
public unsafe struct CSChrDataModule
{
    [FieldOffset(0x0)] public nint Vtable;

    /// <summary>vtable of an embedded CS::CSMsbPartsEne, whose own fields aren't traced</summary>
    [FieldOffset(0x10)] public nint MsbPartsEne;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x94)] public byte Unk_94;
    [FieldOffset(0x98)] public ulong Unk_98;
    [FieldOffset(0xA0)] public ulong Unk_A0;
    [FieldOffset(0xB0)] public ulong Unk_B0;
    [FieldOffset(0xB8)] public ulong Unk_B8;
    [FieldOffset(0x130)] public ulong Unk_130;
    [FieldOffset(0x140)] [Source("state machine 1000 HP取得")] public int Hp;
    [FieldOffset(0x144)] [Source("state machine 2013 最大HP取得")] public int MaxHp;
    [FieldOffset(0x14C)] public uint Unk_14C;
    [FieldOffset(0x150)] [Source("state machine 2016 MP取得")] public int Fp;
    [FieldOffset(0x154)] public uint Unk_154;
    [FieldOffset(0x158)] public uint Unk_158;
    [FieldOffset(0x15C)] [Source("state machine 1001 スタミナ取得")] public int Stamina;
    [FieldOffset(0x160)] [Source("state machine 2010 最大スタミナ取得")] public int MaxStamina;
    [FieldOffset(0x164)] public ulong Unk_164;
    [FieldOffset(0x187)] public byte Unk_187;
    [FieldOffset(0x218)] public ulong Unk_218;
    [FieldOffset(0x230)] public ulong Unk_230;
    [FieldOffset(0x240)] public ulong Unk_240;
    [FieldOffset(0x248)] public ulong Unk_248;
    [FieldOffset(0x260)] public ulong Unk_260;
}
