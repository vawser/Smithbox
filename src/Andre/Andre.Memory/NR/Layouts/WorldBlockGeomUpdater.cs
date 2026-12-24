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

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x140)]
    public ulong Unk_140;

    /// <summary>Number of blocks to update this frame.</summary>
    [FieldOffset(0x218)]
    [Source("update adds blocks up to 64")]
    public long BlockCount;

    [FieldOffset(0x260)]
    public ulong Unk_260;

    /// <summary>Number of work pieces that are running.</summary>
    [FieldOffset(0x268)]
    [Source("set to the pieces started, 0 after the wait")]
    public int RunningCount;
}
