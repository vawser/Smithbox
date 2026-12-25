using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::ProSpEffectEquipCtrl. Keeps the SpEffects of the AC's frame parts</summary>
[GameClass("CS::ProSpEffectEquipCtrl", Vtable = 0x38393F0, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct ProSpEffectEquipCtrl
{
    [FieldOffset(0x0)]
    public SpEffectEquipCtrl Base;

    /// <summary>The parts the AC is built from</summary>
    [FieldOffset(0x28)]
    [Source("B6EC00 hands over PlayerIns.ChrAsm; 961A40 asks it for the part of a slot")]
    public ChrAsm* Equipment;
}
