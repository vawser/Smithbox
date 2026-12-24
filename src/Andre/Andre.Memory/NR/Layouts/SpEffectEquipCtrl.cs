using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::SpEffectEquipCtrl. Its size isn't known: the struct ends at the last field found. Keeps the SpEffects that come from one kind of equipment or param on a character</summary>
[GameClass("CS::SpEffectEquipCtrl", Vtable = 0x2C1B6F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x24)]
public unsafe struct SpEffectEquipCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>What is applied for each slot: a SpEffectParam ID, or for equipment the ID of the armour or talisman, or the item handle of the weapon, that gives the SpEffects</summary>
    [FieldOffset(0x18)]
    [Source("same use as in ER, function 500490")]
    public nint AppliedIds;

    /// <summary>Number of slots</summary>
    [FieldOffset(0x20)]
    [Source("same use as in ER, function 500260")]
    public uint SlotCount;
}
