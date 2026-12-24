using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WepSpEffectEquipCtrl</summary>
[GameClass("CS::WepSpEffectEquipCtrl", Vtable = 0x2A4F8B8, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct WepSpEffectEquipCtrl
{
    [FieldOffset(0x0)] public SpEffectEquipCtrl Base;
    [FieldOffset(0x20)] public uint Unk_20;
    [FieldOffset(0x28)] public ulong Unk_28;
}
