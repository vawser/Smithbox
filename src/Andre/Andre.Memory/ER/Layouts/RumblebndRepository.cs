using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::RumblebndRepositoryImp</summary>
[GameClass("CS::RumblebndRepositoryImp", Vtable = 0x2BBC278, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct RumblebndRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
