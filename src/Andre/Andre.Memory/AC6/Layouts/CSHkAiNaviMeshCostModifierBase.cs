using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSHkAiNaviMeshCostModifierBase</summary>
[GameClass("CS::CSHkAiNaviMeshCostModifierBase", Vtable = 0x3AAF640, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct CSHkAiNaviMeshCostModifierBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public hkReferencedObject hkReferencedObject;
}
