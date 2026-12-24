using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSStepLocal&lt;CS::CSCollectNearNaviMeshParts&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSStepLocal<CS::CSCollectNearNaviMeshParts>", Vtable = 0x2B90F38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct CSStepLocal_CSCollectNearNaviMeshParts
{
    [FieldOffset(0x0)]
    public FD4StepBase_CSCollectNearNaviMeshParts Base;
}
