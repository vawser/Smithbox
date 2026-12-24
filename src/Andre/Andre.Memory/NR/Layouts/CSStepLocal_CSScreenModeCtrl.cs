using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSStepLocal&lt;CS::CSScreenModeCtrl&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSStepLocal<CS::CSScreenModeCtrl>", Vtable = 0x2CDC478)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct CSStepLocal_CSScreenModeCtrl
{
    [FieldOffset(0x0)]
    public FD4StepBase_CSScreenModeCtrl Base;
}
