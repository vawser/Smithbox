using System.Runtime.InteropServices;

namespace Andre.Memory.DS2;

/// <summary>GameManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GameManager", Vtable = 0xEDA03C)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD50)]
public unsafe struct GameManager_2
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x44)]
    public uint Unk_44;

    [FieldOffset(0x54)]
    public uint Unk_54;

    [FieldOffset(0x74)]
    public uint Unk_74;

    /// <summary>vtable of an embedded DLKRD::HeapAllocator&lt;DLKR::DLDynamicHeap&lt;WinAssertHeapStrategy&lt;DLKR::DLDefaultHeapStrategy&lt;DLKR::DLRegularHeap,DLKR::DLMultiThreadingPolicy&gt; &gt; &gt; &gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x128)]
    public uint HeapAllocator_DLDynamicHeap_WinAssertHeapStrategy_DLDefaultHeapStrateg;

    /// <summary>vtable of an embedded DLKRD::HeapAllocator&lt;DLKR::DLDynamicHeap&lt;WinAssertHeapStrategy&lt;DLKR::DLDefaultHeapStrategy&lt;DLKR::DLRegularHeap,DLKR::DLMultiThreadingPolicy&gt; &gt; &gt; &gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x308)]
    public uint HeapAllocator_DLDynamicHeap_WinAssertHeapStrategy_DLDefaultHeapStrateg_308;

    /// <summary>vtable of an embedded DLKRD::HeapAllocator&lt;DLKR::DLDynamicHeap&lt;WinAssertHeapStrategy&lt;DLKR::DLDefaultHeapStrategy&lt;DLKR::DLRegularHeap,DLKR::DLMultiThreadingPolicy&gt; &gt; &gt; &gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x4E0)]
    public uint HeapAllocator_DLDynamicHeap_WinAssertHeapStrategy_DLDefaultHeapStrateg_4E0;

    [FieldOffset(0x63C)]
    public uint Unk_63CAddress;
    public readonly GameManager_2_63C* Unk_63C => (GameManager_2_63C*)Unk_63CAddress;

    /// <summary>vtable of an embedded DLKRD::HeapAllocator&lt;DLKR::DLDynamicHeap&lt;WinAssertHeapStrategy&lt;DLKR::DLDefaultHeapStrategy&lt;DLKR::DLRegularHeap,DLKR::DLMultiThreadingPolicy&gt; &gt; &gt; &gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x6F0)]
    public uint HeapAllocator_DLDynamicHeap_WinAssertHeapStrategy_DLDefaultHeapStrateg_6F0;

    /// <summary>vtable of an embedded DynamicHeapMemoryTemplate&lt;WinAssertHeapStrategy&lt;DLKR::DLBiHeapStrategy&lt;DLKR::DLRobustHeap,DLKR::DLMultiThreadingPolicy&gt; &gt; &gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x850)]
    public uint DynamicHeapMemoryTemplate_WinAssertHeapStrategy_DLBiHeapStrategy_DLRob;

    /// <summary>vtable of an embedded DLKRD::HeapAllocator&lt;DLKR::DLDynamicHeap&lt;WinAssertHeapStrategy&lt;DLKR::DLBiHeapStrategy&lt;DLKR::DLRobustHeap,DLKR::DLMultiThreadingPolicy&gt; &gt; &gt; &gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x8CC)]
    public uint HeapAllocator_DLDynamicHeap_WinAssertHeapStrategy_DLBiHeapStrategy_DLR;

    /// <summary>vtable of an embedded DLKRD::HeapAllocator&lt;DLKR::DLDynamicHeap&lt;WinAssertHeapStrategy&lt;DLKR::DLDefaultHeapStrategy&lt;DLKR::DLRegularHeap,DLKR::DLMultiThreadingPolicy&gt; &gt; &gt; &gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x9A8)]
    public uint HeapAllocator_DLDynamicHeap_WinAssertHeapStrategy_DLDefaultHeapStrateg_9A8;

    /// <summary>vtable of an embedded DLKRD::HeapAllocator&lt;DLKR::DLDynamicHeap&lt;WinAssertHeapStrategy&lt;DLKR::DLDefaultHeapStrategy&lt;DLKR::DLRegularHeap,DLKR::DLMultiThreadingPolicy&gt; &gt; &gt; &gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xB74)]
    public uint HeapAllocator_DLDynamicHeap_WinAssertHeapStrategy_DLDefaultHeapStrateg_B74;

    /// <summary>vtable of an embedded DynamicHeapMemoryTemplate&lt;WinAssertHeapStrategy&lt;DLKR::DLBiHeapStrategy&lt;DLKR::DLBiHeap,DLKR::DLMultiThreadingPolicy&gt; &gt; &gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xCD0)]
    public uint DynamicHeapMemoryTemplate_WinAssertHeapStrategy_DLBiHeapStrategy_DLBiH;

    /// <summary>vtable of an embedded DLKRD::HeapAllocator&lt;DLKR::DLDynamicHeap&lt;WinAssertHeapStrategy&lt;DLKR::DLBiHeapStrategy&lt;DLKR::DLBiHeap,DLKR::DLMultiThreadingPolicy&gt; &gt; &gt; &gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xD4C)]
    public uint HeapAllocator_DLDynamicHeap_WinAssertHeapStrategy_DLBiHeapStrategy_DLB;
}
