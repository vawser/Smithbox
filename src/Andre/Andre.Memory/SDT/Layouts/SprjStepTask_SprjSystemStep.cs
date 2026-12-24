using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjStepTask&lt;NS_SPRJ::SprjSystemStep&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::SprjStepTask<NS_SPRJ::SprjSystemStep>", Vtable = 0x2BCA720)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct SprjStepTask_SprjSystemStep
{
    [FieldOffset(0x0)]
    public FD4StepTaskBase_SprjSystemStep Base;
}
