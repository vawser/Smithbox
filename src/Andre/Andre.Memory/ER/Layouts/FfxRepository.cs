using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::FfxRepositoryImp</summary>
[GameClass("CS::FfxRepositoryImp", Vtable = 0x2BA9088, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct FfxRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
