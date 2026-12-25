using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEventWorldAreaTimeCtrl. Moves the in-game clock with an optional fade and clock display, for EMEVD 2001[04] and the talk command FadeOutAndPassTime</summary>
[GameClass("CS::CSEventWorldAreaTimeCtrl", Vtable = 0x2A7B2E8, Size = 0x100)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x100)]
public unsafe struct WorldAreaTimeChange
{
    [FieldOffset(0x0)]
    public CSStepLocal_CSEventWorldAreaTimeCtrl Base;

    /// <summary>The time change is holding the in-game clock still.</summary>
    [FieldOffset(0xA8)]
    [Source("set when the step adds one to WorldAreaTime's pause count, cleared when it gives it back")]
    public bool IsHoldingClock;

    /// <summary>Hour the clock is set to.</summary>
    [FieldOffset(0xAC)]
    [Source("EMEVD Hours argument, talk command 117 addHours")]
    public int TargetHour;

    /// <summary>Minute the clock is set to.</summary>
    [FieldOffset(0xB0)]
    [Source("EMEVD Minutes argument")]
    public int TargetMinute;

    /// <summary>Second the clock is set to.</summary>
    [FieldOffset(0xB4)]
    [Source("EMEVD Seconds argument")]
    public int TargetSecond;

    /// <summary>Fade used around the change; 1 fades to black.</summary>
    [FieldOffset(0xB8)]
    [Source("EMEVD Fade Transition argument, the talk command always stores 1")]
    public int FadeType;

    /// <summary>Extra seconds the screen stays black after the time is applied.</summary>
    [FieldOffset(0xBC)]
    [Source("talk command 117 blackScreenTime")]
    public float BlackScreenTime;

    /// <summary>Value handed to the flask restore.</summary>
    [FieldOffset(0xC0)]
    [Source("talk command 117 stores it, passed to the flask restore call")]
    public int FlaskRestoreArgument;

    /// <summary>Resets the world when the time is applied.</summary>
    [FieldOffset(0xC4)]
    [Source("talk command 117 resetWorld, ApplyTime step then resets the asset, character and event block managers")]
    public bool ResetsWorld;

    /// <summary>Resets the player when the time is applied.</summary>
    [FieldOffset(0xC5)]
    [Source("talk command 117 resetMainCharacter")]
    public bool ResetsMainCharacter;

    /// <summary>Refills the player's spell charges when the time is applied.</summary>
    [FieldOffset(0xC6)]
    [Source("talk command 117 resetMagicCharges, refills from Magic.maxQuantity")]
    public bool ResetsMagicCharges;

    /// <summary>Refills the player's flasks when the time is applied.</summary>
    [FieldOffset(0xC7)]
    [Source("talk command 117 restoreEstus")]
    public bool RestoresFlasks;

    /// <summary>Shows the clock face during the change.</summary>
    [FieldOffset(0xC8)]
    [Source("EMEVD Show Clock argument")]
    public bool ShowsClock;

    /// <summary>Seconds before the shown clock starts to move.</summary>
    [FieldOffset(0xCC)]
    [Source("EMEVD Clock Startup Delay argument, talk command clockStartupDelayS")]
    public float ClockStartupDelay;

    /// <summary>Seconds the shown clock takes to move.</summary>
    [FieldOffset(0xD0)]
    [Source("EMEVD Clock Move Time argument, talk command clockMoveTimeS")]
    public float ClockMoveTime;

    /// <summary>Seconds the clock stays after it stops moving.</summary>
    [FieldOffset(0xD4)]
    [Source("EMEVD Clock Finish Delay argument, talk command clockFinishDelayS")]
    public float ClockFinishDelay;

    /// <summary>Seconds of the fade to black.</summary>
    [FieldOffset(0xD8)]
    [Source("talk command 117 fadeOutTime, 3 for EMEVD")]
    public float FadeOutTime;

    /// <summary>Seconds of the fade back in.</summary>
    [FieldOffset(0xDC)]
    [Source("talk command 117 fadeInTime, 3 for EMEVD")]
    public float FadeInTime;

    /// <summary>A time change was asked for and has not started yet. No new request is taken while it is set or a change is running.</summary>
    [FieldOffset(0xE0)]
    [Source("every request function sets it, the StandBy step clears it when the change starts")]
    public bool IsRequested;

    /// <summary>Seconds the environment maps have been ready after the time was applied; the fade back waits for half a second.</summary>
    [FieldOffset(0xE4)]
    [Source("WaitApplyTime step adds delta time only while the renderer's environment maps are ready and goes on from 0.5")]
    public float LightingReadyTime;

    /// <summary>Seconds of the extra black screen so far.</summary>
    [FieldOffset(0xE8)]
    [Source("counted against BlackScreenTime")]
    public float BlackScreenTimer;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xED)]
    public byte Unk_ED;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xEE)]
    public byte Unk_EE;

    /// <summary>Not named yet. Seen: returned by 60F900; passed as xmm0 to 601760; asked for through 60F900 by 5E5620.</summary>
    [FieldOffset(0xEF)]
    public byte Unk_EF;

    /// <summary>Seconds since the fade to black began.</summary>
    [FieldOffset(0xF4)]
    [Source("the FadeOut step clears it; WaitFadeOut, WaitLuaEventRespawn and WaitApplyTime add delta time to it every frame")]
    public float WaitTime;

    /// <summary>Seconds after the start of the fade to black at which the change stops waiting and goes on anyway.</summary>
    [FieldOffset(0xF8)]
    [Source("constructor sets 10; the waits for the event respawn and for the environment maps end when WaitTime passes it")]
    public float WaitLimit;
}
