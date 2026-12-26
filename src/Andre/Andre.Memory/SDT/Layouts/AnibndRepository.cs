using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::AnibndRepositoryImp. Holds the loaded animation archives (ANIBND)</summary>
[GameClass("NS_SPRJ::AnibndRepositoryImp", Vtable = 0x2B8C850, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct AnibndRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>Number of buckets in the table</summary>
    [FieldOffset(0x84)]
    [Source("the constructor makes the table at 68 with 25FA800")]
    public uint ResCapBucketCount;

    /// <summary>Table of the archives by name, one list per bucket</summary>
    [FieldOffset(0x88)]
    [Source("25FA4D0 looks a name up in it")]
    public nint ResCapBuckets;

    /// <summary>Order of the list in the debug menu now</summary>
    [FieldOffset(0x90)]
    [Source("107E2E0 copies ListOrderChoice to it and sorts again when they differ")]
    public int ListOrder;

    /// <summary>Order chosen for the list in the debug menu</summary>
    [FieldOffset(0x94)]
    [Source("debug menu text 並び替え; 107E2E0 takes it over")]
    public int ListOrderChoice;

    /// <summary>Its page in the debug menu</summary>
    [FieldOffset(0x98)]
    [Source("made by 25E2890, removed by 25DD590")]
    public FD4DebugMenuItem* DebugMenu;
}
