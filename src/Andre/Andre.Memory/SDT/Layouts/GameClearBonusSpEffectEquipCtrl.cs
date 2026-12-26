using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::GameClearBonusSpEffectEquipCtrl. Keeps the NG+ effect that NpcParam gives an enemy</summary>
[GameClass("NS_SPRJ::GameClearBonusSpEffectEquipCtrl", Vtable = 0x2A2E6A8, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct GameClearBonusSpEffectEquipCtrl
{
    [FieldOffset(0x0)]
    public SpEffectEquipCtrl Base;

    /// <summary>Holds the NpcParam ID and, at +8, the row</summary>
    [FieldOffset(0x28)]
    [Source("A14F90 gets it from the enemy's NpcParam call; A3E3A0 reads the row's NG+ effect through it")]
    public nint NpcParamHolder;
}
