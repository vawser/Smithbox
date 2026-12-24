using System.Runtime.InteropServices;

namespace Andre.Memory.DS2S;

/// <summary>DynamicHeapMemoryTemplate&lt;WinAssertHeapStrategy&lt;DLKR::DLBiHeapStrategy&lt;DLKR::DLBiHeap,DLKR::DLMultiThreadingPolicy&gt; &gt; &gt;</summary>
[GameClass("DynamicHeapMemoryTemplate<WinAssertHeapStrategy<DLKR::DLBiHeapStrategy<DLKR::DLBiHeap,DLKR::DLMultiThreadingPolicy> > >", Vtable = 0x10D2F08, Size = 0x168)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x168)]
public unsafe struct DynamicHeapMemoryTemplate_WinAssertHeapStrategy_DLBiHeapStrategy_DLBiH
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x120)]
    public DLPlainLightMutex DLPlainLightMutex;

    [FieldOffset(0x160)]
    public byte Unk_160;
}
