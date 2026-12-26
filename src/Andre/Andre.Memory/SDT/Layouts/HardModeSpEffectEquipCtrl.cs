using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::HardModeSpEffectEquipCtrl. Keeps the effect that strengthens an enemy in hard mode</summary>
[GameClass("NS_SPRJ::HardModeSpEffectEquipCtrl", Vtable = 0x2A2E728, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct HardModeSpEffectEquipCtrl
{
    [FieldOffset(0x0)]
    public SpEffectEquipCtrl Base;

    /// <summary>Holds the NpcParam ID and, at +8, the row</summary>
    [FieldOffset(0x28)]
    [Source("A14F90 gets it from the enemy's NpcParam call; A3E4A0 reads NpcParam.HardModeSpEffectID through it when event flag 6911 is on")]
    public nint NpcParamHolder;
}
