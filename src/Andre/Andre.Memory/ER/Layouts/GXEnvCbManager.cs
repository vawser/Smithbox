using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXEnvCbManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXEnvCbManager", Vtable = 0x2F26258)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF8)]
public unsafe struct GXEnvCbManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Lighting blocks asked for this frame, one list per thread: two pairs of ids and the weight between them.</summary>
    [FieldOffset(0x8)]
    [Source("function 1AD1CF0 makes 16 arrays of 225 entries of 20h bytes; function 1AD1E10 adds to the one that belongs to the calling thread")]
    public fixed ulong RequestLists[16];

    /// <summary>Number of entries in each of the lists.</summary>
    [FieldOffset(0x88)]
    [Source("function 1AD1E10 raises the one of the calling thread")]
    public fixed uint RequestCounts[16];

    /// <summary>Constant buffer with one block for each different request.</summary>
    [FieldOffset(0xC8)]
    [Source("function 1AD1CF0 makes it for 225 blocks of E0h bytes; the finished blocks are written to it")]
    public nint ConstantBuffer;

    /// <summary>Requests of all threads without doubles.</summary>
    [FieldOffset(0xD0)]
    [Source("function 1AD1760 copies every request to it that is not in it yet; room for 225")]
    public nint MergedRequests;

    /// <summary>Pointers to the merged requests.</summary>
    [FieldOffset(0xD8)]
    [Source("function 1AD1760 stores the address of each entry of MergedRequests here and sorts them")]
    public nint MergedRequestPointers;

    [FieldOffset(0xE0)]
    [Source("function 1AD1760 stores how many requests are left after merging, at most 225")]
    public int MergedRequestCount;

    [FieldOffset(0xE8)]
    [Source("constructor argument")]
    public GXEnvironmentManager* EnvironmentManager;

    [FieldOffset(0xF0)]
    [Source("constructor argument")]
    public nint Allocator;
}
