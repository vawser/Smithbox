using System.Runtime.InteropServices;

namespace Andre.Memory.DS2S;

/// <summary>GameManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GameManager", Vtable = 0x10E60E8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2460)]
public unsafe struct GameManager_2
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    [FieldOffset(0x110)]
    public DynamicHeapMemoryTemplate_WinAssertHeapStrategy_DLDefaultHeapStrategy DynamicHeapMemoryTemplate_WinAssertHeapStrategy_DLDefaultHeapStrategy;

    [FieldOffset(0x678)]
    public DynamicHeapMemoryTemplate_WinAssertHeapStrategy_DLDefaultHeapStrategy DynamicHeapMemoryTemplate_WinAssertHeapStrategy_DLDefaultHeapStrategy_678;

    [FieldOffset(0xBD0)]
    public DynamicHeapMemoryTemplate_WinAssertHeapStrategy_DLDefaultHeapStrategy DynamicHeapMemoryTemplate_WinAssertHeapStrategy_DLDefaultHeapStrategy_BD0;

    [FieldOffset(0x1130)]
    public GameManager_2_1130* Unk_1130;

    [FieldOffset(0x1180)]
    public ulong Unk_1180;

    [FieldOffset(0x1188)]
    public ulong Unk_1188;

    [FieldOffset(0x1190)]
    public ulong Unk_1190;

    [FieldOffset(0x11A0)]
    public DynamicHeapMemoryTemplate_WinAssertHeapStrategy_DLDefaultHeapStrategy DynamicHeapMemoryTemplate_WinAssertHeapStrategy_DLDefaultHeapStrategy_11A0;

    /// <summary>vtable of an embedded DynamicHeapMemoryTemplate&lt;WinAssertHeapStrategy&lt;DLKR::DLBiHeapStrategy&lt;DLKR::DLRobustHeap,DLKR::DLMultiThreadingPolicy&gt; &gt; &gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x1700)]
    public nint DynamicHeapMemoryTemplate_WinAssertHeapStrategy_DLBiHeapStrategy_DLRob;

    [FieldOffset(0x1860)]
    public DynamicHeapMemoryTemplate_WinAssertHeapStrategy_DLDefaultHeapStrategy DynamicHeapMemoryTemplate_WinAssertHeapStrategy_DLDefaultHeapStrategy_1860;

    [FieldOffset(0x1DA0)]
    public DynamicHeapMemoryTemplate_WinAssertHeapStrategy_DLDefaultHeapStrategy DynamicHeapMemoryTemplate_WinAssertHeapStrategy_DLDefaultHeapStrategy_1DA0;

    [FieldOffset(0x22F0)]
    public ulong Unk_22F0;

    [FieldOffset(0x22F8)]
    public DynamicHeapMemoryTemplate_WinAssertHeapStrategy_DLBiHeapStrategy_DLBiH DynamicHeapMemoryTemplate_WinAssertHeapStrategy_DLBiHeapStrategy_DLBiH;
}
