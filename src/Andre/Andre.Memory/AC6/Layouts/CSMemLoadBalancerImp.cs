using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSMemLoadBalancerImp. Lowers the distance of high resolution textures in steps when the video memory runs low</summary>
[GameClass("CS::CSMemLoadBalancerImp", Vtable = 0x3B3AF80, Size = 0x98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct CSMemLoadBalancerImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Free memory of the watched heap, in MB</summary>
    [FieldOffset(0x8)]
    [Source("16C79F0 stores the free size of the heap here each update, shifted down by 20 bits")]
    public ulong FreeMemory;

    /// <summary>Size of the watched heap, in MB</summary>
    [FieldOffset(0x10)]
    [Source("constructor 16C7630 asks the heap for its size, shifted down by 20 bits")]
    public ulong TotalMemory;

    /// <summary>Part of the heap that is free, 0 to 1</summary>
    [FieldOffset(0x18)]
    [Source("16C79F0 divides FreeMemory by TotalMemory")]
    public float FreeRatio;

    /// <summary>How long an effect takes to fade in or out, in seconds</summary>
    [FieldOffset(0x1C)]
    [Source("16C7C00 divides the frame time by it; constructor sets 0.5")]
    public float FadeTime;

    /// <summary>The level rises while the free part is under this</summary>
    [FieldOffset(0x20)]
    [Source("constructor 16C7630 sets 0.1; 16C79F0 compares FreeRatio with it")]
    public float LowFreeRatio;

    /// <summary>The level falls while the free part is over this</summary>
    [FieldOffset(0x24)]
    [Source("constructor 16C7630 sets 0.15; 16C79F0 compares FreeRatio with it")]
    public float HighFreeRatio;

    /// <summary>The level rises after more than this many frames in a row under LowFreeRatio</summary>
    [FieldOffset(0x28)]
    [Source("16C79F0 compares LowFreeFrames with it; set to 5")]
    public uint RaiseFrames;

    /// <summary>The level falls after more than this many frames in a row over HighFreeRatio</summary>
    [FieldOffset(0x2C)]
    [Source("16C79F0 compares HighFreeFrames with it; set to 20")]
    public uint LowerFrames;

    /// <summary>Frames to wait after the level fell</summary>
    [FieldOffset(0x30)]
    [Source("16C79F0 copies it to WaitFrames when the level falls; set to 30")]
    public int WaitAfterLower;

    /// <summary>Frames to wait after the level rose</summary>
    [FieldOffset(0x34)]
    [Source("16C79F0 copies it to WaitFrames when the level rises; set to 10")]
    public int WaitAfterRaise;

    /// <summary>True to let the balancer change the level at all times</summary>
    [FieldOffset(0x38)]
    [Source("16C79F0 sets Level to 0 when this and IsUpdateRequested are both clear; constructor clears it")]
    public bool IsEnabled;

    /// <summary>True to let the balancer change the level in this frame, even if IsEnabled is false; the world sets it each frame</summary>
    [FieldOffset(0x39)]
    [Source("B36570 stores the answer of B81E00 here each frame; 16C79F0 reads and clears it")]
    public bool IsUpdateRequested;

    /// <summary>Current load level, 0 to 3; higher shortens the texture distance</summary>
    [FieldOffset(0x3C)]
    [Source("16C79F0 raises and lowers it between 0 and 3")]
    public int Level;

    /// <summary>Frames left before the level may change again</summary>
    [FieldOffset(0x40)]
    [Source("16C79F0 counts it down and leaves the level alone meanwhile")]
    public int WaitFrames;

    /// <summary>Frames in a row with too little free memory</summary>
    [FieldOffset(0x44)]
    [Source("16C79F0 raises it while FreeRatio is under LowFreeRatio")]
    public uint LowFreeFrames;

    /// <summary>Frames in a row with enough free memory</summary>
    [FieldOffset(0x48)]
    [Source("16C79F0 raises it while FreeRatio is over HighFreeRatio")]
    public uint HighFreeFrames;

    /// <summary>Level to use instead of the computed one; -1 for none</summary>
    [FieldOffset(0x4C)]
    [Source("16C79F0 copies it to Level when it is not negative; constructor sets -1")]
    public int ForcedLevel;

    /// <summary>Level from which the first texture distance cut works</summary>
    [FieldOffset(0x50)]
    [Source("constructor 16C7630 sets 1 beside the name")]
    public int TexDistLv1Threshold;

    /// <summary>Name of the first cut</summary>
    [FieldOffset(0x58)]
    [Source("constructor 16C7630 stores the text HiResTexDistScale(Lv1)")]
    public nint TexDistLv1Name;

    /// <summary>How far the first cut is taken back: 1 while it is not in force, 0 while it is fully in force</summary>
    [FieldOffset(0x60)]
    [Source("16C7C00 raises it by the frame time over FadeTime while Level is under the threshold and lowers it otherwise")]
    public float TexDistLv1Fade;

    /// <summary>True while the first cut is not in force</summary>
    [FieldOffset(0x64)]
    [Source("constructor 16C7630 sets it beside the fade of 1; same part as in CSLoadBalancerImp, where 16C7390 writes Level under the threshold")]
    public bool IsTexDistLv1Normal;

    /// <summary>Level from which the second texture distance cut works</summary>
    [FieldOffset(0x68)]
    [Source("constructor 16C7630 sets 2 beside the name")]
    public int TexDistLv2Threshold;

    /// <summary>Name of the second cut</summary>
    [FieldOffset(0x70)]
    [Source("constructor 16C7630 stores the text HiResTexDistScale(Lv2)")]
    public nint TexDistLv2Name;

    /// <summary>How far the second cut is taken back: 1 while it is not in force, 0 while it is fully in force</summary>
    [FieldOffset(0x78)]
    [Source("constructor 16C7630 sets 1; faded like the first in 16C7C00")]
    public float TexDistLv2Fade;

    /// <summary>True while the second cut is not in force</summary>
    [FieldOffset(0x7C)]
    [Source("constructor 16C7630 sets it beside the fade of 1; same part as in CSLoadBalancerImp, where 16C7390 writes Level under the threshold")]
    public bool IsTexDistLv2Normal;

    /// <summary>Level from which the third texture distance cut works</summary>
    [FieldOffset(0x80)]
    [Source("constructor 16C7630 sets 3 beside the name")]
    public int TexDistLv3Threshold;

    /// <summary>Name of the third cut</summary>
    [FieldOffset(0x88)]
    [Source("constructor 16C7630 stores the text HiResTexDistScale(Lv3)")]
    public nint TexDistLv3Name;

    /// <summary>How far the third cut is taken back: 1 while it is not in force, 0 while it is fully in force</summary>
    [FieldOffset(0x90)]
    [Source("constructor 16C7630 sets 1; faded like the first in 16C7C00")]
    public float TexDistLv3Fade;

    /// <summary>True while the third cut is not in force</summary>
    [FieldOffset(0x94)]
    [Source("constructor 16C7630 sets it beside the fade of 1; same part as in CSLoadBalancerImp, where 16C7390 writes Level under the threshold")]
    public bool IsTexDistLv3Normal;
}
