using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::PartsbndRepositoryImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::PartsbndRepositoryImp", Vtable = 0x2CA7D58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5C)]
public unsafe struct PartsbndRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
