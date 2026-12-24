using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEddRepositoryImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSEddRepositoryImp", Vtable = 0x2CA62B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5C)]
public unsafe struct CSEddRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
