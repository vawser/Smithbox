using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>FD4::FD4StepBase&lt;CS::CSScreenModeCtrl&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4::FD4StepBase<CS::CSScreenModeCtrl>", Vtable = 0x2CDC3B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct FD4StepBase_CSScreenModeCtrl
{
    [FieldOffset(0x0)]
    public FD4StepTemplateBase_CSScreenModeCtrl_FD4StepBaseInterface Base;
}
