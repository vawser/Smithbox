using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>WorldChrMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("WorldChrMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xACC8)]
public unsafe struct WorldChrMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x320)]
    public ulong Unk_320;

    [FieldOffset(0x40C0)]
    public ulong Unk_40C0;

    [FieldOffset(0x4700)]
    public ulong Unk_4700;

    [FieldOffset(0x4738)]
    public ulong Unk_4738;

    [FieldOffset(0x47F8)]
    public ulong Unk_47F8;

    [FieldOffset(0x6390)]
    public ulong Unk_6390;

    [FieldOffset(0x6398)]
    public uint Unk_6398;

    [FieldOffset(0x63A8)]
    public uint Unk_63A8;

    [FieldOffset(0x63B0)]
    public ulong Unk_63B0;

    [FieldOffset(0x63C8)]
    public ulong Unk_63C8;

    [FieldOffset(0x63D8)]
    public ulong Unk_63D8;

    [FieldOffset(0x6528)]
    public uint Unk_6528;

    [FieldOffset(0x6530)]
    public ulong Unk_6530;

    [FieldOffset(0x6538)]
    public ulong Unk_6538;

    [FieldOffset(0x65E8)]
    public ulong Unk_65E8;

    [FieldOffset(0x6640)]
    public ulong Unk_6640;

    [FieldOffset(0xA558)]
    public uint Unk_A558;

    [FieldOffset(0xA568)]
    public ulong Unk_A568;

    [FieldOffset(0xA588)]
    public ulong Unk_A588;

    [FieldOffset(0xA590)]
    public ulong Unk_A590;

    [FieldOffset(0xA5A0)]
    [Source("SpEffect give trace")]
    public PlayerIns* MainPlayer;

    [FieldOffset(0xA5A8)]
    public ulong Unk_A5A8;

    [FieldOffset(0xA5B0)]
    public byte Unk_A5B0;

    [FieldOffset(0xA5B1)]
    public byte Unk_A5B1;

    [FieldOffset(0xA5C0)]
    public uint Unk_A5C0;

    [FieldOffset(0xA5C4)]
    public byte Unk_A5C4;

    [FieldOffset(0xA5C5)]
    public byte Unk_A5C5;

    [FieldOffset(0xA5C8)]
    public WorldChrMan_A5C8* Unk_A5C8;

    [FieldOffset(0xA5D0)]
    public ulong Unk_A5D0;

    [FieldOffset(0xA5F0)]
    public ulong Unk_A5F0;

    [FieldOffset(0xA60C)]
    public float Unk_A60C;

    [FieldOffset(0xA610)]
    public float Unk_A610;

    [FieldOffset(0xA614)]
    public byte Unk_A614;

    [FieldOffset(0xA615)]
    public byte Unk_A615;

    [FieldOffset(0xA617)]
    public byte Unk_A617;

    [FieldOffset(0xA618)]
    public ulong Unk_A618;

    [FieldOffset(0xA620)]
    public uint Unk_A620;

    [FieldOffset(0xA628)]
    public uint Unk_A628;

    [FieldOffset(0xA640)]
    public ulong Unk_A640;

    [FieldOffset(0xA648)]
    public ulong Unk_A648;

    [FieldOffset(0xA650)]
    public ulong Unk_A650;

    [FieldOffset(0xA658)]
    public ulong Unk_A658;

    [FieldOffset(0xA660)]
    public ulong Unk_A660;

    [FieldOffset(0xA668)]
    public ulong Unk_A668;

    [FieldOffset(0xA670)]
    public ulong Unk_A670;

    [FieldOffset(0xA678)]
    public float Unk_A678;

    [FieldOffset(0xA67C)]
    public byte Unk_A67C;

    [FieldOffset(0xA680)]
    public float Unk_A680;

    [FieldOffset(0xA684)]
    public byte Unk_A684;

    [FieldOffset(0xA685)]
    public byte Unk_A685;

    [FieldOffset(0xA688)]
    public WorldChrMan_A688* Unk_A688;

    [FieldOffset(0xA690)]
    public Vector4 Unk_A690;

    [FieldOffset(0xA6A0)]
    public Vector4 Unk_A6A0;

    [FieldOffset(0xA6B0)]
    public Vector4 Unk_A6B0;

    [FieldOffset(0xA6C0)]
    public Vector4 Unk_A6C0;

    [FieldOffset(0xA6D0)]
    public Vector4 Unk_A6D0;

    [FieldOffset(0xA6E0)]
    public Vector4 Unk_A6E0;

    [FieldOffset(0xA790)]
    public ulong Unk_A790;

    [FieldOffset(0xA798)]
    public ulong Unk_A798;

    [FieldOffset(0xA7D0)]
    public ulong Unk_A7D0;

    [FieldOffset(0xA830)]
    public ulong Unk_A830;

    [FieldOffset(0xA860)]
    public ulong Unk_A860;

    [FieldOffset(0xA8C0)]
    public ulong Unk_A8C0;

    [FieldOffset(0xA920)]
    public ulong Unk_A920;

    [FieldOffset(0xA950)]
    public ulong Unk_A950;

    [FieldOffset(0xA980)]
    public ulong Unk_A980;

    [FieldOffset(0xA9B0)]
    public ulong Unk_A9B0;

    [FieldOffset(0xA9E0)]
    public ulong Unk_A9E0;

    [FieldOffset(0xAA10)]
    public ulong Unk_AA10;

    [FieldOffset(0xAA40)]
    public ulong Unk_AA40;

    [FieldOffset(0xAAA0)]
    public ulong Unk_AAA0;

    [FieldOffset(0xAAD0)]
    public ulong Unk_AAD0;

    [FieldOffset(0xAB00)]
    public ulong Unk_AB00;

    [FieldOffset(0xAB40)]
    public ulong Unk_AB40;

    [FieldOffset(0xAC18)]
    public ulong Unk_AC18;

    [FieldOffset(0xAC78)]
    public ulong Unk_AC78;

    [FieldOffset(0xAC80)]
    public ulong Unk_AC80;

    [FieldOffset(0xACB0)]
    public ulong Unk_ACB0;

    [FieldOffset(0xACC0)]
    public ulong Unk_ACC0;
}
