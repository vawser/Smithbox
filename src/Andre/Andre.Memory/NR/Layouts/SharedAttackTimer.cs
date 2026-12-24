using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSWorldAiManagerImp points to at 0x28CC. It has no vtable, so the game doesn't tell its name. One attack of one character model.</summary>
[GameClass("CS::CSWorldAiManagerImp+28CC", Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct SharedAttackTimer
{
    /// <summary>Model number of the character, as in c0000.</summary>
    [FieldOffset(0x0)]
    [Source("26BC60 compares it with the model number it takes from the NpcParam ID")]
    public int CharacterModel;

    [FieldOffset(0x4)]
    [Source("26BC60 compares it with the attack asked for")]
    public int AttackId;

    /// <summary>Seconds since a character with this model did the attack.</summary>
    [FieldOffset(0x8)]
    [Source("2BBA70 returns it")]
    public float TimeSinceAttack;

    /// <summary>Cooldown of the attack in seconds.</summary>
    [FieldOffset(0xC)]
    [Source("2BE5D0 compares TimeSinceAttack with it")]
    public float CooldownTime;
}
