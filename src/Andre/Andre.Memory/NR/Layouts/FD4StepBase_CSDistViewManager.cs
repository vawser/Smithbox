using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>FD4::FD4StepBase&lt;CS::CSDistViewManagerImp&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4::FD4StepBase<CS::CSDistViewManagerImp>", Vtable = 0x2C22DB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct FD4StepBase_CSDistViewManager
{
    [FieldOffset(0x0)]
    public FD4StepTemplateBase_CSDistViewManagerImp_FD4StepBaseInterface Base;
}
