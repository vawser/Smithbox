using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSLoadBalancerImp. Lowers the work done per frame in steps when the frame rate drops</summary>
[GameClass("NS_SPRJ::CSLoadBalancerImp", Vtable = 0x2BB72D0, Size = 0x68)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct CSLoadBalancerImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Frame rate the balancer judges by; starts at 30</summary>
    [FieldOffset(0x8)]
    [Source("1150530 stores SprjFlipperImp.AverageFps here and compares it with the two limits")]
    public float CurrentFps;

    /// <summary>How long an effect takes to fade in or out, in seconds</summary>
    [FieldOffset(0xC)]
    [Source("1150230 sets it to 0.5; 1150A90 passes it to BF5110, which divides the frame time by it")]
    public float FadeTime;

    /// <summary>The level rises while the frame rate is under this</summary>
    [FieldOffset(0x10)]
    [Source("1150530 counts a slow frame while CurrentFps is under it; debug menu text レベルアップFPS閾値 in 1150670; set to 23")]
    public float LowerFps;

    /// <summary>The level falls while the frame rate is over this</summary>
    [FieldOffset(0x14)]
    [Source("1150530 counts a fast frame while CurrentFps is over it; debug menu text レベルダウンFPS閾値 in 1150670; set to 27")]
    public float UpperFps;

    /// <summary>Slow frames in a row that are still allowed before the level rises</summary>
    [FieldOffset(0x18)]
    [Source("1150530 raises the level once SlowFrames is over it; debug menu text レベルアップ判定継続フレーム; set to 5")]
    public uint RaiseFrames;

    /// <summary>Fast frames in a row that are still allowed before the level falls</summary>
    [FieldOffset(0x1C)]
    [Source("1150530 lowers the level once FastFrames is over it; debug menu text レベルダウン判定継続フレーム; set to 20")]
    public uint LowerFrames;

    /// <summary>Frames to wait after the level fell</summary>
    [FieldOffset(0x20)]
    [Source("1150530 puts it into WaitFrames when the level falls; debug menu text レベルダウン後のスリープフレーム数; set to 30")]
    public int WaitAfterLower;

    /// <summary>Frames to wait after the level rose</summary>
    [FieldOffset(0x24)]
    [Source("1150530 puts it into WaitFrames when the level rises; debug menu text レベルアップ後のスリープフレーム数; set to 10")]
    public int WaitAfterRaise;

    /// <summary>True to let the balancer change the level</summary>
    [FieldOffset(0x28)]
    [Source("1150530 sets Level to 0 while it is clear; debug menu text CPU LoadBalancer in 1150670; 1150490 returns 0 without it")]
    public bool IsEnabled;

    /// <summary>Current load level, 0 to 20; higher does less work per frame</summary>
    [FieldOffset(0x2C)]
    [Source("1150530 raises and lowers it between 0 and 20; F3C190 gives it to F3AA60, which picks the column of LoadBalancerDrawDistScaleParam with it")]
    public int Level;

    /// <summary>Frames left before the level may change again</summary>
    [FieldOffset(0x30)]
    [Source("1150530 counts it down and leaves the level alone until it is 0")]
    public int WaitFrames;

    /// <summary>Slow frames in a row</summary>
    [FieldOffset(0x34)]
    [Source("1150530 raises it while CurrentFps is under LowerFps and clears it otherwise")]
    public uint SlowFrames;

    /// <summary>Fast frames in a row</summary>
    [FieldOffset(0x38)]
    [Source("1150530 raises it while CurrentFps is over UpperFps and clears it otherwise")]
    public uint FastFrames;

    /// <summary>Level to use instead of the computed one; -1 for none</summary>
    [FieldOffset(0x3C)]
    [Source("1150530 copies it to Level when it is not negative; debug menu text ForceLevel")]
    public int ForcedLevel;

    /// <summary>Level from which the LOD Dist Scale entry counts as in force. Nothing uses the result: the distance scaling follows Level itself, below this value too</summary>
    [FieldOffset(0x40)]
    [Source("constructor 1150230 sets it to 10 together with the name LOD Dist Scale; 1150A90 compares Level with it")]
    public int LodScaleThreshold;

    /// <summary>Name of the only entry the balancer fades: LOD Dist Scale, the scale of the distances at which models lose detail</summary>
    [FieldOffset(0x48)]
    [Source("constructor 1150230 stores the pointer from 2BB71C8, the text LOD Dist Scale, next to LodScaleThreshold")]
    public nint LodScaleName;

    /// <summary>Fade of the LOD Dist Scale entry: goes to 1 while Level is under LodScaleThreshold and to 0 from there on. Nothing reads it</summary>
    [FieldOffset(0x50)]
    [Source("1150A90 raises it by the frame time over FadeTime while Level is under LodScaleThreshold and lowers it otherwise")]
    public float LodScaleFade;

    /// <summary>True while Level is under LodScaleThreshold. Nothing reads it</summary>
    [FieldOffset(0x54)]
    [Source("1150A90 writes whether Level is under LodScaleThreshold")]
    public bool IsLodScaleNormal;

    /// <summary>Number of other players the balancer reckons with. Without any the level stays 0, so in normal play the balancer does nothing.</summary>
    [FieldOffset(0x58)]
    [Source("1150530 copies CountedRemotePlayers here, or ForcedRemotePlayerCount if that is not negative; at 0 it keeps Level at 0")]
    public int RemotePlayerCount;

    /// <summary>Other players counted so far in this frame</summary>
    [FieldOffset(0x5C)]
    [Source("A4E8E0 raises it for each such character it updates; 1150530 takes the number over and clears it")]
    public int CountedRemotePlayers;

    /// <summary>Number of other players to reckon with instead of the counted one; -1 for none</summary>
    [FieldOffset(0x60)]
    [Source("1150530 uses it when it is not negative; debug menu text OverrideRemotePlayerNum, -1 to 5")]
    public int ForcedRemotePlayerCount;

    /// <summary>True to lower the work for the own player's character too, not only for others</summary>
    [FieldOffset(0x64)]
    [Source("11504B0 returns 0 for the own player while it is clear; debug menu text ApplyLocalPlayer")]
    public bool IsAppliedToLocalPlayer;
}
