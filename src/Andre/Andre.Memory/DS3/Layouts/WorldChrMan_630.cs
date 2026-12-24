using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>What NS_SPRJ::WorldChrManImp points to at 0x630. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::WorldChrManImp+630")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x67A8)]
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
    public ulong Unk_130;

    [FieldOffset(0x138)]
    public uint Unk_138;

    [FieldOffset(0x360)]
    public ulong Unk_360;

    [FieldOffset(0x370)]
    public ulong Unk_370;

    [FieldOffset(0x378)]
    public ulong Unk_378;

    [FieldOffset(0x390)]
    public ulong Unk_390;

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

    [FieldOffset(0x5C58)]
    public ulong Unk_5C58;

    [FieldOffset(0x5C60)]
    public ulong Unk_5C60;

    [FieldOffset(0x5C68)]
    public ulong Unk_5C68;

    [FieldOffset(0x6770)]
    public ulong Unk_6770;

    [FieldOffset(0x6778)]
    public ulong Unk_6778;

    [FieldOffset(0x6780)]
    public ulong Unk_6780;

    [FieldOffset(0x6790)]
    public DLNonCopyable DLNonCopyable;
}
