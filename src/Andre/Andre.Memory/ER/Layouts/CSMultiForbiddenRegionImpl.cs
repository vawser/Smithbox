using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSMultiForbiddenRegionImpl. Its size isn't known: the struct ends at the last field found. Regions where multiplayer is not allowed.</summary>
[GameClass("CS::CSMultiForbiddenRegionImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x44)]
public unsafe struct CSMultiForbiddenRegionImpl
{
    [FieldOffset(0x0)]
    [Source("map allocator")]
    public nint Allocator;

    /// <summary>Head of the map from map ID to its regions.</summary>
    [FieldOffset(0x8)]
    [Source("A771B0 searches it by map ID")]
    public nint RegionsHead;

    [FieldOffset(0x10)]
    [Source("map size beside its head")]
    public long MapCount;

    /// <summary>Map of the position that is tested, -1 tests all maps nearby.</summary>
    [FieldOffset(0x18)]
    [Source("A77050 sets it each frame, A771B0 looks up its regions")]
    public int CheckedMapId;

    [FieldOffset(0x20)]
    [Source("A77050 sets it each frame, A771B0 tests it against the regions")]
    public Vector4 CheckedPosition;

    /// <summary>What the regions at the position forbid, as bits.</summary>
    [FieldOffset(0x30)]
    [Source("A771B0 combines the regions that hold the position, 509C10 tests 1 and 6FE300 tests 2")]
    public byte RegionFlags;

    /// <summary>Not named yet. Seen: passed as rdx to 96C77; tested for 0.</summary>
    [FieldOffset(0x40)]
    public uint Unk_40;
}
