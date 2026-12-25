using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSGeomModelInsDelayCreatorImp. Creates asset models off the main thread</summary>
[GameClass("CS::CSGeomModelInsDelayCreatorImp", Vtable = 0x2A86960, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct GeomModelDelayCreator
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the request list.</summary>
    [FieldOffset(0x8)]
    [Source("69E9A0 frees the list after it with it")]
    public nint RequestAllocator;

    /// <summary>Start of the queued model requests.</summary>
    [FieldOffset(0x10)]
    [Source("first entry of the queued request list")]
    public nint RequestsBegin;

    /// <summary>End of the queued model requests.</summary>
    [FieldOffset(0x18)]
    [Source("one past the last queued request")]
    public nint RequestsEnd;

    /// <summary>End of the memory held for requests.</summary>
    [FieldOffset(0x20)]
    [Source("the list grows when the end reaches it")]
    public nint RequestsCapacityEnd;

    [FieldOffset(0x28)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask;

    [FieldOffset(0x50)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_50;

    [FieldOffset(0x78)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    /// <summary>Models are being created now.</summary>
    [FieldOffset(0xA1)]
    [Source("set when the work starts, cleared after the wait")]
    public bool IsRunning;

    /// <summary>The background work.</summary>
    [FieldOffset(0xA8)]
    [Source("created in the constructor and started by update")]
    public CSEzWork* Work;

    /// <summary>Memory of the work piece that is handed to the worker threads; holds an object only while the work runs.</summary>
    [FieldOffset(0xB0)]
    [Source("69E4F0 takes 48 bytes for it, 69E9A0 waits for the work, destroys the object in it and frees the memory")]
    public nint WorkItem;

    /// <summary>Handle of the running work.</summary>
    [FieldOffset(0xB8)]
    [Source("69E9A0 waits for the work with it and releases it")]
    public nint WorkHandle;
}
