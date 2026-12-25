using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::FlverShaderGroupRepositoryImp</summary>
[GameClass("CS::FlverShaderGroupRepositoryImp", Vtable = 0x3A8A230, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct FlverShaderGroupRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
