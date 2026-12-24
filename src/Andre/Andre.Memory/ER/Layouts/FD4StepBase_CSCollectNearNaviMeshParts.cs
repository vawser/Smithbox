using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>FD4::FD4StepBase&lt;CS::CSCollectNearNaviMeshParts&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4::FD4StepBase<CS::CSCollectNearNaviMeshParts>", Vtable = 0x2B90E70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct FD4StepBase_CSCollectNearNaviMeshParts
{
    [FieldOffset(0x0)]
    public FD4StepTemplateBase_CSCollectNearNaviMeshParts_FD4StepBaseInterface Base;
}
