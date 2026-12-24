using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXBS::GXDrawSceneManager. Holds the draw items and passes of a scene.</summary>
[GameClass("GXBS::GXDrawSceneManager", Size = 0xA30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA30)]
public unsafe struct GXDrawSceneManager
{
    /// <summary>Allocator used when the manager has no parent.</summary>
    [FieldOffset(0x8)]
    [Source("constructed in place by 1D1DDA0")]
    public GXLinearAllocator OwnAllocator;

    /// <summary>Memory for the draw items of the current frame.</summary>
    [FieldOffset(0x78)]
    [Source("function 1D1FBD0 points it at OwnAllocator, function 1D20040 at the one it is given")]
    public nint FrameAllocator;

    [FieldOffset(0x80)]
    [Source("function 1D1FBD0 makes it, function 1D20040 takes the parent's")]
    public GXLinearAllocator* SecondAllocator;

    /// <summary>Heap that owns the allocators; empty when they are the parent's.</summary>
    [FieldOffset(0x88)]
    [Source("function 1D1FBD0 keeps the heap that it made the allocators from")]
    public nint AllocatorOwner;

    /// <summary>Memory for pass contexts.</summary>
    [FieldOffset(0x90)]
    [Source("function 1D1FBD0 makes it; PassAllocatorIndex picks this one or the next")]
    public GXLinearAllocator* PassAllocatorA;

    /// <summary>Memory for pass contexts.</summary>
    [FieldOffset(0x98)]
    [Source("the other choice of PassAllocatorIndex")]
    public GXLinearAllocator* PassAllocatorB;

    [FieldOffset(0xA0)]
    [Source("constructor argument")]
    public nint Allocator;

    /// <summary>Which pass allocator is in use (0 or 1).</summary>
    [FieldOffset(0x10C)]
    [Source("function 1CFB750 picks one of the two pass allocators with it and gives it to the new pass context")]
    public int PassAllocatorIndex;

    /// <summary>Scene information tasks of the manager.</summary>
    [FieldOffset(0x258)]
    [Source("function 1D20500 looks here for a task before adding it")]
    public nint SceneInfoTasksBegin;

    [FieldOffset(0x260)]
    [Source("function 1D20500 stops there and adds new tasks there")]
    public nint SceneInfoTasksEnd;

    [FieldOffset(0x268)]
    [Source("function 1D20500 lets the list grow when the end reaches it")]
    public nint SceneInfoTasksCapacityEnd;

    [FieldOffset(0x270)]
    [Source("function 1D20500 takes it while it adds a task")]
    public nint SceneInfoTasksLock;
}
