using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::SpEffectEquipCtrl. Keeps the SpEffects that come from one kind of equipment or param on a character</summary>
[GameClass("CS::SpEffectEquipCtrl", Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct SpEffectEquipCtrl
{
    /// <summary>The character the effects are on</summary>
    [FieldOffset(0x8)]
    [Source("constructor 96D320 stores it, 961B00 asks it (virtual 288) before an effect is added")]
    public ChrIns* Character;

    /// <summary>The SpEffects of that character</summary>
    [FieldOffset(0x10)]
    [Source("constructor 96D320 stores it; 961B00 and 96FCA0 add and remove effects on it")]
    public SpecialEffect* SpecialEffect;

    /// <summary>What is applied for each slot: a SpEffectParam ID, or for equipment the item handle that gives the SpEffects</summary>
    [FieldOffset(0x18)]
    [Source("96D430 allocates one int per slot; 961B00 and 96FCA0 clear the slot they take off")]
    public nint AppliedIds;

    /// <summary>Number of slots</summary>
    [FieldOffset(0x20)]
    [Source("96D430 stores it and allocates that many IDs")]
    public uint SlotCount;
}
