using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEmeldRepositoryImp</summary>
[GameClass("CS::CSEmeldRepositoryImp", Vtable = 0x2BA8110, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct CSEmeldRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
