using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::FieldArea. State of the map the player is in, taken from its map settings</summary>
[GameClass("CS::FieldArea", Vtable = 0x2A7DF08, Size = 0x690)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x690)]
public unsafe struct FieldArea
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Limit ID for weather made assets here; below 0 lets all pass.</summary>
    [FieldOffset(0xA8)]
    [Source("the weather asset check reads it as one signed byte and compares it with WeatherAssetCreateParam's 4 limit IDs")]
    public sbyte WeatherAssetLimitId;

    /// <summary>Light region the player is in; -1 for none.</summary>
    [FieldOffset(0xC4)]
    [Source("row of MapGdRegionInfoParam, read by the weather code")]
    public int GdRegionId;

    /// <summary>Current PlayRegionParam row.</summary>
    [FieldOffset(0xE8)]
    [Source("the collision's or MSB region's play region ID is stored here")]
    public int PlayRegionId;

    /// <summary>Last choice of WeatherLotParam row; -1 for none.</summary>
    [FieldOffset(0xEC)]
    [Source("from WeatherLotTexParam, used when no region or map tile gives a weather lot")]
    public int FallbackWeatherLotId;

    [FieldOffset(0x100)]
    public ulong Unk_100;

    [FieldOffset(0x108)]
    public ulong Unk_108;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x150)]
    public nint DLNonCopyable;

    [FieldOffset(0x1A0)]
    public WorldBackRead* WorldBackRead;

    [FieldOffset(0x1F8)]
    public ulong Unk_1F8;

    [FieldOffset(0x200)]
    public ulong Unk_200;

    [FieldOffset(0x218)]
    public ulong Unk_218;

    [FieldOffset(0x220)]
    public ulong Unk_220;

    [FieldOffset(0x4A0)]
    public CSEzWork* EzWork;

    [FieldOffset(0x4A8)]
    public ulong Unk_4A8;

    [FieldOffset(0x4B8)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;
}
