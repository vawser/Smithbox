using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::NetPackingContainer&lt;DLUT::DLMap&lt;CS::BehaviorStringId,CS::CSPackPrimitiveType&lt;signed char&gt;,std::less&lt;CS::BehaviorStringId&gt;,DLUT::DLDistinctMemoryTraits&gt;,unsigned char,CS::ValueInsertAdapter,CS::CSMapCallablePackTraits&gt;. Its size isn't known: the struct ends at the last field found. Map from a behavior variable to its value of type signed char, with functions to pack it for sending</summary>
[GameClass("CS::NetPackingContainer<DLUT::DLMap<CS::BehaviorStringId,CS::CSPackPrimitiveType<signed char>,std::less<CS::BehaviorStringId>,DLUT::DLDistinctMemoryTraits>,unsigned char,CS::ValueInsertAdapter,CS::CSMapCallablePackTraits>", Vtable = 0x2C101A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct NetPackingContainer_DLMap_BehaviorStringId_CSPackPrimitiveType_signed
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("allocator the unpack function frees the nodes with")]
    public nint ValuesAllocator;

    /// <summary>Head of the map.</summary>
    [FieldOffset(0x10)]
    [Source("the unpack function empties the map and fills it again")]
    public nint ValuesHead;

    /// <summary>Entries in the map.</summary>
    [FieldOffset(0x18)]
    [Source("the size function multiplies it by the size of an entry")]
    public long ValueCount;
}
