using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::FieldArea. State of the map the player is in, taken from its map settings</summary>
[GameClass("CS::FieldArea", Vtable = 0x2C2F138, Size = 0x660)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x660)]
public unsafe struct FieldArea
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The map resources being loaded and unloaded.</summary>
    [FieldOffset(0x10)]
    [Source("62C800 takes it from WorldRes code, map loading is asked of it")]
    public nint WorldRes;

    /// <summary>The areas and blocks of the loaded maps.</summary>
    [FieldOffset(0x18)]
    [Source("constructor argument, 63D850 walks its open world areas")]
    public WorldInfo* WorldInfo;

    /// <summary>Map the player is in, one byte per part (m60_42_36_00 = 0x3C2A2400); -1 for none.</summary>
    [FieldOffset(0x2C)]
    [Source("63D850 and 655C90 take the player's map from it")]
    public int MapId;

    /// <summary>Open world tile a map without a tile of its own lies in; -1 for none.</summary>
    [FieldOffset(0x34)]
    [Source("63D850 uses it instead of the map ID for maps m20 to m53 and m89")]
    public int GridMapId;

    /// <summary>Event flag that allows fast travel here; 0 for none.</summary>
    [FieldOffset(0x70)]
    [Source("63E070 stores MapDefaultInfoParam.EnableFastTravelEventFlagId, replaced by the collision's flag or a fast travel override region")]
    public int FastTravelEventFlagId;

    /// <summary>Time offset for the weather lot here, in in-game seconds.</summary>
    [FieldOffset(0x74)]
    [Source("63E070 stores MapDefaultInfoParam.WeatherLotTimeOffsetIngameSeconds")]
    public int WeatherLotTimeOffset;

    /// <summary>Limit ID for weather made assets here; below 0 lets all pass.</summary>
    [FieldOffset(0x78)]
    [Source("63E070 stores the collision's value or MapDefaultInfoParam.WeatherCreateAssetLimitId, 663AB0 compares it with WeatherAssetCreateParam's limit IDs")]
    public sbyte WeatherAssetLimitId;

    /// <summary>Limit ID for weather made assets of the connected map.</summary>
    [FieldOffset(0x79)]
    [Source("63E070 stores the connected map's MapDefaultInfoParam.WeatherCreateAssetLimitId, 70ED20 gives it to that map's assets")]
    public sbyte ConnectedWeatherAssetLimitId;

    /// <summary>Map joined to the one the player is in at this place; -1 for none.</summary>
    [FieldOffset(0x7C)]
    [Source("63E070 builds it from the connect collision under the player")]
    public int ConnectedMapId;

    /// <summary>Indoor sound type of the map.</summary>
    [FieldOffset(0x81)]
    [Source("63E070 stores MapDefaultInfoParam.SoundIndoorType")]
    public byte SoundIndoorType;

    /// <summary>Default reverb of the map.</summary>
    [FieldOffset(0x82)]
    [Source("63E070 stores MapDefaultInfoParam.ReverbDefaultType")]
    public byte ReverbType;

    /// <summary>Place used to pick the music.</summary>
    [FieldOffset(0x84)]
    [Source("63E070 stores MapDefaultInfoParam.BgmPlaceInfo, kept when that is 999")]
    public short BgmPlace;

    /// <summary>Place used to pick the ambient sound.</summary>
    [FieldOffset(0x86)]
    [Source("63E070 stores MapDefaultInfoParam.EnvPlaceInfo")]
    public short EnvPlace;

    /// <summary>Height in metres the sound engine adds for this map.</summary>
    [FieldOffset(0x88)]
    [Source("63E070 stores MapDefaultInfoParam.MapHeightForSound, 636A70 adds it to the ground height")]
    public float MapHeightForSound;

    /// <summary>Strength of the light on the player here.</summary>
    [FieldOffset(0x8C)]
    [Source("63E070 stores MapDefaultInfoParam.PlayerLigntScale or the collision's value when that is not negative")]
    public float PlayerLightScale;

    /// <summary>The player's light changes with the time of day here.</summary>
    [FieldOffset(0x90)]
    [Source("63E070 stores MapDefaultInfoParam.IsEnableTimezonnePlayerLigntScale, the collision can force it on or off")]
    public bool IsTimezonePlayerLightScaleEnabled;

    /// <summary>Turns the automatic wind sound at cliffs off.</summary>
    [FieldOffset(0x91)]
    [Source("63E070 stores MapDefaultInfoParam.isDisableAutoCliffWind")]
    public bool DisableAutoCliffWind;

    /// <summary>Light region the player is in, a MapGdRegionInfoParam row.</summary>
    [FieldOffset(0x94)]
    [Source("63E070 stores the collision's region or the map's default, 6628F0 uses it for the WeatherParam row")]
    public int GdRegionId;

    /// <summary>Open world tile whose map textures are read; -1 for none.</summary>
    [FieldOffset(0x98)]
    [Source("63D850 stores the open world tile found under the player and looks its map textures up by it")]
    public int MapTextureTileId;

    /// <summary>Map piece the player is on.</summary>
    [FieldOffset(0x9C)]
    [Source("63D850 reads it from the tile's texture and uses it as MapPieceTexParam row")]
    public int MapPieceTexId;

    /// <summary>Place name area the player is on.</summary>
    [FieldOffset(0xA0)]
    [Source("63D850 reads it from the tile's texture and uses it as MapNameTexParam row")]
    public int MapNameTexId;

    /// <summary>Weather area the player is on; -1 for none.</summary>
    [FieldOffset(0xA4)]
    [Source("63D850 reads it from the tile's texture and uses it as WeatherLotTexParam row")]
    public int WeatherLotTexId;

    /// <summary>Mimicry area the player is on; -1 for none.</summary>
    [FieldOffset(0xA8)]
    [Source("63D850 reads it from the tile's texture and uses it as MimicryEstablishmentTexParam row")]
    public int MimicryEstablishmentTexId;

    /// <summary>Text ID of the place name here; negative when worked out from the map ID.</summary>
    [FieldOffset(0xAC)]
    [Source("63D850 takes it from the player's collision, MapNameTexParam or the map ID")]
    public int PlaceNameId;

    /// <summary>Text ID of the place name for save data.</summary>
    [FieldOffset(0xB0)]
    [Source("63D850 takes it from the player's collision, MapPieceTexParam.saveMapNameId or the place name")]
    public int SavePlaceNameId;

    /// <summary>Current PlayRegionParam row.</summary>
    [FieldOffset(0xB4)]
    [Source("63D850 stores the collision's, the MSB point's or MapPieceTexParam's play region ID")]
    public int PlayRegionId;

    /// <summary>Last choice of WeatherLotParam row; -1 for none.</summary>
    [FieldOffset(0xB8)]
    [Source("63D850 takes it from WeatherLotTexParam, 655C90 uses it when no region or map tile gives a weather lot")]
    public int FallbackWeatherLotId;

    /// <summary>Row for the mimicry forms allowed here; -1 for none.</summary>
    [FieldOffset(0xBC)]
    [Source("63D850 takes it from MimicryEstablishmentTexParam")]
    public int MimicryEstablishmentParamId;

    /// <summary>Limit ID for weather made assets from the MSB region the player is in; -1 for none.</summary>
    [FieldOffset(0xC0)]
    [Source("63D850 copies it from the weather lot region manager")]
    public int RegionWeatherAssetLimitId;

    /// <summary>Tree of the map info textures of each open world tile.</summary>
    [FieldOffset(0xD0)]
    [Source("63D850 looks the tile's textures up in this tree by map ID")]
    public nint MapTextures;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x120)]
    public nint DLNonCopyable;

    /// <summary>Collision the player stands on; null for none.</summary>
    [FieldOffset(0x160)]
    [Source("63E070 and 63D850 read the map, play region and other settings of the place from it")]
    public nint GroundCollision;

    [FieldOffset(0x170)]
    public ulong Unk_170;

    [FieldOffset(0x1C8)]
    public ulong Unk_1C8;

    [FieldOffset(0x1D0)]
    public ulong Unk_1D0;

    [FieldOffset(0x450)]
    public ulong Unk_450;

    [FieldOffset(0x458)]
    public ulong Unk_458;

    [FieldOffset(0x468)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    /// <summary>Replaces the weather asset limit ID; below 0 for none.</summary>
    [FieldOffset(0x601)]
    [Source("63E070 uses it for both limit IDs when it is not negative")]
    public sbyte WeatherAssetLimitOverride;

    /// <summary>Player position on the tile in metres.</summary>
    [FieldOffset(0x618)]
    [Source("63D850 stores the player's X from the tile's west edge")]
    public float TileX;

    /// <summary>Player position on the tile in metres.</summary>
    [FieldOffset(0x61C)]
    [Source("63D850 stores the player's Z from the tile's edge")]
    public float TileZ;

    /// <summary>Pixel of the map textures that is read.</summary>
    [FieldOffset(0x620)]
    [Source("63D850 divides the tile position by 4 and keeps it within 0 to 256")]
    public int TexturePixelX;

    /// <summary>Pixel of the map textures that is read.</summary>
    [FieldOffset(0x624)]
    [Source("63D850 divides the tile position by 4 and keeps it within 0 to 256")]
    public int TexturePixelY;

    /// <summary>Light region that replaces the one found.</summary>
    [FieldOffset(0x628)]
    [Source("63E070 uses it instead of the found region while the flag after it is set")]
    public int GdRegionOverride;

    /// <summary>Uses the light region override.</summary>
    [FieldOffset(0x62D)]
    [Source("63E070 checks it before the light region is stored")]
    public bool HasGdRegionOverride;
}
