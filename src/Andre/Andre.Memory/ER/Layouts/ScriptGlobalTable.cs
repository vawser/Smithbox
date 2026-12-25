using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSWorldAiManagerImp points to at 0x6940. It has no vtable, so the game doesn't tell its name. Hash table of the names of the Lua globals that AI script files defined.</summary>
[GameClass("CS::CSWorldAiManagerImp+6940", Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct ScriptGlobalTable
{
    [FieldOffset(0x0)]
    [Source("taken from CSAiLua by the constructor")]
    public nint LuaState;

    [FieldOffset(0x8)]
    [Source("constructor sets 509, the hash of a name is taken modulo it")]
    public int BucketCount;

    /// <summary>Array of linked lists; an entry holds the hash, the next entry, a use count and the name.</summary>
    [FieldOffset(0x10)]
    [Source("name lookup indexes it by hash")]
    public nint Buckets;

    [FieldOffset(0x20)]
    [Source("373100 takes the memory for new names from it")]
    public nint Allocator;
}
