using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSStepLocal&lt;CS::CSDisplayGhost&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSStepLocal<CS::CSDisplayGhost>", Vtable = 0x2C19568)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct CSStepLocal_CSDisplayGhost
{
    [FieldOffset(0x0)]
    public FD4StepBase_CSDisplayGhost Base;
}
