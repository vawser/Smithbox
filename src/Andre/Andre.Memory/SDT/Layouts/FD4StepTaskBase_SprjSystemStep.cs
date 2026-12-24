using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>FD4::FD4StepTaskBase&lt;NS_SPRJ::SprjSystemStep&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4::FD4StepTaskBase<NS_SPRJ::SprjSystemStep>", Vtable = 0x2BCA6A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct FD4StepTaskBase_SprjSystemStep
{
    [FieldOffset(0x0)]
    public FD4StepTemplateBase_SprjSystemStep_FD4TaskBase Base;
}
