using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrDataModule</summary>
[GameClass("CS::CSChrDataModule", Vtable = 0x2A3A0C8, Size = 0x280)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x280)]
public unsafe struct CSChrDataModule
{
    [FieldOffset(0x0)] public nint Vtable;

    /// <summary>vtable of an embedded CS::CSMsbPartsEne, whose own fields aren't traced</summary>
    [FieldOffset(0x10)] public nint MsbPartsEne;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x90)] public ulong Unk_90;
    [FieldOffset(0x98)] public ulong Unk_98;
    [FieldOffset(0xA8)] public ulong Unk_A8;
    [FieldOffset(0xB0)] public ulong Unk_B0;
    [FieldOffset(0x138)] [Source("state machine 1000 HP取得")] public int Hp;
    [FieldOffset(0x13C)] [Source("state machine 2013 最大HP取得")] public int MaxHp;
    [FieldOffset(0x144)] public uint Unk_144;
    [FieldOffset(0x148)] [Source("state machine 2016 MP取得")] public int Fp;
    [FieldOffset(0x14C)] public uint Unk_14C;
    [FieldOffset(0x150)] public uint Unk_150;
    [FieldOffset(0x154)] [Source("state machine 1001 スタミナ取得")] public int Stamina;
    [FieldOffset(0x158)] [Source("state machine 2010 最大スタミナ取得")] public int MaxStamina;
    [FieldOffset(0x15C)] public ulong Unk_15C;
    [FieldOffset(0x228)] public ulong Unk_228;
    [FieldOffset(0x240)] public ulong Unk_240;
    [FieldOffset(0x250)] public ulong Unk_250;
    [FieldOffset(0x258)] public ulong Unk_258;
    [FieldOffset(0x270)] public ulong Unk_270;
}
