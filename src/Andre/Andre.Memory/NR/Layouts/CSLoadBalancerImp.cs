using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSLoadBalancerImp. Lowers the work done per frame in steps when the frame rate drops</summary>
[GameClass("CS::CSLoadBalancerImp", Vtable = 0x2CC5440, Size = 0x120)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x120)]
public unsafe struct CSLoadBalancerImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Frame rate the balancer judges by</summary>
    [FieldOffset(0x8)]
    [Source("F51DC0 copies it from the flip manager each update; starts at 30")]
    public float CurrentFps;

    /// <summary>How long an effect takes to fade in or out, in seconds</summary>
    [FieldOffset(0xC)]
    [Source("F51ED0 divides the frame time by it to move the fades; set to 0.5")]
    public float FadeTime;

    /// <summary>Slow frames in a row before the level rises</summary>
    [FieldOffset(0x10)]
    [Source("F51E53 compares it with SlowFrames; set to 5")]
    public uint RaiseFrames;

    /// <summary>Fast frames in a row before the level falls</summary>
    [FieldOffset(0x14)]
    [Source("F51E92 compares it with FastFrames; set to 20")]
    public uint LowerFrames;

    /// <summary>Frames to wait after the level fell</summary>
    [FieldOffset(0x18)]
    [Source("update code at 32DA7C copies it to WaitFrames when the level falls; set to 30")]
    public int WaitAfterLower;

    /// <summary>Frames to wait after the level rose</summary>
    [FieldOffset(0x1C)]
    [Source("F51E76 copies it to WaitFrames when the level rises; set to 10")]
    public int WaitAfterRaise;

    /// <summary>The level rises while the frame rate is under this</summary>
    [FieldOffset(0x28)]
    [Source("F51E2D reads it from FpsLimits for the level")]
    public float LowerFps;

    /// <summary>The level falls while the frame rate is over this</summary>
    [FieldOffset(0x2C)]
    [Source("F51E3C reads it from FpsLimits for the level")]
    public float UpperFps;

    /// <summary>True to let the balancer change the level</summary>
    [FieldOffset(0x30)]
    [Source("F51DC0 sets Level to 0 and stops if it is clear")]
    public bool IsEnabled;

    /// <summary>Current load level, 0 to 20; higher does less work per frame</summary>
    [FieldOffset(0x34)]
    [Source("the update at F51E21 raises and lowers it between 0 and 20; F51ED0 compares it with the thresholds")]
    public int Level;

    /// <summary>Frames left before the level may change again</summary>
    [FieldOffset(0x38)]
    [Source("F51DC0 counts it down before the level may change again")]
    public int WaitFrames;

    /// <summary>Slow frames in a row</summary>
    [FieldOffset(0x3C)]
    [Source("F51E4A raises it while CurrentFps is under LowerFps")]
    public uint SlowFrames;

    /// <summary>Fast frames in a row</summary>
    [FieldOffset(0x40)]
    [Source("F51E8C raises it while CurrentFps is over UpperFps")]
    public uint FastFrames;

    /// <summary>Level to use instead of the computed one; -1 for none</summary>
    [FieldOffset(0x44)]
    [Source("F51E11 writes it to Level; the constructor sets it to -1")]
    public int ForcedLevel;

    /// <summary>Level from which character updates are skipped for overload</summary>
    [FieldOffset(0x48)]
    [Source("constructor code at 70A2010 sets it to 1 beside the name Chr Omission Update(Overload)")]
    public int OverloadThreshold;

    /// <summary>Name of the first effect</summary>
    [FieldOffset(0x50)]
    [Source("constructor code at 70A2010 stores the text Chr Omission Update(Overload)")]
    public nint OverloadName;

    /// <summary>How far the first effect is taken back: 1 while it is not in force, 0 while it is fully in force</summary>
    [FieldOffset(0x58)]
    [Source("F51ED0 raises it while Level is under the threshold and lowers it otherwise")]
    public float OverloadFade;

    /// <summary>True while the first effect is not in force</summary>
    [FieldOffset(0x5C)]
    [Source("F51ED0 writes Level under the threshold")]
    public bool IsOverloadNormal;

    /// <summary>Level from which character updates are skipped more strongly</summary>
    [FieldOffset(0x60)]
    [Source("constructor code at 70A2010 sets it to 2 beside the name Chr Omission Update(Emergency)")]
    public int EmergencyThreshold;

    /// <summary>Name of the second effect</summary>
    [FieldOffset(0x68)]
    [Source("constructor code at 70A2010 stores the text Chr Omission Update(Emergency)")]
    public nint EmergencyName;

    /// <summary>How far the second effect is taken back: 1 while it is not in force, 0 while it is fully in force</summary>
    [FieldOffset(0x70)]
    [Source("F51ED0 raises it while Level is under the threshold and lowers it otherwise")]
    public float EmergencyFade;

    /// <summary>True while the second effect is not in force</summary>
    [FieldOffset(0x74)]
    [Source("F51ED0 writes Level under the threshold")]
    public bool IsEmergencyNormal;

    /// <summary>Lower and upper frame rate for each level, 0 to 20</summary>
    [FieldOffset(0x78)]
    [Source("constructor code at 6C3E1F6 fills it with pairs like 29 and 30; F51E21 indexes it by Level")]
    public fixed float FpsLimits[42];
}
