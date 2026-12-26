using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSRapidReentryHelperImp. Keeps loaded files over a return to the same map, so that it loads faster</summary>
[GameClass("NS_SPRJ::CSRapidReentryHelperImp", Vtable = 0x2A693F0, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct CSRapidReentryHelperImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not 0 while loaded files are kept for the next map load</summary>
    [FieldOffset(0x8)]
    [Source("80FFA0 and AF35B0 keep files only while it is not 0; AF36D0 sets it, called with 1 by A5A390 and A6E370 when a map is left")]
    public int IsKeeping;

    /// <summary>How the next map load treats the kept files: 0 the normal way, 1 and 2 leave them as they are, others drop them</summary>
    [FieldOffset(0xC)]
    [Source("inferred: AF3510 returns it to A6BE60 and A6C2E0, which go through the map files at 0, do nothing at 1 and 2 and drop the kept files otherwise (AF31A0); AF36D0 sets it, always to 0")]
    public int ReentryState;

    /// <summary>Map the kept files belong to, as in mAA_BB_CC_DD; -1 for none</summary>
    [FieldOffset(0x10)]
    [Source("AF3560 and AF3AF0 store the map id from 80F9C0; AF31A0 resets it")]
    public int MapId;

    /// <summary>Allocator of the set of files</summary>
    [FieldOffset(0x18)]
    [Source("set header constructed in AF2DC0; AF35B0 adds files to it")]
    public nint KeptFilesAllocator;

    /// <summary>Head node of the set of files kept loaded</summary>
    [FieldOffset(0x20)]
    [Source("AF36E0 and AF31A0 walk the files from it")]
    public nint KeptFilesHead;

    /// <summary>Number of files kept loaded</summary>
    [FieldOffset(0x28)]
    [Source("AF31A0 sets it to 0 as it empties the set")]
    public ulong KeptFilesCount;

    /// <summary>Allocator of the set of sound banks</summary>
    [FieldOffset(0x30)]
    [Source("set header constructed in AF2DC0; AF3640 adds sound banks to it")]
    public nint KeptSoundBanksAllocator;

    /// <summary>Head node of the set of sound banks kept loaded</summary>
    [FieldOffset(0x38)]
    [Source("AF36E0 and AF31A0 walk the banks from it")]
    public nint KeptSoundBanksHead;

    /// <summary>Number of sound banks kept loaded</summary>
    [FieldOffset(0x40)]
    [Source("AF31A0 sets it to 0 as it empties the set")]
    public ulong KeptSoundBanksCount;
}
