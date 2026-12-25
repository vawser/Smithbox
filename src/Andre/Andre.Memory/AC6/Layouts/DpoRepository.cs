using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::DpoRepositoryImp</summary>
[GameClass("CS::DpoRepositoryImp", Vtable = 0x3A89DB8, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct DpoRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
