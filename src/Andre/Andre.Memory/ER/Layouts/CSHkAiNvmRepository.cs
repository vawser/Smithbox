using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSHkAiNvmRepositoryImp. The loaded navmesh files.</summary>
[GameClass("CS::CSHkAiNvmRepositoryImp", Vtable = 0x2B89188, Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct CSHkAiNvmRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    [FieldOffset(0xA0)]
    [Source("the new CSHkAiNvmResCap is allocated from it")]
    public nint Allocator;
}
