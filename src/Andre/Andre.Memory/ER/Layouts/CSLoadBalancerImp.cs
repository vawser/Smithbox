using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSLoadBalancerImp. Lowers the work done per frame in steps when the frame rate drops</summary>
[GameClass("CS::CSLoadBalancerImp", Vtable = 0x2BDF5E0, Size = 0x148)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x148)]
public unsafe struct CSLoadBalancerImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Frame rate the balancer judges by</summary>
    [FieldOffset(0x8)]
    [Source("copied from the flip manager each update; starts at 30")]
    public float CurrentFps;

    /// <summary>How long an effect takes to fade in or out, in seconds</summary>
    [FieldOffset(0xC)]
    [Source("6E4FD0 divides the frame time by it to move the fades; set to 0.5")]
    public float FadeTime;

    /// <summary>Slow frames in a row before the level rises</summary>
    [FieldOffset(0x10)]
    [Source("compared with SlowFrames; set to 5")]
    public uint RaiseFrames;

    /// <summary>Fast frames in a row before the level falls</summary>
    [FieldOffset(0x14)]
    [Source("compared with FastFrames; set to 20")]
    public uint LowerFrames;

    /// <summary>Frames to wait after the level fell</summary>
    [FieldOffset(0x18)]
    [Source("copied to WaitFrames when the level falls; set to 30")]
    public int WaitAfterLower;

    /// <summary>Frames to wait after the level rose</summary>
    [FieldOffset(0x1C)]
    [Source("copied to WaitFrames when the level rises; set to 10")]
    public int WaitAfterRaise;

    /// <summary>The level rises while the frame rate is under this</summary>
    [FieldOffset(0x28)]
    [Source("read from FpsLimits for the level")]
    public float LowerFps;

    /// <summary>The level falls while the frame rate is over this</summary>
    [FieldOffset(0x2C)]
    [Source("read from FpsLimits for the level")]
    public float UpperFps;

    /// <summary>True to let the balancer change the level</summary>
    [FieldOffset(0x30)]
    [Source("update tests it before changing the level")]
    public bool IsEnabled;

    /// <summary>Current load level, 0 to 20; higher does less work per frame</summary>
    [FieldOffset(0x34)]
    [Source("raised and lowered between 0 and 20; rows of LoadBalancerParam compare with it")]
    public int Level;

    /// <summary>Frames left before the level may change again</summary>
    [FieldOffset(0x38)]
    [Source("counted down before the level may change again")]
    public int WaitFrames;

    /// <summary>Slow frames in a row</summary>
    [FieldOffset(0x3C)]
    [Source("raised while CurrentFps is under LowerFps")]
    public uint SlowFrames;

    /// <summary>Fast frames in a row</summary>
    [FieldOffset(0x40)]
    [Source("raised while CurrentFps is over UpperFps")]
    public uint FastFrames;

    /// <summary>Level to use instead of the computed one; -1 for none</summary>
    [FieldOffset(0x44)]
    [Source("replaces Level when not negative")]
    public int ForcedLevel;

    /// <summary>Level from which character updates are skipped for overload</summary>
    [FieldOffset(0x48)]
    [Source("constructor pairs it with the name Chr Omission Update(Overload)")]
    public int OverloadThreshold;

    /// <summary>Name of the first effect</summary>
    [FieldOffset(0x50)]
    [Source("text Chr Omission Update(Overload)")]
    public nint OverloadName;

    /// <summary>How far the first effect is taken back: 1 while it is not in force, 0 while it is fully in force</summary>
    [FieldOffset(0x58)]
    [Source("E10C20 raises it by the frame time over FadeTime while Level is under the threshold and lowers it otherwise")]
    public float OverloadFade;

    /// <summary>True while the first effect is not in force</summary>
    [FieldOffset(0x5C)]
    [Source("E10C20 writes Level under the threshold")]
    public bool IsOverloadNormal;

    /// <summary>Level from which character updates are skipped more strongly</summary>
    [FieldOffset(0x60)]
    [Source("constructor pairs it with the name Chr Omission Update(Emergency)")]
    public int EmergencyThreshold;

    /// <summary>Name of the second effect</summary>
    [FieldOffset(0x68)]
    [Source("text Chr Omission Update(Emergency)")]
    public nint EmergencyName;

    /// <summary>How far the second effect is taken back: 1 while it is not in force, 0 while it is fully in force</summary>
    [FieldOffset(0x70)]
    [Source("E10C20 raises it by the frame time over FadeTime while Level is under the threshold and lowers it otherwise")]
    public float EmergencyFade;

    /// <summary>True while the second effect is not in force</summary>
    [FieldOffset(0x74)]
    [Source("E10C20 writes Level under the threshold")]
    public bool IsEmergencyNormal;

    /// <summary>Level from which frames are skipped</summary>
    [FieldOffset(0x78)]
    [Source("constructor pairs it with the name FrameSkip")]
    public int FrameSkipThreshold;

    /// <summary>Name of the third effect</summary>
    [FieldOffset(0x80)]
    [Source("text FrameSkip")]
    public nint FrameSkipName;

    /// <summary>How far the third effect is taken back: 1 while it is not in force, 0 while it is fully in force</summary>
    [FieldOffset(0x88)]
    [Source("E10C20 raises it by the frame time over FadeTime while Level is under the threshold and lowers it otherwise")]
    public float FrameSkipFade;

    /// <summary>True while the third effect is not in force</summary>
    [FieldOffset(0x8C)]
    [Source("E10C20 writes Level under the threshold")]
    public bool IsFrameSkipNormal;

    /// <summary>Lower and upper frame rate for each level, 0 to 20</summary>
    [FieldOffset(0x90)]
    [Source("constructor fills it with pairs like 29 and 30; indexed by Level")]
    public fixed float FpsLimits[42];
}
