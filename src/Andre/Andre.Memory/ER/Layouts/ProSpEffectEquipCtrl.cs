using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ProSpEffectEquipCtrl</summary>
[GameClass("CS::ProSpEffectEquipCtrl", Vtable = 0x2A4EDF0, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct ProSpEffectEquipCtrl
{
    [FieldOffset(0x0)] public SpEffectEquipCtrl Base;
    [FieldOffset(0x20)] public uint Unk_20;
    [FieldOffset(0x28)] public ulong Unk_28;
}
