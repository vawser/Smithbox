using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::RngSpEffectEquipCtrl. Keeps the SpEffects of the accessory slots (EquipParamAccessory), 5 slots</summary>
[GameClass("CS::RngSpEffectEquipCtrl", Vtable = 0x38394B0, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct RngSpEffectEquipCtrl
{
    [FieldOffset(0x0)]
    public SpEffectEquipCtrl Base;

    /// <summary>The player's data, where the accessory slots are read</summary>
    [FieldOffset(0x28)]
    [Source("B6EC00 hands over PlayerIns.PlayerGameData; 961D90 reads the accessory slots from it")]
    public PlayerGameData* PlayerGameData;
}
