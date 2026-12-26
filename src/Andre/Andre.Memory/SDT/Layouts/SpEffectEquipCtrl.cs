using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SpecialEffectEquipCtrl. Its size isn't known: the struct ends at the last field found. Keeps the SpEffects that come from one kind of equipment or param on a character</summary>
[GameClass("NS_SPRJ::SpecialEffectEquipCtrl", Vtable = 0x2A2E528)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x24)]
public unsafe struct SpEffectEquipCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The character that gets the effects</summary>
    [FieldOffset(0x8)]
    [Source("A32790 and A14F90 hand over the player or enemy; A3DA20 applies the effects to it")]
    public ChrIns* Character;

    /// <summary>The character's SpEffects</summary>
    [FieldOffset(0x10)]
    [Source("A32790 hands over ChrIns+11D0; A3EB90 removes the effects from it")]
    public SpecialEffect* SpecialEffect;

    /// <summary>What is applied for each slot: a SpEffectParam ID, or for equipment the ID of the armour or weapon; -1 for none</summary>
    [FieldOffset(0x18)]
    [Source("A3DAF0 allocates one int per slot (\"m_aEquipID\"), A3E8F0 stores the ID of slot i")]
    public nint AppliedIds;

    /// <summary>Number of slots</summary>
    [FieldOffset(0x20)]
    [Source("A3DAF0 stores it and allocates that many IDs")]
    public uint SlotCount;
}
