using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WorldAreaWeatherImp. Its size isn't known: the struct ends at the last field found. The weather: current and requested weather, wetness, and the effects, wind and sound that go with it</summary>
[GameClass("CS::WorldAreaWeatherImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x21E)]
public unsafe struct WorldAreaWeather
{
    /// <summary>Map area number (the AA of mAA) of the next weather request; 0 or less means no request.</summary>
    [FieldOffset(0x0)]
    [Source("weather requests are written here, apply reads them when no change is running")]
    public short NextAreaNo;

    /// <summary>Weather type to change to; -1 for none.</summary>
    [FieldOffset(0x2)]
    [Source("weather requests are written here, apply passes it to the WeatherParam lookup")]
    public short NextWeather;

    /// <summary>Lifespan of the requested weather in in-game seconds; negative for no end.</summary>
    [FieldOffset(0x4)]
    [Source("copied to the current weather's lifespan when the request is applied")]
    public int NextLifespan;

    /// <summary>The requested weather appears at once, without a transition.</summary>
    [FieldOffset(0x8)]
    [Source("apply skips the wetness ramp and uses no fade when set")]
    public bool IsNextImmediate;

    /// <summary>The request comes from an event script.</summary>
    [FieldOffset(0x9)]
    [Source("set only by the EMEVD 2003[68] Change Weather path, copied to the current weather")]
    public bool IsNextFromScript;

    /// <summary>Map area number of the request waiting behind the running change; 0 or less means none.</summary>
    [FieldOffset(0xC)]
    [Source("requests go here while a change is still being applied")]
    public short QueuedAreaNo;

    /// <summary>Weather type of the waiting request; -1 for none.</summary>
    [FieldOffset(0xE)]
    [Source("requests go here while a change is still being applied")]
    public short QueuedWeather;

    /// <summary>Lifespan of the waiting request in in-game seconds.</summary>
    [FieldOffset(0x10)]
    [Source("copied as one block with the queued request")]
    public int QueuedLifespan;

    /// <summary>The waiting request is to appear at once.</summary>
    [FieldOffset(0x14)]
    [Source("a queued request with it set ends the running change early")]
    public bool IsQueuedImmediate;

    /// <summary>The waiting request comes from an event script.</summary>
    [FieldOffset(0x15)]
    [Source("same block as the next request")]
    public bool IsQueuedFromScript;

    /// <summary>1 while a weather change is being applied, else 0.</summary>
    [FieldOffset(0x18)]
    [Source("1 from applying a request until assets and GPARAM have finished, requests are queued meanwhile")]
    public int IsChanging;

    /// <summary>Weather type shown during a cutscene.</summary>
    [FieldOffset(0x1C)]
    [Source("CutsceneGparamWeatherParam.DstWeather_* lookup is stored here, used as WeatherParam row in cutscenes")]
    public short CutsceneWeather;

    /// <summary>Wetness (0-1) used during a cutscene.</summary>
    [FieldOffset(0x20)]
    [Source("cutscene start sets 0, or 1 when the weather has a WetTime")]
    public float CutsceneWetness;

    /// <summary>Outdoor share during a cutscene, 1 outside and 0 inside.</summary>
    [FieldOffset(0x24)]
    [Source("648AD0 sets 1 or the value for the cutscene's indoor state beside CutsceneWetness")]
    public float CutsceneOutdoorRate;

    /// <summary>Map area number the current weather was chosen for.</summary>
    [FieldOffset(0x28)]
    [Source("copied from the request when it is applied")]
    public short CurrentAreaNo;

    /// <summary>Current weather type; -1 before the first one.</summary>
    [FieldOffset(0x2A)]
    [Source("copied from the request when it is applied, read by all weather checks")]
    public short CurrentWeather;

    /// <summary>WeatherParam row in use: map region x 100 + weather type if it exists, else the weather type. The map region is MapGdRegionId.</summary>
    [FieldOffset(0x30)]
    [Source("WeatherParam lookup result copied here")]
    public int WeatherParamId;

    /// <summary>Pointer to the WeatherParam row in use.</summary>
    [FieldOffset(0x38)]
    [Source("every WeatherParam read of the current weather goes through it")]
    public nint WeatherParamRow;

    /// <summary>Lifespan of the current weather in in-game seconds; negative for no end.</summary>
    [FieldOffset(0x48)]
    [Source("copied from the request, added to the clock for the end time")]
    public int Lifespan;

    /// <summary>How fast things get wet, per second.</summary>
    [FieldOffset(0x4C)]
    [Source("1 / WeatherParam.WetTime, multiplied by delta time and added to the wetness")]
    public float WetRate;

    /// <summary>The current weather was set by an event script.</summary>
    [FieldOffset(0x50)]
    [Source("copied from the request, a weather set by a script isn't rerolled when the lot changes")]
    public bool IsFromScript;

    /// <summary>Map area number of the weather before this one.</summary>
    [FieldOffset(0x58)]
    [Source("the current weather's block is copied here before a change")]
    public short PreviousAreaNo;

    /// <summary>Weather type before this one.</summary>
    [FieldOffset(0x5A)]
    [Source("the current weather's block is copied here before a change")]
    public short PreviousWeather;

    /// <summary>WeatherParam row of the weather before this one.</summary>
    [FieldOffset(0x60)]
    [Source("the current weather's block is copied here before a change")]
    public int PreviousWeatherParamId;

    /// <summary>Pointer to the WeatherParam row of the weather before this one.</summary>
    [FieldOffset(0x68)]
    [Source("the current weather's block is copied here before a change")]
    public nint PreviousWeatherParamRow;

    /// <summary>Lifespan of the weather before this one.</summary>
    [FieldOffset(0x78)]
    [Source("the current weather's block is copied here before a change")]
    public int PreviousLifespan;

    /// <summary>Weather type an event script asked for; -1 ends the scripted weather.</summary>
    [FieldOffset(0x88)]
    [Source("EMEVD 2003[68] Change Weather stores its argument here")]
    public short ScriptWeather;

    /// <summary>Lifespan argument in in-game seconds; -1 for no end.</summary>
    [FieldOffset(0x8C)]
    [Source("EMEVD 2003[68] Change Weather stores its argument here")]
    public float ScriptLifespan;

    /// <summary>The scripted weather is to appear at once.</summary>
    [FieldOffset(0x90)]
    [Source("EMEVD 2003[68] Change Weather stores its argument here")]
    public bool IsScriptImmediate;

    /// <summary>An event script's weather request waits to be applied.</summary>
    [FieldOffset(0x91)]
    [Source("EMEVD 2003[68] Change Weather sets it, apply clears it")]
    public bool HasScriptRequest;

    /// <summary>Map area number of the normal weather kept while a scripted weather is on.</summary>
    [FieldOffset(0x94)]
    [Source("the current weather is stored here when a scripted weather starts")]
    public short SavedAreaNo;

    /// <summary>Normal weather type kept while a scripted weather is on; -1 for none. The host's weather is stored here meanwhile.</summary>
    [FieldOffset(0x96)]
    [Source("restored when the scripted weather ends, if the lot still allows it")]
    public short SavedWeather;

    /// <summary>In-game seconds the kept weather had left.</summary>
    [FieldOffset(0x98)]
    [Source("remaining time is stored here when a scripted weather starts")]
    public int SavedLifespan;

    /// <summary>The kept weather returns at once.</summary>
    [FieldOffset(0x9C)]
    [Source("set from the ending script request, used as the restored request's immediate flag")]
    public bool IsRestoreImmediate;

    /// <summary>Real seconds since the current weather began.</summary>
    [FieldOffset(0xA0)]
    [Source("set to 0 on a change, delta time is added up to 999999")]
    public float WeatherElapsedTime;

    /// <summary>Map region the WeatherParam row was picked for; a change picks the row again.</summary>
    [FieldOffset(0xA4)]
    [Source("compared with the field area's region, region x 100 + type picks the WeatherParam row")]
    public int MapGdRegionId;

    /// <summary>0 while a reroll waits after the weather lot changed, else -1.</summary>
    [FieldOffset(0xA8)]
    [Source("set to 0 when the lot changes, the next check then rerolls and sets -1")]
    public int LotChangeState;

    /// <summary>In-game time the scripted weather ends; 0 for none.</summary>
    [FieldOffset(0xB0)]
    [Source("the clock plus the lifespan when a scripted weather with a lifespan starts")]
    public long ScriptEndTime;

    /// <summary>Packed form of the scripted weather's end time.</summary>
    [FieldOffset(0xB8)]
    [Source("packed form stored with the end time")]
    public ulong ScriptEndTimePacked;

    /// <summary>In-game time of the next weather roll; 0 for none.</summary>
    [FieldOffset(0xC0)]
    [Source("the clock plus the lifespan, passing it rolls the next weather")]
    public long NextLotTime;

    /// <summary>Packed form of the next roll time.</summary>
    [FieldOffset(0xC8)]
    [Source("packed form stored with the roll time")]
    public ulong NextLotTimePacked;

    /// <summary>In-game time at the previous update, to see whether an end time was passed.</summary>
    [FieldOffset(0xD0)]
    [Source("copied from the clock's previous time each update")]
    public long PreviousTime;

    /// <summary>Packed form of the previous time.</summary>
    [FieldOffset(0xD8)]
    [Source("copied from the clock's previous time each update")]
    public ulong PreviousTimePacked;

    /// <summary>In-game time at this update.</summary>
    [FieldOffset(0xE0)]
    [Source("copied from the clock each update")]
    public long CurrentTime;

    /// <summary>Packed form of the current time.</summary>
    [FieldOffset(0xE8)]
    [Source("copied from the clock each update")]
    public ulong CurrentTimePacked;

    /// <summary>Whether the player counts as indoors for the outdoor rate: 0 outdoors, 1 indoors, 255 uses IsIndoor.</summary>
    [FieldOffset(0xF0)]
    [Source("648E80 copies it from the main player each update; 64AC60 counts 0 as outdoors, 1 as indoors and anything else by IsIndoor; constructor writes 255")]
    public byte PlayerIndoorOverride;

    /// <summary>The main player is indoors.</summary>
    [FieldOffset(0xF1)]
    [Source("selects WeatherParam.SfxIdInoor or SfxIdOutdoor, set each update from the main player")]
    public bool IsIndoor;

    /// <summary>The cutscene counts as indoors.</summary>
    [FieldOffset(0xF2)]
    [Source("CutsceneGparamWeatherParam.IndoorOutdoorType is stored here")]
    public bool IsCutsceneIndoor;

    /// <summary>The indoor effect is the one shown now.</summary>
    [FieldOffset(0xF3)]
    [Source("the indoor and outdoor weather effects are swapped when it changes, at most every 3 seconds")]
    public bool IsIndoorEffect;

    /// <summary>Set each frame of normal play for the update that follows; the game never reads it.</summary>
    [FieldOffset(0xF4)]
    [Source("inferred: MoveMapStep STEP_MoveMap sets it every frame, the weather update clears it at its end, nothing reads it")]
    public bool AllowUpdate;

    /// <summary>A cutscene's own weather is shown and normal changes are held.</summary>
    [FieldOffset(0xF5)]
    [Source("cutscene start sets it, cutscene end clears it")]
    public bool IsCutsceneWeather;

    /// <summary>Set when the far view (telescope) camera is entered; the outdoor rate then moves to WeatherParam's distant view weight while outdoors.</summary>
    [FieldOffset(0xF6)]
    [Source("CSDistViewManagerImp STEP_Init_forEnter sets it, nothing was found that clears it; 64AC60 then takes the outdoor rate from WeatherParam's distant view weight")]
    public bool IsDistViewEnabled;

    /// <summary>A first weather has been chosen since loading.</summary>
    [FieldOffset(0xF7)]
    [Source("set by the load data, the host's weather or the first roll, reset clears it")]
    public bool IsInitialized;

    /// <summary>A weather change has completed since the start.</summary>
    [FieldOffset(0xF8)]
    [Source("set when a change ends with its assets and GPARAM ready")]
    public bool HasFinishedChange;

    /// <summary>An event script's weather is on; rolls don't happen meanwhile.</summary>
    [FieldOffset(0xF9)]
    [Source("set when a script's weather starts, cleared when the kept weather returns")]
    public bool IsScriptWeather;

    /// <summary>A new weather roll is asked for.</summary>
    [FieldOffset(0xFA)]
    [Source("the weather lot selection sets it, the next check then rolls")]
    public bool IsRerollRequested;

    /// <summary>Effect of the current weather shown everywhere; -1 for none.</summary>
    [FieldOffset(0xFC)]
    [Source("compared with WeatherParam.SfxId, recreated on change")]
    public int SfxId;

    /// <summary>Handle of the running weather effect.</summary>
    [FieldOffset(0x100)]
    [Source("649590 stops and starts the effect of WeatherParam.SfxId in it")]
    public nint SfxHandle;

    /// <summary>Extra effect shown outdoors; -1 for none.</summary>
    [FieldOffset(0x108)]
    [Source("WeatherParam.SfxIdOutdoor is stored here")]
    public int OutdoorSfxId;

    /// <summary>Handle of the running outdoor effect.</summary>
    [FieldOffset(0x110)]
    [Source("649590 starts OutdoorSfxId in it")]
    public nint OutdoorSfxHandle;

    /// <summary>Extra effect shown indoors; -1 for none. Walking indoors only checks that it is set and then starts the outdoor effect's ID.</summary>
    [FieldOffset(0x118)]
    [Source("WeatherParam.SfxIdInoor is stored here; 649590 starts it when the weather changes, 64CDB0 starts OutdoorSfxId instead when the player walks indoors")]
    public int IndoorSfxId;

    /// <summary>Handle of the running indoor effect.</summary>
    [FieldOffset(0x120)]
    [Source("649590 starts IndoorSfxId in it")]
    public nint IndoorSfxHandle;

    /// <summary>Sound object the weather sound plays on.</summary>
    [FieldOffset(0x130)]
    [Source("created with the name Weather, weather sounds play on it")]
    public MoWwiseSoundObj* SoundObject;

    /// <summary>Sound type used while the weather sound is being changed; holds the none value the rest of the time.</summary>
    [FieldOffset(0x138)]
    [Source("6498D0 writes 5 for the new sound and puts the none value back before the sound is started")]
    public int SoundType;

    /// <summary>Sound ID used while the weather sound is being changed; holds the none value the rest of the time, so it does not show the sound that plays.</summary>
    [FieldOffset(0x13C)]
    [Source("6498D0 writes WeatherParam.SoundId and puts the none value back before the sound is started")]
    public int SoundId;

    /// <summary>Handle of the running weather sound.</summary>
    [FieldOffset(0x140)]
    [Source("6498D0 stops and starts the sound of WeatherParam.SoundId in it")]
    public nint SoundHandle;

    /// <summary>Wind effect in use; -1 for none.</summary>
    [FieldOffset(0x148)]
    [Source("the wind effect is recreated in every map block when it changes")]
    public int ActiveWindSfxId;

    /// <summary>Wind effect of the current weather, used when no override is set.</summary>
    [FieldOffset(0x14C)]
    [Source("WeatherParam.WindSfxId is stored here")]
    public int WindSfxId;

    /// <summary>Wind effect override in use; negative for none.</summary>
    [FieldOffset(0x150)]
    [Source("0 or more wins over the weather's own wind effect")]
    public int WindSfxIdOverride;

    /// <summary>Set this to change the wind effect override; negative for none.</summary>
    [FieldOffset(0x154)]
    [Source("apply copies it to the override and recreates the wind effect")]
    public int RequestedWindSfxIdOverride;

    /// <summary>Allocator of the wind effect tree.</summary>
    [FieldOffset(0x158)]
    [Source("6462C0 frees the entries of the tree after it with it")]
    public nint WindSfxAllocator;

    /// <summary>Head of the tree of wind effects, one per loaded map block.</summary>
    [FieldOffset(0x160)]
    [Source("wind effects are added and removed per map block here")]
    public nint WindSfxTree;

    /// <summary>Number of effects in the wind effect tree.</summary>
    [FieldOffset(0x168)]
    [Source("6462C0 compares it with the most a tree can hold and adds 1")]
    public long WindSfxCount;

    /// <summary>Seconds until the indoor and outdoor effects may switch again.</summary>
    [FieldOffset(0x170)]
    [Source("set to 3 on a switch and counted down, no new switch until it is up")]
    public float IndoorSwitchTimer;

    /// <summary>The wind effects are shown now.</summary>
    [FieldOffset(0x174)]
    [Source("64B260 stores the wanted state here, changes every wind effect and tells the player's cliff wind module the opposite")]
    public bool IsWindSfxShown;

    /// <summary>The wind effects should be shown; hiding must be asked for every frame.</summary>
    [FieldOffset(0x175)]
    [Source("64B260 compares it with the state now and sets it back to 1 each time")]
    public bool WantsWindSfxShown;

    /// <summary>How wet the world is, 0 dry to 1 wet.</summary>
    [FieldOffset(0x178)]
    [Source("grows by the wet rate and shrinks by the dry rate, clamped to 0-1")]
    public float Wetness;

    /// <summary>Outdoor share (0-1) of the weather, faded between indoors and outdoors.</summary>
    [FieldOffset(0x17C)]
    [Source("moves to 1 outdoors and to 0 indoors, or to the distant view weight")]
    public float OutdoorRate;

    /// <summary>Weight for the distant view while one exists; negative for none.</summary>
    [FieldOffset(0x180)]
    [Source("WeatherParam.DistViewWeatherGparamOverrideWeight")]
    public float DistViewGparamWeight;

    /// <summary>How fast things dry, per second.</summary>
    [FieldOffset(0x188)]
    [Source("multiplied by delta time and taken from the wetness when the weather has no WetTime")]
    public float DryRate;

    /// <summary>WeatherLotParam row in force at the player's position.</summary>
    [FieldOffset(0x18C)]
    [Source("the weather lot selection writes it, passed to the WeatherLotParam roll")]
    public int WeatherLotId;

    /// <summary>WeatherLotParam row at the last check.</summary>
    [FieldOffset(0x190)]
    [Source("compared with the current lot to see a change")]
    public int PreviousWeatherLotId;

    /// <summary>Weather may create assets such as tornadoes (WeatherAssetCreateParam).</summary>
    [FieldOffset(0x194)]
    [Source("gates both WeatherAssetCreateParam paths; property Game.Geom.WeatherCreateGeom.isEnable exists")]
    public bool IsAssetCreateEnabled;

    /// <summary>Set it to remove one of the assets the weather created; one asset goes per request.</summary>
    [FieldOffset(0x195)]
    [Source("64C640 clears it at the first created asset it meets and removes that one")]
    public bool RemoveAssetRequested;

    /// <summary>Longest time in seconds a weather asset stays after its limit ID stops matching.</summary>
    [FieldOffset(0x198)]
    [Source("caps an asset's remaining life when the map's asset limit ID no longer matches")]
    public float AssetLimitLifetime;

    /// <summary>Allocator of the created asset tree.</summary>
    [FieldOffset(0x1A0)]
    [Source("646000 frees the entries of the tree after it with it")]
    public nint CreatedAssetAllocator;

    /// <summary>Head of the tree of assets the weather created, by slot number.</summary>
    [FieldOffset(0x1A8)]
    [Source("one entry per WeatherAssetCreateParam slot, with delay, life and state")]
    public nint CreatedAssetTree;

    /// <summary>Number of assets the weather created.</summary>
    [FieldOffset(0x1B0)]
    [Source("size beside the tree head")]
    public long CreatedAssetCount;

    /// <summary>Allocator of the elapsed time tree.</summary>
    [FieldOffset(0x1B8)]
    [Source("646590 frees the entries of the tree after it with it")]
    public nint ElapsedTimeAssetAllocator;

    /// <summary>Head of the tree of asset rows that are created after a weather has lasted a while.</summary>
    [FieldOffset(0x1C0)]
    [Source("built from WeatherAssetCreateParam rows of the elapsed time kind")]
    public nint ElapsedTimeAssetTree;

    /// <summary>Number of those rows.</summary>
    [FieldOffset(0x1C8)]
    [Source("size beside the tree head")]
    public long ElapsedTimeAssetCount;

    /// <summary>Seconds since the last ground hit effect.</summary>
    [FieldOffset(0x1D0)]
    [Source("delta time is added and compared with the interval")]
    public float GroundHitSfxTimer;

    /// <summary>Seconds until the next ground hit effect.</summary>
    [FieldOffset(0x1D4)]
    [Source("rolled between the minimum and maximum interval after each effect")]
    public float GroundHitSfxInterval;

    /// <summary>Shortest distance in metres from the player a ground hit effect appears.</summary>
    [FieldOffset(0x1D8)]
    [Source("6499D0 rolls between it and the next value and multiplies the sine and cosine of the rolled angle with the result")]
    public float GroundHitSfxDistanceMin;

    /// <summary>Longest distance in metres from the player a ground hit effect appears.</summary>
    [FieldOffset(0x1DC)]
    [Source("upper bound of the same roll; the minimum is lowered to it when larger")]
    public float GroundHitSfxDistanceMax;

    /// <summary>Shortest time in seconds between ground hit effects.</summary>
    [FieldOffset(0x1E0)]
    [Source("lower bound of the interval roll")]
    public float GroundHitSfxIntervalMin;

    /// <summary>Longest time in seconds between ground hit effects.</summary>
    [FieldOffset(0x1E4)]
    [Source("upper bound of the interval roll")]
    public float GroundHitSfxIntervalMax;

    /// <summary>Largest angle in degrees to either side of the world's +Z axis, not of the way the player faces; 180 is all around.</summary>
    [FieldOffset(0x1E8)]
    [Source("6499D0 rolls between minus and plus this and turns the result from degrees to radians; sine is added to X, cosine to Z")]
    public float GroundHitSfxAngleRange;

    /// <summary>Height in metres above and below the player searched for ground.</summary>
    [FieldOffset(0x1EC)]
    [Source("the ground ray starts this far above and ends this far below the player")]
    public float GroundHitSfxRayHeight;

    /// <summary>Height in metres above the ground the effect is placed at.</summary>
    [FieldOffset(0x1F0)]
    [Source("added to the ground point's height")]
    public float GroundHitSfxOffsetY;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x1F8)]
    public ulong Unk_1F8;

    /// <summary>Forces the wetness when above 0.</summary>
    [FieldOffset(0x200)]
    [Source("above 0 it is written over the wetness each update")]
    public float WetnessOverride;

    /// <summary>Forces the outdoor rate when above 0.</summary>
    [FieldOffset(0x204)]
    [Source("above 0 it is written over the outdoor rate each update")]
    public float OutdoorRateOverride;

    /// <summary>Turns the ground hit effects off.</summary>
    [FieldOffset(0x208)]
    [Source("the ground hit effect timer is held at 0 while set")]
    public bool DisableGroundHitSfx;

    [FieldOffset(0x20D)]
    public byte Unk_20D;

    /// <summary>Keeps the current weather until its lifespan ends, even when the new area's lot does not contain it.</summary>
    [FieldOffset(0x20E)]
    [Source("while set, the check after a weather lot change is skipped")]
    public bool DisableLotChangeReroll;

    /// <summary>Forces the place: 0 indoors, 1 or more outdoors, negative for no override.</summary>
    [FieldOffset(0x20F)]
    [Source("0 or more replaces the indoor flag, 0 reads as indoor")]
    public sbyte IndoorOverride;

    /// <summary>How fast the outdoor rate fades, per second.</summary>
    [FieldOffset(0x218)]
    [Source("multiplied by delta time and added to or taken from the outdoor rate")]
    public float OutdoorFadeRate;

    /// <summary>Weather type fixed at load; -1 lets the weather change.</summary>
    [FieldOffset(0x21C)]
    [Source("stored from the load data's debug weather, anything but -1 blocks requests and rolls")]
    public short LockedWeather;
}
