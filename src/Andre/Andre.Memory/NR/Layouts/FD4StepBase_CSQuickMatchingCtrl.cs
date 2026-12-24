using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>FD4::FD4StepBase&lt;CS::CSQuickMatchingCtrl&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4::FD4StepBase<CS::CSQuickMatchingCtrl>", Vtable = 0x2C76B10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct FD4StepBase_CSQuickMatchingCtrl
{
    [FieldOffset(0x0)]
    public FD4StepTemplateBase_CSQuickMatchingCtrl_FD4StepBaseInterface Base;
}
