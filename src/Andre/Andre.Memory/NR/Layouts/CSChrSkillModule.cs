using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrSkillModule. A hero's character skill and ultimate art: how full the gauge is and how many uses are left</summary>
[GameClass("CS::CSChrSkillModule", Vtable = 0x2C142C0, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct CSChrSkillModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>CharaInitParam row of the hero.</summary>
    [FieldOffset(0x10)]
    [Source("function 48B990 stores the row it reads the hero ID from")]
    public int CharaInitParamId;

    /// <summary>Charge of the ultimate art so far.</summary>
    [FieldOffset(0x14)]
    [Source("env 375 GetUltimateArtGauge returns it as a percentage of the maximum; 48BB90 adds to it, 48BE60 fills it over time")]
    public float UltimateGauge;

    /// <summary>Charge at which the ultimate art is ready.</summary>
    [FieldOffset(0x18)]
    [Source("function 48B990 sets it from HeroParam.ultimateArtCharge; env 370 IsUltimateArtReady compares UltimateGauge with it")]
    public float MaxUltimateGauge;

    /// <summary>Part of a second since the last gain over time.</summary>
    [FieldOffset(0x1C)]
    [Source("update 48BE60 adds the frame time and gives one gain (508BE0) for each full second")]
    public float UltimateGainTimer;

    /// <summary>Uses of the character skill that are ready.</summary>
    [FieldOffset(0x20)]
    [Source("env 369 IsSkillReady asks whether it is above 0; time act event 1001 InvokeHeroSkill takes one (48B570)")]
    public sbyte SkillUses;

    /// <summary>Most uses the character skill can hold.</summary>
    [FieldOffset(0x21)]
    [Source("update 48BE60 sets it to BaseSkillUses plus the special effects' extra uses (5059B0)")]
    public sbyte MaxSkillUses;

    /// <summary>Uses the hero has without special effects.</summary>
    [FieldOffset(0x22)]
    [Source("function 48B990 sets it from HeroParam.characterAbilityUsageCount")]
    public sbyte BaseSkillUses;

    /// <summary>Time in seconds spent on the next use of the skill.</summary>
    [FieldOffset(0x24)]
    [Source("update 48BE60 adds the frame time while uses are missing and gives one back when it reaches SkillCooldown")]
    public float SkillCooldownTimer;

    /// <summary>Time in seconds one use takes to come back.</summary>
    [FieldOffset(0x28)]
    [Source("update 48BE60 sets it to BaseSkillCooldown times the special effects' rate (508480)")]
    public float SkillCooldown;

    /// <summary>Cooldown of the skill without special effects.</summary>
    [FieldOffset(0x2C)]
    [Source("function 48B990 sets it from HeroParam.characterAbilityCooldown")]
    public float BaseSkillCooldown;

    /// <summary>
    /// Bit 0: IsSkillAlwaysReady. A special effect lets the skill be used without limit (update 48BE60 sets it from state infos 602 and 604; env 369 IsSkillReady is true while it is set)<br/>
    /// Bit 1: IsUltimateAlwaysReady. A special effect lets the ultimate art be used without limit (update 48BE60 sets it from state infos 602 and 605; env 370 IsUltimateArtReady is true while it is set)<br/>
    /// Bit 2: WasSkillAlwaysReady. IsSkillAlwaysReady of the frame before; the ready sound plays when it changes (update 48BE60 copies bit 0 into it first)<br/>
    /// Bit 3: WasUltimateAlwaysReady. IsUltimateAlwaysReady of the frame before; the ready sound plays when it changes (update 48BE60 copies bit 1 into it first)<br/>
    /// Bit 4: IsUltimateGaugeHeld. The gauge can't go down until the next update (48BDB0 sets it when it fills the gauge; 48BB90 and 48BC60 ignore any loss while it is set, the update clears it)<br/>
    /// </summary>
    [FieldOffset(0x30)]
    public byte Flags_30;
    public readonly bool IsSkillAlwaysReady => (Flags_30 >> 0 & 1) != 0;
    public readonly bool IsUltimateAlwaysReady => (Flags_30 >> 1 & 1) != 0;
    public readonly bool WasSkillAlwaysReady => (Flags_30 >> 2 & 1) != 0;
    public readonly bool WasUltimateAlwaysReady => (Flags_30 >> 3 & 1) != 0;
    public readonly bool IsUltimateGaugeHeld => (Flags_30 >> 4 & 1) != 0;

    /// <summary>
    /// Bit 0: IsSkillCooldownPaused. The skill doesn't recharge in this frame (update 48BE60 skips the skill's cooldown while it is set and clears it after)<br/>
    /// Bit 1: IsUltimateGainPaused. The gauge gains nothing over time in this frame (update 48BE60 skips the gain over time while it is set and clears it after)<br/>
    /// Bit 2: IsUltimateGaugeLocked. The gauge can't change in this frame (functions 48BB90 and 48BC60 change nothing while it is set; the update clears it)<br/>
    /// </summary>
    [FieldOffset(0x31)]
    public byte Flags_31;
    public readonly bool IsSkillCooldownPaused => (Flags_31 >> 0 & 1) != 0;
    public readonly bool IsUltimateGainPaused => (Flags_31 >> 1 & 1) != 0;
    public readonly bool IsUltimateGaugeLocked => (Flags_31 >> 2 & 1) != 0;
}
