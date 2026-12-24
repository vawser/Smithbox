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

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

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

    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    [FieldOffset(0x148)]
    public ulong Unk_148;

    [FieldOffset(0x150)]
    public ulong Unk_150;

    [FieldOffset(0x178)]
    public ulong Unk_178;

    [FieldOffset(0x180)]
    public ulong Unk_180;

    [FieldOffset(0x1A8)]
    public ulong Unk_1A8;

    [FieldOffset(0x1B0)]
    public ulong Unk_1B0;

    [FieldOffset(0x1D8)]
    public GXDrawSceneManager_1D8* Unk_1D8;

    /// <summary>Every draw item of the frame in drawing order.</summary>
    [FieldOffset(0x1E0)]
    [Source("the chunks are copied into it and sorted")]
    public nint SortedDrawItems;

    [FieldOffset(0x1E8)]
    [Source("sum of the chunk counts")]
    public uint SortedDrawItemCount;

    [FieldOffset(0x1F0)]
    public ulong Unk_1F0;

    [FieldOffset(0x1F8)]
    public ulong Unk_1F8;
}
