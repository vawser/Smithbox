using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSHkAiManager. Its size isn't known: the struct ends at the last field found. Owns the Havok AI world, where characters look for their paths.</summary>
[GameClass("CSHkAiManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct CSHkAiManager
{
    /// <summary>The Havok AI world: navmesh queries and path search.</summary>
    [FieldOffset(0x20)]
    [Source("13DF8D0 makes it with 13E8B20 and sets it up with 13F11F0")]
    public CSHkAiWorld* HkAiWorld;

    /// <summary>Not named yet. Seen: passed as r8 to 13E8B20 sets up or destroys CS::CSHkAiWorld.</summary>
    [FieldOffset(0x28)]
    public uint Unk_28;

    /// <summary>Not named yet. Seen: passed as r9 to 13E8B20 sets up or destroys CS::CSHkAiWorld.</summary>
    [FieldOffset(0x2C)]
    public uint Unk_2C;

    [FieldOffset(0x30)]
    public uint Unk_30;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; passed as rcx to 592F26.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    [Source("allocator of the std::list emptied by 13DF9E0")]
    public nint PendingIdsAllocator;

    /// <summary>inferred: Head of the list of navmesh section IDs that the running step still uses.</summary>
    [FieldOffset(0x48)]
    [Source("13DFBE0 looks an ID up in it and answers yes when it is missing; 13DF9E0 empties it when the AI world ends a step")]
    public nint PendingIdsHead;

    /// <summary>Number of entries in the list.</summary>
    [FieldOffset(0x50)]
    [Source("13DF9E0 sets it to 0 with the list")]
    public long PendingIdCount;
}
