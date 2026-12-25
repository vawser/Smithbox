using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::NetPackingContainer&lt;DLUT::DLVector&lt;CS::BehaviorStateSyncInfo,DLUT::DLConsecutiveMemoryContainerTraits&gt;,unsigned char,CS::ValuePushBackAdapter,CS::CSContainerDefaultPackTraits&gt;. Its size isn't known: the struct ends at the last field found. Vector of BehaviorStateSyncInfo with functions to pack it for sending</summary>
[GameClass("CS::NetPackingContainer<DLUT::DLVector<CS::BehaviorStateSyncInfo,DLUT::DLConsecutiveMemoryContainerTraits>,unsigned char,CS::ValuePushBackAdapter,CS::CSContainerDefaultPackTraits>", Vtable = 0x2A4D328)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct NetPackingContainer_DLVector_BehaviorStateSyncInfo_DLConsecutiveMemory
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("4EBBB0 takes the memory for the entries from it, 3D5510 gives it back")]
    public nint ValuesAllocator;

    /// <summary>Start of the entries.</summary>
    [FieldOffset(0x10)]
    [Source("the pack functions 4EB560 and 4EB5C0 go from here to the end")]
    public nint ValuesBegin;

    /// <summary>End of the entries.</summary>
    [FieldOffset(0x18)]
    [Source("4EB3C0 sets it back to the start to empty the vector")]
    public nint ValuesEnd;

    /// <summary>End of the memory taken.</summary>
    [FieldOffset(0x20)]
    [Source("4EBBB0 sets it to the end of the new memory")]
    public nint ValuesCapacityEnd;
}
