using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::WorldChrManImp</summary>
[GameClass("NS_FRPG::WorldChrManImp", Vtable = 0x1328210, Size = 0x1F30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1F30)]
public unsafe struct WorldChrMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public int Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x50)]
    public uint Unk_50;

    [FieldOffset(0x68)]
    [Source("the one character pointer most functions start from")]
    public PlayerIns* MainPlayer;

    [FieldOffset(0x70)]
    public byte Unk_70;

    [FieldOffset(0x71)]
    public byte Unk_71;

    [FieldOffset(0x72)]
    public byte Unk_72;

    [FieldOffset(0x73)]
    public byte Unk_73;

    [FieldOffset(0x80)]
    public Vector4 Unk_80;

    [FieldOffset(0x90)]
    public Vector4 Unk_90;

    [FieldOffset(0x180)]
    public uint Unk_180;

    [FieldOffset(0x528)]
    public WorldChrMan_528* Unk_528;

    [FieldOffset(0x530)]
    public ulong Unk_530;

    [FieldOffset(0x538)]
    public ulong Unk_538;

    [FieldOffset(0x540)]
    public ChrProxyThreadMan* ChrProxyThreadMan;

    [FieldOffset(0x548)]
    public WorldChrMan_548* Unk_548;

    [FieldOffset(0x1EF8)]
    public ulong Unk_1EF8;

    [FieldOffset(0x1F08)]
    public ulong Unk_1F08;

    [FieldOffset(0x1F10)]
    public ulong Unk_1F10;

    [FieldOffset(0x1F2C)]
    public byte Unk_1F2C;
}
