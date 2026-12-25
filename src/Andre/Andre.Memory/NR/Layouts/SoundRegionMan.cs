using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::WorldSoundManImp points to at 0x3F88. It has no vtable, so the game doesn't tell its name. Keeps the map's sound regions and finds which of them the player is in, one search for each setting</summary>
[GameClass("CS::WorldSoundManImp+3F88")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3A8)]
public unsafe struct SoundRegionMan
{
    /// <summary>Map of all the sound regions (allocator, head and count)</summary>
    [FieldOffset(0x0)]
    [Source("C16410 walks it, C18180 empties it")]
    public nint Regions;

    /// <summary>Head node of the region map</summary>
    [FieldOffset(0x8)]
    [Source("map head of +0, start of the walk in C16410")]
    public nint RegionsHead;

    /// <summary>Number of sound regions</summary>
    [FieldOffset(0x10)]
    [Source("map count of +0; C16410 skips the walk when it is 0")]
    public long RegionCount;

    /// <summary>Map of the regions from maps that cover a whole area instead of one tile, such as m60_00_00_99; they are switched by distance (allocator, head and count)</summary>
    [FieldOffset(0x18)]
    [Source("C15C00 takes only regions of such maps from it and reads whether each is switched on")]
    public nint AreaWideRegions;

    /// <summary>Head node of the map of area-wide regions</summary>
    [FieldOffset(0x20)]
    [Source("std::map head of +18")]
    public nint AreaWideRegionsHead;

    /// <summary>Regions that set the reverb</summary>
    [FieldOffset(0x30)]
    [Source("its hit gives +358, taken from the region's reverb setting")]
    public CSSoundRegionCheckList ReverbRegions;

    /// <summary>Regions that set whether the player is indoors</summary>
    [FieldOffset(0xA8)]
    [Source("its hit gives +35C, used for RTPC OutdoorIndoor")]
    public CSSoundRegionCheckList OutdoorIndoorRegions;

    /// <summary>Regions that set the BGM place</summary>
    [FieldOffset(0x120)]
    [Source("its hit gives +360, used by the BGM controller")]
    public CSSoundRegionCheckList BgmPlaceRegions;

    /// <summary>Regions that set the environment place type</summary>
    [FieldOffset(0x198)]
    [Source("its hit gives +364, used for EnvPlaceType")]
    public CSSoundRegionCheckList EnvPlaceRegions;

    /// <summary>Regions that set the common place type</summary>
    [FieldOffset(0x210)]
    [Source("its hit gives +366, used for CommonPlaceType")]
    public CSSoundRegionCheckList CommonPlaceRegions;

    /// <summary>Regions that turn off the automatic cliff wind</summary>
    [FieldOffset(0x288)]
    [Source("its hit gives +368, which replaces MapDefaultInfoParam.isDisableAutoCliffWind")]
    public CSSoundRegionCheckList CliffWindRegions;

    /// <summary>Position of the player</summary>
    [FieldOffset(0x340)]
    [Source("C16410 fills it and gives it to all searches")]
    public Vector4 PlayerPosition;

    /// <summary>Whether the area-wide regions must be tested for distance again</summary>
    [FieldOffset(0x350)]
    [Source("C16410 tests the distances of the area-wide regions when it is set, then clears it")]
    public bool IsRangeUpdateNeeded;

    /// <summary>Distance in metres within which area-wide regions are searched</summary>
    [FieldOffset(0x354)]
    [Source("C16410 compares it with the distance of the area-wide regions from +340")]
    public float ActivationDistance;

    /// <summary>Reverb type of the region the player is in; -1 = none</summary>
    [FieldOffset(0x358)]
    [Source("C16410 from the region found at +68; C1CD90 returns it")]
    public int ReverbType;

    /// <summary>Setting of the region the player is in: 0 outdoors, 1 half indoors, 2 indoors, -1 none</summary>
    [FieldOffset(0x35C)]
    [Source("C16410 from the region found at +E0; EFAA50 reads it")]
    public int OutdoorIndoor;

    /// <summary>BGM place of the region the player is in; -1 = none</summary>
    [FieldOffset(0x360)]
    [Source("C16410 from the region found at +158; EFED50 reads it and treats 999 as silent")]
    public int BgmPlace;

    /// <summary>Environment place type of the region the player is in; -1 = none</summary>
    [FieldOffset(0x364)]
    [Source("C16410 from the region found at +1D0; EFA620 reads it")]
    public short EnvPlaceType;

    /// <summary>Common place type of the region the player is in; -1 = none</summary>
    [FieldOffset(0x366)]
    [Source("C16410 from the region found at +248; EFA620 reads it")]
    public short CommonPlaceType;

    /// <summary>Whether the region turns off the automatic cliff wind; -1 = not set</summary>
    [FieldOffset(0x368)]
    [Source("C16410 from the region found at +2C0; EFAA50 uses it instead of MapDefaultInfoParam.isDisableAutoCliffWind")]
    public sbyte DisablesCliffWind;

    /// <summary>Not named yet. Seen: passed as rcx to 6BE8DE8; passed as rcx to C0C9D0; passed as rcx to C0C760.</summary>
    [FieldOffset(0x370)]
    public ulong Unk_370;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x378)]
    public ulong Unk_378;

    [FieldOffset(0x380)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;
}
