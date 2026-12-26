using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSProfileAllocatorManagerImpl</summary>
[GameClass("NS_SPRJ::CSProfileAllocatorManagerImpl", Vtable = 0x2BBB338, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSProfileAllocatorManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the manager</summary>
    [FieldOffset(0x8)]
    [Source("115CFB0 stores it; 115D0C0 frees the shared memory through it")]
    public nint Allocator;
}
