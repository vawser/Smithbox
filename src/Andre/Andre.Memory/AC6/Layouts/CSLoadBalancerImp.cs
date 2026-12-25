using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSLoadBalancerImp. Lowers the work done per frame in steps when the frame rate drops</summary>
[GameClass("CS::CSLoadBalancerImp", Vtable = 0x3B3AA00, Size = 0x148)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x148)]
public unsafe struct CSLoadBalancerImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Frame rate the balancer judges by</summary>
    [FieldOffset(0x8)]
    [Source("16C6EE0 copies the average frame rate of the flip manager here; starts at 30")]
    public float CurrentFps;

    /// <summary>How long an effect takes to fade in or out, in seconds</summary>
    [FieldOffset(0xC)]
    [Source("16C7390 divides the frame time by it; constructor 6478D08 sets 0.5")]
    public float FadeTime;

    /// <summary>The level rises after more than this many slow frames in a row</summary>
    [FieldOffset(0x10)]
    [Source("16C6F37 compares SlowFrames with it; set to 5")]
    public uint RaiseFrames;

    /// <summary>The level falls after more than this many fast frames in a row</summary>
    [FieldOffset(0x14)]
    [Source("16C6F37 compares FastFrames with it; set to 20")]
    public uint LowerFrames;

    /// <summary>Frames to wait after the level fell</summary>
    [FieldOffset(0x18)]
    [Source("16C6F37 copies it to WaitFrames when the level falls; set to 30")]
    public int WaitAfterLower;

    /// <summary>Frames to wait after the level rose</summary>
    [FieldOffset(0x1C)]
    [Source("16C6F37 copies it to WaitFrames when the level rises; set to 10")]
    public int WaitAfterRaise;

    /// <summary>The level rises while the frame rate is under this</summary>
    [FieldOffset(0x28)]
    [Source("16C6F37 reads it from FpsLimits for the level")]
    public float LowerFps;

    /// <summary>The level falls while the frame rate is over this</summary>
    [FieldOffset(0x2C)]
    [Source("16C6F37 reads it from FpsLimits for the level")]
    public float UpperFps;

    /// <summary>Current load level, 0 to 20; higher does less work per frame</summary>
    [FieldOffset(0x30)]
    [Source("16C6F37 raises and lowers it between 0 and 20")]
    public int Level;

    /// <summary>Frames left before the level may change again</summary>
    [FieldOffset(0x34)]
    [Source("602D60 counts it down and leaves the level alone meanwhile")]
    public int WaitFrames;

    /// <summary>Slow frames in a row</summary>
    [FieldOffset(0x38)]
    [Source("16C6F37 raises it while CurrentFps is under LowerFps")]
    public uint SlowFrames;

    /// <summary>Fast frames in a row</summary>
    [FieldOffset(0x3C)]
    [Source("16C6F37 raises it while CurrentFps is over UpperFps")]
    public uint FastFrames;

    /// <summary>Level to use instead of the computed one; -1 for none</summary>
    [FieldOffset(0x40)]
    [Source("16C6F37 copies it to Level when it is not negative")]
    public int ForcedLevel;

    /// <summary>Level from which the first effect works, Chr Omission Update(Overload)</summary>
    [FieldOffset(0x48)]
    [Source("constructor 6478D08 sets 1; 16C7390 compares Level with it")]
    public int OverloadThreshold;

    /// <summary>Name of the first effect</summary>
    [FieldOffset(0x50)]
    [Source("constructor 6478D08 stores the text Chr Omission Update(Overload)")]
    public nint OverloadName;

    /// <summary>How far the first effect is taken back: 1 while it is not in force, 0 while it is fully in force</summary>
    [FieldOffset(0x58)]
    [Source("16C7390 raises it by the frame time over FadeTime while Level is under the threshold and lowers it otherwise")]
    public float OverloadFade;

    /// <summary>True while the first effect is not in force</summary>
    [FieldOffset(0x5C)]
    [Source("16C7390 writes Level under the threshold")]
    public bool IsOverloadNormal;

    /// <summary>Level from which the second effect works, Chr Omission Update(Emergency)</summary>
    [FieldOffset(0x60)]
    [Source("constructor 6478D08 sets 2; 16C7390 compares Level with it")]
    public int EmergencyThreshold;

    /// <summary>Name of the second effect</summary>
    [FieldOffset(0x68)]
    [Source("constructor 6478D08 stores the text Chr Omission Update(Emergency)")]
    public nint EmergencyName;

    /// <summary>How far the second effect is taken back: 1 while it is not in force, 0 while it is fully in force</summary>
    [FieldOffset(0x70)]
    [Source("16C7390 raises it by the frame time over FadeTime while Level is under the threshold and lowers it otherwise")]
    public float EmergencyFade;

    /// <summary>True while the second effect is not in force</summary>
    [FieldOffset(0x74)]
    [Source("16C7390 writes Level under the threshold")]
    public bool IsEmergencyNormal;

    /// <summary>Level from which the third effect works, FrameSkip</summary>
    [FieldOffset(0x78)]
    [Source("constructor 6478D08 sets 3; 16C7390 compares Level with it")]
    public int FrameSkipThreshold;

    /// <summary>Name of the third effect</summary>
    [FieldOffset(0x80)]
    [Source("constructor 6478D08 stores the text FrameSkip")]
    public nint FrameSkipName;

    /// <summary>How far the third effect is taken back: 1 while it is not in force, 0 while it is fully in force</summary>
    [FieldOffset(0x88)]
    [Source("16C7390 raises it by the frame time over FadeTime while Level is under the threshold and lowers it otherwise")]
    public float FrameSkipFade;

    /// <summary>True while the third effect is not in force</summary>
    [FieldOffset(0x8C)]
    [Source("16C7390 writes Level under the threshold")]
    public bool IsFrameSkipNormal;

    /// <summary>Lower and upper frame rate for each level, 0 to 20</summary>
    [FieldOffset(0x90)]
    [Source("constructor 16C6AD1 fills it from tables; 16C6F37 reads the pair of Level")]
    public fixed float FpsLimits[42];

    /// <summary>Number of characters updated in the last frame, or ForcedChrCount</summary>
    [FieldOffset(0x138)]
    [Source("16C6EE0 copies UpdatedChrCount or ForcedChrCount here once per frame")]
    public int LastUpdatedChrCount;

    /// <summary>Characters counted by the character update in this frame</summary>
    [FieldOffset(0x13C)]
    [Source("the character update 986F60 raises it through 16C6C60; 16C6EE0 clears it each frame")]
    public int UpdatedChrCount;

    /// <summary>Count to use instead of the real one; negative for none</summary>
    [FieldOffset(0x140)]
    [Source("16C6EE0 uses it instead of UpdatedChrCount when it is not negative")]
    public int ForcedChrCount;
}
