using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrCostModifier. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSChrCostModifier", Vtable = 0x2A07F58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSChrCostModifier
{
    [FieldOffset(0x0)]
    public CSHkAiNaviMeshCostModifierBase Base;
}
