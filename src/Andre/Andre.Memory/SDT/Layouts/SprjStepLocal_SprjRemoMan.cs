using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjStepLocal&lt;NS_SPRJ::SprjRemoMan&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::SprjStepLocal<NS_SPRJ::SprjRemoMan>", Vtable = 0x2B3F8F8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct SprjStepLocal_SprjRemoMan
{
    [FieldOffset(0x0)]
    public FD4StepBase_SprjRemoMan Base;
}
