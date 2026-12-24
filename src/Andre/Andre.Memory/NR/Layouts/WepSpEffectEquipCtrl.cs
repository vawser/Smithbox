using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WepSpEffectEquipCtrl. Keeps the SpEffects of the held weapons</summary>
[GameClass("CS::WepSpEffectEquipCtrl", Vtable = 0x2C1B7C8, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct WepSpEffectEquipCtrl
{
    [FieldOffset(0x0)]
    public SpEffectEquipCtrl Base;

    /// <summary>The player's equipment</summary>
    [FieldOffset(0x28)]
    [Source("672700 hands over PlayerIns+670; 512660 asks it for the weapon slot in use")]
    public ChrAsm* Equipment;

    /// <summary>One bool for each of the six slots: the weapon of that slot is in use</summary>
    [FieldOffset(0x30)]
    [Source("5122D0 allocates six bytes; 512660 stores for slot i whether its weapon is the one in use")]
    public nint SlotInUse;
}
