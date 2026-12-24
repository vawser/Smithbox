using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WepSpEffectEquipCtrl. Keeps the SpEffects of the held weapons</summary>
[GameClass("CS::WepSpEffectEquipCtrl", Vtable = 0x2A4F8B8, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct WepSpEffectEquipCtrl
{
    [FieldOffset(0x0)]
    public SpEffectEquipCtrl Base;

    /// <summary>The player's equipment</summary>
    [FieldOffset(0x28)]
    [Source("65E2E0 hands over PlayerIns+638; 5027C0 asks it for the weapon of a slot")]
    public ChrAsm* Equipment;
}
