using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSPS5ActivityImp</summary>
[GameClass("CS::CSPS5ActivityImp", Vtable = 0x2BF8568, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSPS5ActivityImp
{
    [FieldOffset(0x0)] public DLRunnable Base;
}
