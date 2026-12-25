using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::WorldBlockMap. Its size isn't known: the struct ends at the last field found. The map pieces of one map block</summary>
[GameClass("CS::WorldBlockMap")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x180)]
public unsafe struct WorldBlockMap
{
    /// <summary>The block's entry in the loaded map information.</summary>
    [FieldOffset(0x8)]
    [Source("C57AF0, C5A160 and C5B360 take the map ID and params from it")]
    public WorldBlockInfo* BlockInfo;

    /// <summary>The block's map pieces have been created.</summary>
    [FieldOffset(0x1C)]
    [Source("C5B360 does nothing while it is 0, C5B1E0 clears it")]
    public bool HasMapPieces;

    /// <summary>All map pieces wanted now are loaded.</summary>
    [FieldOffset(0x1D)]
    [Source("C5B360 sets it when no piece is loading and all wanted ones are finished")]
    public bool IsReady;

    [FieldOffset(0x1E)]
    public byte Unk_1E;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x1F)]
    public byte Unk_1F;

    /// <summary>Another set of display groups kept beside the main one.</summary>
    [FieldOffset(0x20)]
    [Source("C57AF0 compares it with PreviousSecondDisplayMask to tell whether the pieces must be looked through again, and copies it there")]
    public fixed uint SecondDisplayMask[8];

    /// <summary>SecondDisplayMask of the previous update.</summary>
    [FieldOffset(0x40)]
    [Source("C57AF0 copies SecondDisplayMask here at the end")]
    public fixed uint PreviousSecondDisplayMask[8];

    /// <summary>Display groups shown now, one bit each.</summary>
    [FieldOffset(0x60)]
    [Source("C42820 compares each piece's display groups with it")]
    public fixed uint DisplayMask[8];

    /// <summary>Display groups of the previous update.</summary>
    [FieldOffset(0x80)]
    [Source("C57AF0 compares DisplayMask with it and copies that here")]
    public fixed uint PreviousDisplayMask[8];

    /// <summary>Groups whose pieces stay loaded but are not shown, one bit each.</summary>
    [FieldOffset(0xA0)]
    [Source("C57AF0 compares it with the groups of each piece (C43440) and asks for request 1, loaded but not shown, when DisplayMask does not match")]
    public fixed uint LoadMask[8];

    /// <summary>LoadMask of the previous update.</summary>
    [FieldOffset(0xC0)]
    [Source("C57AF0 compares LoadMask with it and copies that here")]
    public fixed uint PreviousLoadMask[8];

    /// <summary>Map layers in use now.</summary>
    [FieldOffset(0xE0)]
    [Source("C57AF0 compares it with the next member to tell whether the pieces must be looked through again")]
    public uint MapLayers;

    /// <summary>Map layers of the previous update.</summary>
    [FieldOffset(0xE4)]
    [Source("C57AF0 copies MapLayers here at the end")]
    public uint PreviousMapLayers;

    /// <summary>Number of map pieces.</summary>
    [FieldOffset(0xE8)]
    [Source("C5B1E0 and C5A330 end their loop over the array after it with it")]
    public int MapPieceCount;

    /// <summary>Array of the block's map pieces.</summary>
    [FieldOffset(0xF0)]
    [Source("C5B1E0 and C5A330 walk it in steps of 0x380 bytes")]
    public MapIns* MapPieces;

    /// <summary>Array of pointers to all map pieces.</summary>
    [FieldOffset(0x118)]
    [Source("C5B360 looks pieces up in it by index")]
    public nint MapPiecePointers;

    /// <summary>Indices of the active map pieces.</summary>
    [FieldOffset(0x120)]
    [Source("C5B360 walks it and uses each entry as a piece index")]
    public nint ActiveIndices;

    /// <summary>Number of active map pieces.</summary>
    [FieldOffset(0x128)]
    [Source("C5B360 ends its loop with it, C5B1E0 sets it to 0")]
    public int ActiveCount;

    /// <summary>Room in the active index array.</summary>
    [FieldOffset(0x12C)]
    [Source("C5B1E0 clears this many entries of the index array")]
    public int ActiveCapacity;

    /// <summary>Map pieces still loading.</summary>
    [FieldOffset(0x130)]
    [Source("C5B360 counts the pieces still loading here, IsReady needs 0")]
    public int LoadingCount;

    /// <summary>Seconds to add to the next update.</summary>
    [FieldOffset(0x134)]
    [Source("C5B360 adds it to the frame time and sets it to 0")]
    public float UpdateTimeLeftOver;

    /// <summary>What is shown must be worked out again.</summary>
    [FieldOffset(0x138)]
    [Source("C57AF0 looks through all pieces when it is set, even with the same masks, and clears it")]
    public bool IsUpdateForced;

    /// <summary>Start of the block's light entries.</summary>
    [FieldOffset(0x148)]
    [Source("C5D410 turns each entry of 0x110 bytes on when its light region (entry +D8) is the one in use or negative")]
    public nint RegionLights;

    /// <summary>End of the light entries.</summary>
    [FieldOffset(0x150)]
    [Source("C5D410 and C5A160 stop their loop here")]
    public nint RegionLightsEnd;

    /// <summary>Strength of the light entries during cutscenes.</summary>
    [FieldOffset(0x160)]
    [Source("C5D410 multiplies the strength of each light entry with it while a cutscene asks for it")]
    public float CutsceneLightScale;

    /// <summary>The cutscene scale was used in the last update.</summary>
    [FieldOffset(0x164)]
    [Source("C5D410 stores here whether the cutscene scale was used and restores the strength when it no longer is")]
    public bool UsedCutsceneLightScale;

    /// <summary>Not named yet. Seen: passed as rcx to 29233D0; tested for 0; set to 0.</summary>
    [FieldOffset(0x170)]
    public ulong Unk_170;

    /// <summary>The block is fading in or out. The functions that start and update the fade are not called in this game.</summary>
    [FieldOffset(0x178)]
    [Source("C5A750 sets it with the fade time after it, C5D6A0 clears it when that time is over")]
    public bool IsFading;

    /// <summary>Seconds left of the fade.</summary>
    [FieldOffset(0x17C)]
    [Source("C5A750 sets 0, C5D6A0 counts it down by the frame time and ends the fade at 0")]
    public float FadeTimeLeft;
}
