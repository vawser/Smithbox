using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::SpEffectEquipCtrl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::SpEffectEquipCtrl", Vtable = 0x2C1B6F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct SpEffectEquipCtrl
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x18)] public ulong Unk_18;
}
