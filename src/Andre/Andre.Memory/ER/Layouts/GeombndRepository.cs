using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::GeombndRepositoryImp</summary>
[GameClass("CS::GeombndRepositoryImp", Vtable = 0x2BA5610, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct GeombndRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
