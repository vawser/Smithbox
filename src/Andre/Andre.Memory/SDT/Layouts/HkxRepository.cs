using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::HkxRepositoryImp. Holds the loaded Havok files (HKX)</summary>
[GameClass("NS_SPRJ::HkxRepositoryImp", Vtable = 0x2B84948, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct HkxRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>Number of buckets in the table</summary>
    [FieldOffset(0x84)]
    [Source("the constructor makes the table at 68 with 25FA800 (call at 105B048)")]
    public uint ResCapBucketCount;

    /// <summary>Table of the loaded files by name, one list per bucket</summary>
    [FieldOffset(0x88)]
    [Source("the constructor makes the table at 68 with 25FA800; 25FA4D0 looks a name up in it")]
    public nint ResCapBuckets;

    /// <summary>Order the debug menu's page is sorted by now</summary>
    [FieldOffset(0x90)]
    [Source("105B3A0 sorts the page again when it differs from WantedDebugSortOrder")]
    public int DebugSortOrder;

    /// <summary>Order chosen in the debug menu</summary>
    [FieldOffset(0x94)]
    [Source("debug menu option \"sort\" in 105C030")]
    public int WantedDebugSortOrder;

    /// <summary>Page of the debug menu that lists the hkx files</summary>
    [FieldOffset(0x98)]
    [Source("page \"HKX\" of the debug menu; 105BF90 frees it")]
    public nint DebugMenu;
}
