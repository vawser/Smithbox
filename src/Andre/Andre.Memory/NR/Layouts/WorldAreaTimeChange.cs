using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEventWorldAreaTimeCtrl. Runs the fade, clock display and refills of the talk command FadeOutAndPassTime. The call that set the in-game clock in Elden Ring does nothing here, so the time itself does not change.</summary>
[GameClass("CS::CSEventWorldAreaTimeCtrl", Vtable = 0x2C2E7C0, Size = 0x100)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x100)]
public unsafe struct WorldAreaTimeChange
{
    [FieldOffset(0x0)]
    public CSStepLocal_CSEventWorldAreaTimeCtrl Base;

    /// <summary>The time change is holding the in-game clock still.</summary>
    [FieldOffset(0xA8)]
    [Source("set when the step adds one to WorldAreaTime's pause count, cleared when it gives it back")]
    public bool IsHoldingClock;

    /// <summary>Hour that was asked for. The clock is not set to it any more.</summary>
    [FieldOffset(0xAC)]
    [Source("talk command 117 stores its hours here; 621310 passes it to a clock function that only returns 0 (65B880)")]
    public int TargetHour;

    /// <summary>Minute that was asked for, unused like the hour.</summary>
    [FieldOffset(0xB0)]
    [Source("stored by 621EA0 with the hour, passed to the same empty function")]
    public int TargetMinute;

    /// <summary>Second that was asked for, unused like the hour.</summary>
    [FieldOffset(0xB4)]
    [Source("stored by 621EA0 with the hour, passed to the same empty function")]
    public int TargetSecond;

    /// <summary>Fade used around the change; 1 fades to black.</summary>
    [FieldOffset(0xB8)]
    [Source("talk command 117 always stores 1, 621610 starts the fade to black for 1")]
    public int FadeType;

    /// <summary>Extra seconds the screen stays black after the time is applied.</summary>
    [FieldOffset(0xBC)]
    [Source("talk command 117 blackScreenTime")]
    public float BlackScreenTime;

    /// <summary>Value handed to the flask restore.</summary>
    [FieldOffset(0xC0)]
    [Source("talk command 117 stores it, 621310 passes it to the flask restore call 606E40")]
    public int FlaskRestoreArgument;

    /// <summary>Resets the world when the time is applied.</summary>
    [FieldOffset(0xC4)]
    [Source("talk command 117 resetWorld, ApplyTime step then resets the asset, character and event block managers")]
    public bool ResetsWorld;

    /// <summary>Resets the player when the time is applied.</summary>
    [FieldOffset(0xC5)]
    [Source("talk command 117 resetMainCharacter")]
    public bool ResetsMainCharacter;

    /// <summary>The command asked for spell charges to be refilled. Nothing acts on it any more.</summary>
    [FieldOffset(0xC6)]
    [Source("talk command 117 resetMagicCharges (621EA0); the step that applies the change, 621310, does not read it")]
    public bool ResetsMagicCharges;

    /// <summary>Refills the player's flasks when the time is applied.</summary>
    [FieldOffset(0xC7)]
    [Source("talk command 117 restoreEstus")]
    public bool RestoresFlasks;

    /// <summary>Shows the clock face during the change.</summary>
    [FieldOffset(0xC8)]
    [Source("talk command 117, 621610 then sets up the clock display")]
    public bool ShowsClock;

    /// <summary>Seconds before the shown clock starts to move.</summary>
    [FieldOffset(0xCC)]
    [Source("talk command 117 clockStartupDelayS, copied to ClockViewModel by 621610")]
    public float ClockStartupDelay;

    /// <summary>Seconds the shown clock takes to move.</summary>
    [FieldOffset(0xD0)]
    [Source("talk command 117 clockMoveTimeS, copied to ClockViewModel by 621610")]
    public float ClockMoveTime;

    /// <summary>Seconds the clock stays after it stops moving.</summary>
    [FieldOffset(0xD4)]
    [Source("talk command 117 clockFinishDelayS, copied to ClockViewModel by 621610")]
    public float ClockFinishDelay;

    /// <summary>Seconds of the fade to black.</summary>
    [FieldOffset(0xD8)]
    [Source("talk command 117 fadeOutTime, 621610 fades with it")]
    public float FadeOutTime;

    /// <summary>Seconds of the fade back in.</summary>
    [FieldOffset(0xDC)]
    [Source("talk command 117 fadeInTime, 621400 fades with it")]
    public float FadeInTime;

    /// <summary>A time change was asked for and has not started yet. No new request is taken while it is set or a change is running.</summary>
    [FieldOffset(0xE0)]
    [Source("every request function sets it, the StandBy step clears it when the change starts")]
    public bool IsRequested;

    /// <summary>Seconds the environment maps have been ready after the change was applied; the fade back waits for half a second.</summary>
    [FieldOffset(0xE4)]
    [Source("621AD0 adds delta time only while the renderer's environment maps are ready and goes on from 0.5")]
    public float LightingReadyTime;

    /// <summary>Seconds of the extra black screen so far.</summary>
    [FieldOffset(0xE8)]
    [Source("621AD0 adds delta time and compares it with BlackScreenTime")]
    public float BlackScreenTimer;

    /// <summary>The change is between the start of the fade to black and the start of the fade back.</summary>
    [FieldOffset(0xEF)]
    [Source("621610 sets it when the fade to black begins, 621400 clears it when the fade back begins")]
    public bool IsRunning;

    /// <summary>The change still fades out or waits, before the extra black screen time starts to count.</summary>
    [FieldOffset(0xF0)]
    [Source("621610 sets it when the fade to black begins, 621AD0 clears it when the waits are over; a talk function returns it")]
    public bool IsBeforeBlackScreenTime;

    /// <summary>Seconds since the fade to black began.</summary>
    [FieldOffset(0xF4)]
    [Source("621610 clears it; 621DA0 and 621AD0 add delta time every frame")]
    public float WaitTime;

    /// <summary>Seconds after the start of the fade to black at which the change stops waiting and goes on anyway.</summary>
    [FieldOffset(0xF8)]
    [Source("constructor 61FF40 sets it; 621AD0 stops waiting for the environment maps when WaitTime passes it")]
    public float WaitLimit;
}
