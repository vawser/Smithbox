using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::NetPackingContainer&lt;DLUT::DLVector&lt;CS::BehaviorStringId,DLUT::DLConsecutiveMemoryContainerTraits&gt;,unsigned char,CS::ValuePushBackAdapter,CS::CSContainerDefaultPackTraits&gt;. Its size isn't known: the struct ends at the last field found. Vector of BehaviorStringId with functions to pack it for sending</summary>
[GameClass("CS::NetPackingContainer<DLUT::DLVector<CS::BehaviorStringId,DLUT::DLConsecutiveMemoryContainerTraits>,unsigned char,CS::ValuePushBackAdapter,CS::CSContainerDefaultPackTraits>", Vtable = 0x2C19B00)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct NetPackingContainer_DLVector_BehaviorStringId_DLConsecutiveMemoryConta
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Start of the entries, 2 bytes each.</summary>
    [FieldOffset(0x10)]
    [Source("the pack function 4F7560 goes from here to the end")]
    public nint ValuesBegin;

    /// <summary>End of the entries.</summary>
    [FieldOffset(0x18)]
    [Source("the unpack function 4F7200 sets it back to the start before filling the vector")]
    public nint ValuesEnd;
}
