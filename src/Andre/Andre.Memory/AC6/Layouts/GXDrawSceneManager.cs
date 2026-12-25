using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXBS::GXDrawSceneManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXDrawSceneManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x330)]
public unsafe struct GXDrawSceneManager
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    [Source("function 23E46B0 sets it up; 23E4A60, which makes a manager that shares its allocators, uses a given one instead")]
    public GXLinearAllocator OwnAllocator;

    /// <summary>Memory for the draw items of the current frame.</summary>
    [FieldOffset(0x78)]
    [Source("function 23E46B0 points it at OwnAllocator, 23E4A60 at the given one; 23E3E60 takes the memory for the sorted items from it")]
    public nint FrameAllocator;

    [FieldOffset(0x80)]
    [Source("function 23E46B0 makes it from its argument heap; 23E4A60 shares that of the parent")]
    public GXLinearAllocator* SecondAllocator;

    [FieldOffset(0x88)]
    [Source("function 23E46B0 stores the heap that SecondAllocator and the pass allocators are made from")]
    public nint AllocatorOwner;

    /// <summary>Memory for pass contexts, used every other frame.</summary>
    [FieldOffset(0x90)]
    [Source("function 23E46B0 makes it from the same heap; 24D8CD0 picks this one or the next by PassAllocatorIndex")]
    public GXLinearAllocator* PassAllocatorA;

    /// <summary>Memory for pass contexts, used in the frames between.</summary>
    [FieldOffset(0x98)]
    [Source("function 23E46B0 makes it; takes turns with PassAllocatorA")]
    public GXLinearAllocator* PassAllocatorB;

    /// <summary>Not named yet. Seen: copied to GXBS::GXDrawSceneManager+318; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 50.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    /// <summary>Which pass allocator is used in the current frame.</summary>
    [FieldOffset(0x11C)]
    [Source("23E3E60 flips it between 0 and 1 each frame after it asked the allocator it stood on for its free size; 24D8CD0 picks one with it")]
    public int PassAllocatorIndex;

    [FieldOffset(0x120)]
    [Source("first member of the list DrawItemChunksBegin; 23E3E60 frees the list with it")]
    public nint DrawItemChunksAllocator;

    /// <summary>Draw items collected this frame, in chunks.</summary>
    [FieldOffset(0x128)]
    [Source("function 23E3E60 goes through its entries, each a pointer to items and their number")]
    public nint DrawItemChunksBegin;

    [FieldOffset(0x130)]
    [Source("end of the same list (function 23E3E60)")]
    public nint DrawItemChunksEnd;

    [FieldOffset(0x138)]
    [Source("third pointer of the same list; 23E2E80 checks from it whether the list has room")]
    public nint DrawItemChunksCapacityEnd;

    /// <summary>Not named yet. Seen: copied to GXBS::GXDrawSceneManager+1D0; compared with GXBS::GXDrawSceneManager+1D0; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x1C8)]
    public ulong Unk_1C8;

    /// <summary>Not named yet. Seen: compared with a calculation with GXBS::GXDrawSceneManager+1C8; compared with GXBS::GXDrawSceneManager+1C8; set to GXBS::GXDrawSceneManager+1C8.</summary>
    [FieldOffset(0x1D0)]
    public ulong Unk_1D0;

    [FieldOffset(0x260)]
    [Source("23E4E90 grows the list SceneInfoTasksBegin with it")]
    public nint SceneInfoTasksAllocator;

    /// <summary>Scene information tasks of the manager.</summary>
    [FieldOffset(0x268)]
    [Source("function 23E4E90 adds the scene information task of a drawn scene (22F1790); 23E32F0 deletes them all before the items are sorted")]
    public nint SceneInfoTasksBegin;

    [FieldOffset(0x270)]
    [Source("23E4E90 adds at the end")]
    public nint SceneInfoTasksEnd;

    /// <summary>Copies of the scene's render pass.</summary>
    [FieldOffset(0x2B0)]
    [Source("23E46B0 creates it; 22EFB70 gives it the finished render pass context through 2525830")]
    public GXRenderPassCopies* PassCopies;

    /// <summary>Every draw item of the frame in drawing order.</summary>
    [FieldOffset(0x2B8)]
    [Source("function 23E3E60 copies the chunks into it and sorts it")]
    public nint SortedDrawItems;

    [FieldOffset(0x2C0)]
    [Source("function 23E3E60 stores the sum of the chunk counts")]
    public uint SortedDrawItemCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; set to GXBS::GXDrawSceneManager+A0.</summary>
    [FieldOffset(0x318)]
    public ulong Unk_318;

    /// <summary>Not named yet. Seen: points to a table of 1-byte steps (UInt32); points to a table of 8-byte steps (UInt32); points to a table of 1-byte steps (UInt64).</summary>
    [FieldOffset(0x320)]
    public ulong Unk_320;

    /// <summary>Not named yet. Seen: compared with -1; passed as rdx to 23E40A0; shr 20h.</summary>
    [FieldOffset(0x328)]
    public ulong Unk_328;
}
