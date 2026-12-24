using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::HpoRepositoryImp</summary>
[GameClass("CS::HpoRepositoryImp", Vtable = 0x2B7A2E8, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct HpoRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
