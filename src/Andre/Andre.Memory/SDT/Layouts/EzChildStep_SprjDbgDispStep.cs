using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::EzChildStep&lt;NS_SPRJ::SprjDbgDispStep&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::EzChildStep<NS_SPRJ::SprjDbgDispStep>", Vtable = 0x2BCA860)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct EzChildStep_SprjDbgDispStep
{
    [FieldOffset(0x0)]
    public EzChildStepBase Base;
}
