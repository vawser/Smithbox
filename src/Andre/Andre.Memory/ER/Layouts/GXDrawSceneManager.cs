using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXBS::GXDrawSceneManager</summary>
[GameClass("GXBS::GXDrawSceneManager", Vtable = 0x3037F60, Size = 0x220)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x220)]
public unsafe struct GXDrawSceneManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("used unless a parent's allocator is given")]
    public GXLinearAllocator OwnAllocator;

    /// <summary>Memory for the draw items of the current frame.</summary>
    [FieldOffset(0x58)]
    [Source("points at OwnAllocator or at the parent's")]
    public nint FrameAllocator;

    [FieldOffset(0x60)]
    [Source("made from the owned heap, or shared with the parent")]
    public GXLinearAllocator* SecondAllocator;

    [FieldOffset(0x68)]
    [Source("freed with the three allocators; null when they are shared")]
    public nint AllocatorOwner;

    /// <summary>Memory for pass contexts, used every other frame.</summary>
    [FieldOffset(0x70)]
    [Source("made from the same heap as SecondAllocator; it and the next one take turns by a number at A4h that flips each time the items are sorted, and pass contexts are given the current one")]
    public GXLinearAllocator* PassAllocatorA;

    /// <summary>Memory for pass contexts, used in the frames between.</summary>
    [FieldOffset(0x78)]
    [Source("takes turns with PassAllocatorA")]
    public GXLinearAllocator* PassAllocatorB;

    /// <summary>Which pass allocator is used in the current frame.</summary>
    [FieldOffset(0xA4)]
    [Source("1B46E90 flips it between 0 and 1 each frame and empties the allocator it stood on; 1B304C0 picks one with it")]
    public int PassAllocatorIndex;

    [FieldOffset(0xA8)]
    [Source("first member of the list DrawItemChunksBegin; 1B46E90 frees the list with it")]
    public nint DrawItemChunksAllocator;

    /// <summary>Draw items collected this frame, in chunks.</summary>
    [FieldOffset(0xB0)]
    [Source("each entry is a pointer to items and their number")]
    public nint DrawItemChunksBegin;

    [FieldOffset(0xB8)]
    [Source("end of the same list")]
    public nint DrawItemChunksEnd;

    [FieldOffset(0xC0)]
    [Source("the list grows when the end reaches it")]
    public nint DrawItemChunksCapacityEnd;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 1AFE470.</summary>
    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 1B15850.</summary>
    [FieldOffset(0x148)]
    public ulong Unk_148;

    /// <summary>Not named yet. Seen: copied to GXBS::GXDrawSceneManager+158; compared with GXBS::GXDrawSceneManager+158; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x150)]
    public ulong Unk_150;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 1B15850.</summary>
    [FieldOffset(0x178)]
    public ulong Unk_178;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x180)]
    public ulong Unk_180;

    [FieldOffset(0x1A8)]
    [Source("1B47880 grows the list SceneInfoTasksBegin with it")]
    public nint SceneInfoTasksAllocator;

    /// <summary>Scene information tasks of the manager.</summary>
    [FieldOffset(0x1B0)]
    [Source("1B47880 adds a GXSceneInfoTask; 1B46CE0 deletes them all")]
    public nint SceneInfoTasksBegin;

    [FieldOffset(0x1B8)]
    [Source("1B47880 adds at the end")]
    public nint SceneInfoTasksEnd;

    [FieldOffset(0x1C0)]
    [Source("1B47880 grows the list when SceneInfoTasksEnd reaches it")]
    public nint SceneInfoTasksCapacityEnd;

    /// <summary>Copies of the scene's render pass.</summary>
    [FieldOffset(0x1D8)]
    [Source("1B474B0 creates it; 1A0DDC0 gives it the finished render pass context through 1B68C20")]
    public GXRenderPassCopies* PassCopies;

    /// <summary>Every draw item of the frame in drawing order.</summary>
    [FieldOffset(0x1E0)]
    [Source("the chunks are copied into it and sorted")]
    public nint SortedDrawItems;

    [FieldOffset(0x1E8)]
    [Source("sum of the chunk counts")]
    public uint SortedDrawItemCount;

    /// <summary>Not named yet. Seen: set to the result of 1F206F0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x1F0)]
    public ulong Unk_1F0;

    /// <summary>Not named yet. Seen: set to the result of 1B47A20; points to an object: reads its +0 (UInt64); passed as r9 to 1B47FF0.</summary>
    [FieldOffset(0x1F8)]
    public ulong Unk_1F8;
}
