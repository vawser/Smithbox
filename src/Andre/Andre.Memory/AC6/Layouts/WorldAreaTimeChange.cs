using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSEventWorldAreaTimeCtrl. Changes the time of day with an optional fade, for EMEVD 2001[03], 2001[04] and 2001[05] and the talk command FadeOutAndPassTime</summary>
[GameClass("CS::CSEventWorldAreaTimeCtrl", Vtable = 0x389A8B0, Size = 0xE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE8)]
public unsafe struct WorldAreaTimeChange
{
    [FieldOffset(0x0)]
    public CSStepLocal_CSEventWorldAreaTimeCtrl Base;

    /// <summary>The change counts in WorldAreaTime's PauseCount.</summary>
    [FieldOffset(0xA8)]
    [Source("STEP_StandBy (B1CEA0) sets it when it adds 1 to the clock's pause count, STEP_WaitFadeIn (B1D100) clears it")]
    public bool IsHoldingClock;

    /// <summary>Hour the clock is set to.</summary>
    [FieldOffset(0xAC)]
    [Source("EMEVD 2001[04] Set Current Time through B1D310; 2001[03] Advance Current Time adds its hours to the clock (B1BBA0)")]
    public int TargetHour;

    /// <summary>Minute the clock is set to.</summary>
    [FieldOffset(0xB0)]
    [Source("EMEVD 2001[04] through B1D310, 2001[03] through B1BBA0")]
    public int TargetMinute;

    /// <summary>Second the clock is set to.</summary>
    [FieldOffset(0xB4)]
    [Source("EMEVD 2001[04] through B1D310, 2001[03] through B1BBA0")]
    public int TargetSecond;

    /// <summary>0 no fade, 1 fade to black and back, 2 only the fade out, 3 only the fade in.</summary>
    [FieldOffset(0xB8)]
    [Source("EMEVD Fade Transition argument (B1D310, B1D380); STEP_FadeOut fades out for 1 and 2, STEP_FadeIn fades in for 1 and 3")]
    public int FadeType;

    /// <summary>Seconds the screen stays black after the time was set.</summary>
    [FieldOffset(0xBC)]
    [Source("B1BE70 stores it, STEP_WaitApplyTime (B1CF60) waits until BlackScreenTimer reaches it")]
    public float BlackScreenTime;

    /// <summary>Seconds of each fade.</summary>
    [FieldOffset(0xC0)]
    [Source("EMEVD 2001[03] argument at +4 (B1BBA0); STEP_FadeOut and STEP_FadeIn give it to the fade")]
    public float FadeTime;

    /// <summary>Which full screen fade is used.</summary>
    [FieldOffset(0xC4)]
    [Source("EMEVD 2001[03] argument at +8; STEP_FadeOut and STEP_FadeIn use fade plate 6, 7 or 8 for 0, 1 or 2")]
    public byte FadePlate;

    /// <summary>Time zone to change to: 0 morning, 1 day A, 2 day B, 3 evening, 4 night, 5 midnight A, 6 midnight B.</summary>
    [FieldOffset(0xD4)]
    [Source("EMEVD 2001[05] Set Time Zone (B1D380), STEP_ApplyTime sets the clock to its first minute (B5A9B0)")]
    public sbyte TargetTimezone;

    /// <summary>The change goes to a time zone.</summary>
    [FieldOffset(0xD5)]
    [Source("B1D380 sets it, STEP_ApplyTime (B1C9F0) then uses TargetTimezone and not the hour, minute and second")]
    public bool UsesTimezone;

    /// <summary>Resets the world when the time is set.</summary>
    [FieldOffset(0xD6)]
    [Source("B1BE70 stores it; STEP_ApplyTime then resets characters and assets (AFF760) and STEP_StandBy waits for the navigation mesh")]
    public bool ResetsWorld;

    /// <summary>Gives the player SpEffects 100 to 109 when the time is set.</summary>
    [FieldOffset(0xD7)]
    [Source("B1BE70 stores it, STEP_ApplyTime calls B69CB0 of the main player with it, which applies the SpEffects 100 to 109 (733810)")]
    public bool AppliesPlayerSpEffects;

    /// <summary>Refills the uses in the player's magic slots when the time is set.</summary>
    [FieldOffset(0xD8)]
    [Source("B1BE70 stores it, STEP_ApplyTime calls 4790C0 through B69C80 of the main player with it, which fills each of 14 slots up from Magic.maxQuantity")]
    public bool RefillsMagic;

    /// <summary>A time change was asked for and has not started yet. No new request is taken while it is set or a change is running.</summary>
    [FieldOffset(0xDC)]
    [Source("B1BBA0, B1D310 and B1D380 set it, STEP_StandBy clears it when the change starts")]
    public bool IsRequested;

    /// <summary>Seconds since the time was set.</summary>
    [FieldOffset(0xE0)]
    [Source("STEP_ApplyTime sets 0, STEP_WaitApplyTime adds delta time and goes on from 0.5")]
    public float WaitTime;

    /// <summary>Seconds of the extra black screen so far.</summary>
    [FieldOffset(0xE4)]
    [Source("STEP_WaitApplyTime adds delta time once the world reset is through and compares it with BlackScreenTime")]
    public float BlackScreenTimer;
}
