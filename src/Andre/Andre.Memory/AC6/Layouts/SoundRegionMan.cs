using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::WorldSoundManImp points to at 0x2878. It has no vtable, so the game doesn't tell its name. Keeps the map's sound regions and finds which of them the player is in, one search for each setting</summary>
[GameClass("CS::WorldSoundManImp+2878")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2E8)]
public unsafe struct SoundRegionMan
{
    /// <summary>Map of all the sound regions (allocator, head and count)</summary>
    [FieldOffset(0x0)]
    [Source("std::map {allocator, head, count} filled by 123E690")]
    public nint Regions;

    /// <summary>Head node of the region map</summary>
    [FieldOffset(0x8)]
    [Source("std::map head of +0 (123DE80)")]
    public nint RegionsHead;

    /// <summary>Number of sound regions</summary>
    [FieldOffset(0x10)]
    [Source("std::map count of +0; 123E090 skips the searches when it is 0")]
    public long RegionCount;

    /// <summary>Map of the regions from maps that cover a whole area instead of one tile; they are switched by distance (allocator, head and count)</summary>
    [FieldOffset(0x18)]
    [Source("123E690 adds only regions of maps whose last number is 99; node +28 = in range")]
    public nint AreaWideRegions;

    /// <summary>Head node of the map of area-wide regions</summary>
    [FieldOffset(0x20)]
    [Source("std::map head of +18 (123E090)")]
    public nint AreaWideRegionsHead;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Regions that set the reverb</summary>
    [FieldOffset(0x30)]
    [Source("123E090 runs its search and takes +2A8 from the hit")]
    public CSSoundRegionCheckList ReverbRegions;

    /// <summary>Regions that set whether the player is indoors</summary>
    [FieldOffset(0xA8)]
    [Source("123E090 runs its search and takes +2AC from the hit")]
    public CSSoundRegionCheckList OutdoorIndoorRegions;

    /// <summary>Not used in this game. Regions that set the BGM place</summary>
    [FieldOffset(0x120)]
    [Source("123E090 takes +2B0 from the hit, but 1239270 always gives -1")]
    public CSSoundRegionCheckList BgmPlaceRegions;

    /// <summary>Not used in this game. Regions that set the environment place type</summary>
    [FieldOffset(0x198)]
    [Source("123E090 takes +2B4 from the hit, but 1239280 always gives -1")]
    public CSSoundRegionCheckList EnvPlaceRegions;

    /// <summary>Not used in this game. Regions that set the common place type</summary>
    [FieldOffset(0x210)]
    [Source("123E090 takes +2B6 from the hit, but 1239160 always gives -1")]
    public CSSoundRegionCheckList CommonPlaceRegions;

    /// <summary>Position of the player</summary>
    [FieldOffset(0x290)]
    [Source("123E090 copies it from the main player and gives it to every search")]
    public Vector4 PlayerPosition;

    /// <summary>Whether the area-wide regions must be tested for distance again</summary>
    [FieldOffset(0x2A0)]
    [Source("123E690 sets it when it adds an area-wide region; 123E090 re-checks the distances and clears it")]
    public bool IsRangeUpdateNeeded;

    /// <summary>Distance in metres within which area-wide regions are searched</summary>
    [FieldOffset(0x2A4)]
    [Source("123C700 sets 512; 123E090 compares it with the distance of the area-wide regions")]
    public float ActivationDistance;

    /// <summary>Reverb type of the region the player is in; -1 = none</summary>
    [FieldOffset(0x2A8)]
    [Source("123E090 stores it from the region at +68")]
    public int ReverbType;

    /// <summary>Setting of the region the player is in: 0 outdoors, 1 half indoors, 2 indoors, -1 none</summary>
    [FieldOffset(0x2AC)]
    [Source("123E090 stores it from the region at +E0; 1643600 reads it")]
    public int OutdoorIndoor;

    /// <summary>Not used in this game, always -1</summary>
    [FieldOffset(0x2B0)]
    [Source("123E090 stores the result of 1239270, which is always -1")]
    public int BgmPlace;

    /// <summary>Not used in this game, always -1</summary>
    [FieldOffset(0x2B4)]
    [Source("123E090 stores the result of 1239280, which is always -1")]
    public short EnvPlaceType;

    /// <summary>Not used in this game, always -1</summary>
    [FieldOffset(0x2B6)]
    [Source("123E090 stores the result of 1239160, which is always -1")]
    public short CommonPlaceType;

    [FieldOffset(0x2C0)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;
}
