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

    /// <summary>Memory source of StartedPairs</summary>
    [FieldOffset(0x40)]
    [Source("4FBEA0 grows the list behind it")]
    public nint StartedPairsAllocator;

    /// <summary>Start of the pairs that begin their animation this frame</summary>
    [FieldOffset(0x48)]
    [Source("4FB550 starts the partner's half of every pair in the list and empties it each frame")]
    public nint StartedPairsBegin;

    /// <summary>End of the pairs that begin this frame</summary>
    [FieldOffset(0x50)]
    [Source("4FBEA0 adds a pair here whose halves are both in place")]
    public nint StartedPairsEnd;

    /// <summary>End of the memory reserved for StartedPairs</summary>
    [FieldOffset(0x58)]
    [Source("4FBEA0 compares StartedPairsEnd with it")]
    public nint StartedPairsCapacityEnd;

    /// <summary>Not named yet. Seen: passed as xmm1 to 3C3C60 sets up or destroys CS::CSHoverWarpConextBase.</summary>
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

    /// <summary>Memory source of FreeProxies</summary>
    [FieldOffset(0xA8)]
    [Source("4FA8B0 grows the list behind it")]
    public nint FreeProxiesAllocator;

    /// <summary>Start of the spare collision bodies for characters in a pair</summary>
    [FieldOffset(0xB0)]
    [Source("4FB0B0 frees every collision body in the list")]
    public nint FreeProxiesBegin;

    /// <summary>End of the spare collision bodies</summary>
    [FieldOffset(0xB8)]
    [Source("4FBD20 takes the last collision body, 4FBDA0 puts one back")]
    public nint FreeProxiesEnd;

    /// <summary>End of the memory reserved for FreeProxies</summary>
    [FieldOffset(0xC0)]
    [Source("4FB350 compares FreeProxiesEnd with it")]
    public nint FreeProxiesCapacityEnd;

    /// <summary>Waiting pairs stay as they are</summary>
    [FieldOffset(0xDC)]
    [Source("4FBEA0 neither counts the timers down nor starts or gives up a pair while it is set")]
    public bool IsPairStartHeld;

    /// <summary>Throws are allowed although something is in the way</summary>
    [FieldOffset(0xDD)]
    [Source("496D70 tests it at its end, as 486430 does in ER")]
    public bool IsThrowPlaceCheckIgnored;

    /// <summary>What is drawn for characters in a throw</summary>
    [FieldOffset(0xE0)]
    [Source("491C90 joins it with the character's own bits to choose what to draw")]
    public uint DebugDrawFlags;

    [FieldOffset(0xF0)]
    public uint Unk_F0;

    [FieldOffset(0xF4)]
    public uint Unk_F4;

    /// <summary>Not named yet. Seen: compared with -1.</summary>
    [FieldOffset(0x170)]
    public uint Unk_170;

    [FieldOffset(0x178)]
    public byte Unk_178;
}
