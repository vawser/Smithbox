using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::WorldAreaRes. The files of a map area with a fixed set of blocks</summary>
[GameClass("CS::WorldAreaRes", Vtable = 0x38A1BA8, Size = 0x1E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1E0)]
public unsafe struct WorldAreaRes
{
    [FieldOffset(0x0)]
    public WorldAreaResBase Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +30 (UInt8); points to an object: reads its +38 (UInt32); points to an object: reads its +B (UInt8).</summary>
    [FieldOffset(0x1C8)]
    public ulong Unk_1C8;

    /// <summary>Number of map blocks in the area.</summary>
    [FieldOffset(0x1D0)]
    [Source("B3FED0 stores it, the loops over the blocks end with it")]
    public int BlockCount;

    /// <summary>Files of the area's map blocks, one entry after the other.</summary>
    [FieldOffset(0x1D8)]
    [Source("B3FED0 stores it, B3FFF0 walks it in steps of 0x740 bytes")]
    public WorldBlockRes* Blocks;
}
