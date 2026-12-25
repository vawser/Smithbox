using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWeatherLotRegionManImp. Its size isn't known: the struct ends at the last field found. Picks the weather lot from the MSB weather lot regions the player stands in</summary>
[GameClass("CS::CSWeatherLotRegionManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct WeatherLotRegionMan
{
    /// <summary>Allocator of the region tree.</summary>
    [FieldOffset(0x0)]
    [Source("640A40 frees the entries of the tree after it with it")]
    public nint MapRegionAllocator;

    /// <summary>Tree of each loaded map's weather lot regions, by map ID.</summary>
    [FieldOffset(0x8)]
    [Source("update walks this tree first")]
    public nint MapRegions;

    /// <summary>Number of maps in the first tree.</summary>
    [FieldOffset(0x10)]
    [Source("grows and shrinks with the tree")]
    public long MapCount;

    /// <summary>Allocator of the second tree.</summary>
    [FieldOffset(0x18)]
    [Source("641180 frees the entries of the tree after it with it")]
    public nint FallbackMapRegionAllocator;

    /// <summary>Tree of regions used when the first tree has none around the player.</summary>
    [FieldOffset(0x20)]
    [Source("update walks it only when the first tree gave no result")]
    public nint FallbackMapRegions;

    /// <summary>Number of maps in the fallback tree.</summary>
    [FieldOffset(0x28)]
    [Source("grows and shrinks with the tree")]
    public long FallbackMapCount;

    /// <summary>Weather lot of the region the player is in; -1 for none.</summary>
    [FieldOffset(0x30)]
    [Source("MSB WeatherLotRegion's WeatherLotParam ID, used first")]
    public int RegionWeatherLotId;

    /// <summary>Weather lot worked out from the map tile the player is in.</summary>
    [FieldOffset(0x34)]
    [Source("built from the map ID's parts, used when the region gives none and the WeatherLotParam row exists")]
    public int MapWeatherLotId;

    /// <summary>Weather lot used when the region and the map tile give none.</summary>
    [FieldOffset(0x38)]
    [Source("copied from the field area, used last")]
    public int FallbackWeatherLotId;

    /// <summary>Weather lot time zone of the last pick; a change picks again.</summary>
    [FieldOffset(0x3C)]
    [Source("copied from WorldAreaTime, passed to the WeatherLotParam time check")]
    public int WeatherLotTimezone;

    /// <summary>Limit ID for weather made assets of the region the player is in; -1 for none.</summary>
    [FieldOffset(0x40)]
    [Source("second ID of the MSB WeatherLotRegion")]
    public int WeatherAssetLimitId;

    /// <summary>Whether the region applies the first mimicry limit effect; -1 when no region says.</summary>
    [FieldOffset(0x44)]
    [Source("MSB WeatherLotRegion's byte at 8")]
    public sbyte ApplyMimicryLotLimitSpEffect0;

    /// <summary>Whether the region applies the second mimicry limit effect; -1 when no region says.</summary>
    [FieldOffset(0x45)]
    [Source("MSB WeatherLotRegion's byte at 9")]
    public sbyte ApplyMimicryLotLimitSpEffect1;

    /// <summary>Whether the region applies the third mimicry limit effect; -1 when no region says.</summary>
    [FieldOffset(0x46)]
    [Source("MSB WeatherLotRegion's byte at A")]
    public sbyte ApplyMimicryLotLimitSpEffect2;

    [FieldOffset(0x50)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;
}
