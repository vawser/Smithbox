using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSDebugChrCreator. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSDebugChrCreator", Vtable = 0x2A53340)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x61)]
public unsafe struct CSDebugChrCreator
{
    [FieldOffset(0x0)]
    public FD4StepBase_CSDebugChrCreator Base;
}
