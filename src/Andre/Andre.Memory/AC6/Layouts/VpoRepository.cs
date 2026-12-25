using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::VpoRepositoryImp</summary>
[GameClass("CS::VpoRepositoryImp", Vtable = 0x3A8B570, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct VpoRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
