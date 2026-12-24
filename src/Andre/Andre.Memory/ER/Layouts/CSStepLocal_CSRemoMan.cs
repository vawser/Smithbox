using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSStepLocal&lt;CS::CSRemoMan&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSStepLocal<CS::CSRemoMan>", Vtable = 0x2B57EF8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct CSStepLocal_CSRemoMan
{
    [FieldOffset(0x0)]
    public FD4StepBase_CSRemoMan Base;
}
