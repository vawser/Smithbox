using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrBodyTrunkModule. Two gauges that hits fill: the body gauge, and an action gauge that takes over when it is full</summary>
[GameClass("CS::CSChrBodyTrunkModule", Vtable = 0x37EE098, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSChrBodyTrunkModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Size of the body gauge.</summary>
    [FieldOffset(0x10)]
    [Source("78AEA0 copies bodyTrunk_BodyGaugePoint of TentativePlayerParam or EnemyCommonParam")]
    public float MaxBodyGauge;

    /// <summary>Size of the action gauge.</summary>
    [FieldOffset(0x14)]
    [Source("78AEA0 copies bodyTrunk_ActionGaugePoint of TentativePlayerParam or EnemyCommonParam; 78ADB0 multiplies it with ActionGaugeRate")]
    public float MaxActionGauge;

    /// <summary>The current animation uses the action gauge.</summary>
    [FieldOffset(0x18)]
    [Source("time act event 243 sets it (78AA90), 78AEA0 clears it; 78A970 fills the action gauge only while it is set")]
    public bool IsActionGaugeEnabled;

    /// <summary>Factor of the current animation on the size of the action gauge.</summary>
    [FieldOffset(0x1C)]
    [Source("78AEA0 sets it to 1, time act event 243 multiplies it (78AA90)")]
    public float ActionGaugeRate;

    /// <summary>Time in seconds until the body gauge starts to go down.</summary>
    [FieldOffset(0x20)]
    [Source("78B200 sets it from bodyTrunk_PointHealWaitTimeSec; 78ADB0 counts it down")]
    public float HealWaitTimer;

    /// <summary>A hit filled the action gauge since the last update.</summary>
    [FieldOffset(0x24)]
    [Source("78A970 sets it when a hit brings ActionGauge to MaxActionGauge; update 78AEA0 clears it each time")]
    public bool IsActionGaugeFull;

    /// <summary>Body gauge; it falls by itself.</summary>
    [FieldOffset(0x28)]
    [Source("78A970 adds the points of a hit, up to MaxBodyGauge; 78ADB0 lowers it by bodyTrunk_PointHealPerSec")]
    public float BodyGauge;

    /// <summary>Action gauge.</summary>
    [FieldOffset(0x2C)]
    [Source("78A970 adds what is over MaxBodyGauge; 78ADB0 clears it while the animation doesn't use it")]
    public float ActionGauge;
}
