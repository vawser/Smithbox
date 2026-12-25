using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::ChrresRepositoryImp</summary>
[GameClass("CS::ChrresRepositoryImp", Vtable = 0x382B048, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct ChrresRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
