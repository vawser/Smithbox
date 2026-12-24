using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::EzChildStep&lt;CS::CSScaleformStep&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::EzChildStep<CS::CSScaleformStep>", Vtable = 0x2BD60A8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct EzChildStep_CSScaleformStep
{
    [FieldOffset(0x0)]
    public EzChildStepBase Base;
}
