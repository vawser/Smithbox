using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEvdRepositoryImp. Holds the loaded event scripts (EMEVD)</summary>
[GameClass("NS_SPRJ::SprjEvdRepositoryImp", Vtable = 0x2B8E980, Size = 0x98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct SprjEvdRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>Number of buckets in the table</summary>
    [FieldOffset(0x84)]
    [Source("the constructor makes the table at 68 with 25FA800 (call at 1087318)")]
    public uint ResCapBucketCount;

    /// <summary>Table of the loaded files by name, one list per bucket</summary>
    [FieldOffset(0x88)]
    [Source("the constructor makes the table at 68 with 25FA800; 25FA4D0 looks a name up in it")]
    public nint ResCapBuckets;

    /// <summary>Page in the debug menu.</summary>
    [FieldOffset(0x90)]
    [Source("constructor 1087260 creates the page Event/EmkResource/Emevd")]
    public nint DebugMenu;
}
