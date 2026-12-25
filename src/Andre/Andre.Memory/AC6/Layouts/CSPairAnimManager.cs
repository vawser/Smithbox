using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSPairAnimManagerImp. Pairs of characters that play an animation together: throws, grabs and riding</summary>
[GameClass("CS::CSPairAnimManagerImp", Size = 0xF8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF8)]
public unsafe struct CSPairAnimManager
{
    /// <summary>Memory source of the pair list</summary>
    [FieldOffset(0x20)]
    [Source("function 95E490 grows the pair list with it")]
    public nint PairsAllocator;

    /// <summary>Start of the list of pairs, one pointer for each pair</summary>
    [FieldOffset(0x28)]
    [Source("functions 95E490 and 95D890 walk the pairs from here, 8 bytes at a time")]
    public nint PairsBegin;

    /// <summary>End of the pairs in use</summary>
    [FieldOffset(0x30)]
    [Source("functions 95E490 and 95D890 stop here")]
    public nint PairsEnd;

    /// <summary>End of the memory reserved for pairs</summary>
    [FieldOffset(0x38)]
    [Source("function 95E490 grows the list when PairsEnd reaches it")]
    public nint PairsCapacityEnd;

    /// <summary>How much of the way to its place a thrown or throwing character is moved in each update, 1 for all of it</summary>
    [FieldOffset(0x60)]
    [Source("inferred: 8F7860 hands it to 72BEA0 as the share of the way for a character that is moved gradually, and 1 for one that is moved at once")]
    public float MoveIntoPlaceRate;

    /// <summary>Seconds a new pair may wait before it is given up</summary>
    [FieldOffset(0x64)]
    [Source("function 95E490 starts a new pair's timer with it, or with three times it")]
    public float PairTimeout;

    /// <summary>Memory source of FreeProxies</summary>
    [FieldOffset(0xA8)]
    [Source("95D7C0 puts a body back into the list behind it")]
    public nint FreeProxiesAllocator;

    /// <summary>Start of the spare collision bodies for characters in a pair</summary>
    [FieldOffset(0xB0)]
    [Source("95D6A0 compares it with FreeProxiesEnd to see if one is left")]
    public nint FreeProxiesBegin;

    /// <summary>End of the spare collision bodies</summary>
    [FieldOffset(0xB8)]
    [Source("95D6A0 takes the last collision body for a character's physics (8C9E00), or has a new one made when there is none")]
    public nint FreeProxiesEnd;

    /// <summary>End of the memory reserved for FreeProxies</summary>
    [FieldOffset(0xC0)]
    [Source("5C6DDFD reads it with the other members of the list")]
    public nint FreeProxiesCapacityEnd;

    /// <summary>Memory source of FreeSecondProxies</summary>
    [FieldOffset(0xC8)]
    [Source("95D820 puts a body back into the list behind it")]
    public nint FreeSecondProxiesAllocator;

    /// <summary>Start of the second list of spare collision bodies, used for the characters whose physics has the flag for it</summary>
    [FieldOffset(0xD0)]
    [Source("95D730 compares it with FreeSecondProxiesEnd to see if one is left")]
    public nint FreeSecondProxiesBegin;

    /// <summary>End of the second list of spare collision bodies</summary>
    [FieldOffset(0xD8)]
    [Source("95D730 takes the last body; 8C9E00 picks this list by bit 0 of physics member 555")]
    public nint FreeSecondProxiesEnd;

    /// <summary>Waiting pairs stay as they are</summary>
    [FieldOffset(0xF4)]
    [Source("95D910 neither counts the timers down nor starts or gives up a pair while it is set")]
    public bool IsPairStartHeld;
}
