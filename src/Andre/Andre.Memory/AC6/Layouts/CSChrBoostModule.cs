using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrBoostModule. Boosting: when the character boosts and the effects and sounds of its thrusters</summary>
[GameClass("CS::CSChrBoostModule", Vtable = 0x37EF4D8, Size = 0x180)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x180)]
public unsafe struct CSChrBoostModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>State of the boost button logic.</summary>
    [FieldOffset(0x28)]
    [Source("78FBF0 picks by it what the update does and changes it with the input; 766880 compares it with 2")]
    public int BoostState;

    /// <summary>The character moves over the ground by boost.</summary>
    [FieldOffset(0x2D)]
    [Source("inferred: 78FBF0 sets it, 78F360 returns it; movement code 8545C0 then uses the turn-back angle for boosting (TentativePlayerParam.BoostSwitchBackCondAngleDeg)")]
    public bool IsDashBoosting;

    /// <summary>The current animation raised time act event 774.</summary>
    [FieldOffset(0x2F)]
    [Source("time act event 774 sets it (78F590), the update clears it")]
    public bool IsRequestedByAnim774;

    /// <summary>The current animation raised time act event 733.</summary>
    [FieldOffset(0x30)]
    [Source("time act event 733 sets it (78F570), the update clears it")]
    public bool IsRequestedByAnim733;

    /// <summary>Not named yet. Seen: returned by 78F230 virtual CS::CSChrBoostModule[18]; passed as rcx to 73E580; address passed as rcx to 795390.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: returned by 78F320 virtual CS::CSChrBoostModule[20].</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>The boosters are burning.</summary>
    [FieldOffset(0x50)]
    [Source("795710 works it out; 84E4E0, 854910, 8936B0 and 7934F0 ask for it")]
    public bool IsBoosting;

    /// <summary>Direction in which the character boosts.</summary>
    [FieldOffset(0x70)]
    [Source("inferred: 78EE40 reads it; 795390 scales such a direction by TentativePlayerParam.BoostDirSpeedRate_Side and its counterparts")]
    public Vector4 BoostDirection;

    /// <summary>Seconds left before the counter boost sound may play again.</summary>
    [FieldOffset(0x98)]
    [Source("the update sets it to SoundParam.CounterBoostPlayInterval and counts it down")]
    public float CounterBoostSoundTimer;

    /// <summary>The thrusters burn even without a time act event.</summary>
    [FieldOffset(0x106)]
    [Source("78F900 sets it; the update then acts as if the animation had raised its thruster event")]
    public bool ForcesThrusterEvent;

    /// <summary>Seconds the movement takes to blend back after boosting.</summary>
    [FieldOffset(0x158)]
    [Source("790DD0 copies TentativePlayerParam.boosterLocomotionReturnLerpTime")]
    public float LocomotionReturnLerpTime;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x178)]
    public byte Unk_178;
}
