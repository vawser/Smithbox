using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::WorldSoundManImp points to at 0x5C38. It has no vtable, so the game doesn't tell its name. Finds how near the closest sound source of each of five kinds is and tells Wwise</summary>
[GameClass("CS::WorldSoundManImp+5C38")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct NearestSourceTracker
{
    /// <summary>Allocator of the map of sources</summary>
    [FieldOffset(0x0)]
    [Source("AC1300 frees the head node of the map with it")]
    public nint SourcesAllocator;

    /// <summary>Head node of the map of sources</summary>
    [FieldOffset(0x8)]
    [Source("AC1710 walks the map: node +38 is the kind, +40 the position")]
    public nint SourcesHead;

    /// <summary>Number of sources</summary>
    [FieldOffset(0x10)]
    [Source("AC0E20 raises it for a new node")]
    public long SourceCount;

    /// <summary>Distance from the player to the closest source of each kind, at most 200</summary>
    [FieldOffset(0x18)]
    [Source("AC1710 starts them at 200, lowers each to the nearest source of its kind and sends them with DC6A40")]
    public fixed float NearestDistances[5];

    [FieldOffset(0x2C)]
    public byte Unk_2C;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;
}
