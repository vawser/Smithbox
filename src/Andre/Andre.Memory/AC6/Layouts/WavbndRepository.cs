using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::WavbndRepositoryImp</summary>
[GameClass("CS::WavbndRepositoryImp", Vtable = 0x3B04230, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct WavbndRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
