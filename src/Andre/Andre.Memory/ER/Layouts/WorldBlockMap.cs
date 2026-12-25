using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WorldBlockMap. The map pieces of one map block</summary>
[GameClass("CS::WorldBlockMap", Vtable = 0x2A947C0, Size = 0x220)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x220)]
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
    [Source("built from the block's area, block, region and index")]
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
    [Source("update sets it once IsReady held for more than 2 frames")]
    public bool IsReadyForFrames;

    /// <summary>Map pieces appear at once, without a fade.</summary>
    [FieldOffset(0x1F)]
    [Source("update skips the fade code when it is set")]
    public bool DisablesFade;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x21)]
    public byte Unk_21;

    /// <summary>The block's light entries have been created.</summary>
    [FieldOffset(0x22)]
    [Source("72EEE0 sets it when it makes the light entries, 72F6B0 clears it when they are removed")]
    public bool HasRegionLights;

    /// <summary>The block is registered with the environment map manager.</summary>
    [FieldOffset(0x23)]
    [Source("set when the block is registered with CSEnvMapManager, cleared when removed")]
    public bool HasEnvMapEntry;

    /// <summary>Frames the block has been ready, counted up to 3.</summary>
    [FieldOffset(0x24)]
    [Source("update adds 1 while IsReady is set and stops when IsReadyForFrames is set")]
    public int ReadyFrameCount;

    /// <summary>Another set of display groups kept beside the main one. A change makes the block choose its pieces again, the choice itself does not use it.</summary>
    [FieldOffset(0x28)]
    [Source("72A230 compares it with its copy, a change picks the shown pieces again; set to all groups when the block is made")]
    public fixed uint SecondDisplayMask[8];

    /// <summary>That mask at the last change.</summary>
    [FieldOffset(0x48)]
    [Source("72A230 copies the mask here after comparing them")]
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
    [Source("72A230 and 71BB40 test it against each piece's display and draw groups when DisplayMask does not match")]
    public fixed uint LoadMask[8];

    /// <summary>That mask at the last change.</summary>
    [FieldOffset(0xC8)]
    [Source("72A230 copies the mask here after comparing them")]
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
    [Source("72A230 and 72D820 copy ActiveCount here after each pass")]
    public int UpdatedPieceCount;

    /// <summary>Allocator of the piece pointer list and the index list.</summary>
    [FieldOffset(0x118)]
    [Source("729CC0 frees both lists with it")]
    public nint PieceListAllocator;

    /// <summary>Array of pointers to all map pieces.</summary>
    [FieldOffset(0x128)]
    [Source("update looks pieces up in it by index")]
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
    [Source("72D820 adds it to the frame time and sets it to 0")]
    public float UpdateTimeLeftOver;

    /// <summary>Allocator of the block's light entries.</summary>
    [FieldOffset(0x158)]
    [Source("first member of the vector 72EEE0 fills")]
    public nint RegionLightAllocator;

    /// <summary>Start of the block's light entries.</summary>
    [FieldOffset(0x160)]
    [Source("72EEE0 adds entries of 0x110 bytes, 72F890 turns each on when its light region (entry +D8) is the one in use or negative")]
    public nint RegionLights;

    /// <summary>End of the light entries.</summary>
    [FieldOffset(0x168)]
    [Source("end of the vector")]
    public nint RegionLightsEnd;

    /// <summary>End of the memory of the light entries.</summary>
    [FieldOffset(0x170)]
    [Source("end of the memory of the vector")]
    public nint RegionLightsCapacityEnd;

    /// <summary>Strength of the light entries during cutscenes.</summary>
    [FieldOffset(0x178)]
    [Source("72F890 multiplies the strength of each light entry with it while a cutscene asks for it, 1 by default")]
    public float CutsceneLightScale;

    /// <summary>Light region the block's light entries were made for.</summary>
    [FieldOffset(0x17C)]
    [Source("compared with the GD region in use, row of MapGdRegionInfoParam")]
    public int GdRegionId;

    /// <summary>The cutscene scale was used in the last update.</summary>
    [FieldOffset(0x180)]
    [Source("72F890 stores here whether the cutscene scale was used this frame and restores the strength when it no longer is")]
    public bool UsedCutsceneLightScale;

    /// <summary>The block's light entries may be on.</summary>
    [FieldOffset(0x181)]
    [Source("72E6B0 returns whether the block is the player's map, or for open world blocks whether it is in the player's open world area, 72F890 turns the light entries on and off with it")]
    public bool ShowsRegionLights;

    /// <summary>Number of entries in the entity ID list.</summary>
    [FieldOffset(0x184)]
    [Source("72C9B0 counts the pieces with an entity ID")]
    public int EntityIdCount;

    /// <summary>List of the entity IDs of the pieces.</summary>
    [FieldOffset(0x188)]
    [Source("72C9B0 stores the entity ID (MSB part) and the handle of each piece, 16 bytes per entry")]
    public nint EntityIds;

    /// <summary>Number of entries in the group ID list.</summary>
    [FieldOffset(0x190)]
    [Source("72C9B0 counts the group IDs of all pieces")]
    public int EntityGroupIdCount;

    /// <summary>List of the entity group IDs of the pieces, 16 bytes per entry.</summary>
    [FieldOffset(0x198)]
    [Source("72C9B0 stores each entity group ID (up to 8 a piece) and the handle of the piece, 5B47B0 takes the pieces out of the groups with it")]
    public nint EntityGroupIds;

    /// <summary>Allocator of the list after it.</summary>
    [FieldOffset(0x1A0)]
    [Source("first member of the vector 7319B0 fills")]
    public nint DistanceSwitchAllocator;

    /// <summary>Start of the list of map pieces that are swapped with other parts by the distance to the camera.</summary>
    [FieldOffset(0x1A8)]
    [Source("72C9B0 adds pieces that have an entry in the block's parts relation file (D5E230), 72D820 calls 71CA40 for each with the camera position, which shows or hides the linked parts by distance")]
    public nint DistanceSwitchPieces;

    /// <summary>End of that list.</summary>
    [FieldOffset(0x1B0)]
    [Source("end of the vector")]
    public nint DistanceSwitchPiecesEnd;

    /// <summary>End of the memory of that list.</summary>
    [FieldOffset(0x1B8)]
    [Source("end of the memory of the vector")]
    public nint DistanceSwitchPiecesCapacityEnd;

    /// <summary>Allocator of the tree after it.</summary>
    [FieldOffset(0x1C0)]
    [Source("72DD30 makes the tree head with it")]
    public nint LinkedPieceAllocator;

    /// <summary>Head of the tree of map pieces that belong to such a swap.</summary>
    [FieldOffset(0x1C8)]
    [Source("72C9B0 adds the pieces that the parts relation file names as linked parts (D5E0C0), by part key")]
    public nint LinkedPieceTree;

    /// <summary>Number of pieces in that tree.</summary>
    [FieldOffset(0x1D0)]
    [Source("728790 adds 1 for each new entry")]
    public long LinkedPieceCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x1D8)]
    public ulong Unk_1D8;

    /// <summary>Not named yet. Seen: set to the result of 72DCE0; compared with argument r9; points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0x1E0)]
    public ulong Unk_1E0;

    /// <summary>The block takes part in the choice of high detail tiles by height.</summary>
    [FieldOffset(0x1F0)]
    [Source("constructor sets it when the map's grid tiles have height settings")]
    public bool HasHeightDetail;

    /// <summary>The block counts as a high place for the player's current tile.</summary>
    [FieldOffset(0x1F1)]
    [Source("constructor and 72DBF0 store the answer of MapGridCreateHeightDetailLimitInfo.isHeightPlace for the block or whether the player is above the border")]
    public bool IsHeightPlace;

    /// <summary>IsHeightPlace has been set.</summary>
    [FieldOffset(0x1F2)]
    [Source("72DBF0 always applies the first answer and sets it")]
    public bool IsHeightPlaceKnown;

    /// <summary>The block is fading in or out.</summary>
    [FieldOffset(0x1F3)]
    [Source("update starts and ends it with the fade time")]
    public bool IsFading;

    /// <summary>Seconds left of the block's fade.</summary>
    [FieldOffset(0x1F4)]
    [Source("starts at 1.5 and is counted down")]
    public float FadeTimeLeft;

    /// <summary>Seconds after a fade of the block before its pieces are set to fully shown again in every update; -1 when it has run out.</summary>
    [FieldOffset(0x1F8)]
    [Source("72FB50 sets 0.5 when a fade ends and counts it down; while it is not above 0 each update sets every piece to fully shown (72E2B0)")]
    public float FadeRecheckTime;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x200)]
    public ulong Unk_200;
}
