using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>FD4::FD4StepBase&lt;NS_SPRJ::SprjRemoMan&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4::FD4StepBase<NS_SPRJ::SprjRemoMan>", Vtable = 0x2940A98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct FD4StepBase_SprjRemoMan
{
    [FieldOffset(0x0)]
    public FD4StepTemplateBase_SprjRemoMan_FD4StepBaseInterface Base;
}
