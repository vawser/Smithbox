using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ChrresRepositoryImp. Holds the loaded character resources</summary>
[GameClass("NS_SPRJ::ChrresRepositoryImp", Vtable = 0x2A90CD0, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct ChrresRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>Number of buckets in the table</summary>
    [FieldOffset(0x84)]
    [Source("the constructor makes the table at 68 with 25FA800 (call at BEE8BA)")]
    public uint ResCapBucketCount;

    /// <summary>Table of the loaded files by name, one list per bucket</summary>
    [FieldOffset(0x88)]
    [Source("the constructor makes the table at 68 with 25FA800; 25FA4D0 looks a name up in it")]
    public nint ResCapBuckets;
}
