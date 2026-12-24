using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::EzChildStep&lt;CS::CSFD4LocationStep&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::EzChildStep<CS::CSFD4LocationStep>", Vtable = 0x2BD60B8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct EzChildStep_CSFD4LocationStep
{
    [FieldOffset(0x0)]
    public EzChildStepBase Base;
}
