using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSDebugChrCreator. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSDebugChrCreator", Vtable = 0x2C1CBE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x49)]
public unsafe struct CSDebugChrCreator
{
    [FieldOffset(0x0)]
    public FD4StepBase_CSDebugChrCreator Base;
}
