using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>FD4::FD4StepBase&lt;CS::CSEventWorldAreaTimeCtrl&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4::FD4StepBase<CS::CSEventWorldAreaTimeCtrl>", Vtable = 0x2C2E628)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct FD4StepBase_CSEventWorldAreaTimeCtrl
{
    [FieldOffset(0x0)]
    public FD4StepTemplateBase_CSEventWorldAreaTimeCtrl_FD4StepBaseInterface Base;
}
