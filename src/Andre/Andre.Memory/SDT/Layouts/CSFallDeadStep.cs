using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSFallDeadStep</summary>
[GameClass("NS_SPRJ::CSFallDeadStep", Vtable = 0x2BD6740, Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct CSFallDeadStep
{
    [FieldOffset(0x0)]
    public FD4StepBase_CSFallDeadStep Base;
}
