using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::WorldSoundManImp points to at 0x3F98. It has no vtable, so the game doesn't tell its name. Finds how near the closest sound source of each kind is and tells Wwise</summary>
[GameClass("CS::WorldSoundManImp+3F98")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct NearestSourceTracker
{
    /// <summary>Allocator of the map of sources</summary>
    [FieldOffset(0x0)]
    [Source("BFCCE0 allocates the map's nodes with it")]
    public nint SourcesAllocator;

    /// <summary>Head node of the map of sources</summary>
    [FieldOffset(0x8)]
    [Source("BFB7F0 adds a source for each map point of its type")]
    public nint SourcesHead;

    /// <summary>Number of sources</summary>
    [FieldOffset(0x10)]
    [Source("BFB7F0 checks it against the largest size of a map")]
    public long SourceCount;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;
}
