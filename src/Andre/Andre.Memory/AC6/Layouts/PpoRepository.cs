using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::PpoRepositoryImp</summary>
[GameClass("CS::PpoRepositoryImp", Vtable = 0x3A8AED8, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct PpoRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
