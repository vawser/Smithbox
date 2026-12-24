using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::RumblebndRepositoryImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::RumblebndRepositoryImp", Vtable = 0x2CB26D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5C)]
public unsafe struct RumblebndRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
