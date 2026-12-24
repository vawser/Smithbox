using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::GfxRepositoryImp</summary>
[GameClass("CS::GfxRepositoryImp", Vtable = 0x2BA9B20, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct GfxRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
