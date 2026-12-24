using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEventFadeWarpCtrl. Warps a character behind a screen fade (EMEVD 2004[74]).</summary>
[GameClass("CS::CSEventFadeWarpCtrl", Vtable = 0x2A78408, Size = 0xD0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD0)]
public unsafe struct CSEventFadeWarpCtrl
{
    [FieldOffset(0x0)]
    public CSStepLocal_CSEventFadeWarpCtrl Base;

    /// <summary>This warp is holding the world time.</summary>
    [FieldOffset(0xA8)]
    [Source("STEP_StandBy raises WorldAreaTime.PauseCount and sets it, STEP_WaitFadeIn undoes it")]
    public bool HasPausedWorldTime;

    /// <summary>The character to warp.</summary>
    [FieldOffset(0xAC)]
    [Source("first argument of EMEVD 2004[74]")]
    public int CharacterEntityId;

    /// <summary>Target entity type of the destination, as in EMEVD.</summary>
    [FieldOffset(0xB0)]
    [Source("second argument of EMEVD 2004[74]")]
    public byte DestinationType;

    [FieldOffset(0xB4)]
    [Source("third argument of EMEVD 2004[74]")]
    public int DestinationEntityId;

    [FieldOffset(0xB8)]
    [Source("fourth argument of EMEVD 2004[74]")]
    public int DummyPolyId;

    /// <summary>The character whose floor is copied to the warped one.</summary>
    [FieldOffset(0xBC)]
    [Source("fifth argument of EMEVD 2004[74]")]
    public int CopyFloorEntityId;

    [FieldOffset(0xC0)]
    [Source("sixth argument of EMEVD 2004[74]")]
    public bool UseBonfireEffect;

    [FieldOffset(0xC1)]
    [Source("seventh argument, STEP_Warp resets the camera when set")]
    public bool ResetCamera;

    /// <summary>A warp waits to start.</summary>
    [FieldOffset(0xC4)]
    [Source("6017E0 sets it, STEP_StandBy clears it and starts")]
    public bool IsRequested;

    /// <summary>A warp runs, from its start until the screen fades in again.</summary>
    [FieldOffset(0xC5)]
    [Source("set by STEP_StandBy, cleared by STEP_FadeIn; action prompts are off while set")]
    public bool IsWarping;

    [FieldOffset(0xC6)]
    [Source("set by STEP_FadeOut, cleared by STEP_FadeIn")]
    public bool IsScreenFaded;

    /// <summary>Seconds waited before the warp.</summary>
    [FieldOffset(0xC8)]
    [Source("STEP_WaitWaitWarp counts it up and clears it")]
    public float WarpDelayTime;

    /// <summary>Seconds waited for the warp to finish.</summary>
    [FieldOffset(0xCC)]
    [Source("STEP_WaitWarp counts it up and clears it")]
    public float WarpWaitTime;
}
