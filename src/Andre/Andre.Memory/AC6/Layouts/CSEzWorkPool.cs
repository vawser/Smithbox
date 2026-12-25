using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSEzWorkPoolImp. The worker thread groups that the whole game shares; the names tell priority and allowed cores.</summary>
[GameClass("CS::CSEzWorkPoolImp", Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct CSEzWorkPool
{
    [FieldOffset(0x0)]
    [Source("175C8B0, text EzWorkPool_HIGHEST_Fixed_Cluster0")]
    public CSEzWork* HighestFixedCluster0;

    [FieldOffset(0x8)]
    [Source("175C8B0, text EzWorkPool_HIGHEST_Fixed_Cluster0_withoutCore0")]
    public CSEzWork* HighestFixedWithoutCore0;

    [FieldOffset(0x10)]
    [Source("175C8B0, text EzWorkPool_HIGHEST_Single_Cluster0_Core23")]
    public CSEzWork* HighestSingleCore23;

    [FieldOffset(0x18)]
    [Source("175C8B0, text EzWorkPool_LOW_Cluster0")]
    public CSEzWork* LowCluster0;

    [FieldOffset(0x20)]
    [Source("175C8B0, text EzWorkPool_LOW_AllCore_withoutCore0")]
    public CSEzWork* LowAllCoreWithoutCore0;

    [FieldOffset(0x28)]
    [Source("175C8B0, text EzWorkPool_HIGHEST_Single_Cluster0")]
    public CSEzWork* HighestSingleCluster0;

    [FieldOffset(0x30)]
    [Source("175C8B0, text EzWorkPool_LOW_Single_Cluster0_withoutCore0")]
    public CSEzWork* LowSingleWithoutCore0;

    [FieldOffset(0x38)]
    [Source("175C8B0, text EzWorkPool_NORMAL_Single_Cluster1")]
    public CSEzWork* NormalSingleCluster1;

    [FieldOffset(0x40)]
    [Source("175C8B0, text EzWork_LOWEST_Not0")]
    public CSEzWork* LowestNotCore0;

    /// <summary>Worker threads for hits of bullets on the map.</summary>
    [FieldOffset(0x48)]
    [Source("175C8B0, text EzWork_BulletDmgGeom")]
    public CSEzWork* BulletDamageGeometry;

    /// <summary>Worker threads for the world shift and the update of targets.</summary>
    [FieldOffset(0x50)]
    [Source("175C8B0, text WorldShiftAndTargetUpdate")]
    public CSEzWork* WorldShiftAndTargetUpdate;
}
