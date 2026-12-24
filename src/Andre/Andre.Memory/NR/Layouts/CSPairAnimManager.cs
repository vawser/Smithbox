using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSPairAnimManagerImp. Its size isn't known: the struct ends at the last field found. Pairs of characters that play an animation together: throws, grabs and riding</summary>
[GameClass("CS::CSPairAnimManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x179)]
public unsafe struct CSPairAnimManager
{
    /// <summary>Memory source of the pair list</summary>
    [FieldOffset(0x20)]
    [Source("function 4FBB40 grows the pair list that starts here")]
    public nint PairsAllocator;

    /// <summary>Start of the list of pairs, one pointer for each pair</summary>
    [FieldOffset(0x28)]
    [Source("function 4FBB40 looks for the character's pair from here")]
    public nint PairsBegin;

    /// <summary>End of the pairs in use</summary>
    [FieldOffset(0x30)]
    [Source("function 4FBB40 adds the new pair here")]
    public nint PairsEnd;

    /// <summary>End of the memory reserved for pairs</summary>
    [FieldOffset(0x38)]
    [Source("function 4FBB40 grows the list when PairsEnd reaches it")]
    public nint PairsCapacityEnd;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x60)]
    public float Unk_60;

    /// <summary>Seconds a new pair may wait before it is given up</summary>
    [FieldOffset(0x64)]
    [Source("function 4FBB40 starts a new pair's timer with it, or with three times it")]
    public float PairTimeout;

    /// <summary>Throw and ride messages waiting to be sent to the other players</summary>
    [FieldOffset(0x68)]
    [Source("ride code 485430 and throw code 4942D0 queue their packets here")]
    public nint PairSendQueue;

    /// <summary>Throw and ride messages received from other players</summary>
    [FieldOffset(0x70)]
    [Source("function 4FB620 handles the messages in it")]
    public nint PairReceiveQueue;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    [FieldOffset(0xDC)]
    public byte Unk_DC;

    [FieldOffset(0xDD)]
    public byte Unk_DD;

    [FieldOffset(0xE0)]
    public Vector4 Unk_E0;

    [FieldOffset(0xF0)]
    public uint Unk_F0;

    [FieldOffset(0xF4)]
    public uint Unk_F4;

    [FieldOffset(0x170)]
    public uint Unk_170;

    [FieldOffset(0x178)]
    public byte Unk_178;
}
