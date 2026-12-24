using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::WorldChrManImp points to at 0x630. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::WorldChrManImp+630")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x6AF8)]
public unsafe struct WorldChrMan_630
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x128)]
    public uint Unk_128;

    [FieldOffset(0x130)]
    public Vector4 Unk_130;

    [FieldOffset(0x360)]
    public ulong Unk_360;

    [FieldOffset(0x368)]
    public ulong Unk_368;

    [FieldOffset(0x378)]
    public ulong Unk_378;

    [FieldOffset(0x380)]
    public ulong Unk_380;

    [FieldOffset(0x3F0)]
    public ulong Unk_3F0;

    [FieldOffset(0x3F8)]
    public ulong Unk_3F8;

    [FieldOffset(0x400)]
    public ulong Unk_400;

    [FieldOffset(0x408)]
    public ulong Unk_408;

    [FieldOffset(0x410)]
    public ulong Unk_410;

    [FieldOffset(0x418)]
    public ulong Unk_418;

    [FieldOffset(0x420)]
    public byte Unk_420;

    [FieldOffset(0x5C78)]
    public ulong Unk_5C78;

    [FieldOffset(0x5C80)]
    public ulong Unk_5C80;

    [FieldOffset(0x5C88)]
    public ulong Unk_5C88;

    [FieldOffset(0x6990)]
    public ulong Unk_6990;

    [FieldOffset(0x6998)]
    public ulong Unk_6998;

    [FieldOffset(0x69A0)]
    public ulong Unk_69A0;

    [FieldOffset(0x69B0)]
    public DLNonCopyable DLNonCopyable;
}
