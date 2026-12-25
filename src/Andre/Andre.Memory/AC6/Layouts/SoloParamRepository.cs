using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::SoloParamRepositoryImp</summary>
[GameClass("CS::SoloParamRepositoryImp", Vtable = 0x3B00EA0, Size = 0x4BA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4BA0)]
public unsafe struct SoloParamRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
