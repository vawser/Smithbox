using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSGeomModelInsDelayCreatorImp. Its size isn't known: the struct ends at the last field found. Creates asset models off the main thread</summary>
[GameClass("CS::CSGeomModelInsDelayCreatorImp", Vtable = 0x2C330E8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct GeomModelDelayCreator
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the request list.</summary>
    [FieldOffset(0x8)]
    [Source("6EF3B50 stores the heap at the start of the list")]
    public nint RequestAllocator;

    /// <summary>Start of the queued model requests.</summary>
    [FieldOffset(0x10)]
    [Source("first entry of the list 6DF580 adds to")]
    public nint RequestsBegin;

    /// <summary>End of the queued model requests.</summary>
    [FieldOffset(0x18)]
    [Source("one past the last queued request")]
    public nint RequestsEnd;

    /// <summary>End of the memory held for requests.</summary>
    [FieldOffset(0x20)]
    [Source("6DF580 grows the list when the end reaches it")]
    public nint RequestsCapacityEnd;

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
    [Source("6DEBB0 takes the memory, 6DF490 makes the work object in it, 6DF430 waits for the work and destroys the object")]
    public nint WorkItem;

    /// <summary>Handle of the running work.</summary>
    [FieldOffset(0xB8)]
    [Source("6DF430 waits for the work with it and releases it")]
    public nint WorkHandle;
}
