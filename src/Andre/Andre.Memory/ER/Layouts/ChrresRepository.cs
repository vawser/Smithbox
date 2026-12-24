using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ChrresRepositoryImp</summary>
[GameClass("CS::ChrresRepositoryImp", Vtable = 0x2A42470, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct ChrresRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
