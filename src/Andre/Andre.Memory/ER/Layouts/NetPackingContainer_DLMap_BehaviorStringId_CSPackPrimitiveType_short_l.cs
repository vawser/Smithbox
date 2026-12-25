using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::NetPackingContainer&lt;DLUT::DLMap&lt;CS::BehaviorStringId,CS::CSPackPrimitiveType&lt;short&gt;,std::less&lt;CS::BehaviorStringId&gt;,DLUT::DLDistinctMemoryTraits&gt;,unsigned char,CS::ValueInsertAdapter,CS::CSMapCallablePackTraits&gt;. Its size isn't known: the struct ends at the last field found. Map from a behavior variable to its value of type short, with functions to pack it for sending</summary>
[GameClass("CS::NetPackingContainer<DLUT::DLMap<CS::BehaviorStringId,CS::CSPackPrimitiveType<short>,std::less<CS::BehaviorStringId>,DLUT::DLDistinctMemoryTraits>,unsigned char,CS::ValueInsertAdapter,CS::CSMapCallablePackTraits>", Vtable = 0x2A38D48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct NetPackingContainer_DLMap_BehaviorStringId_CSPackPrimitiveType_short_l
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("constructor 422830 stores it and 4241F0 makes the head of the map with it")]
    public nint ValuesAllocator;

    /// <summary>Head of the map.</summary>
    [FieldOffset(0x10)]
    [Source("the pack function 423990 walks the map from here")]
    public nint ValuesHead;

    /// <summary>Entries in the map.</summary>
    [FieldOffset(0x18)]
    [Source("the size function 4236E0 uses it, the pack function 423990 stops at once when it is 0")]
    public long ValueCount;
}
