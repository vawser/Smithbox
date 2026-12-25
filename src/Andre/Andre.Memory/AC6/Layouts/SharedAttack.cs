using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSWorldAiManagerImp points to at 0x4220C. It has no vtable, so the game doesn't tell its name. One attack that several AIs keep the time of together.</summary>
[GameClass("CS::CSWorldAiManagerImp+4220C", Size = 0x14)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x14)]
public unsafe struct SharedAttack
{
    /// <summary>Which characters share the attack.</summary>
    [FieldOffset(0x0)]
    [Source("50DEE3 compares it with the ID the character gives for its NpcParam")]
    public int GroupId;

    [FieldOffset(0x4)]
    [Source("50DEE7 compares it with the attack asked for")]
    public int AttackId;

    /// <summary>Seconds since one of the characters used the attack.</summary>
    [FieldOffset(0x8)]
    [Source("65B9E0 counts it up to 3600")]
    public float TimeSinceAttack;
}
