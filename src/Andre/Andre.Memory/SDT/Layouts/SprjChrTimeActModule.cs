using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjChrTimeActModule. Animations whose time act events are being played</summary>
[GameClass("NS_SPRJ::SprjChrTimeActModule", Vtable = 0x2A7B4D0, Size = 0x108)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x108)]
public unsafe struct SprjChrTimeActModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Time act file of the character.</summary>
    [FieldOffset(0x10)]
    [Source("B5C580 looks the animation up in it (98ED70)")]
    public nint TimeActResource;

    /// <summary>Plays the events of one animation.</summary>
    [FieldOffset(0x18)]
    [Source("B5C580 and B5C730 give it the animation and let it play the events")]
    public SprjChrTaeAnimEvent* AnimEvent;

    /// <summary>Ring of 10 animations of 20 bytes each: animation ID (int), time of the frame before, current time and length of the animation (floats, seconds), and an int kept from an earlier entry of the same animation.</summary>
    [FieldOffset(0x20)]
    [Source("B5C580 writes entry AnimWriteIndex, B5C730 plays the entries up to it")]
    public fixed byte AnimQueue[200];

    /// <summary>Next free entry of AnimQueue; the entry before it is the latest animation.</summary>
    [FieldOffset(0xE8)]
    [Source("B5C580 adds an animation there")]
    public int AnimWriteIndex;

    /// <summary>Next entry of AnimQueue to play.</summary>
    [FieldOffset(0xEC)]
    [Source("B5BEF0 moves it up to AnimWriteIndex")]
    public int AnimReadIndex;

    /// <summary>First entry of the update before.</summary>
    [FieldOffset(0xF0)]
    [Source("B5BEF0 copies AnimReadIndex into it; B5C580 looks for the same animation from there")]
    public int PreviousAnimReadIndex;

    /// <summary>Special blend asked for the next animation; -1 none.</summary>
    [FieldOffset(0xF4)]
    [Source("HKS act 2020 SetSpecialInterpolation (B5C910); B5C850 sets -1")]
    public int SpecialBlend;

    /// <summary>Animation whose events are being played; -1 none.</summary>
    [FieldOffset(0xF8)]
    [Source("B5C580 and B5C730 store the animation being played; time act events print it")]
    public int CurrentAnimId;

    /// <summary>Debug: prints the played animations.</summary>
    [FieldOffset(0x104)]
    [Source("debug text \"ログ出力\" (B5C2D0)")]
    public bool LogsOutput;
}
