using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::WepSpEffectEquipCtrl. Keeps the SpEffects of the AC's four weapon units</summary>
[GameClass("CS::WepSpEffectEquipCtrl", Vtable = 0x383A298, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct WepSpEffectEquipCtrl
{
    [FieldOffset(0x0)]
    public SpEffectEquipCtrl Base;

    /// <summary>The parts the AC is built from</summary>
    [FieldOffset(0x28)]
    [Source("B6EC00 hands over PlayerIns.ChrAsm; 96FB80 asks it for the weapon of a slot")]
    public ChrAsm* Equipment;
}
