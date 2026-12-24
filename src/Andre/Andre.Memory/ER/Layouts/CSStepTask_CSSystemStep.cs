using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSStepTask&lt;CS::CSSystemStep&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSStepTask<CS::CSSystemStep>", Vtable = 0x2BD5F98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct CSStepTask_CSSystemStep
{
    [FieldOffset(0x0)]
    public FD4StepTaskBase_CSSystemStep Base;
}
