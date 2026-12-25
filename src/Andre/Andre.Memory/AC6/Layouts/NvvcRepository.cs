using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::NvvcRepositoryImp</summary>
[GameClass("CS::NvvcRepositoryImp", Vtable = 0x3AD2A40, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct NvvcRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
