using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSMapbndRepositoryImp</summary>
[GameClass("CS::CSMapbndRepositoryImp", Vtable = 0x2BAA7B8, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct CSMapbndRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
