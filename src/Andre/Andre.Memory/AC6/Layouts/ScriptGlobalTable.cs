using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSWorldAiManagerImp points to at 0x3900. It has no vtable, so the game doesn't tell its name. Hash table of the names of the Lua globals that AI script files defined.</summary>
[GameClass("CS::CSWorldAiManagerImp+3900")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct ScriptGlobalTable
{
    [FieldOffset(0x0)]
    [Source("650C90 takes the hash of a name modulo it")]
    public int BucketCount;

    /// <summary>Array of linked lists; an entry holds the hash, the next entry, a use count and the name.</summary>
    [FieldOffset(0x8)]
    [Source("650C90 indexes it by hash")]
    public nint Buckets;

    [FieldOffset(0x18)]
    [Source("650C90 takes the memory for new names from it")]
    public nint Allocator;
}
