using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjWorldAiManagerImp points to at 0x1F70. It has no vtable, so the game doesn't tell its name. Hash table of the names of the Lua globals that AI script files defined.</summary>
[GameClass("NS_SPRJ::SprjWorldAiManagerImp+1F70", Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct ScriptGlobalTable
{
    [FieldOffset(0x0)]
    [Source("constructor 647900, called with 509; 647B60 takes the hash of a name modulo it")]
    public int BucketCount;

    /// <summary>Array of linked lists. An entry holds the hash, the next entry at 8, a use count at 10 and the name at 14.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 647900 allocates BucketCount pointers; 647B60 indexes it by hash")]
    public nint Buckets;

    [FieldOffset(0x10)]
    [Source("constructor 647900 took the memory of Buckets from it")]
    public nint BucketAllocator;

    [FieldOffset(0x18)]
    [Source("647A50 takes the memory for new names from it")]
    public nint Allocator;
}
