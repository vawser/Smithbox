using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSR::GXEnvCbManager</summary>
[GameClass("GXSR::GXEnvCbManager", Vtable = 0x3E6FC48, Size = 0x100)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x100)]
public unsafe struct GXEnvCbManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Lighting blocks asked for this frame, one list per thread: two pairs of ids and the weight between them.</summary>
    [FieldOffset(0x8)]
    [Source("function 24638A0 makes 16 arrays of 225 entries of 20h bytes; function 24639C0 adds to the one that belongs to the calling thread")]
    public fixed ulong RequestLists[16];

    /// <summary>Number of requests in each of the lists.</summary>
    [FieldOffset(0x88)]
    [Source("function 24638A0 clears the 16 numbers; 24639C0 adds 1 to that of the calling thread for a new request")]
    public fixed int RequestCounts[16];

    /// <summary>Constant buffer with one block for each different request.</summary>
    [FieldOffset(0xC8)]
    [Source("function 24638A0 makes it for 225 blocks of E0h bytes")]
    public nint ConstantBuffer;

    /// <summary>Requests of all threads without doubles.</summary>
    [FieldOffset(0xD0)]
    [Source("function 2463250 copies every request to it that is not in it yet; room for 225")]
    public nint MergedRequests;

    /// <summary>Pointers to the merged requests.</summary>
    [FieldOffset(0xD8)]
    [Source("function 2463250 stores the address of each entry of MergedRequests here and sorts them")]
    public nint MergedRequestPointers;

    [FieldOffset(0xE0)]
    [Source("function 2463250 stores how many requests are left after merging, at most 225")]
    public int MergedRequestCount;

    [FieldOffset(0xE8)]
    [Source("constructor 2463070 stores its argument")]
    public GXEnvironmentManager* EnvironmentManager;

    [FieldOffset(0xF0)]
    [Source("constructor 2463070 stores its argument; 24638A0 makes the lists with it")]
    public nint Allocator;
}
