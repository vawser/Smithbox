using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSStepLocal&lt;CS::CSPrefetchForSlowStorageStep&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSStepLocal<CS::CSPrefetchForSlowStorageStep>", Vtable = 0x2CCC560)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct CSStepLocal_CSPrefetchForSlowStorageStep
{
    [FieldOffset(0x0)]
    public FD4StepBase_CSPrefetchForSlowStorageStep Base;
}
