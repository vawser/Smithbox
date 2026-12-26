using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::PlayerAttackGrowthSpEffectCtrl. Keeps the effect that gives the player their Attack Power</summary>
[GameClass("NS_SPRJ::PlayerAttackGrowthSpEffectCtrl", Vtable = 0x2A2E628, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct PlayerAttackGrowthSpEffectCtrl
{
    [FieldOffset(0x0)]
    public SpEffectEquipCtrl Base;

    /// <summary>The player's data, where Attack Power is read</summary>
    [FieldOffset(0x28)]
    [Source("A32790 hands over PlayerIns+2000; A3E500 adds its +48, the attack power, to effect ID 160000")]
    public PlayerGameData* PlayerGameData;
}
