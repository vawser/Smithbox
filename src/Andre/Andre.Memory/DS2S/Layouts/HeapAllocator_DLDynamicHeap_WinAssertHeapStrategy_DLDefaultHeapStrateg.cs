using System.Runtime.InteropServices;

namespace Andre.Memory.DS2S;

/// <summary>DLKRD::HeapAllocator&lt;DLKR::DLDynamicHeap&lt;WinAssertHeapStrategy&lt;DLKR::DLDefaultHeapStrategy&lt;DLKR::DLRegularHeap,DLKR::DLMultiThreadingPolicy&gt; &gt; &gt; &gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLKRD::HeapAllocator<DLKR::DLDynamicHeap<WinAssertHeapStrategy<DLKR::DLDefaultHeapStrategy<DLKR::DLRegularHeap,DLKR::DLMultiThreadingPolicy> > > >", Vtable = 0x10E4538)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x348)]
public unsafe struct HeapAllocator_DLDynamicHeap_WinAssertHeapStrategy_DLDefaultHeapStrateg
{
    [FieldOffset(0x0)]
    public DLAllocator Base;
}
