using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSStepLocal&lt;CS::CSInitSyncStep&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSStepLocal<CS::CSInitSyncStep>", Vtable = 0x2CA0EA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD8)]
public unsafe struct CSStepLocal_CSInitSyncStep
{
    [FieldOffset(0x0)]
    public FD4StepBase_CSInitSyncStep Base;
}
