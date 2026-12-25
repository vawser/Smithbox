using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSMemoryImp. Makes and lists the memory heaps of the game</summary>
[GameClass("CS::CSMemoryImp", Vtable = 0x2CC7818, Size = 0x2B8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2B8)]
public unsafe struct CSMemoryImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The heaps by name</summary>
    [FieldOffset(0x8)]
    [Source("2816100 makes it; 2815BF0 looks a heap up in it by name")]
    public HeapNameMap* HeapsByName;

    /// <summary>Allocator for the lists of the manager itself</summary>
    [FieldOffset(0x10)]
    [Source("2816100 stores it, then allocates the map of heaps with it")]
    public nint OwnAllocator;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x2B0)]
    public byte Unk_2B0;
}
