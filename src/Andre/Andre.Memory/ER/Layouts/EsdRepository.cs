using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::EsdRepositoryImp</summary>
[GameClass("CS::EsdRepositoryImp", Vtable = 0x2BA71F8, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct EsdRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
