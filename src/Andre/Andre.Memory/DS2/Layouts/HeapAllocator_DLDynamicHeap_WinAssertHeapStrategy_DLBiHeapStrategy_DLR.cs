using System.Runtime.InteropServices;

namespace Andre.Memory.DS2;

/// <summary>DLKRD::HeapAllocator&lt;DLKR::DLDynamicHeap&lt;WinAssertHeapStrategy&lt;DLKR::DLBiHeapStrategy&lt;DLKR::DLRobustHeap,DLKR::DLMultiThreadingPolicy&gt; &gt; &gt; &gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLKRD::HeapAllocator<DLKR::DLDynamicHeap<WinAssertHeapStrategy<DLKR::DLBiHeapStrategy<DLKR::DLRobustHeap,DLKR::DLMultiThreadingPolicy> > > >", Vtable = 0xED8C0C)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x190)]
public unsafe struct HeapAllocator_DLDynamicHeap_WinAssertHeapStrategy_DLBiHeapStrategy_DLR
{
    [FieldOffset(0x0)]
    public DLAllocator Base;
}
