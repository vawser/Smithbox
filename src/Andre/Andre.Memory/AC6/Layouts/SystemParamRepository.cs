using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::SystemParamRepositoryImp</summary>
[GameClass("CS::SystemParamRepositoryImp", Vtable = 0x3B01310, Size = 0x88)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x88)]
public unsafe struct SystemParamRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
