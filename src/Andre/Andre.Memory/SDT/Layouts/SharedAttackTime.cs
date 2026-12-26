using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjWorldAiManagerImp points to at 0x1FEC. It has no vtable, so the game doesn't tell its name. Time since an attack, shared by characters of the same kind.</summary>
[GameClass("NS_SPRJ::SprjWorldAiManagerImp+1FEC", Size = 0x14)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x14)]
public unsafe struct SharedAttackTime
{
    [FieldOffset(0x0)]
    [Source("5A0D40 compares it with the NpcParam ID divided by 10000 (10C6490)")]
    public int CharacterModel;

    [FieldOffset(0x4)]
    [Source("5A0D40 compares it with the attack asked for by AI Lua GetAttackPassedTime")]
    public int AttackId;

    /// <summary>Seconds since the attack.</summary>
    [FieldOffset(0x8)]
    [Source("AI Lua GetAttackPassedTime returns it, 64D190 counts it up to at most 3600")]
    public float PassedTime;

    /// <summary>Seconds the attack may not be used again.</summary>
    [FieldOffset(0xC)]
    [Source("AI Lua GetRemainingAttackCoolTime returns it minus PassedTime")]
    public float CoolTime;

    [FieldOffset(0x10)]
    [Source("AI Lua IsFinishAttackCoolTime answers yes without looking at the times when it is off")]
    public bool HasCoolTime;
}
