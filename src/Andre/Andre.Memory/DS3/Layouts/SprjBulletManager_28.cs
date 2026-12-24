using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>What SprjBulletManager points to at 0x28. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("SprjBulletManager+28")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x858)]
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

    [FieldOffset(0x2F0)]
    public uint Unk_2F0;

    [FieldOffset(0x2F4)]
    public byte Unk_2F4;

    [FieldOffset(0x2F6)]
    public byte Unk_2F6;

    [FieldOffset(0x778)]
    public float Unk_778;

    [FieldOffset(0x780)]
    public Vector4 Unk_780;

    [FieldOffset(0x790)]
    public Vector4 Unk_790;

    [FieldOffset(0x7A0)]
    public Vector4 Unk_7A0;

    [FieldOffset(0x7E0)]
    public uint Unk_7E0;

    [FieldOffset(0x808)]
    public ulong Unk_808;

    [FieldOffset(0x810)]
    public ulong Unk_810;

    [FieldOffset(0x820)]
    public float Unk_820;

    [FieldOffset(0x828)]
    public SprjBulletManager_28* Unk_828;

    [FieldOffset(0x830)]
    public SprjRand_forDLRandomGenerator_DLRandomGeneratorXorshift Rand_forDLRandomGenerator_DLRandomGeneratorXorshift;

    [FieldOffset(0x850)]
    public ulong Unk_850;
}
