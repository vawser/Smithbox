using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::NvaRepositoryImp</summary>
[GameClass("NS_SPRJ::NvaRepositoryImp", Vtable = 0x2B961A0, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct NvaRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
