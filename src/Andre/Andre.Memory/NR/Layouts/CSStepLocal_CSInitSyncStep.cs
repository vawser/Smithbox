using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSStepLocal&lt;CS::CSInitSyncStep&gt;</summary>
[GameClass("CS::CSStepLocal<CS::CSInitSyncStep>", Vtable = 0x2CA0EA8, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct CSStepLocal_CSInitSyncStep
{
    [FieldOffset(0x0)]
    public FD4StepBase_CSInitSyncStep Base;
}
