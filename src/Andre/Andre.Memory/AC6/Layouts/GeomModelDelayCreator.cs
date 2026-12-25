using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSGeomModelInsDelayCreatorImp. Creates asset models off the main thread</summary>
[GameClass("CS::CSGeomModelInsDelayCreatorImp", Vtable = 0x38BAC10, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct GeomModelDelayCreator
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the request list.</summary>
    [FieldOffset(0x8)]
    [Source("BB8220 frees the list after it with it")]
    public nint RequestAllocator;

    /// <summary>Start of the queued model requests.</summary>
    [FieldOffset(0x10)]
    [Source("BB8C70 walks the requests from here")]
    public nint RequestsBegin;

    /// <summary>End of the queued model requests.</summary>
    [FieldOffset(0x18)]
    [Source("BB8C70 stops here, BB8950 starts work only when it differs from the start")]
    public nint RequestsEnd;

    /// <summary>End of the memory held for requests.</summary>
    [FieldOffset(0x20)]
    [Source("constructor BB7D70 makes room for 2048 requests with it")]
    public nint RequestsCapacityEnd;

    [FieldOffset(0x28)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask;

    [FieldOffset(0x50)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_50;

    [FieldOffset(0x78)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    /// <summary>Asks the running work to stop; the rest is done later.</summary>
    [FieldOffset(0xA0)]
    [Source("BB8950 sets it before it waits for the work, BB8C70 leaves its loop when it is set and clears it")]
    public bool IsStopRequested;

    /// <summary>Models are being created now.</summary>
    [FieldOffset(0xA1)]
    [Source("BB8950 and BB8220 wait for the work when it is set and clear it after")]
    public bool IsRunning;

    /// <summary>The background work.</summary>
    [FieldOffset(0xA8)]
    [Source("BB8220 destroys it and frees its memory")]
    public CSEzWork* Work;

    /// <summary>Memory of the work piece that is handed to the worker threads; holds an object only while the work runs.</summary>
    [FieldOffset(0xB0)]
    [Source("BB7D70 takes the memory for it, BB8220 waits for the work and destroys the object in it")]
    public nint WorkItem;

    /// <summary>Handle of the running work.</summary>
    [FieldOffset(0xB8)]
    [Source("BB8950 and BB8220 wait for the work with it and release it")]
    public nint WorkHandle;
}
