using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>FD4::FD4StepBase&lt;NS_SPRJ::CSDebugChrCreator&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4::FD4StepBase<NS_SPRJ::CSDebugChrCreator>", Vtable = 0x2A95200)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct FD4StepBase_CSDebugChrCreator
{
    [FieldOffset(0x0)]
    public FD4StepTemplateBase_CSDebugChrCreator_FD4StepBaseInterface Base;
}
