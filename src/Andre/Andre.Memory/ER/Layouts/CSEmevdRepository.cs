using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEmevdRepositoryImp</summary>
[GameClass("CS::CSEmevdRepositoryImp", Vtable = 0x2BA8690, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct CSEmevdRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
