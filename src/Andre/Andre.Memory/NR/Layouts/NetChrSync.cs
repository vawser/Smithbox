using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::WorldChrManImp points to at 0x17530. It has no vtable, so the game doesn't tell its name. Keeps enemies alike between the players of a session</summary>
[GameClass("CS::WorldChrManImp+17530")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE38)]
public unsafe struct NetChrSync
{
    /// <summary>List of the maps that make up the world</summary>
    [FieldOffset(0x0)]
    [Source("constructor 4E8690 stores it and takes the block count at +120 for SetCount")]
    public WorldInfo* WorldInfo;

    /// <summary>Number of character sets that can be synchronised</summary>
    [FieldOffset(0x8)]
    [Source("constructor sets it to the block count plus 5, 4EAA70 rejects a set index at or above it")]
    public int SetCount;

    /// <summary>First of 133 pointers to the synchronisation of each character set</summary>
    [FieldOffset(0x10)]
    [Source("function 4EAA70 stores a CS::NetChrSetSync or CS::NetOpenFieldChrSetSync here by set index")]
    public nint SetSyncs;

    /// <summary>Number of character sets being synchronised</summary>
    [FieldOffset(0x438)]
    [Source("function 4EAA70 adds one when a set is registered and takes one off when it is removed")]
    public int ActiveSetCount;

    [FieldOffset(0x440)]
    public Vector4 Unk_440;

    /// <summary>Memory for one packet</summary>
    [FieldOffset(0xC90)]
    [Source("same use as in ER, function 4E91E0")]
    public nint PacketBuffer;

    /// <summary>Size of PacketBuffer in bytes</summary>
    [FieldOffset(0xC98)]
    [Source("constructor takes the largest of the packet sizes")]
    public int PacketBufferSize;

    [FieldOffset(0xCA8)]
    public ulong Unk_CA8;

    [FieldOffset(0xCB8)]
    public ulong Unk_CB8;

    [FieldOffset(0xCC0)]
    public ulong Unk_CC0;

    [FieldOffset(0xCC8)]
    public ulong Unk_CC8;

    [FieldOffset(0xCE0)]
    public ulong Unk_CE0;

    [FieldOffset(0xCF0)]
    public ulong Unk_CF0;

    [FieldOffset(0xCF8)]
    public ulong Unk_CF8;

    [FieldOffset(0xD00)]
    public ulong Unk_D00;

    [FieldOffset(0xD10)]
    public ulong Unk_D10;

    [FieldOffset(0xD18)]
    public ulong Unk_D18;

    [FieldOffset(0xD38)]
    public ulong Unk_D38;

    [FieldOffset(0xD40)]
    public ulong Unk_D40;

    [FieldOffset(0xD50)]
    public ulong Unk_D50;

    [FieldOffset(0xD68)]
    public ulong Unk_D68;

    [FieldOffset(0xD70)]
    public ulong Unk_D70;

    [FieldOffset(0xD78)]
    public ulong Unk_D78;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0xDF8)]
    public nint DLNonCopyable;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0xE30)]
    public nint DLNonCopyable_E30;
}
