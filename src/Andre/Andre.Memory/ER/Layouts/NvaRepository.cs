using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::NvaRepositoryImp</summary>
[GameClass("CS::NvaRepositoryImp", Vtable = 0x2B9AD68, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct NvaRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
