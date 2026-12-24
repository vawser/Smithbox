using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::MfrRepositoryImp</summary>
[GameClass("CS::MfrRepositoryImp", Vtable = 0x2BAAF80, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct MfrRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
