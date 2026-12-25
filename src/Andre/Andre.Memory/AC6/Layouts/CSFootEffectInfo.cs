using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSChrFootEffectModule points to at 0x18. It has no vtable, so the game doesn't tell its name. State of one foot</summary>
[GameClass("CS::CSChrFootEffectModule+18", Size = 0x150)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x150)]
public unsafe struct CSFootEffectInfo
{
    /// <summary>Seconds since the foot made its last effect.</summary>
    [FieldOffset(0x38)]
    [Source("debug text of 890950 calls it m_effectElapsedTime")]
    public float EffectElapsedTime;

    /// <summary>The check below the foot hits the ground.</summary>
    [FieldOffset(0x41)]
    [Source("debug text of 890950 calls it m_isHitGround")]
    public bool IsHitGround;

    /// <summary>The foot is on the ground.</summary>
    [FieldOffset(0x42)]
    [Source("debug text of 890950 calls it m_isGround")]
    public bool IsGround;

    /// <summary>The foot slides.</summary>
    [FieldOffset(0x43)]
    [Source("debug text of 890950 calls it m_isSlip")]
    public bool IsSlip;

    /// <summary>This is the first step.</summary>
    [FieldOffset(0x44)]
    [Source("debug text of 890950 calls it m_isFirstStep")]
    public bool IsFirstStep;

    /// <summary>The foot walks.</summary>
    [FieldOffset(0x45)]
    [Source("debug text of 890950 calls it m_isWalk")]
    public bool IsWalk;

    /// <summary>The effect of this step was made.</summary>
    [FieldOffset(0x46)]
    [Source("debug text of 890950 calls it m_isCreatedEffect")]
    public bool IsCreatedEffect;

    /// <summary>Debug: the step came from the animation.</summary>
    [FieldOffset(0x148)]
    [Source("debug text of 890950 calls it m_dbgIsActFootStep")]
    public bool DebugIsActFootStep;
}
