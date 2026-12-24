using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>FD4::FD4StepBase&lt;NS_SPRJ::CSStealthEffectStep&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4::FD4StepBase<NS_SPRJ::CSStealthEffectStep>", Vtable = 0x2B212C8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct FD4StepBase_CSStealthEffectStep
{
    [FieldOffset(0x0)]
    public FD4StepTemplateBase_CSStealthEffectStep_FD4StepBaseInterface Base;

    /// <summary>vtable of an embedded FD4::FD4StepBase&lt;NS_SPRJ::CSWeakStealthEffectStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xB8)]
    public nint FD4StepBase_CSWeakStealthEffectStep;
}
