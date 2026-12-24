using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::NetPackingContainer&lt;DLUT::DLVector&lt;CS::BehaviorStateSyncInfo,DLUT::DLConsecutiveMemoryContainerTraits&gt;,unsigned char,CS::ValuePushBackAdapter,CS::CSContainerDefaultPackTraits&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::NetPackingContainer<DLUT::DLVector<CS::BehaviorStateSyncInfo,DLUT::DLConsecutiveMemoryContainerTraits>,unsigned char,CS::ValuePushBackAdapter,CS::CSContainerDefaultPackTraits>", Vtable = 0x2A4D328)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct NetPackingContainer_DLVector_BehaviorStateSyncInfo_DLConsecutiveMemory
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;
}
