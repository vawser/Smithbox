using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::MsbRepositoryImp</summary>
[GameClass("NS_SPRJ::MsbRepositoryImp", Vtable = 0x2B91D20, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct MsbRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
