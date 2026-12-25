using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WorldAreaTimeImp. Its size isn't known: the struct ends at the last field found. The in-game clock: the current time of day, the time zones made from it, and the player light change by time of day</summary>
[GameClass("CS::WorldAreaTimeImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x115)]
public unsafe struct WorldAreaTime
{
    /// <summary>Current in-game date and time as milliseconds. The packed form beside it holds the same time.</summary>
    [FieldOffset(0x0)]
    [Source("every reader takes the hour, minute and second from this pair")]
    public long CurrentTime;

    /// <summary>The same date and time in bits: year 0-11, milliseconds 12-21, month 22-25, day 29-33, hour 34-38, minute 39-44, second 45-50.</summary>
    [FieldOffset(0x8)]
    [Source("hour, minute and second are shifted out of it everywhere")]
    public ulong CurrentTimePacked;

    /// <summary>In-game time at the previous update.</summary>
    [FieldOffset(0x10)]
    [Source("update copies the current time here before advancing it")]
    public long PreviousTime;

    /// <summary>Packed form of the time at the previous update.</summary>
    [FieldOffset(0x18)]
    [Source("update copies the packed current time here before advancing it")]
    public ulong PreviousTimePacked;

    /// <summary>Hour (0-24) shown during a cutscene instead of the clock.</summary>
    [FieldOffset(0x20)]
    [Source("cutscene start stores CutsceneTimezoneConvertParam's cutscene hour, clock readers use it while the cutscene flag is set")]
    public float CutsceneTime;

    /// <summary>Time zone the cutscene is lit for: 0 morning, 1 noon, 2 afternoon, 3 evening, 4 night, 5 deep night A, 6 deep night B.</summary>
    [FieldOffset(0x24)]
    [Source("CutsceneGparamTimeParam.DstTimezone_* lookup is stored here, cutscene time zone acts switch on it")]
    public byte CutsceneTimezone;

    /// <summary>Hour the clock is to be set to at the next update; -1 when there is no request. Write hour, minute and second together.</summary>
    [FieldOffset(0x28)]
    [Source("EMEVD 2001[04] Set Current Time sets it, update applies it")]
    public int RequestedHour;

    /// <summary>Minute of the requested time; -1 for none.</summary>
    [FieldOffset(0x2C)]
    [Source("EMEVD 2001[04] Set Current Time sets it, update applies it")]
    public int RequestedMinute;

    /// <summary>Second of the requested time; -1 for none.</summary>
    [FieldOffset(0x30)]
    [Source("EMEVD 2001[04] Set Current Time sets it, update applies it")]
    public int RequestedSecond;

    /// <summary>Normal in-game seconds per real second.</summary>
    [FieldOffset(0x34)]
    [Source("constructor reads it from the game properties, the online clock sync resets the time scale to it")]
    public float DefaultTimeScale;

    /// <summary>In-game seconds that pass per real second. Online guests get it nudged to catch up with the host's clock.</summary>
    [FieldOffset(0x38)]
    [Source("update adds delta time x this x 1000 ms to the clock")]
    public float TimeScale;

    /// <summary>Number of events holding the clock still.</summary>
    [FieldOffset(0x40)]
    [Source("update stops the clock while it is above 0, time change and fade warp events add and remove one")]
    public int PauseCount;

    /// <summary>Set each frame of normal play; without it the clock stands still that frame.</summary>
    [FieldOffset(0x44)]
    [Source("MoveMapStep STEP_MoveMap sets it every frame, update needs it and clears it")]
    public bool AllowAdvance;

    /// <summary>A cutscene's own time of day is in use and the clock is stopped.</summary>
    [FieldOffset(0x45)]
    [Source("cutscene start sets it, clock readers then use the cutscene hour")]
    public bool IsCutsceneTime;

    /// <summary>The clock runs this frame.</summary>
    [FieldOffset(0x46)]
    [Source("update works it out from the pause conditions and mirrors its opposite to event flag 2200")]
    public bool IsAdvancing;

    /// <summary>Number of GPARAM time zones, normally 7.</summary>
    [FieldOffset(0xB0)]
    [Source("constructor counts the entries of the list before it")]
    public long GparamTimezoneCount;

    /// <summary>Index of the GPARAM time zone the clock is in.</summary>
    [FieldOffset(0xB8)]
    [Source("update searches the zone whose start and end contain the hour")]
    public int GparamTimezone;

    /// <summary>Time zone the environment maps are taken from.</summary>
    [FieldOffset(0xBC)]
    [Source("the environment map manager asks for it together with the zones after and before it and rebuilds its list when one differs")]
    public int EnvMapTimezone;

    /// <summary>Time zone being blended from; equal to the target when no blend runs.</summary>
    [FieldOffset(0xC0)]
    [Source("returned with the blend target and rate by a getter the environment map code calls")]
    public int BlendFromTimezone;

    /// <summary>Time zone being blended to.</summary>
    [FieldOffset(0xC4)]
    [Source("returned with the blend source and rate by a getter the environment map code calls")]
    public int BlendToTimezone;

    /// <summary>Weight (0-1) of the time zone blended to.</summary>
    [FieldOffset(0xC8)]
    [Source("update sets it to 1 minus the remaining part of the blend")]
    public float BlendToRate;

    /// <summary>Weight (0-1) of the time zone blended from.</summary>
    [FieldOffset(0xCC)]
    [Source("update sets it to 1 minus the other weight")]
    public float BlendFromRate;

    /// <summary>Time zone for weather lots: 0 morning, 1 day, 2 evening, 3 night, 4 daybreak.</summary>
    [FieldOffset(0xD4)]
    [Source("found from GameSystemCommonParam.weatherLotConditionStart_*, compared with WeatherLotParam's time condition")]
    public int WeatherLotTimezone;

    /// <summary>Time zone for enemy sight: 0 morning, 1 noon, 2 evening, 3 night, 4 midnight.</summary>
    [FieldOffset(0xD8)]
    [Source("found from GameSystemCommonParam.aiSightRateStart_*, selects aiSightRate_*")]
    public int AiSightTimezone;

    /// <summary>Time zone shown in menus: 0 morning, 1 day 1, 2 day 2, 3 evening, 4 night, 5 midnight.</summary>
    [FieldOffset(0xDC)]
    [Source("found from GameSystemCommonParam.menuTimezoneStart_*, read by the world map")]
    public int MenuTimezone;

    /// <summary>Minute of the day the player light's changed strength begins.</summary>
    [FieldOffset(0xE0)]
    [Source("GameSystemCommonParam.pclightScaleChangeStart_Hour x 60 + Minute")]
    public int PlayerLightChangeStart;

    /// <summary>Minute of the day the player light's changed strength ends.</summary>
    [FieldOffset(0xE4)]
    [Source("GameSystemCommonParam.pclightScaleChangeEnd_Hour x 60 + Minute")]
    public int PlayerLightChangeEnd;

    /// <summary>Player light strength used between the start and end minutes.</summary>
    [FieldOffset(0xE8)]
    [Source("GameSystemCommonParam.pclightScaleByTimezone")]
    public float PlayerLightChangeScale;

    /// <summary>Current player light strength from the time of day.</summary>
    [FieldOffset(0xEC)]
    [Source("set to the changed strength or 1, multiplied into the player light when the map enables it")]
    public float PlayerLightScale;

    /// <summary>Seconds since the host last sent its clock to the other players.</summary>
    [FieldOffset(0xF0)]
    [Source("the online host adds delta time and sends the clock when it passes 60")]
    public float ClockSyncTimer;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    /// <summary>Requests to change the time are ignored.</summary>
    [FieldOffset(0x114)]
    [Source("644B20 sets it while loading the map when a game property asks for a fixed time and stops the clock with it; time requests are then refused")]
    public bool IsTimeRequestLocked;
}
