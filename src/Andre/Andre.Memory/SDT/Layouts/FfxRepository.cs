using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FfxRepositoryImp</summary>
[GameClass("NS_SPRJ::FfxRepositoryImp", Vtable = 0x2B8F580, Size = 0x98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct FfxRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>Number of buckets in the table</summary>
    [FieldOffset(0x84)]
    [Source("the constructor makes the table at 68 with 25FA800")]
    public uint ResCapBucketCount;

    /// <summary>Table of the effects by name, one list per bucket</summary>
    [FieldOffset(0x88)]
    [Source("25FA4D0 looks a name up in it")]
    public nint ResCapBuckets;

    /// <summary>Its page in the debug menu</summary>
    [FieldOffset(0x90)]
    [Source("made by 25E2890, removed by 25DD590")]
    public FD4DebugMenuItem* DebugMenu;
}
