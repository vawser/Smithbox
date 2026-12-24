using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::EzChildStep&lt;CS::CSPadStep&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::EzChildStep<CS::CSPadStep>", Vtable = 0x2BD6078)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct EzChildStep_CSPadStep
{
    [FieldOffset(0x0)]
    public EzChildStepBase Base;
}
