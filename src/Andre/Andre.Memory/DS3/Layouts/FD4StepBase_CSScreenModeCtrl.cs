using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>FD4::FD4StepBase&lt;NS_SPRJ::CSScreenModeCtrl&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4::FD4StepBase<NS_SPRJ::CSScreenModeCtrl>", Vtable = 0x29B5288)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct FD4StepBase_CSScreenModeCtrl
{
    [FieldOffset(0x0)]
    public FD4StepTemplateBase_CSScreenModeCtrl_FD4StepBaseInterface Base;
}
