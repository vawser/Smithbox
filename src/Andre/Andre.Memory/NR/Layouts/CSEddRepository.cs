using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEddRepositoryImp</summary>
[GameClass("CS::CSEddRepositoryImp", Vtable = 0x2CA62B0, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct CSEddRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
