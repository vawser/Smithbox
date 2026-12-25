using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSPairAnimManagerImp. Its size isn't known: the struct ends at the last field found. Pairs of characters that play an animation together: throws, grabs and riding</summary>
[GameClass("CS::CSPairAnimManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF8)]
public unsafe struct CSPairAnimManager
{
    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Memory source of the pair list</summary>
    [FieldOffset(0x20)]
    [Source("function 4EFF40 grows the pair list with it")]
    public nint PairsAllocator;

    /// <summary>Start of the list of pairs, one pointer for each pair</summary>
    [FieldOffset(0x28)]
    [Source("functions 4EFF40 and 4EF6E0 walk the pairs from here, 8 bytes at a time")]
    public nint PairsBegin;

    /// <summary>End of the pairs in use</summary>
    [FieldOffset(0x30)]
    [Source("functions 4EFF40 and 4EF6E0 stop here")]
    public nint PairsEnd;

    /// <summary>End of the memory reserved for pairs</summary>
    [FieldOffset(0x38)]
    [Source("function 4EFF40 grows the list when PairsEnd reaches it")]
    public nint PairsCapacityEnd;

    /// <summary>Memory source of StartedPairs</summary>
    [FieldOffset(0x40)]
    [Source("4EF4B0 grows the list behind it")]
    public nint StartedPairsAllocator;

    /// <summary>Start of the pairs that begin their animation this frame</summary>
    [FieldOffset(0x48)]
    [Source("4EF4B0 adds a pair whose halves are both in place, 4EEF70 starts the partner's half and empties the list each frame")]
    public nint StartedPairsBegin;

    /// <summary>End of the pairs that begin this frame</summary>
    [FieldOffset(0x50)]
    [Source("4EF4B0 adds the pair here")]
    public nint StartedPairsEnd;

    /// <summary>End of the memory reserved for StartedPairs</summary>
    [FieldOffset(0x58)]
    [Source("4EF4B0 compares StartedPairsEnd with it")]
    public nint StartedPairsCapacityEnd;

    /// <summary>Not named yet. Seen: passed as xmm1 to 3E4560 sets up or destroys CS::CSHoverWarpConextBase.</summary>
    [FieldOffset(0x60)]
    public float Unk_60;

    /// <summary>Seconds a new pair may wait before it is given up</summary>
    [FieldOffset(0x64)]
    [Source("function 4EFF40 starts a new pair's timer with it, or with three times it")]
    public float PairTimeout;

    /// <summary>Throw and ride messages waiting to be sent to the other players</summary>
    [FieldOffset(0x68)]
    [Source("ride code 478BF0 and throw code 483990 queue their packets here")]
    public nint PairSendQueue;

    /// <summary>Throw and ride messages received from other players</summary>
    [FieldOffset(0x70)]
    [Source("function 4EF060 handles the messages in it")]
    public nint PairReceiveQueue;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x78)]
    public nint DLNonCopyable;

    /// <summary>Memory source of FreeProxies</summary>
    [FieldOffset(0xA8)]
    [Source("4F0140 grows the list behind it")]
    public nint FreeProxiesAllocator;

    /// <summary>Start of the spare collision bodies for characters in a pair</summary>
    [FieldOffset(0xB0)]
    [Source("4EFB90 frees every collision body in the list")]
    public nint FreeProxiesBegin;

    /// <summary>End of the spare collision bodies</summary>
    [FieldOffset(0xB8)]
    [Source("4EF5F0 takes the last collision body for CSChrPhysicsModule.PairAnimProxy, or makes a new one when there is none")]
    public nint FreeProxiesEnd;

    /// <summary>End of the memory reserved for FreeProxies</summary>
    [FieldOffset(0xC0)]
    [Source("4EFCE0 compares FreeProxiesEnd with it")]
    public nint FreeProxiesCapacityEnd;

    /// <summary>Waiting pairs stay as they are</summary>
    [FieldOffset(0xDC)]
    [Source("4EF760 neither counts the timers down nor starts or gives up a pair while it is set")]
    public bool IsPairStartHeld;

    /// <summary>Throws are allowed although something is in the way</summary>
    [FieldOffset(0xDD)]
    [Source("486430 returns true whatever its collision tests found when it is set; 482EA0 asks it before a throw")]
    public bool IsThrowPlaceCheckIgnored;

    /// <summary>What is drawn for characters in a throw</summary>
    [FieldOffset(0xE0)]
    [Source("481B30 joins it with the character's own bits and draws the capsule for bit 0 and an arrow for bit 1")]
    public uint DebugDrawFlags;

    [FieldOffset(0xF0)]
    public uint Unk_F0;

    [FieldOffset(0xF4)]
    public uint Unk_F4;
}
