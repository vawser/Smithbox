using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEventFadeWarpCtrl. Its size isn't known: the struct ends at the last field found. Warps a character behind a screen fade (EMEVD 2004[74]).</summary>
[GameClass("CS::CSEventFadeWarpCtrl", Vtable = 0x2C2C260)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct CSEventFadeWarpCtrl
{
    [FieldOffset(0x0)]
    public CSStepLocal_CSEventFadeWarpCtrl Base;

    /// <summary>This warp is holding the world time.</summary>
    [FieldOffset(0xA8)]
    [Source("612B00 raises WorldAreaTime.PauseCount and sets it, STEP_WaitFadeIn (612F00) undoes it")]
    public bool HasPausedWorldTime;

    /// <summary>The character to warp.</summary>
    [FieldOffset(0xAC)]
    [Source("612660 stores it, 6132E0 finds the character with it")]
    public int CharacterEntityId;

    /// <summary>Target entity type of the destination, as in EMEVD.</summary>
    [FieldOffset(0xB0)]
    [Source("612660 stores it, 6132E0 chooses one of three ways to warp by it")]
    public byte DestinationType;

    [FieldOffset(0xB4)]
    [Source("612660 stores it, 6132E0 warps the character to it")]
    public int DestinationEntityId;

    /// <summary>Dummy poly of the destination to warp to.</summary>
    [FieldOffset(0xB8)]
    [Source("612660 stores it, 6132E0 passes it beside DestinationEntityId for types 0 and 2")]
    public int DummyPolyId;

    /// <summary>The character whose floor is copied to the warped one.</summary>
    [FieldOffset(0xBC)]
    [Source("6132E0 passes it with the character to 5ED270 before the warp")]
    public int CopyFloorEntityId;

    /// <summary>Warp with the effects of a rest at a grace.</summary>
    [FieldOffset(0xC0)]
    [Source("same use as in ER, function 6132E0")]
    public bool UseBonfireEffect;

    [FieldOffset(0xC1)]
    [Source("6132E0 resets the camera when set")]
    public bool ResetCamera;

    /// <summary>Don't warp a dead character.</summary>
    [FieldOffset(0xC3)]
    [Source("6132E0 goes to step 6 without a warp when it is set and the character has no HP left")]
    public bool SkipsWhenDead;

    /// <summary>Let go of the lock-on target at the warp.</summary>
    [FieldOffset(0xC4)]
    [Source("6132E0 sets LockTgtMan.ReleaseRequest when it is set")]
    public bool ReleasesLockOn;

    /// <summary>What the warp does to the lighting: 0 nothing, 1 sets DrawParamId, 2 goes back to normal.</summary>
    [FieldOffset(0xCC)]
    [Source("6132E0: 1 sets the scene draw params to DrawParamId, 2 takes that back")]
    public byte DrawParamChange;

    /// <summary>-1 for none.</summary>
    [FieldOffset(0xD0)]
    [Source("6132E0 gives it to CSWorldSceneDrawParamManager when DrawParamChange is 1")]
    public int DrawParamId;

    /// <summary>A warp waits to start.</summary>
    [FieldOffset(0xD4)]
    [Source("612660 sets it, 612B00 clears it and starts")]
    public bool IsRequested;

    /// <summary>A warp runs, from its start until the screen fades in again.</summary>
    [FieldOffset(0xD5)]
    [Source("612B00 sets it, STEP_FadeIn (612740) clears it; 612640 returns it to CSActionButtonMan, which runs no prompt while it is set")]
    public bool IsWarping;

    /// <summary>The character could be warped.</summary>
    [FieldOffset(0xD6)]
    [Source("6132E0 stores the result of the warp")]
    public bool HasWarped;

    /// <summary>Seconds waited before the warp.</summary>
    [FieldOffset(0xDC)]
    [Source("6130B0 counts it up and clears it")]
    public float WarpDelayTime;
}
