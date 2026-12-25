using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWorldBlockGeomUpdaterMT. Updates the assets of the map blocks on several threads</summary>
[GameClass("CS::CSWorldBlockGeomUpdaterMT", Vtable = 0x2C33490, Size = 0x270)]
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
    [Source("6F42B0 takes the block for each work piece from the places that start here")]
    public nint Blocks;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt64); copied to another object.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: inc.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Not named yet. Seen: is an index into a table; passed as rcx to 2436BA5.</summary>
    [FieldOffset(0x140)]
    public ulong Unk_140;

    /// <summary>Number of blocks to update this frame.</summary>
    [FieldOffset(0x218)]
    [Source("update adds blocks up to 64")]
    public long BlockCount;

    /// <summary>Work group the pieces run in.</summary>
    [FieldOffset(0x220)]
    [Source("6F42B0 makes it when it is null and starts every work piece in it, 6F4220 waits for it")]
    public nint WorkGroup;

    /// <summary>Function object that is run for each block.</summary>
    [FieldOffset(0x260)]
    [Source("6BD66FA, part of 6F42B0, stores the caller's function object at 228 and 6F42B0 gives it to every work piece; 6F40D0 destroys it through this")]
    public nint UpdateFunction;

    /// <summary>Number of work pieces that are running.</summary>
    [FieldOffset(0x268)]
    [Source("set to the pieces started, 0 after the wait")]
    public int RunningCount;
}
