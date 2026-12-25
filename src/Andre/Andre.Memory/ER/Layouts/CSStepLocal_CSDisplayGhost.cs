using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSStepLocal&lt;CS::CSDisplayGhost&gt;</summary>
[GameClass("CS::CSStepLocal<CS::CSDisplayGhost>", Vtable = 0x2A4B410, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct CSStepLocal_CSDisplayGhost
{
    [FieldOffset(0x0)]
    public FD4StepBase_CSDisplayGhost Base;
}
