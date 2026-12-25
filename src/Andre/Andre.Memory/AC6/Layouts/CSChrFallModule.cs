using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrFallModule. Tells whether the character is falling and handles death by falling</summary>
[GameClass("CS::CSChrFallModule", Vtable = 0x3817850, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSChrFallModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>The current animation doesn't count as falling.</summary>
    [FieldOffset(0x11)]
    [Source("time act event 0 type 51 sets it, 88E560 then answers that the character isn't falling")]
    public bool IsFallingDisabled;

    /// <summary>The character has already taken the damage of a deadly fall.</summary>
    [FieldOffset(0x12)]
    [Source("inferred: 88E0B0 deals the damage of a deadly fall once and sets it; it does nothing while it is set")]
    public bool HasFallDeathStarted;

    /// <summary>HP the character had when it fell to its death.</summary>
    [FieldOffset(0x18)]
    [Source("inferred: 88E0B0 copies Hp of the data module into it right before it deals the damage of the deadly fall")]
    public int HpBeforeFallDeath;
}
