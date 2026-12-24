using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSStepTask&lt;CS::CSRegulationStep&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSStepTask<CS::CSRegulationStep>", Vtable = 0x2CC4B60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct CSStepTask_CSRegulationStep
{
    [FieldOffset(0x0)]
    public FD4StepTaskBase_CSRegulationStep Base;
}
