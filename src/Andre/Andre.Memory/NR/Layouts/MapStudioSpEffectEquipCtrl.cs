using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::MapStudioSpEffectEquipCtrl</summary>
[GameClass("CS::MapStudioSpEffectEquipCtrl", Vtable = 0x2C1B2E0, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct MapStudioSpEffectEquipCtrl
{
    [FieldOffset(0x0)]
    public SpEffectEquipCtrl Base;

    [FieldOffset(0x28)]
    public byte Unk_28;
}
