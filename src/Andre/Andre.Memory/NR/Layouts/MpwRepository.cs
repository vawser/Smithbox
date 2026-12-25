using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::MpwRepositoryImp</summary>
[GameClass("CS::MpwRepositoryImp", Vtable = 0x2CA7F20, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct MpwRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
