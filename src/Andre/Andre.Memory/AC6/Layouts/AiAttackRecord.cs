using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSAiThink points to at 0x3ADC. It has no vtable, so the game doesn't tell its name. One attack in the history of an AI.</summary>
[GameClass("CS::CSAiThink+3ADC", Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct AiAttackRecord
{
    [FieldOffset(0x0)]
    [Source("50DE60 compares it with the attack asked for")]
    public int AttackId;

    /// <summary>Seconds since the attack.</summary>
    [FieldOffset(0x4)]
    [Source("50E170 counts it up to 3600")]
    public float TimeSinceAttack;
}
