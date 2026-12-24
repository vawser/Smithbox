using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::EzChildStep&lt;NS_SPRJ::PadStep&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::EzChildStep<NS_SPRJ::PadStep>", Vtable = 0x2BCA7E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct EzChildStep_PadStep
{
    [FieldOffset(0x0)]
    public EzChildStepBase Base;
}
