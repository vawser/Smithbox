using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSProfileAllocatorManagerImpl</summary>
[GameClass("NS_SPRJ::CSProfileAllocatorManagerImpl", Vtable = 0x2BBB338, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSProfileAllocatorManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;
}
