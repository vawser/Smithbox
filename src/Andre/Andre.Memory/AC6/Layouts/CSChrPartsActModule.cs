using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrPartsActModule. Actions of one weapon or body part with a behaviour graph of its own</summary>
[GameClass("CS::CSChrPartsActModule", Vtable = 0x3802300, Size = 0xFB80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xFB80)]
public unsafe struct CSChrPartsActModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Not named yet. Seen: add 18h; set to argument rdx; set to 0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: passed as rcx to 7F5480; passed as rcx to 7F4B50; passed as rcx to 7F4920.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Number of the part this module belongs to.</summary>
    [FieldOffset(0x30)]
    [Source("803350 stores it and compares it with AttackActionParam.connectPartsSlotIndex")]
    public int PartsSlotIndex;

    /// <summary>Not named yet. Seen: returned by 8031E0 virtual CS::CSChrPartsActModule[18].</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: returned by 803220 virtual CS::CSChrPartsActModule[20]; address passed as rcx to 5FECBC9; address passed as rcx to 815970.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>First of 11 actions, one for each attack state of the part.</summary>
    [FieldOffset(0x1330)]
    [Source("constructor makes 11 entries of 12B0 bytes; update 8038A0 runs each with 814570")]
    public CSPartAttackAct FirstAttackAct;

    /// <summary>vtable of an embedded FD4::FD4Time, whose own fields aren't traced</summary>
    [FieldOffset(0xE0F0)]
    public nint FD4Time;

    /// <summary>Time step in seconds before the speeds are applied.</summary>
    [FieldOffset(0xE0F8)]
    [Source("constructor sets it to 1/30; updates 8037F0 and 8038A0 multiply it with the speeds")]
    public float FrameTime;

    /// <summary>Factor on the speed of the part's actions.</summary>
    [FieldOffset(0xE100)]
    [Source("constructor sets it to 1; updates 8037F0 and 8038A0 multiply the time step with it")]
    public float SpeedRate;

    /// <summary>vtable of an embedded FD4::FD4Time, whose own fields aren't traced</summary>
    [FieldOffset(0xE108)]
    public nint FD4Time_E108;

    /// <summary>Time step in seconds of this update.</summary>
    [FieldOffset(0xE110)]
    [Source("updates 8037F0 and 8038A0 store FrameTime times the speeds; 814570 and 815C70 run the actions with it")]
    public float ScaledFrameTime;

    /// <summary>Actions of the parts have arrived over the network for this update.</summary>
    [FieldOffset(0xFB60)]
    [Source("803AC0 stores whether ReceivedPartActs or ReceivedPartAttackActs of the online sync module holds anything")]
    public bool HasReceivedActs;

    /// <summary>The part belongs to a player's AC or a character built like one.</summary>
    [FieldOffset(0xFB61)]
    [Source("constructor copies IsPlayerLike of the character; 802B40 names the debug menu by it")]
    public bool IsPlayerLike;

    /// <summary>Factor on the speed of the part's actions.</summary>
    [FieldOffset(0xFB64)]
    [Source("inferred: constructor sets it to 1; updates 8037F0 and 8038A0 multiply the time step with it; it lies beside the values of the debug menu 803D50")]
    public float DebugSpeedRate;

    /// <summary>Debug: number of the animation to test.</summary>
    [FieldOffset(0xFB68)]
    [Source("debug menu 803D50 shows it as the ID of the test animation")]
    public int DebugAnimId;

    /// <summary>Debug: the test animation repeats.</summary>
    [FieldOffset(0xFB6C)]
    [Source("debug menu 803D50 calls the test animation looped when it is set and one-shot when it isn't")]
    public bool IsDebugAnimLooped;

    /// <summary>Debug: the part's actions stand still.</summary>
    [FieldOffset(0xFB6D)]
    [Source("debug menu 803D50 calls it Pause; updates 8037F0 and 8038A0 use 0 as the time step while it is set")]
    public bool IsPaused;

    /// <summary>Debug: go one update further and pause again.</summary>
    [FieldOffset(0xFB6E)]
    [Source("debug menu 803D50 calls it FramePlay; update 8038A0 clears it and sets IsPaused")]
    public bool IsFrameStepRequested;

    /// <summary>Debug: how the skeleton is drawn; 0 is off.</summary>
    [FieldOffset(0xFB70)]
    [Source("debug menu 803D50 calls it Draw Skeleton; 802170 draws nothing for 0 unless the bone check is on")]
    public int DebugSkeletonMode;

    /// <summary>Debug: the part uses its behaviour graph.</summary>
    [FieldOffset(0xFB75)]
    [Source("debug menu 803D50 calls it Use Behavior; the constructor sets it")]
    public bool IsBehaviorUsed;
}
