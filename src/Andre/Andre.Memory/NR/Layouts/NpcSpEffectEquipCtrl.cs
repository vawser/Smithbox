using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::NpcSpEffectEquipCtrl</summary>
[GameClass("CS::NpcSpEffectEquipCtrl", Vtable = 0x2C1B410, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct NpcSpEffectEquipCtrl
{
    [FieldOffset(0x0)] public SpEffectEquipCtrl Base;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x30)] public ushort Unk_30;
}
