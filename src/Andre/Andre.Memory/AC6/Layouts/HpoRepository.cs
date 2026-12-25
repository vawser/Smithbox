using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::HpoRepositoryImp</summary>
[GameClass("CS::HpoRepositoryImp", Vtable = 0x3A8AAA8, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct HpoRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
