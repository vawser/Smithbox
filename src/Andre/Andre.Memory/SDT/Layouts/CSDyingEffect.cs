using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSDyingEffectImp. The screen effect while the player lies dead and may resurrect: four layers, each a GPARAM file and a menu animation, that follow one another</summary>
[GameClass("NS_SPRJ::CSDyingEffectImp", Vtable = 0x2A9DE50, Size = 0x158)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x158)]
public unsafe struct CSDyingEffect
{
    [FieldOffset(0x0)]
    public FD4StepBase_CSDyingEffectImp Base;

    /// <summary>GPARAM of the first layer, shown when the player falls</summary>
    [FieldOffset(0xA8)]
    [Source("C2F690 looks up graphics file number 10 (F47BB0, F45050); C31C70 uses it")]
    public nint BeginGparam;

    /// <summary>GPARAM of the second layer, shown while the player lies there</summary>
    [FieldOffset(0xB0)]
    [Source("C2F690 looks up graphics file number 11; C32770 uses it")]
    public nint LoopGparam;

    /// <summary>GPARAM of the third layer, shown when the wait for the resurrection choice begins</summary>
    [FieldOffset(0xB8)]
    [Source("C2F690 looks up graphics file number 12; C315B0 uses it")]
    public nint WaitBeginGparam;

    /// <summary>GPARAM of the fourth layer, shown during the wait</summary>
    [FieldOffset(0xC0)]
    [Source("C2F690 looks up graphics file number 13; C2FBF0 lets go of it")]
    public nint WaitGparam;

    /// <summary>DyingEffectParam row with the fade times; null turns the effect off</summary>
    [FieldOffset(0xC8)]
    [Source("C2F690 stores the row of param 65h; the steps read its five fade times")]
    public nint ParamRow;

    /// <summary>Length of the first layer's fade-out, in seconds; -1 when it isn't fading out</summary>
    [FieldOffset(0xD0)]
    [Source("assertion text m_fadeTime_Begin in C329D0; C30E40 sets it from DyingEffectParam.fadeTime_DyingBeginToDyingLoop")]
    public float BeginFadeTime;

    /// <summary>Length of the second layer's fade-out, in seconds; -1 when it isn't fading out</summary>
    [FieldOffset(0xD4)]
    [Source("assertion text m_fadeTime_Loop in C329D0; C315B0 sets it from DyingEffectParam.fadeTime_DyingLoopToWaitBegin")]
    public float LoopFadeTime;

    /// <summary>Seconds left of the first layer's fade-out; -1 when it isn't fading out</summary>
    [FieldOffset(0xD8)]
    [Source("C329D0 counts it down and divides it by +D0")]
    public float BeginFadeRemaining;

    /// <summary>Seconds left of the second layer's fade-out; -1 when it isn't fading out</summary>
    [FieldOffset(0xDC)]
    [Source("C329D0 counts it down and divides it by +D4")]
    public float LoopFadeRemaining;

    /// <summary>Seconds left in the current step of the wait</summary>
    [FieldOffset(0xE0)]
    [Source("C315B0, C31240 and C31400 count it down and go to the next step at 0; C31240 starts it with the player's revival time limit less 1 second")]
    public float WaitStepTimer;

    /// <summary>Menu animation of the Begin layer: 0 is hidden, 1 fades in, 2 is shown, 3 fades out</summary>
    [FieldOffset(0xE4)]
    [Source("C31B90 goes from 1 to 2 and from 3 to 0 once the time has run; the steps start a layer with 1 and end it with 3")]
    public int BeginFadeState;

    /// <summary>Seconds since that fade began</summary>
    [FieldOffset(0xE8)]
    [Source("C31B90 adds the frame time while the state is 1 or 3")]
    public float BeginFadeElapsed;

    /// <summary>Length of that fade, in seconds; -1 when none runs</summary>
    [FieldOffset(0xEC)]
    [Source("C31B90 compares +E8 with it")]
    public float BeginFadeLength;

    /// <summary>A new fade is to start at the next update</summary>
    [FieldOffset(0xF0)]
    [Source("the steps set it with the next state, C31B90 takes both over and clears it")]
    public bool BeginHasNextFade;

    /// <summary>State to take over at the next update</summary>
    [FieldOffset(0xF4)]
    [Source("C31B90 copies it to +E4")]
    public int BeginNextFadeState;

    /// <summary>Length to take over at the next update, in seconds</summary>
    [FieldOffset(0xF8)]
    [Source("C31B90 copies it to +EC")]
    public float BeginNextFadeLength;

    /// <summary>Menu animation of the Loop layer: 0 is hidden, 1 fades in, 2 is shown, 3 fades out</summary>
    [FieldOffset(0xFC)]
    [Source("C31B90 goes from 1 to 2 and from 3 to 0 once the time has run; the steps start a layer with 1 and end it with 3")]
    public int LoopFadeState;

    /// <summary>Seconds since that fade began</summary>
    [FieldOffset(0x100)]
    [Source("C31B90 adds the frame time while the state is 1 or 3")]
    public float LoopFadeElapsed;

    /// <summary>Length of that fade, in seconds; -1 when none runs</summary>
    [FieldOffset(0x104)]
    [Source("C31B90 compares +100 with it")]
    public float LoopFadeLength;

    /// <summary>A new fade is to start at the next update</summary>
    [FieldOffset(0x108)]
    [Source("the steps set it with the next state, C31B90 takes both over and clears it")]
    public bool LoopHasNextFade;

    /// <summary>State to take over at the next update</summary>
    [FieldOffset(0x10C)]
    [Source("C31B90 copies it to +FC")]
    public int LoopNextFadeState;

    /// <summary>Length to take over at the next update, in seconds</summary>
    [FieldOffset(0x110)]
    [Source("C31B90 copies it to +104")]
    public float LoopNextFadeLength;

    /// <summary>Menu animation of the WaitBegin layer: 0 is hidden, 1 fades in, 2 is shown, 3 fades out</summary>
    [FieldOffset(0x114)]
    [Source("C31B90 goes from 1 to 2 and from 3 to 0 once the time has run; the steps start a layer with 1 and end it with 3")]
    public int WaitBeginFadeState;

    /// <summary>Seconds since that fade began</summary>
    [FieldOffset(0x118)]
    [Source("C31B90 adds the frame time while the state is 1 or 3")]
    public float WaitBeginFadeElapsed;

    /// <summary>Length of that fade, in seconds; -1 when none runs</summary>
    [FieldOffset(0x11C)]
    [Source("C31B90 compares +118 with it")]
    public float WaitBeginFadeLength;

    /// <summary>A new fade is to start at the next update</summary>
    [FieldOffset(0x120)]
    [Source("the steps set it with the next state, C31B90 takes both over and clears it")]
    public bool WaitBeginHasNextFade;

    /// <summary>State to take over at the next update</summary>
    [FieldOffset(0x124)]
    [Source("C31B90 copies it to +114")]
    public int WaitBeginNextFadeState;

    /// <summary>Length to take over at the next update, in seconds</summary>
    [FieldOffset(0x128)]
    [Source("C31B90 copies it to +11C")]
    public float WaitBeginNextFadeLength;

    /// <summary>Menu animation of the Wait layer: 0 is hidden, 1 fades in, 2 is shown, 3 fades out</summary>
    [FieldOffset(0x12C)]
    [Source("C31B90 goes from 1 to 2 and from 3 to 0 once the time has run; the steps start a layer with 1 and end it with 3")]
    public int WaitFadeState;

    /// <summary>Seconds since that fade began</summary>
    [FieldOffset(0x130)]
    [Source("C31B90 adds the frame time while the state is 1 or 3")]
    public float WaitFadeElapsed;

    /// <summary>Length of that fade, in seconds; -1 when none runs</summary>
    [FieldOffset(0x134)]
    [Source("C31B90 compares +130 with it")]
    public float WaitFadeLength;

    /// <summary>A new fade is to start at the next update</summary>
    [FieldOffset(0x138)]
    [Source("the steps set it with the next state, C31B90 takes both over and clears it")]
    public bool WaitHasNextFade;

    /// <summary>State to take over at the next update</summary>
    [FieldOffset(0x13C)]
    [Source("C31B90 copies it to +12C")]
    public int WaitNextFadeState;

    /// <summary>Length to take over at the next update, in seconds</summary>
    [FieldOffset(0x140)]
    [Source("C31B90 copies it to +134")]
    public float WaitNextFadeLength;

    /// <summary>The effect ended in this update</summary>
    [FieldOffset(0x144)]
    [Source("C31400 sets it when the effect goes back to normal, C31B90 clears it; D9CFA0 then plays FadeOut on every part")]
    public bool HasEnded;

    /// <summary>Debug: menu of the effect</summary>
    [FieldOffset(0x148)]
    [Source("C32420 creates it, C323A0 frees it")]
    public nint DebugMenu;
}
