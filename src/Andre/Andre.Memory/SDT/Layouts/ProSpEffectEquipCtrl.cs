using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ProEquipCtrl. Keeps the SpEffects of the worn armour</summary>
[GameClass("NS_SPRJ::ProEquipCtrl", Vtable = 0x2A2E5E8, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct ProSpEffectEquipCtrl
{
    [FieldOffset(0x0)]
    public SpEffectEquipCtrl Base;

    /// <summary>The player's equipment</summary>
    [FieldOffset(0x28)]
    [Source("A32790 hands over PlayerIns+2140; A3E640 asks it for the armour of a slot")]
    public ChrAsm* Equipment;
}
