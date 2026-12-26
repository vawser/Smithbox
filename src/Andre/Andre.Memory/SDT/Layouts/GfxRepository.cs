using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::GfxRepositoryImp</summary>
[GameClass("NS_SPRJ::GfxRepositoryImp", Vtable = 0x2B8FCE0, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct GfxRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
