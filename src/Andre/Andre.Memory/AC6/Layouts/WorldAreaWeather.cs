using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>WorldAreaWeather. Its size isn't known: the struct ends at the last field found. The weather of the mission: type, how wet things are, and the effect and sound that go with it. The six types are 0 sunny, 1 rain, 2 weak storm, 3 strong storm, 4 geyser, 5 small and large geysers</summary>
[GameClass("WorldAreaWeather")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x72D)]
public unsafe struct WorldAreaWeather
{
    /// <summary>Map area number (the AA of mAA) of the weather request; 0 for no request.</summary>
    [FieldOffset(0x0)]
    [Source("B5E190 stores the request here, B5D170 copies it to CurrentAreaNo and sets 0")]
    public short NextAreaNo;

    /// <summary>Weather type to change to; -1 for none.</summary>
    [FieldOffset(0x2)]
    [Source("EMEVD Change Weather (A713D0) and MissionParam.weatherType (126CFF0) end in B5E190, which stores it; B5D170 applies it at the next update")]
    public short NextWeather;

    /// <summary>How long the requested weather is meant to last, in seconds of the time of day; negative for no end.</summary>
    [FieldOffset(0x4)]
    [Source("B5D170 copies it to Lifespan and adds it to the clock when it is not negative")]
    public int NextLifespan;

    /// <summary>The requested weather appears at once, without a transition.</summary>
    [FieldOffset(0x8)]
    [Source("B5D170 then sets WetRate's result at once and ends the old effect without waiting (B5E090)")]
    public bool IsNextImmediate;

    /// <summary>Weather type a cutscene is made for; -1 for none.</summary>
    [FieldOffset(0xC)]
    [Source("constructor writes -1; the cutscene acts pick their setting with it (11C1C70, values 0 to 3)")]
    public short CutsceneWeather;

    /// <summary>Map area number the current weather was chosen for.</summary>
    [FieldOffset(0x18)]
    [Source("B5D170 copies it from the request")]
    public short CurrentAreaNo;

    /// <summary>Weather type now; -1 before the first one.</summary>
    [FieldOffset(0x1A)]
    [Source("B5D170 copies it from the request; asked for by B5CB30, B5E3E0 and C0D9B0")]
    public short CurrentWeather;

    /// <summary>The fixed settings of the current weather.</summary>
    [FieldOffset(0x28)]
    [Source("B5D170 points it to one of six fixed entries of 0x14 bytes: +0 effect, +4 sound, +8 gets things wet, +C seconds until wet, +10 storm type")]
    public nint WeatherInfo;

    /// <summary>How long the weather lasts, in seconds of the time of day; negative for no end.</summary>
    [FieldOffset(0x30)]
    [Source("B5D170 copies it from the request, B5E490 only looks for the end time when it is above 0")]
    public int Lifespan;

    /// <summary>How fast things get wet, per second.</summary>
    [FieldOffset(0x34)]
    [Source("B5D170 sets 1 divided by the seconds until wet, B5E490 multiplies it by delta time and adds it to Wetness")]
    public float WetRate;

    /// <summary>Map area number of the weather before this one.</summary>
    [FieldOffset(0x38)]
    [Source("B5D170 copies the current weather's 32 bytes here before a change")]
    public short PreviousAreaNo;

    /// <summary>Weather type before this one.</summary>
    [FieldOffset(0x3A)]
    [Source("same copy; B5CB30 answers for the weather before this one with it")]
    public short PreviousWeather;

    /// <summary>Settings of the weather before this one.</summary>
    [FieldOffset(0x48)]
    [Source("same copy in B5D170")]
    public nint PreviousWeatherInfo;

    /// <summary>Lifespan of the weather before this one.</summary>
    [FieldOffset(0x50)]
    [Source("same copy in B5D170")]
    public int PreviousLifespan;

    /// <summary>How fast that weather made things wet.</summary>
    [FieldOffset(0x54)]
    [Source("same copy in B5D170")]
    public float PreviousWetRate;

    /// <summary>Seconds since the current weather began.</summary>
    [FieldOffset(0x58)]
    [Source("B5D170 sets 0 on a change, B5E490 adds delta time up to 999999")]
    public float WeatherElapsedTime;

    /// <summary>Time of day at which the weather ends, in milliseconds; 0 for no end.</summary>
    [FieldOffset(0x60)]
    [Source("B5D170 and B5E190 store the clock plus the lifespan, 0 for a negative one; B5E490 asks for new weather with B5CBC0 when the clock passes it")]
    public long EndTime;

    /// <summary>Packed form of the end time.</summary>
    [FieldOffset(0x68)]
    [Source("stored with EndTime in B5D170")]
    public ulong EndTimePacked;

    /// <summary>Time of day at the previous update, in milliseconds.</summary>
    [FieldOffset(0x70)]
    [Source("B5E490 stores the clock here at its end and compares the end time with both")]
    public long PreviousTime;

    /// <summary>Packed form of that time.</summary>
    [FieldOffset(0x78)]
    [Source("stored with PreviousTime in B5E490")]
    public ulong PreviousTimePacked;

    /// <summary>Set in each frame of normal play.</summary>
    [FieldOffset(0x80)]
    [Source("inferred: STEP_MoveMap (126E930) sets it every frame and B5CEA0 clears it at its end, no reader was found")]
    public bool AllowUpdate;

    [FieldOffset(0x81)]
    public byte Unk_81;

    /// <summary>Effect of the weather; -1 for none.</summary>
    [FieldOffset(0x84)]
    [Source("B5D400 stores the effect it starts, B5D170 compares it with the new weather's")]
    public int SfxId;

    /// <summary>The running weather effect.</summary>
    [FieldOffset(0x90)]
    [Source("vtable of an embedded FX4HG::FXHGSfxCtrl, whose own fields aren't traced")]
    public nint Sfx;

    /// <summary>Second effect of the same kind; no code was found that starts it.</summary>
    [FieldOffset(0x380)]
    [Source("vtable of an embedded FX4HG::FXHGSfxCtrl, whose own fields aren't traced")]
    public nint SecondSfx;

    /// <summary>Sound of the weather that plays.</summary>
    [FieldOffset(0x670)]
    [Source("B5D170 compares the pair with the new weather's sound and stores it")]
    public int SoundId;

    /// <summary>Sound type of the weather sound, 5.</summary>
    [FieldOffset(0x674)]
    [Source("B5D170 writes 5 beside the sound ID")]
    public int SoundType;

    /// <summary>How wet the world is: 0 dry, 1 wet.</summary>
    [FieldOffset(0x680)]
    [Source("B5E490 adds WetRate and takes DryRate away, 0 to 1; 1208350 hands it to the scene's materials")]
    public float Wetness;

    /// <summary>Wetness with a lower limit at night and at midnight.</summary>
    [FieldOffset(0x684)]
    [Source("B5E490 moves it like Wetness, but towards the value of B5D0F0: NightWetnessLimit when GparamTimezone is 4, MidnightWetnessLimit when it is 5 or 6, 1 otherwise")]
    public float LimitedWetness;

    /// <summary>Highest LimitedWetness in the night time zone.</summary>
    [FieldOffset(0x688)]
    [Source("B5D0F0 returns it while GparamTimezone is 4, constructor sets 0.5")]
    public float NightWetnessLimit;

    /// <summary>Highest LimitedWetness in the two midnight time zones.</summary>
    [FieldOffset(0x68C)]
    [Source("B5D0F0 returns it while GparamTimezone is 5 or 6, constructor B5C310 sets 0.25")]
    public float MidnightWetnessLimit;

    /// <summary>Seconds until wet things are dry. Only used once, change DryRate instead.</summary>
    [FieldOffset(0x690)]
    [Source("constructor sets 15 and stores 1 divided by it in DryRate")]
    public float DryTime;

    /// <summary>How fast things dry, per second.</summary>
    [FieldOffset(0x694)]
    [Source("B5E490 multiplies it by delta time and takes it from Wetness when the weather is dry")]
    public float DryRate;

    /// <summary>Seconds since the last splash of rain on the ground.</summary>
    [FieldOffset(0x6F8)]
    [Source("B5E3E0 adds delta time and compares it with the interval")]
    public float GroundHitSfxTimer;

    /// <summary>Seconds until the next splash. Splashes only appear in weather 1, rain.</summary>
    [FieldOffset(0x6FC)]
    [Source("B5E3E0 rolls it between the smallest and largest interval")]
    public float GroundHitSfxInterval;

    /// <summary>Shortest distance in metres from the player to a splash.</summary>
    [FieldOffset(0x700)]
    [Source("B5D5D0 rolls between it and the next value; constructor sets 1")]
    public float GroundHitSfxDistanceMin;

    /// <summary>Longest distance in metres from the player to a splash.</summary>
    [FieldOffset(0x704)]
    [Source("B5D5D0 rolls up to it; constructor sets 5")]
    public float GroundHitSfxDistanceMax;

    /// <summary>Shortest time in seconds between splashes.</summary>
    [FieldOffset(0x708)]
    [Source("B5E3E0 rolls from it; constructor sets 0.2")]
    public float GroundHitSfxIntervalMin;

    /// <summary>Longest time in seconds between splashes.</summary>
    [FieldOffset(0x70C)]
    [Source("B5E3E0 rolls up to it; constructor sets 0.3")]
    public float GroundHitSfxIntervalMax;

    /// <summary>Largest angle in degrees to either side of the world's +X axis; 180 is all around.</summary>
    [FieldOffset(0x710)]
    [Source("B5D5D0 rolls between minus and plus this, turns it into radians and moves X by the cosine and Z by the sine")]
    public float GroundHitSfxAngleRange;

    /// <summary>Height in metres above and below the player that is searched for ground.</summary>
    [FieldOffset(0x714)]
    [Source("B5D5D0 looks for ground from this far above to this far below the player; constructor sets 128")]
    public float GroundHitSfxRayHeight;

    /// <summary>Height in metres of a splash above the ground.</summary>
    [FieldOffset(0x718)]
    [Source("B5D5D0 adds it to the height of the ground; constructor sets 0.02")]
    public float GroundHitSfxOffsetY;

    /// <summary>Forces the wetness when above 0.</summary>
    [FieldOffset(0x728)]
    [Source("B5E490 writes it over Wetness and 1208350 reads it first when it is above 0; constructor sets -1")]
    public float WetnessOverride;

    /// <summary>Turns the splashes of rain off.</summary>
    [FieldOffset(0x72C)]
    [Source("B5E3E0 holds the timer at 0 while it is set")]
    public bool DisableGroundHitSfx;
}
