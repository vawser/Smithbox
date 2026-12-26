using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXBS::GXDrawSceneManager</summary>
[GameClass("GXBS::GXDrawSceneManager", Vtable = 0x325A978, Size = 0x200)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x200)]
public unsafe struct GXDrawSceneManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not used by managers that share the allocators of the main one.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 2E6B50 sets it up in place; 2E6FA0 gives it its memory and uses it as FrameAllocator")]
    public GXLinearAllocator OwnAllocator;

    /// <summary>Memory for the draw items of the current frame.</summary>
    [FieldOffset(0x50)]
    [Source("2E6FA0 points it at OwnAllocator; 15B6D0 copies it from the main manager; 2E72D0 gets the sorted draw items from it; 15B960 empties it each frame")]
    public nint FrameAllocator;

    [FieldOffset(0x58)]
    [Source("2E6FA0 makes it; 15B6D0 copies it from the main manager")]
    public GXLinearAllocator* SecondAllocator;

    [FieldOffset(0x60)]
    [Source("2E7180 frees the allocators through it; null when they are shared")]
    public nint AllocatorOwner;

    /// <summary>Memory for pass contexts, used every other frame.</summary>
    [FieldOffset(0x68)]
    [Source("2E6FA0 makes it; 15B960 empties the one PassAllocatorIndex stands on; 2E72D0 flips the index each frame")]
    public GXLinearAllocator* PassAllocatorA;

    /// <summary>Memory for pass contexts, used in the frames between.</summary>
    [FieldOffset(0x70)]
    [Source("2E6FA0 makes it; takes turns with PassAllocatorA")]
    public GXLinearAllocator* PassAllocatorB;

    [FieldOffset(0x78)]
    public DLPlainSpinLock DLPlainSpinLock;

    [FieldOffset(0x88)]
    public DLPlainSpinLock DLPlainSpinLock_88;

    /// <summary>Which pass allocator is used in the current frame.</summary>
    [FieldOffset(0x9C)]
    [Source("2E72D0 flips it between 0 and 1 each frame and empties the allocator it stood on; 2F5FD0 picks one with it")]
    public int PassAllocatorIndex;

    [FieldOffset(0xA0)]
    [Source("first member of the list DrawItemChunksBegin; 2E72D0 frees the list with it")]
    public nint DrawItemChunksAllocator;

    /// <summary>Draw items collected this frame, in chunks: a pointer to the items and their number.</summary>
    [FieldOffset(0xA8)]
    [Source("2E72D0 copies the items of every chunk to SortedDrawItems and empties it; 2E6E10 frees it")]
    public nint DrawItemChunksBegin;

    [FieldOffset(0xB0)]
    [Source("end of the vector at +A8 (2E6B50, 2E72D0)")]
    public nint DrawItemChunksEnd;

    [FieldOffset(0xB8)]
    [Source("third pointer of the vector at +A8, cleared by 2E6B50")]
    public nint DrawItemChunksCapacityEnd;

    /// <summary>Draw items of the frame are still being collected. Nothing was found that reads it.</summary>
    [FieldOffset(0xC0)]
    [Source("15BA10 and 37A3F0 set it where they clear SortedDrawItems for a new frame; 2E72D0 clears it once the items are sorted")]
    public bool IsCollectingDrawItems;

    [FieldOffset(0x128)]
    [Source("2E7690 grows the list ModelInstanceTasksBegin with it")]
    public nint ModelInstanceTasksAllocator;

    /// <summary>Tasks that draw many instances of a model.</summary>
    [FieldOffset(0x130)]
    [Source("2E7690 adds a GXModelInstanceForTask; 2E77D0 deletes them all")]
    public nint ModelInstanceTasksBegin;

    [FieldOffset(0x138)]
    [Source("2E7690 adds at the end")]
    public nint ModelInstanceTasksEnd;

    [FieldOffset(0x140)]
    [Source("2E7690 grows the list when the end reaches it")]
    public nint ModelInstanceTasksCapacityEnd;

    [FieldOffset(0x148)]
    [Source("2E7690 takes it around the change of the list")]
    public DLPlainSpinLock ModelInstanceTasksLock;

    [FieldOffset(0x158)]
    [Source("2E75F0 grows the list EntityDrawTasksBegin with it")]
    public nint EntityDrawTasksAllocator;

    /// <summary>Tasks that draw the objects of the scene.</summary>
    [FieldOffset(0x160)]
    [Source("2E75F0 adds a GXEntityDrawForTask")]
    public nint EntityDrawTasksBegin;

    [FieldOffset(0x168)]
    [Source("2E75F0 adds at the end")]
    public nint EntityDrawTasksEnd;

    [FieldOffset(0x170)]
    [Source("2E75F0 grows the list when the end reaches it")]
    public nint EntityDrawTasksCapacityEnd;

    [FieldOffset(0x178)]
    [Source("2E75F0 takes it around the change of the list")]
    public DLPlainSpinLock EntityDrawTasksLock;

    [FieldOffset(0x188)]
    [Source("2E7730 grows the list SceneInfoTasksBegin with it")]
    public nint SceneInfoTasksAllocator;

    /// <summary>Scene information tasks of the manager.</summary>
    [FieldOffset(0x190)]
    [Source("2E7730 adds a GXSceneInfoTask; 2E77D0 deletes them all")]
    public nint SceneInfoTasksBegin;

    [FieldOffset(0x198)]
    [Source("2E7730 adds at the end")]
    public nint SceneInfoTasksEnd;

    [FieldOffset(0x1A0)]
    [Source("2E7730 grows the list when SceneInfoTasksEnd reaches it")]
    public nint SceneInfoTasksCapacityEnd;

    [FieldOffset(0x1A8)]
    public DLPlainSpinLock DLPlainSpinLock_1A8;

    /// <summary>Copies of the scene's render pass.</summary>
    [FieldOffset(0x1B8)]
    [Source("1FB280 fills it with copies of a render pass through 379A20; 2E7180 destroys it")]
    public GXRenderPassCopies* PassCopies;

    /// <summary>Every draw item of the frame in drawing order.</summary>
    [FieldOffset(0x1C0)]
    [Source("2E72D0 copies the chunks into it and sorts them; 15BA10 clears it")]
    public nint SortedDrawItems;

    [FieldOffset(0x1C8)]
    [Source("2E72D0 stores the number of items in SortedDrawItems; 15BA10 clears it")]
    public uint SortedDrawItemCount;

    /// <summary>Not named yet. Seen: set to the result of 1A0EBC0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x1D0)]
    public ulong Unk_1D0;

    /// <summary>Not named yet. Seen: set to the result of 2E8AC0; points to an object: reads its +0 (UInt64); passed as r9 to 2E7FF0.</summary>
    [FieldOffset(0x1D8)]
    public ulong Unk_1D8;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x1F0)]
    public nint DLNonCopyable;
}
