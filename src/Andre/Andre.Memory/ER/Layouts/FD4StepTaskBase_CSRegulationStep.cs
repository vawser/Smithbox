using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>FD4::FD4StepTaskBase&lt;CS::CSRegulationStep&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4::FD4StepTaskBase<CS::CSRegulationStep>", Vtable = 0x2BDE8B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct FD4StepTaskBase_CSRegulationStep
{
    [FieldOffset(0x0)]
    public FD4StepTemplateBase_CSRegulationStep_FD4TaskBase Base;
}
