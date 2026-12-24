using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::MpwRepositoryImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::MpwRepositoryImp", Vtable = 0x2CA7F20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5C)]
public unsafe struct MpwRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
