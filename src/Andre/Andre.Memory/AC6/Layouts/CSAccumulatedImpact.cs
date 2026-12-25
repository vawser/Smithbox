using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSChrDamageModule points to at 0xC8. It has no vtable, so the game doesn't tell its name. ACS strain: the sum of the impacts of the last hits and of what is left of older ones</summary>
[GameClass("CS::CSChrDamageModule+C8", Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct CSAccumulatedImpact
{
    /// <summary>Allocator of the Impact list.</summary>
    [FieldOffset(0x0)]
    [Source("DLVector: allocator at the start, constructor 868A60")]
    public nint ImpactAllocator;

    /// <summary>First of the impacts that still count in full.</summary>
    [FieldOffset(0x8)]
    [Source("DLVector of 8-byte entries: 87A300 stores the impact (int) and GameSystemParam.Damage_ImpactLifeTimeSec as its time left (float)")]
    public nint ImpactBegin;

    /// <summary>Address after the last Impact entry.</summary>
    [FieldOffset(0x10)]
    [Source("DLVector: end of the used entries, 86EC10 keeps at most 32")]
    public nint ImpactEnd;

    /// <summary>Address after the last Impact entry there is room for.</summary>
    [FieldOffset(0x18)]
    [Source("DLVector: end of the buffer")]
    public nint ImpactCapacityEnd;

    /// <summary>Sum of the impacts that still count in full.</summary>
    [FieldOffset(0x60)]
    [Source("87A300 adds the impact, 871430 takes it off when its time is over")]
    public int ImpactSum;

    /// <summary>What is left of the impact, which falls over time.</summary>
    [FieldOffset(0x64)]
    [Source("86EC10 adds the impact; 871430 lowers it by the decay rate of virtual 2D0 of ChrIns once no new impacts are left")]
    public float ResidualImpact;

    /// <summary>ACS strain of the character.</summary>
    [FieldOffset(0x68)]
    [Source("86EC10, 870E80 and 871430 store ImpactSum plus ResidualImpact here; 86D170 returns it")]
    public int TotalImpact;

    /// <summary>The strain was set to 0 in this frame and takes no new impact.</summary>
    [FieldOffset(0x6C)]
    [Source("86EF10, 86EF90 and 87A300: set when everything was cleared, which keeps new impacts out until 871430 clears it")]
    public bool IsCleared;

    /// <summary>The strain doesn't fall; it goes back to 0 when the stagger ends.</summary>
    [FieldOffset(0x6D)]
    [Source("870B40 sets it with the stagger, where it empties the Impact list, and sets both sums to 0 when the stagger ends; 871430 takes nothing off while it is set")]
    public bool IsLocked;

    /// <summary>Seconds left in which hits don't add to the strain. The character also takes stagger damage during this time.</summary>
    [FieldOffset(0x70)]
    [Source("870CC0 sets it to TentativePlayerParam or EnemyCommonParam addImpactDisableTimeSec; 86EC10 adds nothing while it runs, 871430 counts it down")]
    public float DisableTimer;
}
