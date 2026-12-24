using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSRapidReentryHelperImp. Keeps loaded files over a return to the same map, so that it loads faster</summary>
[GameClass("CS::CSRapidReentryHelperImp", Vtable = 0x29FF8F8, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct CSRapidReentryHelperImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not 0 while files are to be kept for the return; the game never seems to set it, so the feature looks unused</summary>
    [FieldOffset(0x8)]
    [Source("files are only kept while it is not 0; every write found clears it (2A5D40, 2A6120)")]
    public int IsKeeping;

    /// <summary>How the next map load treats the kept files: 0 the normal way, 1 and 2 leaves them as they are, others drop them; always 0 as far as found</summary>
    [FieldOffset(0xC)]
    [Source("inferred: map loading branches on it; only at 0 does it go through the files of the map, at 1 and 2 it does nothing, otherwise it drops the kept files; only clearing writes found")]
    public int ReentryState;

    /// <summary>Map the files belong to, as in mAA_BB_CC_DD; -1 for none</summary>
    [FieldOffset(0x10)]
    [Source("the current map id is stored when leaving; cleared to -1")]
    public int MapId;

    /// <summary>Allocator of the set of files</summary>
    [FieldOffset(0x18)]
    [Source("set header constructed here")]
    public nint KeptFilesAllocator;

    /// <summary>Head node of the set of files kept loaded</summary>
    [FieldOffset(0x20)]
    [Source("the files are walked from it and released")]
    public nint KeptFilesHead;

    /// <summary>Number of files kept loaded</summary>
    [FieldOffset(0x28)]
    [Source("cleared with the set")]
    public ulong KeptFilesCount;

    /// <summary>Allocator of the set of sound banks</summary>
    [FieldOffset(0x30)]
    [Source("set header constructed here")]
    public nint KeptSoundBanksAllocator;

    /// <summary>Head node of the set of sound banks kept loaded</summary>
    [FieldOffset(0x38)]
    [Source("the banks are walked from it and released through the sound bank repository")]
    public nint KeptSoundBanksHead;

    /// <summary>Number of sound banks kept loaded</summary>
    [FieldOffset(0x40)]
    [Source("cleared with the set")]
    public ulong KeptSoundBanksCount;
}
