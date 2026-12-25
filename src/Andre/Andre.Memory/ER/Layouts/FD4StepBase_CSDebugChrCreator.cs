using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>FD4::FD4StepBase&lt;CS::CSDebugChrCreator&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4::FD4StepBase<CS::CSDebugChrCreator>", Vtable = 0x2A53278)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x61)]
public unsafe struct FD4StepBase_CSDebugChrCreator
{
    [FieldOffset(0x0)]
    public FD4StepTemplateBase_CSDebugChrCreator_FD4StepBaseInterface Base;
}
