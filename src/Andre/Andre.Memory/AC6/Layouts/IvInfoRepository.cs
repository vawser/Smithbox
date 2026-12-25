using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::IvInfoRepositoryImp</summary>
[GameClass("CS::IvInfoRepositoryImp", Vtable = 0x3A84648, Size = 0xB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct IvInfoRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
