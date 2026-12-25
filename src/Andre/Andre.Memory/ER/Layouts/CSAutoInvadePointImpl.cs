using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSAutoInvadePointImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSAutoInvadePointImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct CSAutoInvadePointImpl
{
    [FieldOffset(0x0)]
    [Source("first member of the map at 8")]
    public nint MapsAllocator;

    /// <summary>Map from a map ID to its invasion points.</summary>
    [FieldOffset(0x8)]
    [Source("A6A4E0 adds the points of a loaded map, A6AE10 takes them out")]
    public nint Maps;

    /// <summary>Number of maps with invasion points loaded.</summary>
    [FieldOffset(0x10)]
    [Source("size of the map of invasion point files")]
    public long MapCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 54BF6EF.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as r9 to 54BF6EF.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Sum of the world shifts so far.</summary>
    [FieldOffset(0x40)]
    [Source("moved along with the world shift; same call as the characters and the navmesh")]
    public Vector4 WorldOffset;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;
}
