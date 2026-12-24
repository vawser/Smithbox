using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjBulletManagerImp points to at 0x28. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::SprjBulletManagerImp+28")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x888)]
public unsafe struct SprjBulletManager_28
{
    [FieldOffset(0x0)]
    public uint Unk_0;

    [FieldOffset(0x4)]
    public ulong Unk_4;

    [FieldOffset(0x190)]
    public uint Unk_190;

    [FieldOffset(0x198)]
    public byte Unk_198;

    [FieldOffset(0x199)]
    public byte Unk_199;

    [FieldOffset(0x1A4)]
    public uint Unk_1A4;

    [FieldOffset(0x1A8)]
    public uint Unk_1A8;

    [FieldOffset(0x1AC)]
    public uint Unk_1AC;

    [FieldOffset(0x350)]
    public uint Unk_350;

    [FieldOffset(0x355)]
    public byte Unk_355;

    [FieldOffset(0x357)]
    public byte Unk_357;

    [FieldOffset(0x7AC)]
    public float Unk_7AC;

    [FieldOffset(0x7B0)]
    public Vector4 Unk_7B0;

    [FieldOffset(0x7C0)]
    public Vector4 Unk_7C0;

    [FieldOffset(0x7D0)]
    public Vector4 Unk_7D0;

    [FieldOffset(0x810)]
    public uint Unk_810;

    [FieldOffset(0x838)]
    public ulong Unk_838;

    [FieldOffset(0x840)]
    public ulong Unk_840;

    [FieldOffset(0x850)]
    public float Unk_850;

    [FieldOffset(0x858)]
    public SprjBulletManager_28* Unk_858;

    [FieldOffset(0x860)]
    public SprjRand_forDLRandomGenerator_DLRandomGeneratorXorshift Rand_forDLRandomGenerator_DLRandomGeneratorXorshift;

    [FieldOffset(0x880)]
    public ulong Unk_880;
}
