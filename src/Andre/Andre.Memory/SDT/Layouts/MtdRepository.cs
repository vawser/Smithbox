using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::MtdRepositoryImp</summary>
[GameClass("NS_SPRJ::MtdRepositoryImp", Vtable = 0x2B59240, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct MtdRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>Number of buckets in the table</summary>
    [FieldOffset(0x84)]
    [Source("the constructor makes the table at 68 with 25FA800")]
    public uint ResCapBucketCount;

    /// <summary>Table of the materials by name, one list per bucket</summary>
    [FieldOffset(0x88)]
    [Source("25FA4D0 looks a name up in it")]
    public nint ResCapBuckets;

    /// <summary>Not named yet. Seen: set to the result of 25E2890; compared with 0; passed as rcx to F63CA0.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>Not named yet. Seen: compared with 0; passed as rdx to 25DD590; set to 0.</summary>
    [FieldOffset(0x98)]
    public ulong Unk_98;
}
