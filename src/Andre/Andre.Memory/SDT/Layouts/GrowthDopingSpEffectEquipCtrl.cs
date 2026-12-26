using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::GrowthDopingSpEffectEquipCtrl. Keeps the effect that strengthens an enemy as the game goes on</summary>
[GameClass("NS_SPRJ::GrowthDopingSpEffectEquipCtrl", Vtable = 0x2A2E6E8, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct GrowthDopingSpEffectEquipCtrl
{
    [FieldOffset(0x0)]
    public SpEffectEquipCtrl Base;

    /// <summary>Holds the NpcParam ID and, at +8, the row</summary>
    [FieldOffset(0x28)]
    [Source("A14F90 gets it from the enemy's NpcParam call; A3E3F0 reads NpcParam.growthDopingSpEffectID through it")]
    public nint NpcParamHolder;
}
