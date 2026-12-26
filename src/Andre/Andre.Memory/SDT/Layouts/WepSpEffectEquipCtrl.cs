using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::WepEquipCtrl. Keeps the SpEffects of the held weapons</summary>
[GameClass("NS_SPRJ::WepEquipCtrl", Vtable = 0x2A2E5A8, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct WepSpEffectEquipCtrl
{
    [FieldOffset(0x0)]
    public SpEffectEquipCtrl Base;

    /// <summary>The player's equipment</summary>
    [FieldOffset(0x28)]
    [Source("A32790 hands over PlayerIns+2140; A3E680 asks it for the weapon of a slot")]
    public ChrAsm* Equipment;
}
