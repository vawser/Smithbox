using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSRapidReentryHelperImp. Its size isn't known: the struct ends at the last field found. Keeps loaded files over a return to the same map, so that it loads faster</summary>
[GameClass("CS::CSRapidReentryHelperImp", Vtable = 0x2BF59A8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct CSRapidReentryHelperImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>True while files are to be kept for the return; the game never seems to set it</summary>
    [FieldOffset(0x8)]
    [Source("255DA0 and 255EF0 only keep files while it is set; 5CB8D63 clears it and no write that sets it was found")]
    public bool IsKeeping;

    /// <summary>Map the files belong to, as in mAA_BB_CC_DD; -1 for none</summary>
    [FieldOffset(0x10)]
    [Source("255D50 stores the map the player is in; 5CB8D63 sets -1")]
    public int MapId;

    /// <summary>Allocator of the set of files</summary>
    [FieldOffset(0x18)]
    [Source("first word of the set that 6F39526 adds files to")]
    public nint KeptFilesAllocator;

    /// <summary>Head node of the set of files kept loaded</summary>
    [FieldOffset(0x20)]
    [Source("256050 walks the files from it")]
    public nint KeptFilesHead;

    /// <summary>Allocator of the set of sound banks</summary>
    [FieldOffset(0x30)]
    [Source("first word of the set that 255EF0 adds to")]
    public nint KeptSoundBanksAllocator;

    /// <summary>Head node of the set of sound banks kept loaded</summary>
    [FieldOffset(0x38)]
    [Source("255EF0 looks the item up from it before adding")]
    public nint KeptSoundBanksHead;

    /// <summary>Number of sound banks kept loaded</summary>
    [FieldOffset(0x40)]
    [Source("255EF0 compares it with the largest size of a set")]
    public ulong KeptSoundBanksCount;
}
