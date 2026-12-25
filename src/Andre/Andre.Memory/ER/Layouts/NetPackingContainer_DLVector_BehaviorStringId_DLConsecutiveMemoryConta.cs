using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::NetPackingContainer&lt;DLUT::DLVector&lt;CS::BehaviorStringId,DLUT::DLConsecutiveMemoryContainerTraits&gt;,unsigned char,CS::ValuePushBackAdapter,CS::CSContainerDefaultPackTraits&gt;. Its size isn't known: the struct ends at the last field found. Vector of BehaviorStringId with functions to pack it for sending</summary>
[GameClass("CS::NetPackingContainer<DLUT::DLVector<CS::BehaviorStringId,DLUT::DLConsecutiveMemoryContainerTraits>,unsigned char,CS::ValuePushBackAdapter,CS::CSContainerDefaultPackTraits>", Vtable = 0x2A4D378)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct NetPackingContainer_DLVector_BehaviorStringId_DLConsecutiveMemoryConta
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("constructor 4EAF40 stores it")]
    public nint ValuesAllocator;

    /// <summary>Start of the entries, 2 bytes each.</summary>
    [FieldOffset(0x10)]
    [Source("the pack function 4EB690 goes from here to the end")]
    public nint ValuesBegin;

    /// <summary>End of the entries.</summary>
    [FieldOffset(0x18)]
    [Source("the unpack function 4EB4A0 sets it back to the start before filling the vector")]
    public nint ValuesEnd;

    /// <summary>End of the memory taken.</summary>
    [FieldOffset(0x20)]
    [Source("constructor 4EAF40 clears it as the last member of the vector")]
    public nint ValuesCapacityEnd;
}
