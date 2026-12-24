using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSMemLoadBalancerImp. Its size isn't known: the struct ends at the last field found. Lowers the distance of high resolution textures in steps when the video memory runs low</summary>
[GameClass("CS::CSMemLoadBalancerImp", Vtable = 0x2CC56C8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xAD)]
public unsafe struct CSMemLoadBalancerImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Free memory of the watched heap, in MB</summary>
    [FieldOffset(0x8)]
    [Source("update F523A0 stores a heap query shifted down by 20 bits")]
    public ulong FreeMemory;

    /// <summary>Size of the watched heap, in MB</summary>
    [FieldOffset(0x10)]
    [Source("constructor F52040 stores the heap query shifted down by 20 bits")]
    public ulong TotalMemory;

    /// <summary>Part of the heap that is free, 0 to 1</summary>
    [FieldOffset(0x18)]
    [Source("F523A0 divides FreeMemory by TotalMemory")]
    public float FreeRatio;

    /// <summary>How long an effect takes to fade in or out, in seconds</summary>
    [FieldOffset(0x1C)]
    [Source("F524D0 divides the frame time by it to move the fades; set to 0.5")]
    public float FadeTime;

    /// <summary>The level rises while the free part is under this</summary>
    [FieldOffset(0x20)]
    [Source("F523A0 counts towards a higher level while FreeRatio is under it; set to 0.15")]
    public float LowFreeRatio;

    /// <summary>The level falls while the free part is over this</summary>
    [FieldOffset(0x24)]
    [Source("F523A0 counts towards a lower level while FreeRatio is over it; set to 0.2")]
    public float HighFreeRatio;

    /// <summary>Frames in a row under LowFreeRatio before the level rises</summary>
    [FieldOffset(0x28)]
    [Source("F523A0 compares it with LowFreeFrames; set to 5")]
    public uint RaiseFrames;

    /// <summary>Frames in a row over HighFreeRatio before the level falls</summary>
    [FieldOffset(0x2C)]
    [Source("update code at 212F4BF compares it with HighFreeFrames; set to 20")]
    public uint LowerFrames;

    /// <summary>Frames to wait after the level fell</summary>
    [FieldOffset(0x30)]
    [Source("F524B0 copies it to WaitFrames when the level falls; set to 30")]
    public int WaitAfterLower;

    /// <summary>Frames to wait after the level rose</summary>
    [FieldOffset(0x34)]
    [Source("F52484 copies it to WaitFrames when the level rises; set to 10")]
    public int WaitAfterRaise;

    /// <summary>True to let the balancer change the level</summary>
    [FieldOffset(0x38)]
    [Source("constructor F52040 takes it from the setting Performance.IsEnableLoadBalancer_Memory; F523A0 tests it")]
    public bool IsEnabled;

    /// <summary>True to let the balancer change the level even if IsEnabled is false</summary>
    [FieldOffset(0x39)]
    [Source("F523A0 keeps Level at 0 only if both IsEnabled and this are clear")]
    public bool AlwaysUpdate;

    /// <summary>True if a block and an area of the world are loaded; the balancer no longer looks at it</summary>
    [FieldOffset(0x3A)]
    [Source("636A70 sets it from the test for loaded blocks and areas (69A6D0); update F523A0 does not read it")]
    public bool IsWorldLoaded;

    /// <summary>Current load level, 0 to 4; higher shortens the texture distance</summary>
    [FieldOffset(0x3C)]
    [Source("F523A0 raises and lowers it between 0 and 4; F524D0 compares it with the threshold of each effect")]
    public int Level;

    /// <summary>Frames left before the level may change again</summary>
    [FieldOffset(0x40)]
    [Source("F523A0 counts it down before the level may change again")]
    public int WaitFrames;

    /// <summary>Frames in a row with too little free memory</summary>
    [FieldOffset(0x44)]
    [Source("F523A0 raises it while FreeRatio is under LowFreeRatio")]
    public uint LowFreeFrames;

    /// <summary>Frames in a row with enough free memory</summary>
    [FieldOffset(0x48)]
    [Source("update code at 1FB6138 raises it while FreeRatio is over HighFreeRatio")]
    public uint HighFreeFrames;

    /// <summary>Level to use instead of the computed one; -1 for none</summary>
    [FieldOffset(0x4C)]
    [Source("F523A0 copies it to Level when it is not negative; starts at -1")]
    public int ForcedLevel;

    /// <summary>Level from which the first texture distance cut works</summary>
    [FieldOffset(0x50)]
    [Source("constructor F52040 sets it to 1 beside the name HiResTexDistScale(Lv1)")]
    public int TexDistLv1Threshold;

    /// <summary>Name of the first cut</summary>
    [FieldOffset(0x58)]
    [Source("constructor F52040 stores the text HiResTexDistScale(Lv1)")]
    public nint TexDistLv1Name;

    /// <summary>How far the first cut is taken back: 1 while it is not in force, 0 while it is fully in force</summary>
    [FieldOffset(0x60)]
    [Source("F524D0 raises it while Level is under the threshold and lowers it otherwise")]
    public float TexDistLv1Fade;

    /// <summary>True while the first cut is not in force</summary>
    [FieldOffset(0x64)]
    [Source("F524D0 writes Level under the threshold")]
    public bool IsTexDistLv1Normal;

    /// <summary>Level from which the second texture distance cut works</summary>
    [FieldOffset(0x68)]
    [Source("constructor F52040 sets it to 2 beside the name HiResTexDistScale(Lv2)")]
    public int TexDistLv2Threshold;

    /// <summary>Name of the second cut</summary>
    [FieldOffset(0x70)]
    [Source("constructor F52040 stores the text HiResTexDistScale(Lv2)")]
    public nint TexDistLv2Name;

    /// <summary>How far the second cut is taken back: 1 while it is not in force, 0 while it is fully in force</summary>
    [FieldOffset(0x78)]
    [Source("F524D0 raises it while Level is under the threshold and lowers it otherwise")]
    public float TexDistLv2Fade;

    /// <summary>True while the second cut is not in force</summary>
    [FieldOffset(0x7C)]
    [Source("F524D0 writes Level under the threshold")]
    public bool IsTexDistLv2Normal;

    /// <summary>Level from which the third texture distance cut works</summary>
    [FieldOffset(0x80)]
    [Source("constructor F52040 sets it to 3 beside the name HiResTexDistScale(Lv3)")]
    public int TexDistLv3Threshold;

    /// <summary>Name of the third cut</summary>
    [FieldOffset(0x88)]
    [Source("constructor F52040 stores the text HiResTexDistScale(Lv3)")]
    public nint TexDistLv3Name;

    /// <summary>How far the third cut is taken back: 1 while it is not in force, 0 while it is fully in force</summary>
    [FieldOffset(0x90)]
    [Source("F524D0 raises it while Level is under the threshold and lowers it otherwise")]
    public float TexDistLv3Fade;

    /// <summary>True while the third cut is not in force</summary>
    [FieldOffset(0x94)]
    [Source("F524D0 writes Level under the threshold")]
    public bool IsTexDistLv3Normal;

    /// <summary>Level from which the fourth texture distance cut works</summary>
    [FieldOffset(0x98)]
    [Source("constructor F52040 sets it to 4 beside the name HiResTexDistScale(Lv4)")]
    public int TexDistLv4Threshold;

    /// <summary>Name of the fourth cut</summary>
    [FieldOffset(0xA0)]
    [Source("constructor F52040 stores the text HiResTexDistScale(Lv4)")]
    public nint TexDistLv4Name;

    /// <summary>How far the fourth cut is taken back: 1 while it is not in force, 0 while it is fully in force</summary>
    [FieldOffset(0xA8)]
    [Source("F524D0 raises it while Level is under the threshold and lowers it otherwise")]
    public float TexDistLv4Fade;

    /// <summary>True while the fourth cut is not in force</summary>
    [FieldOffset(0xAC)]
    [Source("F524D0 writes Level under the threshold")]
    public bool IsTexDistLv4Normal;
}
