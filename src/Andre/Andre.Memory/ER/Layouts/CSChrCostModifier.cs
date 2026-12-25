using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrCostModifier</summary>
[GameClass("CS::CSChrCostModifier", Vtable = 0x2A07F58, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct CSChrCostModifier
{
    [FieldOffset(0x0)]
    public CSHkAiNaviMeshCostModifierBase Base;
}
