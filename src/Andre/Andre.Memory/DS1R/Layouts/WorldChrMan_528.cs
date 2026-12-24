using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>What NS_FRPG::WorldChrManImp points to at 0x528. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_FRPG::WorldChrManImp+528")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x798)]
public unsafe struct WorldChrMan_528
{
    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0xF8)]
    public uint Unk_F8;

    [FieldOffset(0x2D0)]
    public ulong Unk_2D0;

    [FieldOffset(0x2D8)]
    public ulong Unk_2D8;

    [FieldOffset(0x2E8)]
    public ulong Unk_2E8;

    [FieldOffset(0x2F0)]
    public ulong Unk_2F0;

    [FieldOffset(0x308)]
    public ulong Unk_308;

    [FieldOffset(0x310)]
    public ulong Unk_310;

    [FieldOffset(0x390)]
    public ulong Unk_390;

    [FieldOffset(0x398)]
    public ulong Unk_398;

    [FieldOffset(0x3A8)]
    public ulong Unk_3A8;

    [FieldOffset(0x3B0)]
    public ulong Unk_3B0;

    [FieldOffset(0x770)]
    public ulong Unk_770;

    [FieldOffset(0x778)]
    public ulong Unk_778;

    [FieldOffset(0x790)]
    public ulong Unk_790;
}
