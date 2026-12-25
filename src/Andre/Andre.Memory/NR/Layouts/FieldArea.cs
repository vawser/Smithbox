using System.Numerics;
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

    /// <summary>Number of the block the player is in; -1 for none.</summary>
    [FieldOffset(0x28)]
    [Source("639540 stores what 682ED0 returns, which looks the map's block up in the world information")]
    public int BlockIndex;

    /// <summary>Map the player is in, one byte per part (m60_42_36_00 = 0x3C2A2400); -1 for none.</summary>
    [FieldOffset(0x2C)]
    [Source("63D850 and 655C90 take the player's map from it")]
    public int MapId;

    /// <summary>Map the player was in before.</summary>
    [FieldOffset(0x30)]
    [Source("639540 stores the old MapId here when it changes")]
    public int PreviousMapId;

    /// <summary>Open world tile a map without a tile of its own lies in; -1 for none.</summary>
    [FieldOffset(0x34)]
    [Source("63D850 uses it instead of the map ID for maps m20 to m53 and m89")]
    public int GridMapId;

    /// <summary>Load type of the connect collision in use.</summary>
    [FieldOffset(0x3C)]
    [Source("63E7D0 stores MapId as ConnectedLoadMapId when this is 5 or 20 and no tile was found, as in ER")]
    public byte ConnectedLoadType;

    /// <summary>Open world tile that is loaded because of the connect collision the player stands on, for some load types the player's own map; -1 for none.</summary>
    [FieldOffset(0x40)]
    [Source("63E7D0 stores the tile here, or MapId for load types 5 and 20 without one")]
    public int ConnectedLoadMapId;

    /// <summary>The next larger tile over that one.</summary>
    [FieldOffset(0x44)]
    [Source("63E7D0 gets it from the tile before it with 31D4D0")]
    public int ConnectedLoadLod1MapId;

    /// <summary>The largest tile over that one.</summary>
    [FieldOffset(0x48)]
    [Source("63E7D0 halves the grid numbers of the tile before it, as ER does with 1B7610")]
    public int ConnectedLoadLod2MapId;

    /// <summary>Player's height inside the open world area.</summary>
    [FieldOffset(0x4C)]
    [Source("636A70 stores the player's Y less the open world area's height")]
    public float HeightAboveArea;

    /// <summary>Height of the open world area's zero level in the game's coordinates.</summary>
    [FieldOffset(0x50)]
    [Source("636A70 stores the height at which the open world area sits")]
    public float AreaHeightOffset;

    /// <summary>Height of the zero level of the map block the player stands in.</summary>
    [FieldOffset(0x54)]
    [Source("636A70 takes the height of the block of the ground collision, 0 without one")]
    public float GroundBlockHeightOffset;

    /// <summary>Height the sound engine measures from.</summary>
    [FieldOffset(0x58)]
    [Source("636A70 adds MapHeightForSound to the member before it")]
    public float SoundBaseHeight;

    /// <summary>First 32 display groups of the collision that decides what is shown.</summary>
    [FieldOffset(0x5C)]
    [Source("63D540 stores the first display group value of the ground collision and hands it to all asset blocks when it changes")]
    public uint GroundDisplayGroups;

    /// <summary>The last display groups came from the override and not from the ground.</summary>
    [FieldOffset(0x60)]
    [Source("63D540 sets it when DisplayHitOverride was used")]
    public bool UsedDisplayOverride;

    /// <summary>An open world area is active, so the heights were measured in it.</summary>
    [FieldOffset(0x61)]
    [Source("636A70 clears it and sets it when an open world area is active, whose height it then uses")]
    public bool HasOpenWorldArea;

    /// <summary>All maps are being unloaded.</summary>
    [FieldOffset(0x63)]
    [Source("62D540 sets it before the unloading of WorldRes and clears it after")]
    public bool IsUnloadingWorld;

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

    /// <summary>Asset setting that depends on the play area.</summary>
    [FieldOffset(0x7A)]
    [Source("63E070 stores what 68C670 says of the play area manager or the override and hands it to the assets with the weather asset limits")]
    public bool PlayAreaAssetSetting;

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

    /// <summary>Allocator of the map texture tree.</summary>
    [FieldOffset(0xC8)]
    [Source("62D540 frees the tree with it, 63F190 makes its head")]
    public nint MapTextureAllocator;

    /// <summary>Tree of the map info textures of each open world tile.</summary>
    [FieldOffset(0xD0)]
    [Source("63D850 looks the tile's textures up in this tree by map ID")]
    public nint MapTextures;

    /// <summary>Number of entries in the map texture tree.</summary>
    [FieldOffset(0xD8)]
    [Source("constructor 62C800 sets 0 beside the new tree head")]
    public long MapTextureCount;

    /// <summary>Entity the player is being sent to; 0 for none.</summary>
    [FieldOffset(0xE0)]
    [Source("639540 stores the entity ID after the player was sent there, 6351C0 checks it for 0")]
    public int WarpDestinationEntityId;

    /// <summary>Flag kept with the destination.</summary>
    [FieldOffset(0xE4)]
    [Source("639540 stores its fourth argument here")]
    public bool WarpDestinationFlag;

    /// <summary>Map of a warp asked for by another thread; -1 for none.</summary>
    [FieldOffset(0xF0)]
    [Source("638D50 takes it with the position and rotation under the lock at +120 and sets -1")]
    public int RequestedWarpMapId;

    /// <summary>Place in that map.</summary>
    [FieldOffset(0x100)]
    [Source("638D50 places the player there, 3D75B0")]
    public Vector4 RequestedWarpPosition;

    /// <summary>Rotation of the player there.</summary>
    [FieldOffset(0x110)]
    [Source("638D50 passes it to 3DAA70 after the position")]
    public Vector4 RequestedWarpRotation;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x120)]
    public nint DLNonCopyable;

    /// <summary>Weather to set on arrival.</summary>
    [FieldOffset(0x150)]
    [Source("6351C0 asks the weather manager for it, 65535 for none")]
    public ushort ArrivalWeather;

    /// <summary>How long that weather lasts.</summary>
    [FieldOffset(0x154)]
    [Source("6351C0 passes it with the weather")]
    public float ArrivalWeatherLifespan;

    /// <summary>A time is to be set on arrival.</summary>
    [FieldOffset(0x158)]
    [Source("6351C0 checks it before the time is set")]
    public bool HasArrivalTime;

    /// <summary>Hour to set on arrival.</summary>
    [FieldOffset(0x159)]
    [Source("6351C0 passes it to the world time as hour")]
    public byte ArrivalHour;

    /// <summary>Minute to set on arrival.</summary>
    [FieldOffset(0x15A)]
    [Source("6351C0 passes it to the world time as minute")]
    public byte ArrivalMinute;

    /// <summary>Second to set on arrival.</summary>
    [FieldOffset(0x15B)]
    [Source("6351C0 passes it to the world time as second")]
    public byte ArrivalSecond;

    /// <summary>The arrival time and weather have been asked for.</summary>
    [FieldOffset(0x15C)]
    [Source("6351C0 sets it when the time and weather have been asked for, 639540 clears it")]
    public bool IsArrivalStarted;

    /// <summary>Collision the player stands on; null for none.</summary>
    [FieldOffset(0x160)]
    [Source("63E070 and 63D850 read the map, play region and other settings of the place from it")]
    public nint GroundCollision;

    /// <summary>Collision that decides what is shown for the next frame; null for none.</summary>
    [FieldOffset(0x168)]
    [Source("63D540 uses it once in place of the ground for the display groups and clears it")]
    public nint DisplayHitOverride;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as rcx to virtual 0 of CS::WorldBackRead; passed as rcx to F61390.</summary>
    [FieldOffset(0x170)]
    public ulong Unk_170;

    /// <summary>Collision at the place the player was sent to.</summary>
    [FieldOffset(0x178)]
    [Source("6351C0 stores the collision found at the arrival place")]
    public nint WarpHit;

    /// <summary>First collision a cutscene uses for the settings of the place.</summary>
    [FieldOffset(0x180)]
    [Source("62ECB0 adds a collision to the places from here on")]
    public nint CutsceneHit0;

    /// <summary>Maps of the cutscene's collisions; -1 for a free place.</summary>
    [FieldOffset(0x1C0)]
    [Source("62ECF0 adds a map to the places from here on, the constructor fills them with -1")]
    public fixed int CutsceneMapIds[2];

    /// <summary>File with the AI scripts shared by all maps.</summary>
    [FieldOffset(0x1C8)]
    [Source("62ED40 loads aiscript:/aiCommon.luabnd")]
    public nint CommonAiScript;

    /// <summary>The same for the first DLC.</summary>
    [FieldOffset(0x1D0)]
    [Source("62ED40 loads aiscript:/aiCommon_DLC01.luabnd")]
    public nint CommonAiScriptDlc01;

    /// <summary>The world is to be moved this frame.</summary>
    [FieldOffset(0x1F8)]
    [Source("639CE0 sets it with WorldShift")]
    public bool IsWorldShiftPending;

    /// <summary>How far everything is moved so that the player is near the centre again.</summary>
    [FieldOffset(0x200)]
    [Source("639CE0 works it out from the player's distance to the centre")]
    public Vector4 WorldShift;

    /// <summary>Distance from the centre at which the world is moved.</summary>
    [FieldOffset(0x210)]
    [Source("639CE0 compares the player's position with it on each axis")]
    public Vector4 WorldShiftLimit;

    /// <summary>The move grows by whole steps of this size on each axis when the limit alone is not enough.</summary>
    [FieldOffset(0x220)]
    [Source("639CE0 adds whole numbers of this to the move when the player would still be further away than one step")]
    public Vector4 WorldShiftStep;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as rcx to virtual 0 of CS::CSEzWork; passed as rcx to F61390.</summary>
    [FieldOffset(0x450)]
    public ulong Unk_450;

    /// <summary>Not named yet. Seen: passed as rcx to FB1880; passed as rcx to FB1750; passed as rcx to F61390.</summary>
    [FieldOffset(0x458)]
    public ulong Unk_458;

    [FieldOffset(0x468)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    /// <summary>Number of maps in the list before it.</summary>
    [FieldOffset(0x598)]
    [Source("63D2C0 empties the list at +490 with it before the maps are collected again")]
    public long LoadedTileCount;

    /// <summary>Replaces the weather asset limit ID; below 0 for none.</summary>
    [FieldOffset(0x601)]
    [Source("63E070 uses it for both limit IDs when it is not negative")]
    public sbyte WeatherAssetLimitOverride;

    /// <summary>Replaces ConnectedWeatherAssetLimitId; -1 to leave it.</summary>
    [FieldOffset(0x602)]
    [Source("63E070 reads it with WeatherAssetLimitOverride and uses it in place of the collision's value")]
    public sbyte ConnectedWeatherAssetLimitOverride;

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

    /// <summary>Turns PlayAreaAssetSetting on whatever the play area says.</summary>
    [FieldOffset(0x62C)]
    [Source("63E070 sets PlayAreaAssetSetting to 1 when this is set")]
    public bool ForcesPlayAreaAssetSetting;

    /// <summary>Uses the light region override.</summary>
    [FieldOffset(0x62D)]
    [Source("63E070 checks it before the light region is stored")]
    public bool HasGdRegionOverride;
}
