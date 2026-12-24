using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ProSpEffectEquipCtrl. Keeps the SpEffects of the worn armour</summary>
[GameClass("CS::ProSpEffectEquipCtrl", Vtable = 0x2C1B4A8, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct ProSpEffectEquipCtrl
{
    [FieldOffset(0x0)]
    public SpEffectEquipCtrl Base;

    /// <summary>The player's equipment</summary>
    [FieldOffset(0x28)]
    [Source("672700 hands over PlayerIns+670, 5001D0 stores it")]
    public ChrAsm* Equipment;
}
