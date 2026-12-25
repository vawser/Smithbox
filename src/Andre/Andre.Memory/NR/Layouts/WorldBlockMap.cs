using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WorldBlockMap. The map pieces of one map block</summary>
[GameClass("CS::WorldBlockMap", Vtable = 0x2C37230, Size = 0x1F8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1F8)]
public unsafe struct WorldBlockMap
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The block's entry in the loaded map information.</summary>
    [FieldOffset(0x8)]
    [Source("constructor argument, map ID and params are taken from it")]
    public nint BlockInfo;

    /// <summary>Map ID of the block, one byte per part (m60_42_36_00 = 0x3C2A2400).</summary>
    [FieldOffset(0x18)]
    [Source("76B2E0 builds it from the block info, one byte each for area, block, region and index")]
    public int MapId;

    /// <summary>The block's map pieces have been created.</summary>
    [FieldOffset(0x1C)]
    [Source("update does nothing while it is 0, unload clears it")]
    public bool HasMapPieces;

    /// <summary>All map pieces wanted now are loaded.</summary>
    [FieldOffset(0x1D)]
    [Source("update sets it when no piece is loading and all wanted ones are finished")]
    public bool IsReady;

    /// <summary>The block has been ready for more than two frames.</summary>
    [FieldOffset(0x1E)]
    [Source("76BB90 sets it when the frame count beside it goes above 2")]
    public bool IsReadyForFrames;

    /// <summary>Map pieces appear at once, without a fade.</summary>
    [FieldOffset(0x1F)]
    [Source("update skips the fade code when it is set")]
    public bool DisablesFade;

    /// <summary>The block is registered with the environment map manager.</summary>
    [FieldOffset(0x21)]
    [Source("7700A0 clears it after the block's entry is taken out of the environment map manager")]
    public bool HasEnvMapEntry;

    /// <summary>Frames the block has been ready, counted up to 3.</summary>
    [FieldOffset(0x24)]
    [Source("update adds 1 while IsReady is set and stops when IsReadyForFrames is set")]
    public int ReadyFrameCount;

    /// <summary>Another set of display groups kept beside the main one. A change makes the block choose its pieces again.</summary>
    [FieldOffset(0x28)]
    [Source("76BB90 compares it with its copy, a change picks the shown pieces again")]
    public fixed uint SecondDisplayMask[8];

    /// <summary>That mask at the last change.</summary>
    [FieldOffset(0x48)]
    [Source("76BB90 copies the mask here after comparing them")]
    public fixed uint PreviousSecondDisplayMask[8];

    /// <summary>Display groups shown now, one bit each.</summary>
    [FieldOffset(0x68)]
    [Source("tested against each piece's MSB display groups")]
    public fixed uint DisplayMask[8];

    /// <summary>Display groups of the previous update.</summary>
    [FieldOffset(0x88)]
    [Source("update copies the display mask here")]
    public fixed uint PreviousDisplayMask[8];

    /// <summary>Groups whose pieces stay loaded but are not shown, one bit each. Tested against the display and draw groups of the MSB together.</summary>
    [FieldOffset(0xA8)]
    [Source("76BB90 compares it with its copy beside the display mask, 76EC80 hands it with DisplayMask to 75E550 for the pieces swapped by distance, as in ER")]
    public fixed uint LoadMask[8];

    /// <summary>That mask at the last change.</summary>
    [FieldOffset(0xC8)]
    [Source("76BB90 copies the mask here after comparing them")]
    public fixed uint PreviousLoadMask[8];

    /// <summary>Number of map pieces.</summary>
    [FieldOffset(0xE8)]
    [Source("counts the array after it")]
    public int MapPieceCount;

    /// <summary>Array of the block's map pieces.</summary>
    [FieldOffset(0xF0)]
    [Source("MapIns entries of 0x2B0 bytes")]
    public nint MapPieces;

    /// <summary>Number of map pieces in the second array.</summary>
    [FieldOffset(0xF8)]
    [Source("counts the array after it")]
    public int ExtraMapPieceCount;

    /// <summary>Second array of map pieces.</summary>
    [FieldOffset(0x100)]
    [Source("MapIns entries of 0x2B0 bytes")]
    public nint ExtraMapPieces;

    /// <summary>Number of active map pieces at the last pass.</summary>
    [FieldOffset(0x108)]
    [Source("76BB90 sets it to 0 when it starts, 76EC80 copies ActiveCount here at its end")]
    public int UpdatedPieceCount;

    /// <summary>Allocator of the piece pointer list and the index list.</summary>
    [FieldOffset(0x118)]
    [Source("76BAA0 frees both lists with it")]
    public nint PieceListAllocator;

    /// <summary>Array of pointers to the map pieces, used through the active indices.</summary>
    [FieldOffset(0x128)]
    [Source("freed by 76BAA0 with the pool of MapIns pointers it is part of")]
    public nint MapPiecePointers;

    /// <summary>Indices of the active map pieces.</summary>
    [FieldOffset(0x130)]
    [Source("update walks it and uses each entry as a piece index")]
    public nint ActiveIndices;

    /// <summary>Number of active map pieces.</summary>
    [FieldOffset(0x138)]
    [Source("counts the active index array")]
    public int ActiveCount;

    /// <summary>Room in the active index array.</summary>
    [FieldOffset(0x13C)]
    [Source("limit of the active index array")]
    public int ActiveCapacity;

    /// <summary>Map pieces still loading.</summary>
    [FieldOffset(0x140)]
    [Source("update counts pieces still loading, IsReady needs 0")]
    public int LoadingCount;

    /// <summary>Map pieces that should be shown.</summary>
    [FieldOffset(0x144)]
    [Source("update counts pieces that should show")]
    public int WantedCount;

    /// <summary>Map pieces that are not finished.</summary>
    [FieldOffset(0x148)]
    [Source("update counts the pieces that are not finished")]
    public int UnfinishedCount;

    /// <summary>Shown map pieces that finished loading.</summary>
    [FieldOffset(0x14C)]
    [Source("update counts wanted pieces that are finished, IsReady compares it with the wanted count")]
    public int WantedFinishedCount;

    /// <summary>Seconds to add to the next update.</summary>
    [FieldOffset(0x154)]
    [Source("76EC80 adds it to the frame time and sets it to 0")]
    public float UpdateTimeLeftOver;

    /// <summary>Number of entries in the entity ID list.</summary>
    [FieldOffset(0x158)]
    [Source("76E8F0 clears it with the list")]
    public int EntityIdCount;

    /// <summary>List of the entity IDs of the pieces.</summary>
    [FieldOffset(0x160)]
    [Source("76E8F0 frees it beside the group list, same order as in ER")]
    public nint EntityIds;

    /// <summary>Number of entries in the group ID list.</summary>
    [FieldOffset(0x168)]
    [Source("76E8F0 passes it with the list to the function that takes the pieces out of their groups")]
    public int EntityGroupIdCount;

    /// <summary>List of the entity group IDs of the pieces, 16 bytes per entry.</summary>
    [FieldOffset(0x170)]
    [Source("76E8F0 passes it to that function and frees it")]
    public nint EntityGroupIds;

    /// <summary>Allocator of the list after it.</summary>
    [FieldOffset(0x178)]
    [Source("76BAA0 frees the list with it")]
    public nint DistanceSwitchAllocator;

    /// <summary>Start of the list of map pieces that are swapped with other parts by the distance to the camera.</summary>
    [FieldOffset(0x180)]
    [Source("76EC80 calls 75E550 for each with the camera position and both masks, as in ER, 76BAA0 frees the list")]
    public nint DistanceSwitchPieces;

    /// <summary>End of that list.</summary>
    [FieldOffset(0x188)]
    [Source("76EC80 stops there")]
    public nint DistanceSwitchPiecesEnd;

    /// <summary>End of the memory of that list.</summary>
    [FieldOffset(0x190)]
    [Source("end of the memory of the vector")]
    public nint DistanceSwitchPiecesCapacityEnd;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rdx to 1F80D85.</summary>
    [FieldOffset(0x1B0)]
    public ulong Unk_1B0;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt64); address passed as rcx to 1F80D85; copied to another object.</summary>
    [FieldOffset(0x1B8)]
    public ulong Unk_1B8;

    /// <summary>The block is fading in or out.</summary>
    [FieldOffset(0x1CB)]
    [Source("update starts and ends it with the fade time")]
    public bool IsFading;

    /// <summary>Seconds left of the block's fade.</summary>
    [FieldOffset(0x1CC)]
    [Source("inferred: 76C780 clears it with the fading flag, the same function as in ER where it counts down from 1.5; the countdown itself was not found")]
    public float FadeTimeLeft;

    /// <summary>Seconds after a fade of the block before its pieces are set to fully shown again in every update; -1 when it has run out.</summary>
    [FieldOffset(0x1D0)]
    [Source("76EC80 sets 0.5 when a fade ends and counts it down; while it is not above 0 each update goes through every piece")]
    public float FadeRecheckTime;
}
