using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::MapStudioSpEffectEquipCtrl</summary>
[GameClass("CS::MapStudioSpEffectEquipCtrl", Vtable = 0x2C1B2E0, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct MapStudioSpEffectEquipCtrl
{
    [FieldOffset(0x0)]
    public SpEffectEquipCtrl Base;

    /// <summary>Not named yet. Seen: set to a calculation with CS::ChrIns+1F9 Flags_1F9 {6:IsRebornBuddy, 0:IsLocalPlayerBeast, 3:IsOutsideSafeZone}; compared with 0.</summary>
    [FieldOffset(0x28)]
    public byte Unk_28;
}
