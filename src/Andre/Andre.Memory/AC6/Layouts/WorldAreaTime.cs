using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>WorldAreaTime. Its size isn't known: the struct ends at the last field found. The time of day of the mission. It only changes when a mission starts, an event script or a talk script sets it, or a cutscene uses its own</summary>
[GameClass("WorldAreaTime")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct WorldAreaTime
{
    /// <summary>Current date and time as milliseconds. The packed form beside it holds the same time.</summary>
    [FieldOffset(0x0)]
    [Source("B5A5F0 fills it, every reader takes hour, minute and second from the packed form after it, B90990 saves it to GameMan")]
    public long CurrentTime;

    /// <summary>The same date and time in bits: year 0-11, milliseconds 12-21, month 22-25, day 29-33, hour 34-38, minute 39-44, second 45-50.</summary>
    [FieldOffset(0x8)]
    [Source("B5A4C0 takes bits 34, 39 and 45 as hour, minute and second; B1BBA0 takes the date apart")]
    public ulong CurrentTimePacked;

    /// <summary>Time at the previous update.</summary>
    [FieldOffset(0x10)]
    [Source("B5AF20 copies the current time here at the start of the update, EMEVD condition A8B6F0 compares the two")]
    public long PreviousTime;

    /// <summary>Packed form of the time at the previous update.</summary>
    [FieldOffset(0x18)]
    [Source("B5AF20 copies the packed time here with PreviousTime")]
    public ulong PreviousTimePacked;

    /// <summary>Hour (0-24) a cutscene is lit for.</summary>
    [FieldOffset(0x20)]
    [Source("B5AEA0 stores the hour 1597110 finds for the time zone, B5A2D0 sets 0 at the end of the cutscene")]
    public float CutsceneTime;

    /// <summary>Time zone the cutscene is lit for: 0 morning, 1 noon, 2 afternoon, 3 evening, 4 night, 5 midnight A, 6 midnight B.</summary>
    [FieldOffset(0x24)]
    [Source("B5AEA0 stores CutsceneGparamTimeParam.DstTimezone_* (1597150), the cutscene acts pick their setting with it (11C1B90)")]
    public byte CutsceneTimezone;

    /// <summary>Hour the time is to be set to at the next update; -1 for no request. Write hour, minute and second together.</summary>
    [FieldOffset(0x28)]
    [Source("B5AF20 passes it to B5B240 when hour, minute and second are in range and then writes -1; B5A2D0 fills it after a cutscene")]
    public int RequestedHour;

    /// <summary>Minute of the requested time; -1 for none.</summary>
    [FieldOffset(0x2C)]
    [Source("B5AF20 compares it with 59 and passes it to B5B240")]
    public int RequestedMinute;

    /// <summary>Second of the requested time; -1 for none.</summary>
    [FieldOffset(0x30)]
    [Source("B5AF20 compares it with 59 and passes it to B5B240")]
    public int RequestedSecond;

    /// <summary>Length in hours of the change from one time zone to the next.</summary>
    [FieldOffset(0x3C)]
    [Source("B5A5F0 stores a game property here and half of it in the next member")]
    public float TimezoneBlendHours;

    /// <summary>Hours before and after the edge of a time zone in which the two zones are mixed.</summary>
    [FieldOffset(0x40)]
    [Source("B5BCB0 blends while the hour is within this of a time zone's start or end")]
    public float HalfTimezoneBlendHours;

    /// <summary>Number of time changes that are running. No code was found that tests it.</summary>
    [FieldOffset(0x44)]
    [Source("STEP_StandBy of the time change (B1CEA0) adds 1, STEP_WaitFadeIn (B1D100) takes it away")]
    public int PauseCount;

    /// <summary>Set in each frame of normal play for the update that follows.</summary>
    [FieldOffset(0x48)]
    [Source("inferred: STEP_MoveMap (126E930) sets it every frame, B5AF20 clears it at its end, no reader was found")]
    public bool AllowAdvance;

    /// <summary>A cutscene's own time of day is in use. The cutscene sets it again in every frame.</summary>
    [FieldOffset(0x49)]
    [Source("B5AEA0 sets it with the cutscene's time, B5A2D0 clears it and so does B5AF20 at the end of every update")]
    public bool IsCutsceneTime;

    /// <summary>The time is near the edge of a time zone and two zones are mixed.</summary>
    [FieldOffset(0x4A)]
    [Source("B5BCB0 clears it and sets it when two time zones get a share")]
    public bool IsTimezoneBlending;

    /// <summary>Time zone now: 0 morning, 1 day A, 2 day B, 3 evening, 4 night, 5 midnight A, 6 midnight B.</summary>
    [FieldOffset(0x4C)]
    [Source("B5BCB0 finds the entry of Timezones the hour lies in and stores its first value; it picks the MapAreaParam sky (BC69C0)")]
    public int GparamTimezone;

    /// <summary>Start of the list of the 7 time zones, with the minute of the day each starts at.</summary>
    [FieldOffset(0x58)]
    [Source("B5A5F0 adds entries of 0x18 bytes: +0 number, +4 first minute, +8 minutes long, +C and +10 shares")]
    public nint Timezones;

    /// <summary>End of the list.</summary>
    [FieldOffset(0x60)]
    [Source("B5A5F0 adds 18h for each entry, B5ABB0 works out the count from it")]
    public nint TimezonesEnd;

    /// <summary>End of the memory of the list.</summary>
    [FieldOffset(0x68)]
    [Source("B5A5F0 makes the list larger when the end reaches it")]
    public nint TimezonesCapacityEnd;

    /// <summary>Not named yet. Seen: returned by B5A580; passed as xmm0 to 73CA10; asked for through B5A580 by C51F10.</summary>
    [FieldOffset(0x70)]
    public float Unk_70;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;
}
