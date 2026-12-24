using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::MapStudioSpEffectEquipCtrl</summary>
[GameClass("CS::MapStudioSpEffectEquipCtrl", Vtable = 0x2A4EC78, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct MapStudioSpEffectEquipCtrl
{
    [FieldOffset(0x0)]
    public SpEffectEquipCtrl Base;
}
