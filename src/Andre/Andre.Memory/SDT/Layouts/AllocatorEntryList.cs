using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::CSMemoryImp points to at 0x38. It has no vtable, so the game doesn't tell its name. List of memory entries of the memory manager</summary>
[GameClass("NS_SPRJ::CSMemoryImp+38")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct AllocatorEntryList
{
    /// <summary>The entries, 8 bytes each</summary>
    [FieldOffset(0x8)]
    [Source("2622DD0 walks it in steps of 8; 2623FB0 indexes it")]
    public nint EntriesBegin;

    /// <summary>End of the used entries at EntriesBegin</summary>
    [FieldOffset(0x10)]
    [Source("2622DD0 stops at it and lowers it by 8 for a removed entry")]
    public nint EntriesEnd;
}
