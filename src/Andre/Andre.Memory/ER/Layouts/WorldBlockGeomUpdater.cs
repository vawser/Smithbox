using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWorldBlockGeomUpdaterMT. Updates the assets of the map blocks on several threads</summary>
[GameClass("CS::CSWorldBlockGeomUpdaterMT", Vtable = 0x2A88E90, Size = 0x270)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x270)]
public unsafe struct WorldBlockGeomUpdater
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Array of work pieces, 64 at most.</summary>
    [FieldOffset(0x8)]
    [Source("entries of 0x28 bytes, one started per batch")]
    public nint TaskFragments;

    /// <summary>First of the pointers to the blocks to update this frame.</summary>
    [FieldOffset(0x10)]
    [Source("6BA7D0 takes the block for each work piece from the 64 places that start here")]
    public nint Blocks;

    /// <summary>Number of blocks to update this frame.</summary>
    [FieldOffset(0x218)]
    [Source("update adds blocks up to 64")]
    public long BlockCount;

    /// <summary>Work group the pieces run in.</summary>
    [FieldOffset(0x220)]
    [Source("6BA7D0 makes it with E846D0 and starts every work piece in it")]
    public nint WorkGroup;

    /// <summary>Function object that is run for each block.</summary>
    [FieldOffset(0x260)]
    [Source("6BA9F0 stores the function object copied from the caller, 6BA7D0 gives it to every work piece")]
    public nint UpdateFunction;

    /// <summary>Number of work pieces that are running.</summary>
    [FieldOffset(0x268)]
    [Source("set to the pieces started, 0 after the wait")]
    public int RunningCount;
}
