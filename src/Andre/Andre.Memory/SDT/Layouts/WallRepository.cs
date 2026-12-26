using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::WallRepositoryImp</summary>
[GameClass("NS_SPRJ::WallRepositoryImp", Vtable = 0x2B9EEF0, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct WallRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
