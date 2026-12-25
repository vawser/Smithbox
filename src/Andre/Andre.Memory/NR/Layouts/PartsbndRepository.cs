using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::PartsbndRepositoryImp</summary>
[GameClass("CS::PartsbndRepositoryImp", Vtable = 0x2CA7D58, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct PartsbndRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
