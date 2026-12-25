using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSAddAnimModule points to at 0x154. It has no vtable, so the game doesn't tell its name. Added animation for heavy parts</summary>
[GameClass("CS::CSAddAnimModule+154", Size = 0x1C)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1C)]
public unsafe struct CSHeavyWeightAnim
{
    /// <summary>The animation is playing.</summary>
    [FieldOffset(0x0)]
    [Source("76BC60 starts or stops the animation when the wanted state differs and stores the new one")]
    public bool IsPlaying;

    /// <summary>The animation is off for this update.</summary>
    [FieldOffset(0x10)]
    [Source("76BC60 doesn't play the animation while it is set and clears it at its end")]
    public bool IsBlocked;

    /// <summary>Time in seconds the animation takes to fade out.</summary>
    [FieldOffset(0x14)]
    [Source("76BC60 hands it to 3A52B0 when it stops the animation")]
    public float FadeOutTime;

    /// <summary>Time in seconds the animation takes to fade in.</summary>
    [FieldOffset(0x18)]
    [Source("76BC60 hands it to 3A5010 when it starts the animation")]
    public float FadeInTime;
}
