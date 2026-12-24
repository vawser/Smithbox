using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CSMenuMan points to at 0x18. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CSMenuMan+18")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2EC)]
public unsafe struct CSMenuMan_18
{
    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x180)]
    public ulong Unk_180;

    [FieldOffset(0x188)]
    public ulong Unk_188;

    [FieldOffset(0x190)]
    public uint Unk_190;

    [FieldOffset(0x198)]
    public uint Unk_198;

    [FieldOffset(0x1B4)]
    public uint Unk_1B4;

    [FieldOffset(0x1B8)]
    public uint Unk_1B8;

    [FieldOffset(0x1F0)]
    public Vector4 Unk_1F0;

    [FieldOffset(0x200)]
    public byte Unk_200;

    [FieldOffset(0x238)]
    public ulong Unk_238;

    [FieldOffset(0x270)]
    public byte Unk_270;

    [FieldOffset(0x278)]
    public ulong Unk_278;

    [FieldOffset(0x2E8)]
    public float Unk_2E8;
}
