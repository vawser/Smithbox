using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::SpEffectEquipCtrl. Keeps the SpEffects that come from one kind of equipment or param on a character</summary>
[GameClass("CS::SpEffectEquipCtrl", Vtable = 0x2A4F730, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct SpEffectEquipCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>What is applied for each slot: a SpEffectParam ID, or for equipment the ID of the armour or talisman, or the item handle of the weapon, that gives the SpEffects</summary>
    [FieldOffset(0x18)]
    [Source("4FF6D0 allocates one int per slot; 4F2CB0, 4F3020 and 502520 store the equipment of slot i, 4FF920 the SpEffect")]
    public nint AppliedIds;

    /// <summary>Number of slots</summary>
    [FieldOffset(0x20)]
    [Source("4FF6D0 stores it and allocates that many IDs")]
    public uint SlotCount;
}
