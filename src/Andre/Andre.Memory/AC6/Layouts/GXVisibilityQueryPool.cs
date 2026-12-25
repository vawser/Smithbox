using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What GXSR::GXRenderingSystem points to at 0xD618. It has no vtable, so the game doesn't tell its name. Reuses GPU visibility queries. Queries in use are read once their result is there; released ones go back to the free list.</summary>
[GameClass("GXSR::GXRenderingSystem+D618")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE8)]
public unsafe struct GXVisibilityQueryPool
{
    [FieldOffset(0x0)]
    [Source("function 24F9B20 makes new queries with it")]
    public nint Allocator;

    [FieldOffset(0x8)]
    [Source("24F98A0 frees the list FreeQueriesBegin with it; 24F9B20 grows it")]
    public nint FreeQueriesAllocator;

    [FieldOffset(0x10)]
    [Source("function 24F9B20 makes the queries and puts them here; 24F9D10 puts released ones back")]
    public nint FreeQueriesBegin;

    [FieldOffset(0x18)]
    [Source("function 24F9D10 adds released queries here")]
    public nint FreeQueriesEnd;

    [FieldOffset(0x20)]
    [Source("function 24F9D10 makes the list longer when FreeQueriesEnd reaches it")]
    public nint FreeQueriesCapacityEnd;

    [FieldOffset(0x28)]
    [Source("24F98A0 frees the list ActiveQueriesBegin with it; 24F9B20 grows it")]
    public nint ActiveQueriesAllocator;

    /// <summary>Queries in use.</summary>
    [FieldOffset(0x30)]
    [Source("function 24F9D10 collects those in state 3 so that their result is read")]
    public nint ActiveQueriesBegin;

    [FieldOffset(0x38)]
    [Source("function 24F9D10 goes from ActiveQueriesBegin to here")]
    public nint ActiveQueriesEnd;

    [FieldOffset(0x40)]
    [Source("function 24F9B20 makes the list longer when ActiveQueriesEnd reaches it")]
    public nint ActiveQueriesCapacityEnd;

    [FieldOffset(0x48)]
    [Source("24F98A0 frees the list ReleasedQueriesBegin with it")]
    public nint ReleasedQueriesAllocator;

    /// <summary>Queries that are no longer needed and go back to the free list.</summary>
    [FieldOffset(0x50)]
    [Source("function 24F9D10 takes each query that is no longer busy (256FE00) out of this list and the active one, resets it and puts it on the free list")]
    public nint ReleasedQueriesBegin;

    [FieldOffset(0x58)]
    [Source("function 24F9D10 goes from ReleasedQueriesBegin to here")]
    public nint ReleasedQueriesEnd;

    [FieldOffset(0x60)]
    [Source("destructor 24F98A0 clears it with ReleasedQueriesBegin and ReleasedQueriesEnd")]
    public nint ReleasedQueriesCapacityEnd;

    [FieldOffset(0x68)]
    [Source("24F98A0 destroys it with 293CF10; 24F9D10 takes it with 293CF80 while it changes the lists")]
    public DLPlainLightMutex Lock;

    [FieldOffset(0x98)]
    [Source("2671DE0 grows the list that starts here; 24F9B20 passes this part to each new query")]
    public nint GpuQueriesAllocator;

    /// <summary>Query objects of the graphics interface that are free to use.</summary>
    [FieldOffset(0xA0)]
    [Source("2671C70 releases every entry from here to the end; 2671DE0 makes the entries through 28F4E30")]
    public nint GpuQueriesBegin;

    [FieldOffset(0xA8)]
    [Source("2671D20 takes the last entry before it")]
    public nint GpuQueriesEnd;

    [FieldOffset(0xB0)]
    [Source("2672050 makes the list longer when there is no room up to here")]
    public nint GpuQueriesCapacityEnd;

    [FieldOffset(0xB8)]
    [Source("2671D20 takes it with 293CF80 while it changes the list")]
    public DLPlainLightMutex GpuQueriesLock;
}
