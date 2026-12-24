using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrActionFlagModule. What the character's animation and the last hit allow or ask for this frame</summary>
[GameClass("CS::CSChrActionFlagModule", Vtable = 0x2A34448, Size = 0x258)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x258)]
public unsafe struct CSChrActionFlagModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>
    /// What the behaviour script reports about the character in this frame. Cleared every frame.<br/>
    /// Bit 0: IsIdle. The behaviour script says that the character is idle, so every request is accepted (behaviour script act 9100 Wait and env 1105 IsStayState)<br/>
    /// Bit 0: IsIdle (state machine 1105 待機ステートか)<br/>
    /// Bit 1: IsPlayingEventAnim. An event animation is playing (behaviour script act 9102 SetIsEventAnim)<br/>
    /// Bit 2: IsTurnAnimInProgress. A turning animation is playing (behaviour script act 9104 SetIsTurnAnimInProgress)<br/>
    /// Bit 11: IsPlayingItemAnim. An item use animation is playing (behaviour script act 150 SetIsItemAnimationPlaying)<br/>
    /// Bit 12: IsEventAnimRequestDenied. The behaviour script refuses event animation requests (behaviour script act 152 DenyEventAnimPlaybackRequest)<br/>
    /// Bit 13: IsLockOnAngleFixCanceled. The character may turn away from its lock-on target (behaviour script act 2018 LockonFixedAngleCancel)<br/>
    /// Bit 15: IsMagicSwitchDisabled. The selected spell can't be switched (behaviour script act 2022 DisableMagicIDSwitching)<br/>
    /// Bit 16: IsItemSwitchDisabled. The selected item can't be switched (behaviour script act 2023 DisableToolIDSwitching)<br/>
    /// </summary>
    [FieldOffset(0x10)]
    [Source("function 406140 clears it each frame, behaviour script acts set its bits")]
    public uint BehaviorFlags;
    public readonly bool IsIdle => (BehaviorFlags >> 0 & 1) != 0;
    public readonly bool IsPlayingEventAnim => (BehaviorFlags >> 1 & 1) != 0;
    public readonly bool IsTurnAnimInProgress => (BehaviorFlags >> 2 & 1) != 0;
    public readonly bool IsPlayingItemAnim => (BehaviorFlags >> 11 & 1) != 0;
    public readonly bool IsEventAnimRequestDenied => (BehaviorFlags >> 12 & 1) != 0;
    public readonly bool IsLockOnAngleFixCanceled => (BehaviorFlags >> 13 & 1) != 0;
    public readonly bool IsMagicSwitchDisabled => (BehaviorFlags >> 15 & 1) != 0;
    public readonly bool IsItemSwitchDisabled => (BehaviorFlags >> 16 & 1) != 0;

    /// <summary>Attack state the behaviour script reports for the AI.</summary>
    [FieldOffset(0x14)]
    [Source("behaviour script act 9103 SetAIAttackState")]
    public int AiAttackState;

    /// <summary>Bit 0: IsFallPreventionAssisted. The behaviour script asks to be kept from walking off ledges (behaviour script act 2027 FallPreventionAssist)</summary>
    [FieldOffset(0x18)]
    public byte Flags_18;
    public readonly bool IsFallPreventionAssisted => (Flags_18 >> 0 & 1) != 0;

    [FieldOffset(0x1C)]
    [Source("state machine 236 ダメージレベル取得")]
    public sbyte DamageLevel;

    [FieldOffset(0x20)]
    [Source("state machine 258 ガードレベル取得")]
    public uint GuardLevel;

    /// <summary>First behaviour ID of the attack that hit last; 254 is none.</summary>
    [FieldOffset(0x24)]
    [Source("copied from AtkParam.atkBehaviorId on a hit")]
    public byte AttackBehaviorId1;

    /// <summary>Second behaviour ID of the attack that hit last; 254 is none.</summary>
    [FieldOffset(0x25)]
    [Source("copied from AtkParam.atkBehaviorId_2 on a hit")]
    public byte AttackBehaviorId2;

    [FieldOffset(0x26)]
    [Source("state machine 284 物理属性を取得")]
    public byte PhysicalAttribute;

    [FieldOffset(0x27)]
    [Source("state machine 285 特殊属性を取得")]
    public byte SpecialAttribute;

    [FieldOffset(0x28)]
    [Source("state machine 364 イベントアニメIDを取得")]
    public uint EventAnimId;

    /// <summary>
    /// Bit 0: GeneratesAction (state machine 254 ジェネレートアクションするか)<br/>
    /// Bit 1: WasHit (state machine 256 少しでもダメージを食らったか)<br/>
    /// Bit 2: PlaysWeakPointAnim (state machine 265 弱点アニメ再生するか)<br/>
    /// Bit 3: SuperArmorBroke (state machine 329 SAブレイクしたか)<br/>
    /// Bit 4: EventAnimRequested (state machine 346 イベントアニメ再生要求があるか)<br/>
    /// Bit 6: IsAiJumpStateChanged. The behaviour script reports a change of jump state to the AI (behaviour script act 4001 NotifyAIOfJumpState)<br/>
    /// Bit 7: IsAiJumping. The behaviour script reports that the character is in an AI jump (behaviour script act 4002 AIJumpState)<br/>
    /// Bit 8: SummonsBuddy (state machine 255 バディ生成するか)<br/>
    /// </summary>
    [FieldOffset(0x2C)]
    public uint Flags_2C;
    public readonly bool GeneratesAction => (Flags_2C >> 0 & 1) != 0;
    public readonly bool WasHit => (Flags_2C >> 1 & 1) != 0;
    public readonly bool PlaysWeakPointAnim => (Flags_2C >> 2 & 1) != 0;
    public readonly bool SuperArmorBroke => (Flags_2C >> 3 & 1) != 0;
    public readonly bool EventAnimRequested => (Flags_2C >> 4 & 1) != 0;
    public readonly bool IsAiJumpStateChanged => (Flags_2C >> 6 & 1) != 0;
    public readonly bool IsAiJumping => (Flags_2C >> 7 & 1) != 0;
    public readonly bool SummonsBuddy => (Flags_2C >> 8 & 1) != 0;

    /// <summary>
    /// Bit 0: WasHit (at animation end) (state machine 287 少しでもダメージを食らったか_アニメ終了)<br/>
    /// Bit 2: HitByHolyDamage (state machine 299 対神聖ダメージか)<br/>
    /// </summary>
    [FieldOffset(0x30)]
    public uint Flags_30;
    public readonly bool HitByHolyDamage => (Flags_30 >> 2 & 1) != 0;

    [FieldOffset(0x34)]
    [Source("state machine 202 食らったダメージタイプを取得")]
    public uint LastDamageType;

    [FieldOffset(0x38)]
    [Source("state machine 222 食らったダメージ方向を取得; 8 bytes read as one, encoding not traced")]
    public ulong LastDamageDirection;

    /// <summary>
    /// What the current animation allows or switches on in this frame. Cleared every frame.<br/>
    /// Bit 2: IsThrowInvincible. Ordinary hits don't lower the character's HP. During a throw they wear down the throw instead (time act event 0 type 68 sets it; damage code 444BD0 then skips the HP damage and lowers the throw's EscapeHp instead; env 205)<br/>
    /// Bit 8: DamageAnimDisabled (state machine 349 ダメージモーション無効か)<br/>
    /// Bit 18: IsPreciseShootingPossible. Precision aiming is allowed (behaviour script act 2012 SetIsPreciseShootingPossible)<br/>
    /// Bit 26: CanDualCast (state machine 331 二重詠唱可能か)<br/>
    /// Bit 29: IsBuddyWarpAllowed. A spirit ash may warp to its summoner (behaviour script act 2040 AllowBuddyWarp)<br/>
    /// Bit 31: AdditiveDamageBlendDisabled (state machine 336 部位・ダメージ加算ブレンド無効か)<br/>
    /// </summary>
    [FieldOffset(0x40)]
    [Source("function 406140 clears all 8 bytes each frame, time act event 0 and behaviour script acts set its bits")]
    public ulong AnimFlags;
    public readonly bool IsThrowInvincible => (AnimFlags >> 2 & 1) != 0;
    public readonly bool DamageAnimDisabled => (AnimFlags >> 8 & 1) != 0;
    public readonly bool IsPreciseShootingPossible => (AnimFlags >> 18 & 1) != 0;
    public readonly bool CanDualCast => (AnimFlags >> 26 & 1) != 0;
    public readonly bool IsBuddyWarpAllowed => (AnimFlags >> 29 & 1) != 0;
    public readonly bool AdditiveDamageBlendDisabled => (AnimFlags >> 31 & 1) != 0;

    /// <summary>Model parts hidden by the current animation, one bit for each model mask.</summary>
    [FieldOffset(0x48)]
    [Source("EnemyIns vfunc 448 removes these bits from the model mask; time act events 233 set them")]
    public fixed int HiddenModelMask[4];

    /// <summary>Model parts the current animation shows, one bit for each model mask.</summary>
    [FieldOffset(0x58)]
    [Source("EnemyIns vfunc 448 adds these bits to the model mask")]
    public fixed int ShownModelMask[4];

    [FieldOffset(0xA8)]
    public float Unk_A8;

    [FieldOffset(0x1E0)]
    public float Unk_1E0;

    /// <summary>Behaviour judge ID of the current guard.</summary>
    [FieldOffset(0x204)]
    [Source("time act event 0 type 3 sets it, 446540 looks the guard behaviour up with it")]
    public int GuardBehaviorJudgeId;

    /// <summary>Multiplier for how fast stance refills.</summary>
    [FieldOffset(0x208)]
    [Source("the enemy super armor update multiplies the recovery by it; reset to 1 each frame")]
    public float SuperArmorRecoveryRate;

    /// <summary>
    /// Flags collected during this frame; they are read from Flags_220 in the next one.<br/>
    /// Bit 3: IsLadderSlideCanceled. Ends sliding down a ladder (behaviour script act 2021 LadderSlideDownCancel)<br/>
    /// </summary>
    [FieldOffset(0x21C)]
    [Source("function 407070 moves it to Flags_220 each frame and clears it")]
    public uint NextFlags;
    public readonly bool IsLadderSlideCanceled => (NextFlags >> 3 & 1) != 0;

    /// <summary>Bit 4: LadderSlideFinished (state machine 353 はしご滑り降り完了)</summary>
    [FieldOffset(0x220)]
    public uint Flags_220;
    public readonly bool LadderSlideFinished => (Flags_220 >> 4 & 1) != 0;
}
