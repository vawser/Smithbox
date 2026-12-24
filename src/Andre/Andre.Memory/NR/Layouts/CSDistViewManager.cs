using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSDistViewManagerImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSDistViewManagerImp", Vtable = 0x2C22F48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x180)]
public unsafe struct CSDistViewManager
{
    [FieldOffset(0x0)] public CSStepLocal_CSDistViewManager Base;
}
