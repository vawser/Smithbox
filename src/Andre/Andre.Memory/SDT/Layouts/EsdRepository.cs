using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::EsdRepositoryImp</summary>
[GameClass("NS_SPRJ::EsdRepositoryImp", Vtable = 0x2B8DD58, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct EsdRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
