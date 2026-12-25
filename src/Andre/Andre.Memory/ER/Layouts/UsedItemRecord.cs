using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::EquipGameData points to at 0x340. It has no vtable, so the game doesn't tell its name. List of items to give back, each with the count to restore.</summary>
[GameClass("CS::EquipGameData+340")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct UsedItemRecord
{
    /// <summary>Points to a DLKR::DLAllocator</summary>
    [FieldOffset(0x0)]
    [Source("used to free the list")]
    public nint Allocator;

    /// <summary>First entry of the list.</summary>
    [FieldOffset(0x8)]
    [Source("vector of 8-byte entries, item ID and count")]
    public nint ListBegin;

    /// <summary>End of the used entries.</summary>
    [FieldOffset(0x10)]
    [Source("vector of 8-byte entries, set back to the start when cleared")]
    public nint ListEnd;

    /// <summary>End of the allocated entries.</summary>
    [FieldOffset(0x18)]
    [Source("vector of 8-byte entries")]
    public nint ListCapacityEnd;
}
