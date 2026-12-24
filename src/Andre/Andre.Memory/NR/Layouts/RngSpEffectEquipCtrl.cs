using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::RngSpEffectEquipCtrl. Keeps the SpEffects of the equipped talismans</summary>
[GameClass("CS::RngSpEffectEquipCtrl", Vtable = 0x2C1B540, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct RngSpEffectEquipCtrl
{
    [FieldOffset(0x0)]
    public SpEffectEquipCtrl Base;

    /// <summary>The player's equipment</summary>
    [FieldOffset(0x28)]
    [Source("672700 hands over PlayerIns+670, 500560 stores it")]
    public ChrAsm* Equipment;
}
