using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEzWorkPoolImp. Its size isn't known: the struct ends at the last field found. The worker thread groups that the whole game shares; the names tell priority and allowed cores.</summary>
[GameClass("CS::CSEzWorkPoolImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSEzWorkPool
{
    [FieldOffset(0x0)]
    [Source("text EzWorkPool_HIGHEST_Fixed_Cluster0")]
    public CSEzWork* HighestFixedCluster0;

    [FieldOffset(0x8)]
    [Source("text EzWorkPool_HIGHEST_Fixed_Cluster0_withoutCore0")]
    public CSEzWork* HighestFixedWithoutCore0;

    [FieldOffset(0x10)]
    [Source("text EzWorkPool_HIGHEST_Single_Cluster0_Core23")]
    public CSEzWork* HighestSingleCore23;

    [FieldOffset(0x18)]
    [Source("text EzWorkPool_LOW_Cluster0")]
    public CSEzWork* LowCluster0;

    [FieldOffset(0x20)]
    [Source("text EzWorkPool_LOW_AllCore_withoutCore0")]
    public CSEzWork* LowAllWithoutCore0;

    [FieldOffset(0x28)]
    [Source("text EzWorkPool_LOW_Single_Cluster0_withoutCore0")]
    public CSEzWork* LowSingleWithoutCore0;

    [FieldOffset(0x30)]
    [Source("text EzWork_LOWEST_Not0")]
    public CSEzWork* LowestNotCore0;
}
