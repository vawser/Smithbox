using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::MsbRepositoryImp</summary>
[GameClass("CS::MsbRepositoryImp", Vtable = 0x2BAC5F0, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct MsbRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
