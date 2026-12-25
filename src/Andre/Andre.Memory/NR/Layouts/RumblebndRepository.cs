using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::RumblebndRepositoryImp</summary>
[GameClass("CS::RumblebndRepositoryImp", Vtable = 0x2CB26D8, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct RumblebndRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
