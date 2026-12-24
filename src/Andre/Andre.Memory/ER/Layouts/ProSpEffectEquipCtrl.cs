using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ProSpEffectEquipCtrl. Keeps the SpEffects of the worn armour</summary>
[GameClass("CS::ProSpEffectEquipCtrl", Vtable = 0x2A4EDF0, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct ProSpEffectEquipCtrl
{
    [FieldOffset(0x0)]
    public SpEffectEquipCtrl Base;

    /// <summary>The player's equipment</summary>
    [FieldOffset(0x28)]
    [Source("65E2E0 hands over PlayerIns+638; 4F2DE0 asks it for the armour of a slot")]
    public ChrAsm* Equipment;
}
