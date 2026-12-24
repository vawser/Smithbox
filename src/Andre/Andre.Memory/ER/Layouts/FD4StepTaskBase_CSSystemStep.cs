using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>FD4::FD4StepTaskBase&lt;CS::CSSystemStep&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4::FD4StepTaskBase<CS::CSSystemStep>", Vtable = 0x2BD5EF8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct FD4StepTaskBase_CSSystemStep
{
    [FieldOffset(0x0)]
    public FD4StepTemplateBase_CSSystemStep_FD4TaskBase Base;
}
