using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSAddAnimModule points to at 0x10. It has no vtable, so the game doesn't tell its name. An animation laid over the current one</summary>
[GameClass("CS::CSAddAnimModule+10", Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSAddAnimEntry
{
    /// <summary>Number of the added animation.</summary>
    [FieldOffset(0x10)]
    [Source("update 76A990 looks the request up with it")]
    public int AnimId;

    /// <summary>How strongly the animation shows.</summary>
    [FieldOffset(0x14)]
    [Source("update 76A990 takes it from the request; the animation ends when it is 0")]
    public float Weight;

    /// <summary>Time in seconds the animation takes to fade out.</summary>
    [FieldOffset(0x1C)]
    [Source("update 76A990 takes it from the request and hands it to 3A52B0 when the animation ends")]
    public float FadeOutTime;

    /// <summary>Which of the ten requests the animation comes from.</summary>
    [FieldOffset(0x24)]
    [Source("update 76A990 stores the number of the request; 76A8B0 looks the entry up by it")]
    public int RequestIndex;
}
