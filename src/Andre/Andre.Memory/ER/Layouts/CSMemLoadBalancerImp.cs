using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSMemLoadBalancerImp. Lowers the distance of high resolution textures in steps when the video memory runs low</summary>
[GameClass("CS::CSMemLoadBalancerImp", Vtable = 0x2BDF908, Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct CSMemLoadBalancerImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Free memory of the watched heap, in MB</summary>
    [FieldOffset(0x8)]
    [Source("heap query shifted down by 20 bits each update")]
    public ulong FreeMemory;

    /// <summary>Size of the watched heap, in MB</summary>
    [FieldOffset(0x10)]
    [Source("heap query shifted down by 20 bits in the constructor")]
    public ulong TotalMemory;

    /// <summary>Part of the heap that is free, 0 to 1</summary>
    [FieldOffset(0x18)]
    [Source("FreeMemory divided by TotalMemory")]
    public float FreeRatio;

    /// <summary>How long an effect takes to fade in or out, in seconds</summary>
    [FieldOffset(0x1C)]
    [Source("6E4FD0 divides the frame time by it to move the fades; set to 0.5")]
    public float FadeTime;

    /// <summary>The level rises while the free part is under this</summary>
    [FieldOffset(0x20)]
    [Source("FreeRatio under it counts towards a higher level; set to 0.1")]
    public float LowFreeRatio;

    /// <summary>The level falls while the free part is over this</summary>
    [FieldOffset(0x24)]
    [Source("FreeRatio over it counts towards a lower level; set to 0.15")]
    public float HighFreeRatio;

    /// <summary>Frames in a row under LowFreeRatio before the level rises</summary>
    [FieldOffset(0x28)]
    [Source("compared with LowFreeFrames; set to 5")]
    public uint RaiseFrames;

    /// <summary>Frames in a row over HighFreeRatio before the level falls</summary>
    [FieldOffset(0x2C)]
    [Source("compared with HighFreeFrames; set to 20")]
    public uint LowerFrames;

    /// <summary>Frames to wait after the level fell</summary>
    [FieldOffset(0x30)]
    [Source("copied to WaitFrames when the level falls; set to 30")]
    public int WaitAfterLower;

    /// <summary>Frames to wait after the level rose</summary>
    [FieldOffset(0x34)]
    [Source("copied to WaitFrames when the level rises; set to 10")]
    public int WaitAfterRaise;

    /// <summary>True to let the balancer change the level</summary>
    [FieldOffset(0x38)]
    [Source("update tests it with IsWorldLoaded")]
    public bool IsEnabled;

    /// <summary>True to update even when disabled or no world is loaded</summary>
    [FieldOffset(0x39)]
    [Source("update runs when it is set, whatever the other two hold")]
    public bool AlwaysUpdate;

    /// <summary>True in frames where a block and an area of the world are loaded</summary>
    [FieldOffset(0x3A)]
    [Source("set each frame from the test for loaded blocks and areas, cleared after the update")]
    public bool IsWorldLoaded;

    /// <summary>Current load level, 0 to 4; higher shortens the texture distance</summary>
    [FieldOffset(0x3C)]
    [Source("raised and lowered between 0 and 4; compared with the threshold of each effect")]
    public int Level;

    /// <summary>Frames left before the level may change again</summary>
    [FieldOffset(0x40)]
    [Source("counted down before the level may change again")]
    public int WaitFrames;

    /// <summary>Frames in a row with too little free memory</summary>
    [FieldOffset(0x44)]
    [Source("raised while FreeRatio is under LowFreeRatio")]
    public uint LowFreeFrames;

    /// <summary>Frames in a row with enough free memory</summary>
    [FieldOffset(0x48)]
    [Source("raised while FreeRatio is over HighFreeRatio")]
    public uint HighFreeFrames;

    /// <summary>Level to use instead of the computed one; -1 for none</summary>
    [FieldOffset(0x4C)]
    [Source("replaces Level when not negative")]
    public int ForcedLevel;

    /// <summary>Level from which the first texture distance cut works</summary>
    [FieldOffset(0x50)]
    [Source("constructor pairs it with the name HiResTexDistScale(Lv1)")]
    public int TexDistLv1Threshold;

    /// <summary>Name of the first cut</summary>
    [FieldOffset(0x58)]
    [Source("text HiResTexDistScale(Lv1)")]
    public nint TexDistLv1Name;

    /// <summary>How far the first cut is taken back: 1 while it is not in force, 0 while it is fully in force</summary>
    [FieldOffset(0x60)]
    [Source("E11350 raises it by the frame time over FadeTime while Level is under the threshold and lowers it otherwise")]
    public float TexDistLv1Fade;

    /// <summary>True while the first cut is not in force</summary>
    [FieldOffset(0x64)]
    [Source("written as Level under the threshold")]
    public bool IsTexDistLv1Normal;

    /// <summary>Level from which the second texture distance cut works</summary>
    [FieldOffset(0x68)]
    [Source("constructor pairs it with the name HiResTexDistScale(Lv2)")]
    public int TexDistLv2Threshold;

    /// <summary>Name of the second cut</summary>
    [FieldOffset(0x70)]
    [Source("text HiResTexDistScale(Lv2)")]
    public nint TexDistLv2Name;

    /// <summary>How far the second cut is taken back: 1 while it is not in force, 0 while it is fully in force</summary>
    [FieldOffset(0x78)]
    [Source("E11350 raises it by the frame time over FadeTime while Level is under the threshold and lowers it otherwise")]
    public float TexDistLv2Fade;

    /// <summary>True while the second cut is not in force</summary>
    [FieldOffset(0x7C)]
    [Source("written as Level under the threshold")]
    public bool IsTexDistLv2Normal;

    /// <summary>Level from which the third texture distance cut works</summary>
    [FieldOffset(0x80)]
    [Source("constructor pairs it with the name HiResTexDistScale(Lv3)")]
    public int TexDistLv3Threshold;

    /// <summary>Name of the third cut</summary>
    [FieldOffset(0x88)]
    [Source("text HiResTexDistScale(Lv3)")]
    public nint TexDistLv3Name;

    /// <summary>How far the third cut is taken back: 1 while it is not in force, 0 while it is fully in force</summary>
    [FieldOffset(0x90)]
    [Source("E11350 raises it by the frame time over FadeTime while Level is under the threshold and lowers it otherwise")]
    public float TexDistLv3Fade;

    /// <summary>True while the third cut is not in force</summary>
    [FieldOffset(0x94)]
    [Source("written as Level under the threshold")]
    public bool IsTexDistLv3Normal;

    /// <summary>Level from which the fourth texture distance cut works</summary>
    [FieldOffset(0x98)]
    [Source("constructor pairs it with the name HiResTexDistScale(Lv4)")]
    public int TexDistLv4Threshold;

    /// <summary>Name of the fourth cut</summary>
    [FieldOffset(0xA0)]
    [Source("text HiResTexDistScale(Lv4)")]
    public nint TexDistLv4Name;

    /// <summary>How far the fourth cut is taken back: 1 while it is not in force, 0 while it is fully in force</summary>
    [FieldOffset(0xA8)]
    [Source("E11350 raises it by the frame time over FadeTime while Level is under the threshold and lowers it otherwise")]
    public float TexDistLv4Fade;

    /// <summary>True while the fourth cut is not in force</summary>
    [FieldOffset(0xAC)]
    [Source("written as Level under the threshold")]
    public bool IsTexDistLv4Normal;
}
