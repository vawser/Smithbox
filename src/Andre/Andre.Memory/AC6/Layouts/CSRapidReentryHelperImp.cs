using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSRapidReentryHelperImp. Keeps loaded files over a return to the same map, so that it loads faster</summary>
[GameClass("CS::CSRapidReentryHelperImp", Vtable = 0x3770358, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct CSRapidReentryHelperImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>1 while files are kept for the return, from the end of one map to the start of the next; 0 otherwise</summary>
    [FieldOffset(0x8)]
    [Source("the last step of a map (126D320) sets 1 with 4F45D0, as both conditions before it are fixed; the first step of the next map (126C420) and 1270350 clear it; 4F4420, 4F4480 and 4F4510 only keep something while it is not 0")]
    public int IsKeeping;

    /// <summary>How the next map load treats the kept files: 0 the normal way, 1 and 2 leaves them as they are, others drop them; always 0 as far as found</summary>
    [FieldOffset(0xC)]
    [Source("inferred: map loading (126F9F0) reads it with 4F43C0: only at 0 does it go through the files of the map, at 1 and 2 it does nothing, otherwise it drops the kept files; every call of its setter 4F45D0 passes 0")]
    public int ReentryState;

    /// <summary>Map the files belong to, as in mAA_BB_CC_DD; -1 for none</summary>
    [FieldOffset(0x10)]
    [Source("the current map id is stored when leaving; cleared to -1; seen in 4F3C50 and 4F4420")]
    public int MapId;

    /// <summary>Allocator of the set of files</summary>
    [FieldOffset(0x18)]
    [Source("set header constructed here; seen in 4F3C50")]
    public nint KeptFilesAllocator;

    /// <summary>Head node of the set of files kept loaded</summary>
    [FieldOffset(0x20)]
    [Source("the files are walked from it and released; seen in 4F3C50 and 4F45E0")]
    public nint KeptFilesHead;

    /// <summary>Number of files kept loaded</summary>
    [FieldOffset(0x28)]
    [Source("cleared with the set; seen in 4F3C50")]
    public ulong KeptFilesCount;

    /// <summary>Allocator of the set of sound banks</summary>
    [FieldOffset(0x30)]
    [Source("set header constructed here; seen in 4F3C50 and 4F45E0")]
    public nint KeptSoundBanksAllocator;

    /// <summary>Head node of the set of sound banks kept loaded</summary>
    [FieldOffset(0x38)]
    [Source("4F45E0 walks the set from it after the one of the files")]
    public nint KeptSoundBanksHead;
}
