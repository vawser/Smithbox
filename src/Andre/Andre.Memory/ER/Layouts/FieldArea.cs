using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::FieldArea. State of the map the player is in, taken from its map settings</summary>
[GameClass("CS::FieldArea", Vtable = 0x2A7DF08, Size = 0x690)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x690)]
public unsafe struct FieldArea
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The map resources being loaded and unloaded.</summary>
    [FieldOffset(0x10)]
    [Source("619EF0 takes it from WorldRes code, 624710 updates the map loading through it")]
    public nint WorldRes;

    /// <summary>The areas and blocks of the loaded maps.</summary>
    [FieldOffset(0x18)]
    [Source("constructor argument, 62B6F0 walks its open world areas")]
    public WorldInfo* WorldInfo;

    /// <summary>Number of the block the player is in; -1 for none.</summary>
    [FieldOffset(0x28)]
    [Source("619EF0 stores what 66B070 returns, which looks the map's block up by area and block number and gives its number (+30)")]
    public int BlockIndex;

    /// <summary>Map the player is in, one byte per part (m60_42_36_00 = 0x3C2A2400); -1 for none.</summary>
    [FieldOffset(0x2C)]
    [Source("62B6F0 takes the player's map from it for the tile, place name and textures")]
    public int MapId;

    /// <summary>Not named yet. Seen: set to the result of 1F206F0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: set to the result of 62D5D0; set to 0.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Load type of the connect collision in use.</summary>
    [FieldOffset(0x68)]
    [Source("62C950 stores the entry of its list of 5 allowed values that ConnectedLoadTypeIndex points to, 5 and 20 fall back to the player's own map")]
    public byte ConnectedLoadType;

    /// <summary>Which of the allowed load types is in use; -1 for none.</summary>
    [FieldOffset(0x69)]
    [Source("62C950 stores the place of the load type in its list of 5 allowed values and changes the type only when this changes")]
    public sbyte ConnectedLoadTypeIndex;

    /// <summary>Open world tile that is loaded because of the connect collision the player stands on, for some load types the player's own map; -1 for none.</summary>
    [FieldOffset(0x6C)]
    [Source("62C950 builds it from the connect collision under the player or from a warp's or cutscene's collision, load types 5 and 20 without a tile store MapId; 63BB50 loads tiles around it")]
    public int ConnectedLoadMapId;

    /// <summary>The next larger tile over that one.</summary>
    [FieldOffset(0x70)]
    [Source("62C950 gets it from the tile before it with 1B7610")]
    public int ConnectedLoadLod1MapId;

    /// <summary>The largest tile over that one.</summary>
    [FieldOffset(0x74)]
    [Source("62C950 gets it from the tile before it with 1B7610")]
    public int ConnectedLoadLod2MapId;

    /// <summary>Player's height inside the open world area.</summary>
    [FieldOffset(0x78)]
    [Source("62B2A0 stores the player's Y less the open world area's height, 62B6F0 compares it with the border heights of the map texture params")]
    public float HeightAboveArea;

    /// <summary>Height of the open world area's zero level in the game's coordinates.</summary>
    [FieldOffset(0x7C)]
    [Source("62B2A0 stores the height at which the open world area sits")]
    public float AreaHeightOffset;

    /// <summary>Height of the zero level of the map block the player stands in.</summary>
    [FieldOffset(0x80)]
    [Source("62B2A0 takes the height of the block of the ground collision, 0 without one")]
    public float GroundBlockHeightOffset;

    /// <summary>Height the sound engine measures from.</summary>
    [FieldOffset(0x84)]
    [Source("62B2A0 adds MapHeightForSound to the member before it")]
    public float SoundBaseHeight;

    /// <summary>First 32 display groups of the collision that decides what is shown.</summary>
    [FieldOffset(0x88)]
    [Source("624710 stores the first display group value of the ground collision and hands it to all asset blocks when it changes")]
    public uint GroundDisplayGroups;

    /// <summary>Area the height was measured in (60 or 61); -1 for none.</summary>
    [FieldOffset(0x8C)]
    [Source("62B2A0 stores the area number of the first open world area that is active, -1 first")]
    public int OpenWorldAreaNumber;

    /// <summary>The last display groups came from the override and not from the ground.</summary>
    [FieldOffset(0x90)]
    [Source("624710 sets it when DisplayHitOverride was used")]
    public bool UsedDisplayOverride;

    /// <summary>All maps are being unloaded.</summary>
    [FieldOffset(0x92)]
    [Source("61AEE0 sets it around the unloading of WorldRes")]
    public bool IsUnloadingWorld;

    /// <summary>Event flag that allows fast travel here; 0 for none.</summary>
    [FieldOffset(0xA0)]
    [Source("62C110 stores MapDefaultInfoParam.EnableFastTravelEventFlagId, replaced by the collision's flag or a fast travel override region")]
    public int FastTravelEventFlagId;

    /// <summary>Time offset for the weather lot here, in in-game seconds.</summary>
    [FieldOffset(0xA4)]
    [Source("62C110 stores MapDefaultInfoParam.WeatherLotTimeOffsetIngameSeconds")]
    public int WeatherLotTimeOffset;

    /// <summary>Limit ID for weather made assets here; below 0 lets all pass.</summary>
    [FieldOffset(0xA8)]
    [Source("the weather asset check reads it as one signed byte and compares it with WeatherAssetCreateParam's 4 limit IDs")]
    public sbyte WeatherAssetLimitId;

    /// <summary>Limit ID for weather made assets of the connected map; -1 for none.</summary>
    [FieldOffset(0xA9)]
    [Source("62C110 stores the connected map's MapDefaultInfoParam.WeatherCreateAssetLimitId, 6D3810 gives it to that map's assets")]
    public sbyte ConnectedWeatherAssetLimitId;

    /// <summary>Map joined to the one the player is in at this place; -1 for none.</summary>
    [FieldOffset(0xAC)]
    [Source("62C110 builds it from the connect collision under the player")]
    public int ConnectedMapId;

    /// <summary>Indoor sound type of the map.</summary>
    [FieldOffset(0xB1)]
    [Source("62C110 stores MapDefaultInfoParam.SoundIndoorType")]
    public byte SoundIndoorType;

    /// <summary>Default reverb of the map.</summary>
    [FieldOffset(0xB2)]
    [Source("62C110 stores MapDefaultInfoParam.ReverbDefaultType")]
    public byte ReverbType;

    /// <summary>Place used to pick the music.</summary>
    [FieldOffset(0xB4)]
    [Source("62C110 stores MapDefaultInfoParam.BgmPlaceInfo, kept when that is 999")]
    public short BgmPlace;

    /// <summary>Place used to pick the ambient sound.</summary>
    [FieldOffset(0xB6)]
    [Source("62C110 stores MapDefaultInfoParam.EnvPlaceInfo")]
    public short EnvPlace;

    /// <summary>Height in metres the sound engine adds for this map.</summary>
    [FieldOffset(0xB8)]
    [Source("62C110 stores MapDefaultInfoParam.MapHeightForSound, 62B2A0 adds it to the ground height")]
    public float MapHeightForSound;

    /// <summary>Strength of the light on the player here.</summary>
    [FieldOffset(0xBC)]
    [Source("62C110 stores MapDefaultInfoParam.PlayerLigntScale or the collision's value when that is not negative")]
    public float PlayerLightScale;

    /// <summary>The player's light changes with the time of day here.</summary>
    [FieldOffset(0xC0)]
    [Source("62C110 stores MapDefaultInfoParam.IsEnableTimezonnePlayerLigntScale, the collision can force it on or off")]
    public bool IsTimezonePlayerLightScaleEnabled;

    /// <summary>Turns the automatic wind sound at cliffs off.</summary>
    [FieldOffset(0xC1)]
    [Source("62C110 stores MapDefaultInfoParam.isDisableAutoCliffWind")]
    public bool DisableAutoCliffWind;

    /// <summary>The music place of the map before is kept.</summary>
    [FieldOffset(0xC2)]
    [Source("62C110 sets it when BgmPlaceInfo is 999 and clears it when a new place is stored")]
    public bool KeepsBgmPlace;

    /// <summary>Light region the player is in; -1 for none.</summary>
    [FieldOffset(0xC4)]
    [Source("row of MapGdRegionInfoParam, read by the weather code")]
    public int GdRegionId;

    /// <summary>Row that limits which tiles are shown in high detail here by height; 0 for none.</summary>
    [FieldOffset(0xC8)]
    [Source("62C110 takes it from the collision or finds the row of MapGridCreateHeightDetailLimitInfo with this tile as current tile")]
    public int HeightDetailLimitId;

    /// <summary>Open world tile whose map textures are read; -1 for none.</summary>
    [FieldOffset(0xCC)]
    [Source("62B6F0 stores the open world tile found under the player and looks its map textures up by it")]
    public int MapTextureTileId;

    /// <summary>Map piece the player is on.</summary>
    [FieldOffset(0xD0)]
    [Source("62B6F0 reads it from the tile's texture and uses it as MapPieceTexParam row, D31410")]
    public int MapPieceTexId;

    /// <summary>Place name area the player is on.</summary>
    [FieldOffset(0xD4)]
    [Source("62B6F0 reads it from the tile's texture and uses it as MapNameTexParam row, D310E0")]
    public int MapNameTexId;

    /// <summary>Weather area the player is on; -1 for none.</summary>
    [FieldOffset(0xD8)]
    [Source("62B6F0 reads it from the tile's texture and gets FallbackWeatherLotId from its row")]
    public int WeatherLotTexId;

    /// <summary>Mimicry area the player is on; -1 for none.</summary>
    [FieldOffset(0xDC)]
    [Source("62B6F0 reads it from the tile's texture in area 61 and uses it as MimicryEstablishmentTexParam_m61 row, D30D70")]
    public int MimicryEstablishmentTexId;

    /// <summary>Text ID of the place name here; negative when worked out from the map ID.</summary>
    [FieldOffset(0xE0)]
    [Source("62B6F0 takes it from the player's collision, MapNameTexParam or the map ID")]
    public int PlaceNameId;

    /// <summary>Text ID of the place name for save data.</summary>
    [FieldOffset(0xE4)]
    [Source("62B6F0 takes it from the player's collision, MapPieceTexParam.saveMapNameId or the place name")]
    public int SavePlaceNameId;

    /// <summary>Current PlayRegionParam row.</summary>
    [FieldOffset(0xE8)]
    [Source("the collision's or MSB region's play region ID is stored here")]
    public int PlayRegionId;

    /// <summary>Last choice of WeatherLotParam row; -1 for none.</summary>
    [FieldOffset(0xEC)]
    [Source("from WeatherLotTexParam, used when no region or map tile gives a weather lot")]
    public int FallbackWeatherLotId;

    /// <summary>Which of the three groups of mimicry forms are blocked here.</summary>
    [FieldOffset(0xF0)]
    [Source("62B6F0 fills it from the MimicryEstablishmentTexParam_m61 row; each one that is not 0 gives the player MimicryLotVariationLimitedSpEffectId_0 to _2")]
    public fixed byte MimicryLotLimits[3];

    /// <summary>The same from the MSB region the player is in; -1 for no change.</summary>
    [FieldOffset(0xF3)]
    [Source("62B6F0 copies it from the weather lot region manager (+44) and uses it before the values above when it is not -1")]
    public fixed sbyte RegionMimicryLotLimits[3];

    /// <summary>Place used for the music instead of the map's; 999 for none.</summary>
    [FieldOffset(0xF6)]
    [Source("62B6F0 stores BgmPlaceInfo of the MapNameTexParam_m61 row in area 61, 999 in every other case")]
    public short BgmPlaceOverride;

    /// <summary>Place used for the ambient sound instead of the map's; 999 for none.</summary>
    [FieldOffset(0xF8)]
    [Source("62B6F0 stores EnvPlaceInfo of the same row, 999 in every other case")]
    public short EnvPlaceOverride;

    /// <summary>Allocator of the tree after it.</summary>
    [FieldOffset(0x100)]
    [Source("61AEE0 frees the tree with it")]
    public nint MapTextureAllocator;

    /// <summary>Tree of the map info textures of each open world tile.</summary>
    [FieldOffset(0x108)]
    [Source("62B6F0 looks the tile's textures up in this tree by map ID")]
    public nint MapTextures;

    /// <summary>Number of tiles in the tree.</summary>
    [FieldOffset(0x110)]
    [Source("619EF0 sets 0 beside the new tree head")]
    public long MapTextureCount;

    /// <summary>Entity the player is being sent to; 0 for none.</summary>
    [FieldOffset(0x118)]
    [Source("6273E0 stores the entity ID after the player was sent there, 626970 does the warp again when the map is there and this is not 0")]
    public int WarpDestinationEntityId;

    /// <summary>Option given with that warp, 1 by default.</summary>
    [FieldOffset(0x11C)]
    [Source("6273E0 stores its fourth argument here and 626970 hands it back to it")]
    public bool WarpDestinationFlag;

    /// <summary>Map of a warp asked for by another thread; -1 for none.</summary>
    [FieldOffset(0x120)]
    [Source("626970 takes it with the position and rotation under WarpRequestLock and sets -1")]
    public int RequestedWarpMapId;

    /// <summary>Place in that map.</summary>
    [FieldOffset(0x130)]
    [Source("626970 passes it to 627100 as position")]
    public Vector4 RequestedWarpPosition;

    /// <summary>Rotation of the player there.</summary>
    [FieldOffset(0x140)]
    [Source("626970 passes it to 627100 after the position")]
    public Vector4 RequestedWarpRotation;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x150)]
    public nint DLNonCopyable;

    /// <summary>Weather set when the player arrives after a warp.</summary>
    [FieldOffset(0x180)]
    [Source("622A10 asks the weather manager for it once the ground is loaded, 65535 for none")]
    public ushort ArrivalWeather;

    /// <summary>How long that weather stays.</summary>
    [FieldOffset(0x184)]
    [Source("622A10 passes it with the weather")]
    public float ArrivalWeatherLifespan;

    /// <summary>The time of day is set when the player arrives.</summary>
    [FieldOffset(0x188)]
    [Source("622A10 checks it before the time is set")]
    public bool HasArrivalTime;

    /// <summary>Hour that is set.</summary>
    [FieldOffset(0x189)]
    [Source("622A10 passes it to the world time as hour")]
    public byte ArrivalHour;

    /// <summary>Minute that is set.</summary>
    [FieldOffset(0x18A)]
    [Source("622A10 passes it to the world time as minute")]
    public byte ArrivalMinute;

    /// <summary>Second that is set.</summary>
    [FieldOffset(0x18B)]
    [Source("622A10 passes it to the world time as second")]
    public byte ArrivalSecond;

    /// <summary>Time and weather of the arrival have been started.</summary>
    [FieldOffset(0x18C)]
    [Source("622A10 sets it when the time and weather have been asked for and then waits for both to be done")]
    public bool IsArrivalStarted;

    /// <summary>Collision the player stands on; null for none.</summary>
    [FieldOffset(0x190)]
    [Source("62C110, 62B6F0 and 62B2A0 read the map, play region and other settings of the place from it")]
    public nint GroundCollision;

    /// <summary>Collision that decides what is shown for the next frame; null for none.</summary>
    [FieldOffset(0x198)]
    [Source("6240C0 stores the cutscene's collision, 624710 uses it once in place of the ground for the display groups")]
    public nint DisplayHitOverride;

    [FieldOffset(0x1A0)]
    public WorldBackRead* WorldBackRead;

    /// <summary>Collision that decides what is loaded after a warp; null for none.</summary>
    [FieldOffset(0x1A8)]
    [Source("622A10 and 623390 store the collision found at the arrival place, 62C950 uses it before the ground")]
    public nint WarpHit;

    /// <summary>First of eight collisions whose surroundings stay loaded during a cutscene.</summary>
    [FieldOffset(0x1B0)]
    [Source("61C620 adds the collisions a cutscene names, 62C950 uses the first one before the ground, but after the warp's")]
    public nint CutsceneHit0;

    /// <summary>Maps of those collisions.</summary>
    [FieldOffset(0x1F0)]
    [Source("61C660 adds the maps of the cutscene's collisions, -1 is a free place")]
    public fixed int CutsceneMapIds[2];

    /// <summary>The AI script file all enemies share.</summary>
    [FieldOffset(0x1F8)]
    [Source("61C8E0 loads aiscript:/aiCommon.luabnd")]
    public nint CommonAiScript;

    /// <summary>The same for the first DLC.</summary>
    [FieldOffset(0x200)]
    [Source("61C8E0 loads aiscript:/aiCommon_DLC01.luabnd")]
    public nint CommonAiScriptDlc01;

    /// <summary>The same for the second DLC.</summary>
    [FieldOffset(0x208)]
    [Source("61C8E0 loads aiscript:/aiCommon_DLC02.luabnd")]
    public nint CommonAiScriptDlc02;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 59DFF03.</summary>
    [FieldOffset(0x218)]
    public ulong Unk_218;

    /// <summary>Not named yet. Seen: set to the result of 527FC77; points to an object: reads its +0 (UInt64); passed as r9 to 59DFF03.</summary>
    [FieldOffset(0x220)]
    public ulong Unk_220;

    /// <summary>World time of the host when this player joined; 0 while not set.</summary>
    [FieldOffset(0x230)]
    [Source("626690 sets it to today with the hour, minute and second a session host sent, 61FB00 starts the world time with it when joined to a session")]
    public long HostWorldTime;

    /// <summary>The same time as packed date and clock.</summary>
    [FieldOffset(0x238)]
    [Source("626690 stores it with the member before it")]
    public long HostWorldTimePacked;

    /// <summary>Setting of the host for the world time.</summary>
    [FieldOffset(0x240)]
    [Source("626690 stores bit 18 of the same packet, 61FB00 hands it to the world time in place of the own setting")]
    public bool HostTimeFlag;

    /// <summary>The world is to be moved this frame.</summary>
    [FieldOffset(0x241)]
    [Source("627C60 sets it with WorldShift, 6206C0 moves everything and clears it")]
    public bool IsWorldShiftPending;

    /// <summary>How far everything is moved so that the player is near the centre again.</summary>
    [FieldOffset(0x250)]
    [Source("627C60 works it out from the player's distance to the centre, 6206C0 hands it to every manager")]
    public Vector4 WorldShift;

    /// <summary>Distance from the centre at which the world is moved.</summary>
    [FieldOffset(0x260)]
    [Source("627C60 compares the player's position with it on each axis")]
    public Vector4 WorldShiftLimit;

    /// <summary>The move grows by whole steps of this size on each axis when the limit alone is not enough.</summary>
    [FieldOffset(0x270)]
    [Source("627C60 adds whole numbers of this to the move when the player would still be further away than one step")]
    public Vector4 WorldShiftStep;

    /// <summary>Number of listeners that are told of a world move on work threads.</summary>
    [FieldOffset(0x388)]
    [Source("624460 walks the 32 pointers at +280 with it")]
    public long ShiftListenerCount;

    /// <summary>Number of listeners that are told of a world move one after the other.</summary>
    [FieldOffset(0x498)]
    [Source("6206C0 calls each of the pointers at +390 with the move")]
    public long MainShiftListenerCount;

    [FieldOffset(0x4A0)]
    public CSEzWork* EzWork;

    /// <summary>Work that moves the world on several threads.</summary>
    [FieldOffset(0x4A8)]
    [Source("61DDD0 adds one work piece per manager to it, 6206C0 waits for it")]
    public nint WorldShiftWork;

    [FieldOffset(0x4B8)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    /// <summary>Number of maps in the list before it.</summary>
    [FieldOffset(0x5E8)]
    [Source("62B080 fills the list at +4E0 with it, 64 at most")]
    public long LoadedTileCount;

    /// <summary>Replaces the weather asset limit ID; below 0 for none.</summary>
    [FieldOffset(0x651)]
    [Source("62C110 uses it for both limit IDs when it is not negative")]
    public sbyte WeatherAssetLimitOverride;

    /// <summary>Replaces the limit ID of the connected map; below 0 for none.</summary>
    [FieldOffset(0x652)]
    [Source("62C110 uses it for the connected map's limit ID when it is not negative")]
    public sbyte ConnectedWeatherAssetLimitOverride;

    /// <summary>Player position on the tile in metres.</summary>
    [FieldOffset(0x668)]
    [Source("62B6F0 stores the player's X from the tile's west edge")]
    public float TileX;

    /// <summary>Player position on the tile in metres.</summary>
    [FieldOffset(0x66C)]
    [Source("62B6F0 stores the player's Z from the tile's edge")]
    public float TileZ;

    /// <summary>Pixel of the map textures that is read.</summary>
    [FieldOffset(0x670)]
    [Source("62B6F0 divides the tile position and keeps it within 0 to 256")]
    public int TexturePixelX;

    /// <summary>Pixel of the map textures that is read.</summary>
    [FieldOffset(0x674)]
    [Source("62B6F0 divides the tile position and keeps it within 0 to 256")]
    public int TexturePixelY;

    /// <summary>Height detail row that replaces the one found.</summary>
    [FieldOffset(0x678)]
    [Source("62C110 uses it instead of the found row while HasHeightDetailLimitOverride is set")]
    public int HeightDetailLimitOverride;

    /// <summary>Uses the height detail override.</summary>
    [FieldOffset(0x680)]
    [Source("62C110 checks it before HeightDetailLimitId is stored")]
    public bool HasHeightDetailLimitOverride;

    /// <summary>Uses the light region override.</summary>
    [FieldOffset(0x681)]
    [Source("62C110 checks it before the light region is stored")]
    public bool HasGdRegionOverride;

    /// <summary>Light region that replaces the one found.</summary>
    [FieldOffset(0x684)]
    [Source("62C110 uses it instead of the found region while HasGdRegionOverride is set")]
    public int GdRegionOverride;
}
