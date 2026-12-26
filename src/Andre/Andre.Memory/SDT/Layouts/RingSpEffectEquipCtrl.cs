using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::RingEquipCtrl. Keeps the SpEffects of the ring slots, left over from Dark Souls</summary>
[GameClass("NS_SPRJ::RingEquipCtrl", Vtable = 0x2A2E568, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct RingSpEffectEquipCtrl
{
    [FieldOffset(0x0)]
    public SpEffectEquipCtrl Base;

    /// <summary>The player's data, where the slots are read</summary>
    [FieldOffset(0x28)]
    [Source("A32790 hands over PlayerIns+2000; A3E660 reads the ring slots from its +278")]
    public PlayerGameData* PlayerGameData;
}
