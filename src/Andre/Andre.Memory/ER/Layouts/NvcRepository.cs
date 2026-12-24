using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::NvcRepositoryImp</summary>
[GameClass("CS::NvcRepositoryImp", Vtable = 0x2B9B3E8, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct NvcRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
