using System.Runtime.InteropServices;

namespace Andre.Memory.DS2S;

/// <summary>DynamicHeapMemoryTemplate&lt;WinAssertHeapStrategy&lt;DLKR::DLDefaultHeapStrategy&lt;DLKR::DLRegularHeap,DLKR::DLMultiThreadingPolicy&gt; &gt; &gt;</summary>
[GameClass("DynamicHeapMemoryTemplate<WinAssertHeapStrategy<DLKR::DLDefaultHeapStrategy<DLKR::DLRegularHeap,DLKR::DLMultiThreadingPolicy> > >", Vtable = 0x10C4B68, Size = 0x540)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x540)]
public unsafe struct DynamicHeapMemoryTemplate_WinAssertHeapStrategy_DLDefaultHeapStrategy
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>vtable of an embedded DLKRD::HeapAllocator&lt;DLKR::DLDynamicHeap&lt;WinAssertHeapStrategy&lt;DLKR::DLDefaultHeapStrategy&lt;DLKR::DLRegularHeap,DLKR::DLMultiThreadingPolicy&gt; &gt; &gt; &gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xA8)]
    public nint HeapAllocator_DLDynamicHeap_WinAssertHeapStrategy_DLDefaultHeapStrateg;

    [FieldOffset(0x4F8)]
    public DLPlainLightMutex DLPlainLightMutex;

    [FieldOffset(0x538)]
    public byte Unk_538;
}
