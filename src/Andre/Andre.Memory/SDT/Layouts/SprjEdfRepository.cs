using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEdfRepositoryImp. Holds the loaded EMEDF files, the definitions for event scripts</summary>
[GameClass("NS_SPRJ::SprjEdfRepositoryImp", Vtable = 0x2B8E230, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct SprjEdfRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>Number of buckets in the table</summary>
    [FieldOffset(0x84)]
    [Source("the constructor makes the table at 68 with 25FA800 (call at 108519A)")]
    public uint ResCapBucketCount;

    /// <summary>Table of the loaded files by name, one list per bucket</summary>
    [FieldOffset(0x88)]
    [Source("the constructor makes the table at 68 with 25FA800; 25FA4D0 looks a name up in it")]
    public nint ResCapBuckets;
}
