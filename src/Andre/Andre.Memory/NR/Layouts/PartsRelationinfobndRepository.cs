using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::PartsRelationinfobndRepositoryImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::PartsRelationinfobndRepositoryImp", Vtable = 0x2CB2090)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5C)]
public unsafe struct PartsRelationinfobndRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
