using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrCostModifier_STPLosSpecial</summary>
[GameClass("CS::CSChrCostModifier_STPLosSpecial", Vtable = 0x2B87C90, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct CSChrCostModifier_STPLosSpecial
{
    [FieldOffset(0x0)]
    public CSHkAiNaviMeshCostModifierBase Base;
}
