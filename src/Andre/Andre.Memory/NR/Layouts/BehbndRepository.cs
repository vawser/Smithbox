using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::BehbndRepositoryImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::BehbndRepositoryImp", Vtable = 0x2CA58C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5C)]
public unsafe struct BehbndRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
