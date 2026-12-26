using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSEzWorkPoolImp. Its size isn't known: the struct ends at the last field found. The worker thread groups that the whole game shares; the names tell priority and allowed cores.</summary>
[GameClass("NS_SPRJ::CSEzWorkPoolImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSEzWorkPool
{
    [FieldOffset(0x0)]
    [Source("11A9E10 asserts m_ezWork_forHIGHEST_Fixed_Cluster0")]
    public CSEzWork* HighestFixedCluster0;

    [FieldOffset(0x8)]
    [Source("11A9E10 asserts m_ezWork_forHIGHEST_Fixed_Cluster0_withoutCore0")]
    public CSEzWork* HighestFixedWithoutCore0;

    [FieldOffset(0x10)]
    [Source("11A9E10 asserts m_ezWork_forHIGHEST_Single_Cluster0_Core23")]
    public CSEzWork* HighestSingleCore23;

    [FieldOffset(0x18)]
    [Source("11A9E10 asserts m_ezWork_forLOW_Single_Cluster0_withoutCore0")]
    public CSEzWork* LowSingleWithoutCore0;
}
