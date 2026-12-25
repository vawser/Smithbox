using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::BehbndRepositoryImp</summary>
[GameClass("CS::BehbndRepositoryImp", Vtable = 0x2CA58C0, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct BehbndRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
