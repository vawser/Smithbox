using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::SystemParamRepositoryImp</summary>
[GameClass("CS::SystemParamRepositoryImp", Vtable = 0x2BB63D8, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct SystemParamRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
