using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::WorldGridAreaChr. Its size isn't known: the struct ends at the last field found. Characters of a map area made of tiles, which come and go</summary>
[GameClass("CS::WorldGridAreaChr")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct WorldGridAreaChr
{
    /// <summary>Not named yet. Seen: points to an object: reads its +30 (UInt8).</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Head node of the map from map ID to the characters of the block.</summary>
    [FieldOffset(0x20)]
    [Source("95BDC0 goes through the tree and asks the object of each node")]
    public nint Blocks;
}
