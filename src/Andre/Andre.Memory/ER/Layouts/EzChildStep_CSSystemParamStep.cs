using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::EzChildStep&lt;CS::CSSystemParamStep&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::EzChildStep<CS::CSSystemParamStep>", Vtable = 0x2BD6148)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct EzChildStep_CSSystemParamStep
{
    [FieldOffset(0x0)]
    public EzChildStepBase Base;
}
