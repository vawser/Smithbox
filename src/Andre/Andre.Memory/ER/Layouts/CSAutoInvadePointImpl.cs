using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSAutoInvadePointImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSAutoInvadePointImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct CSAutoInvadePointImpl
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Number of maps with invasion points loaded.</summary>
    [FieldOffset(0x10)]
    [Source("size of the map of invasion point files")]
    public long MapCount;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Sum of the world shifts so far.</summary>
    [FieldOffset(0x40)]
    [Source("moved along with the world shift; same call as the characters and the navmesh")]
    public Vector4 WorldOffset;

    [FieldOffset(0x50)]
    public ulong Unk_50;
}
