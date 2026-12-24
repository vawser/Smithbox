using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::WorldChrManImp points to at 0x1E5E0. It has no vtable, so the game doesn't tell its name. Keeps enemies alike between the players of a session</summary>
[GameClass("CS::WorldChrManImp+1E5E0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1478)]
public unsafe struct NetChrSync
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Number of character sets that can be synchronised</summary>
    [FieldOffset(0x8)]
    [Source("constructor sets it to the block count plus 5, 4DF090 rejects a set index at or above it")]
    public int SetCount;

    /// <summary>First of 197 pointers to the synchronisation of each character set</summary>
    [FieldOffset(0x10)]
    [Source("function 4DF090 stores a CS::NetChrSetSync or CS::NetOpenFieldChrSetSync here by set index")]
    public nint SetSyncs;

    /// <summary>Number of character sets being synchronised</summary>
    [FieldOffset(0x638)]
    [Source("function 4DF090 adds one when a set is registered and takes one off when it is removed")]
    public int ActiveSetCount;

    [FieldOffset(0x640)]
    public Vector4 Unk_640;

    /// <summary>Memory for one packet</summary>
    [FieldOffset(0x1290)]
    [Source("functions 4DFD00 and 4DFAC0 write and read packets in it")]
    public nint PacketBuffer;

    /// <summary>Size of PacketBuffer in bytes</summary>
    [FieldOffset(0x1298)]
    [Source("constructor takes the largest of the packet sizes")]
    public int PacketBufferSize;

    [FieldOffset(0x12A0)]
    public ulong Unk_12A0;

    [FieldOffset(0x12A8)]
    public ulong Unk_12A8;

    [FieldOffset(0x12B8)]
    public ulong Unk_12B8;

    [FieldOffset(0x12C0)]
    public ulong Unk_12C0;

    [FieldOffset(0x12C8)]
    public ulong Unk_12C8;

    [FieldOffset(0x12D8)]
    public ulong Unk_12D8;

    [FieldOffset(0x12E0)]
    public ulong Unk_12E0;

    [FieldOffset(0x12F0)]
    public ulong Unk_12F0;

    [FieldOffset(0x12F8)]
    public ulong Unk_12F8;

    [FieldOffset(0x1300)]
    public ulong Unk_1300;

    [FieldOffset(0x1310)]
    public ulong Unk_1310;

    [FieldOffset(0x1318)]
    public ulong Unk_1318;

    [FieldOffset(0x1328)]
    public ulong Unk_1328;

    [FieldOffset(0x1330)]
    public ulong Unk_1330;

    [FieldOffset(0x1338)]
    public ulong Unk_1338;

    [FieldOffset(0x1340)]
    public ulong Unk_1340;

    [FieldOffset(0x1348)]
    public ulong Unk_1348;

    [FieldOffset(0x1350)]
    public ulong Unk_1350;

    [FieldOffset(0x1368)]
    public ulong Unk_1368;

    [FieldOffset(0x1370)]
    public ulong Unk_1370;

    [FieldOffset(0x1390)]
    public ulong Unk_1390;

    [FieldOffset(0x1398)]
    public ulong Unk_1398;

    [FieldOffset(0x13A0)]
    public ulong Unk_13A0;

    [FieldOffset(0x13B8)]
    public ulong Unk_13B8;

    [FieldOffset(0x13C0)]
    public ulong Unk_13C0;

    [FieldOffset(0x13E8)]
    public ulong Unk_13E8;

    [FieldOffset(0x13F0)]
    public ulong Unk_13F0;

    [FieldOffset(0x1400)]
    public ulong Unk_1400;

    [FieldOffset(0x1408)]
    public ulong Unk_1408;

    /// <summary>Character set whose enemies are sent next</summary>
    [FieldOffset(0x1418)]
    [Source("function 4E0220 goes on from this set in the next frame")]
    public int SendSetIndex;

    /// <summary>Slot in that set to be sent next</summary>
    [FieldOffset(0x141C)]
    [Source("function 4E0220 goes on from this slot in the next frame")]
    public int SendSlotIndex;

    /// <summary>A round of sending every enemy is running</summary>
    [FieldOffset(0x1420)]
    [Source("function 4E0220 sets it at the start of a round and clears it after the last set")]
    public bool IsSending;

    /// <summary>Character set whose activation states are sent next</summary>
    [FieldOffset(0x1424)]
    [Source("function 4DFD00 goes on from this set when it sends packet 3")]
    public int ActivationSetIndex;

    /// <summary>Slot in that set whose activation state is sent next</summary>
    [FieldOffset(0x1428)]
    [Source("function 4DFD00 hands it to 4D9A90, which writes one byte for each character")]
    public int ActivationSlotIndex;

    /// <summary>A round of sending activation states is running</summary>
    [FieldOffset(0x142C)]
    [Source("function 4DFD00 clears it after the last set")]
    public bool IsSendingActivation;

    /// <summary>Most characters handled in one go; default 32</summary>
    [FieldOffset(0x1430)]
    [Source("constructor sets 32; 4E0220 and 4DFD00 stop at it")]
    public int MaxChrsPerSend;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x1438)]
    public nint DLNonCopyable;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x1470)]
    public nint DLNonCopyable_1470;
}
