using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::SystemParamRepositoryImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::SystemParamRepositoryImp", Vtable = 0x2CAE428)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5C)]
public unsafe struct SystemParamRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
