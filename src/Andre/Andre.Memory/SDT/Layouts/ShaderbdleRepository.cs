using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ShaderbdleRepositoryImp</summary>
[GameClass("NS_SPRJ::ShaderbdleRepositoryImp", Vtable = 0x2B59928, Size = 0x98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct ShaderbdleRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>Number of buckets in the table</summary>
    [FieldOffset(0x84)]
    [Source("the constructor makes the table at 68 with 25FA800")]
    public uint ResCapBucketCount;

    /// <summary>Table of the shader bundles by name, one list per bucket</summary>
    [FieldOffset(0x88)]
    [Source("25FA4D0 looks a name up in it")]
    public nint ResCapBuckets;

    /// <summary>Its page in the debug menu</summary>
    [FieldOffset(0x90)]
    [Source("made by 25E2890, removed by 25DD590")]
    public FD4DebugMenuItem* DebugMenu;
}
