using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>FD4::FD4StepBase&lt;CS::CSRemoMan&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4::FD4StepBase<CS::CSRemoMan>", Vtable = 0x2C80838)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct FD4StepBase_CSRemoMan
{
    [FieldOffset(0x0)]
    public FD4StepTemplateBase_CSRemoMan_FD4StepBaseInterface Base;
}
