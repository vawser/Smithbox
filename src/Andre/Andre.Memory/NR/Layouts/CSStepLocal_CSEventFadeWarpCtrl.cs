using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSStepLocal&lt;CS::CSEventFadeWarpCtrl&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSStepLocal<CS::CSEventFadeWarpCtrl>", Vtable = 0x2C2C190)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct CSStepLocal_CSEventFadeWarpCtrl
{
    [FieldOffset(0x0)]
    public FD4StepBase_CSEventFadeWarpCtrl Base;
}
