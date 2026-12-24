using System.Runtime.InteropServices;

namespace Andre.Memory.DS2;

/// <summary>DynamicHeapMemoryTemplate&lt;WinAssertHeapStrategy&lt;DLKR::DLBiHeapStrategy&lt;DLKR::DLRobustHeap,DLKR::DLMultiThreadingPolicy&gt; &gt; &gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DynamicHeapMemoryTemplate<WinAssertHeapStrategy<DLKR::DLBiHeapStrategy<DLKR::DLRobustHeap,DLKR::DLMultiThreadingPolicy> > >", Vtable = 0xEC4EA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct DynamicHeapMemoryTemplate_WinAssertHeapStrategy_DLBiHeapStrategy_DLRob
{
    [FieldOffset(0x0)]
    public HeapMemory Base;
}
