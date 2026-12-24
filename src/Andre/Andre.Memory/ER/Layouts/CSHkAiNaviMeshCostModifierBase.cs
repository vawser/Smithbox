using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSHkAiNaviMeshCostModifierBase. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSHkAiNaviMeshCostModifierBase", Vtable = 0x2B89A60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSHkAiNaviMeshCostModifierBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded hkaiAstarCostModifier, whose own fields aren't traced</summary>
    [FieldOffset(0x8)]
    public nint hkaiAstarCostModifier;

    /// <summary>vtable of an embedded hkaiAstarEdgeFilter, whose own fields aren't traced</summary>
    [FieldOffset(0x28)]
    public nint hkaiAstarEdgeFilter;
}
