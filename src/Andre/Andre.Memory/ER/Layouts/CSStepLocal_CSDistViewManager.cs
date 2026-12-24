using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSStepLocal&lt;CS::CSDistViewManagerImp&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSStepLocal<CS::CSDistViewManagerImp>", Vtable = 0x2A5DA80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct CSStepLocal_CSDistViewManager
{
    [FieldOffset(0x0)]
    public FD4StepBase_CSDistViewManager Base;
}
