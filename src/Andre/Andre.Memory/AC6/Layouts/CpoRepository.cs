using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CpoRepositoryImp</summary>
[GameClass("CS::CpoRepositoryImp", Vtable = 0x3A89988, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct CpoRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
