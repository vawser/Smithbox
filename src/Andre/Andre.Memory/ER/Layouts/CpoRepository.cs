using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CpoRepositoryImp</summary>
[GameClass("CS::CpoRepositoryImp", Vtable = 0x2B79308, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct CpoRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
