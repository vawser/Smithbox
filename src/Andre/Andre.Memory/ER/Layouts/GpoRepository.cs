using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::GpoRepositoryImp</summary>
[GameClass("CS::GpoRepositoryImp", Vtable = 0x2B79EE0, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct GpoRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
