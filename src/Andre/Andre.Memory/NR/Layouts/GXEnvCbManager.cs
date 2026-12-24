using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXSR::GXEnvCbManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXEnvCbManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF8)]
public unsafe struct GXEnvCbManager
{
    /// <summary>Lighting blocks asked for this frame, one list per thread: two pairs of ids and the weight between them.</summary>
    [FieldOffset(0x8)]
    [Source("function 1C85390 makes 16 arrays of 225 entries of 20h bytes; function 1C854B0 adds to the one that belongs to the calling thread")]
    public fixed ulong RequestLists[16];

    /// <summary>Number of entries in each of the lists.</summary>
    [FieldOffset(0x88)]
    [Source("function 1C854B0 raises the one of the calling thread; function 1C855C0 clears them")]
    public fixed uint RequestCounts[16];

    /// <summary>Constant buffer with one block for each different request.</summary>
    [FieldOffset(0xC8)]
    [Source("function 1C85390 makes it for 225 blocks of E0h bytes; function 1C85310 writes the finished blocks to it")]
    public nint ConstantBuffer;

    /// <summary>Requests of all threads without doubles.</summary>
    [FieldOffset(0xD0)]
    [Source("function 1C84B30 copies every request to it that is not in it yet; room for 225")]
    public nint MergedRequests;

    /// <summary>Pointers to the merged requests.</summary>
    [FieldOffset(0xD8)]
    [Source("function 1C84B30 stores the address of each entry of MergedRequests here and sorts them")]
    public nint MergedRequestPointers;

    [FieldOffset(0xE0)]
    [Source("function 1C84B30 stores how many requests are left after merging, at most 225")]
    public int MergedRequestCount;

    /// <summary>Points to a GXSR::GXEnvironmentManager</summary>
    [FieldOffset(0xE8)]
    [Source("constructor argument")]
    public nint EnvironmentManager;

    [FieldOffset(0xF0)]
    [Source("constructor argument")]
    public nint Allocator;
}
