using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>FD4::FD4StepBase&lt;CS::CSEventFadeWarpCtrl&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4::FD4StepBase<CS::CSEventFadeWarpCtrl>", Vtable = 0x2A78270)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct FD4StepBase_CSEventFadeWarpCtrl
{
    [FieldOffset(0x0)]
    public FD4StepTemplateBase_CSEventFadeWarpCtrl_FD4StepBaseInterface Base;
}
