using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::RngSpEffectEquipCtrl. Keeps the SpEffects of the equipped talismans</summary>
[GameClass("CS::RngSpEffectEquipCtrl", Vtable = 0x2A4EEA8, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct RngSpEffectEquipCtrl
{
    [FieldOffset(0x0)]
    public SpEffectEquipCtrl Base;

    /// <summary>The player's data, where the talisman slots are read</summary>
    [FieldOffset(0x28)]
    [Source("65E2E0 hands over PlayerIns+580; 4F30F0 reads the talisman slots from it")]
    public PlayerGameData* PlayerGameData;
}
