using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrActionFlagModule. What the character's animation and the last hit allow or ask for this frame</summary>
[GameClass("CS::CSChrActionFlagModule", Vtable = 0x2C0C6D0, Size = 0x2A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2A0)]
public unsafe struct CSChrActionFlagModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>
    /// What the behaviour script reports about the character in this frame. Cleared every frame.<br/>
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
    [Source("function 3E7670 clears it each frame, behaviour script acts set its bits")]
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
    [Source("behaviour script act 9103 SetAIAttackState (3F71EA); 3E7670 clears it each frame")]
    public int AiAttackState;

    /// <summary>Bit 0: IsFallPreventionAssisted. The behaviour script asks to be kept from walking off ledges (behaviour script act 2027 FallPreventionAssist)</summary>
    [FieldOffset(0x18)]
    public byte Flags_18;
    public readonly bool IsFallPreventionAssisted => (Flags_18 >> 0 & 1) != 0;

    [FieldOffset(0x1C)]
    [Source("state machine 236 ダメージレベル取得")]
    public sbyte DamageLevel;

    [FieldOffset(0x1D)]
    [Source("state machine 398 攻撃に設定されたダメージレベル取得")]
    public sbyte AttackDamageLevel;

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
    [Source("state machine 420 食らった攻撃のウルトゲージ増加量取得")]
    public uint UltimateGaugeGain;

    [FieldOffset(0x2C)]
    [Source("state machine 364 イベントアニメIDを取得")]
    public uint EventAnimId;

    /// <summary>
    /// Bit 0: GeneratesAction (state machine 254 ジェネレートアクションするか)<br/>
    /// Bit 1: WasHit (state machine 256 少しでもダメージを食らったか)<br/>
    /// Bit 2: PlaysWeakPointAnim (state machine 265 弱点アニメ再生するか)<br/>
    /// Bit 3: SuperArmorBroke (state machine 329 SAブレイクしたか)<br/>
    /// Bit 4: SubSuperArmorBroke (state machine 393 サブSAブレイクしたか)<br/>
    /// Bit 5: EventAnimRequested (state machine 346 イベントアニメ再生要求があるか)<br/>
    /// Bit 7: IsAiJumpStateChanged. The behaviour script reports a change of jump state to the AI (behaviour script act 4001 NotifyAIOfJumpState (mask 80h))<br/>
    /// Bit 8: IsAiJumping. The behaviour script reports that the character is in an AI jump (behaviour script act 4002 AIJumpState (mask 100h))<br/>
    /// Bit 9: SummonsBuddy (state machine 255 バディ生成するか)<br/>
    /// Bit 10: SpecialSuperArmorBreak (state machine 390 特殊なSAブレイクをしたか)<br/>
    /// Bit 11: LethalDamageNegated (state machine 391 致死ダメージを無効化したか)<br/>
    /// Bit 12: PassesUltimateWall. The falling character passes through the rock wall an ultimate art raised (behaviour script act 2090, whose name says "pass through the ultimate art's rock wall while falling" (mask 1000h))<br/>
    /// Bit 13: AutoDodged (state machine 421 オート回避発動したか)<br/>
    /// Bit 14: MistDragonBuffTriggered (state machine 1012 ミストドラゴン永続バフが発動したか)<br/>
    /// Bit 15: NegatedWhileDefenceLowered (state machine 426 カット率低下時に確率で無効化が発動したか)<br/>
    /// </summary>
    [FieldOffset(0x30)]
    public uint Flags_30;
    public readonly bool GeneratesAction => (Flags_30 >> 0 & 1) != 0;
    public readonly bool WasHit => (Flags_30 >> 1 & 1) != 0;
    public readonly bool PlaysWeakPointAnim => (Flags_30 >> 2 & 1) != 0;
    public readonly bool SuperArmorBroke => (Flags_30 >> 3 & 1) != 0;
    public readonly bool SubSuperArmorBroke => (Flags_30 >> 4 & 1) != 0;
    public readonly bool EventAnimRequested => (Flags_30 >> 5 & 1) != 0;
    public readonly bool IsAiJumpStateChanged => (Flags_30 >> 7 & 1) != 0;
    public readonly bool IsAiJumping => (Flags_30 >> 8 & 1) != 0;
    public readonly bool SummonsBuddy => (Flags_30 >> 9 & 1) != 0;
    public readonly bool SpecialSuperArmorBreak => (Flags_30 >> 10 & 1) != 0;
    public readonly bool LethalDamageNegated => (Flags_30 >> 11 & 1) != 0;
    public readonly bool PassesUltimateWall => (Flags_30 >> 12 & 1) != 0;
    public readonly bool AutoDodged => (Flags_30 >> 13 & 1) != 0;
    public readonly bool MistDragonBuffTriggered => (Flags_30 >> 14 & 1) != 0;
    public readonly bool NegatedWhileDefenceLowered => (Flags_30 >> 15 & 1) != 0;

    /// <summary>
    /// Bit 0: WasHit (at animation end) (state machine 287 少しでもダメージを食らったか_アニメ終了)<br/>
    /// Bit 2: HitByHolyDamage (state machine 299 対神聖ダメージか)<br/>
    /// Bit 3: HitByDragonBaneDamage (state machine 298 対竜特攻ダメージか)<br/>
    /// </summary>
    [FieldOffset(0x34)]
    public uint Flags_34;
    public readonly bool HitByHolyDamage => (Flags_34 >> 2 & 1) != 0;
    public readonly bool HitByDragonBaneDamage => (Flags_34 >> 3 & 1) != 0;

    [FieldOffset(0x38)]
    [Source("state machine 202 食らったダメージタイプを取得")]
    public uint LastDamageType;

    [FieldOffset(0x3C)]
    [Source("state machine 222 食らったダメージ方向を取得; 8 bytes read as one, encoding not traced")]
    public ulong LastDamageDirection;

    [FieldOffset(0x44)]
    [Source("state machine 392 無効化したダメージ方向取得; 8 bytes read as one, encoding not traced")]
    public ulong NegatedDamageDirection;

    [FieldOffset(0x4C)]
    [Source("state machine 422 オート回避したダメージ方向取得; 8 bytes read as one, encoding not traced")]
    public ulong AutoDodgedDamageDirection;

    /// <summary>
    /// Bit 0: IsInvincible. Every hit is ignored (time act event 0 type 94 sets it; hit test 3DF380 returns true for it before any other check)<br/>
    /// Bit 1: IsDodging. The current animation dodges: hits that don't pierce a dodge are ignored (time act event 0 type 8 sets it; hit test 3DF380 ignores the hit unless the attack is marked to hit dodging characters)<br/>
    /// Bit 2: IsThrowInvincible. Ordinary hits don't lower the character's HP. During a throw they wear down the throw instead (time act event 0 type 68 sets it; damage code 436530 then skips the HP damage and gives it to the throw (490320) instead; env 205)<br/>
    /// Bit 3: IsThrownInvincible. Ordinary hits do nothing while the character is held in a throw (time act event 0 type 67 sets it; damage code 436530 then lets only the hit's kind 2 through)<br/>
    /// Bit 5: IsGuardWindow. The current animation guards (time act event 0 type 3 sets it with GuardBehaviorJudgeId; hit code 439E80 tests the guard only while it is set)<br/>
    /// Bit 7: DamageAnimDisabled (state machine 349 ダメージモーション無効か)<br/>
    /// Bit 8: HasKnockBackPushTime. KnockBackPushTime counts for this frame (time act event 0 type 72 sets it and stores the time at 264)<br/>
    /// Bit 12: IsWallBounceDisabled. The attack doesn't bounce off walls (time act event 0 type 56 sets it; 4389D0 returns before the wall reaction while it or bit 13 is set)<br/>
    /// Bit 13: IsWallBounceDisabled2. Same effect as IsWallBounceDisabled, set by another time act flag (time act event 0 type 57 sets it; 4389D0 returns before the wall reaction while it or bit 12 is set)<br/>
    /// Bit 14: IsTurningDisabled. The current animation doesn't let the character turn (inferred: time act event 0 type 7 sets it)<br/>
    /// Bit 15: HookshotMode. The behaviour script asks for the hookshot movement (behaviour script act 2060 sets it, env 410 reads it)<br/>
    /// Bit 15: HookshotMode (state machine 410 フックショットモード中か)<br/>
    /// Bit 17: IsUnableToDieByAnim. HP stops at 1 during this part of the animation (time act event 0 type 96 sets it; HP setter 427BC0 and can't-die check 4272D0 then keep 1 HP)<br/>
    /// Bit 18: IsPreciseShootingPossible. Precision aiming is allowed (behaviour script act 2012 SetIsPreciseShootingPossible)<br/>
    /// Bit 21: StanceBreaksWhenHit. A hit breaks the character's stance at once during this part of the animation, whatever is left of it (time act event 0 type 102 sets it; the stance damage code 48D980 reads it from the owner of the super armor module, the character that is hit)<br/>
    /// Bit 24: HasAimYawOffset. AimYawOffset counts for this frame (time act event 705 sets it with AimYawOffset; 3C9D20 uses that only while it is set)<br/>
    /// Bit 25: IsFadedByAnim. The animation fades the character out or in (time act event 197 sets it together with the opacity it works out; 499D40 updates no body effects while it is set)<br/>
    /// Bit 26: CanDualCast (state machine 331 二重詠唱可能か)<br/>
    /// Bit 29: IsBuddyWarpAllowed. A spirit ash may warp to its summoner (behaviour script act 2040 AllowBuddyWarp (mask 20000000h))<br/>
    /// Bit 32: IsAdditiveDamageBlendDisabled. Damage of body parts isn't blended into the animation (time act event 791 sets it, env 336 returns it)<br/>
    /// </summary>
    [FieldOffset(0x58)]
    public ulong Flags_58;
    public readonly bool IsInvincible => (Flags_58 >> 0 & 1) != 0;
    public readonly bool IsDodging => (Flags_58 >> 1 & 1) != 0;
    public readonly bool IsThrowInvincible => (Flags_58 >> 2 & 1) != 0;
    public readonly bool IsThrownInvincible => (Flags_58 >> 3 & 1) != 0;
    public readonly bool IsGuardWindow => (Flags_58 >> 5 & 1) != 0;
    public readonly bool DamageAnimDisabled => (Flags_58 >> 7 & 1) != 0;
    public readonly bool HasKnockBackPushTime => (Flags_58 >> 8 & 1) != 0;
    public readonly bool IsWallBounceDisabled => (Flags_58 >> 12 & 1) != 0;
    public readonly bool IsWallBounceDisabled2 => (Flags_58 >> 13 & 1) != 0;
    public readonly bool IsTurningDisabled => (Flags_58 >> 14 & 1) != 0;
    public readonly bool HookshotMode => (Flags_58 >> 15 & 1) != 0;
    public readonly bool IsUnableToDieByAnim => (Flags_58 >> 17 & 1) != 0;
    public readonly bool IsPreciseShootingPossible => (Flags_58 >> 18 & 1) != 0;
    public readonly bool StanceBreaksWhenHit => (Flags_58 >> 21 & 1) != 0;
    public readonly bool HasAimYawOffset => (Flags_58 >> 24 & 1) != 0;
    public readonly bool IsFadedByAnim => (Flags_58 >> 25 & 1) != 0;
    public readonly bool CanDualCast => (Flags_58 >> 26 & 1) != 0;
    public readonly bool IsBuddyWarpAllowed => (Flags_58 >> 29 & 1) != 0;
    public readonly bool IsAdditiveDamageBlendDisabled => (Flags_58 >> 32 & 1) != 0;

    /// <summary>Model parts hidden by the current animation, one bit for each model mask.</summary>
    [FieldOffset(0x60)]
    [Source("EnemyIns virtual 458 (4DAA60) removes these bits from the model mask; time act event 710 sets them through 3E8790")]
    public fixed int HiddenModelMask[4];

    /// <summary>Model parts the current animation shows, one bit for each model mask.</summary>
    [FieldOffset(0x70)]
    [Source("EnemyIns virtual 458 (4DAA60) adds these bits to the model mask; time act event 713 sets them through 3E8720")]
    public fixed int ShownModelMask[4];

    /// <summary>Not named yet. Seen: address passed as rdx to 42C120; set to 0.</summary>
    [FieldOffset(0xC0)]
    public byte Unk_C0;

    /// <summary>Turn speed the current animation asks for; -1 is none.</summary>
    [FieldOffset(0xCC)]
    [Source("inferred: time act event 224 stores it through 3E8800 when its priority isn't lower; reset to -1 each frame")]
    public float TurnSpeed;

    /// <summary>Turn speed the current animation asks for while locked on; -1 is none.</summary>
    [FieldOffset(0xD0)]
    [Source("time act event 706 stores it through 3E8310 when its priority isn't lower; reset to -1 each frame")]
    public float LockOnTurnSpeed;

    /// <summary>Turn speed the current animation asks for the turning of the joints; -1 is none.</summary>
    [FieldOffset(0xD4)]
    [Source("inferred: time act event 717 stores it through 3E8190 when its priority isn't lower; reset to -1 each frame")]
    public float JointTurnSpeed;

    /// <summary>Lowest priority value any of the three turn speeds came with in this frame; 99 is none.</summary>
    [FieldOffset(0xD8)]
    [Source("functions 3E8800, 3E8310 and 3E8190 keep the lowest one; reset to 99 each frame")]
    public sbyte TurnSpeedPriority;

    /// <summary>Priority value TurnSpeed was set with; lower wins, 99 is none.</summary>
    [FieldOffset(0xD9)]
    [Source("function 3E8800 replaces TurnSpeed only when the new value isn't higher")]
    public sbyte NormalTurnSpeedPriority;

    /// <summary>Priority value LockOnTurnSpeed was set with; lower wins, 99 is none.</summary>
    [FieldOffset(0xDA)]
    [Source("function 3E8310 replaces LockOnTurnSpeed only when the new value isn't higher")]
    public sbyte LockOnTurnSpeedPriority;

    /// <summary>Priority value JointTurnSpeed was set with; lower wins, 99 is none.</summary>
    [FieldOffset(0xDB)]
    [Source("function 3E8190 replaces JointTurnSpeed only when the new value isn't higher")]
    public sbyte JointTurnSpeedPriority;

    /// <summary>Angle in radians added to the direction the character faces while HasAimYawOffset is set.</summary>
    [FieldOffset(0xF0)]
    [Source("time act event 705 stores it, turned from degrees into radians; 3C9D20 adds it to the yaw")]
    public float AimYawOffset;

    /// <summary>Number of bones held in place (BoneFixOn and BoneFixPos in the behaviour graph).</summary>
    [FieldOffset(0x210)]
    [Source("DLFixedVector: function 3E7670 counts it down when it removes an entry; the entries start at 108 with 16 bytes each")]
    public long BoneFixCount;

    /// <summary>Angle in degrees of the cone below the character in which it can't be locked on to. 0 is none.</summary>
    [FieldOffset(0x228)]
    [Source("time act event 522 stores its argument; 3E7670 resets it each frame to NpcParam.disableLockOnAng; 3C9D20 draws it as a cone")]
    public float DisableLockOnAngle;

    /// <summary>Not named yet. Seen: copied to CS::CSChrActionFlagModule+230; set to the result of 5E1DD33; set to 0.</summary>
    [FieldOffset(0x234)]
    public uint Unk_234;

    /// <summary>Not named yet. Seen: copied to CS::CSChrActionFlagModule+238; set to the result of 5E1DD33; returned by 3E8850.</summary>
    [FieldOffset(0x23C)]
    public uint Unk_23C;

    /// <summary>Multiplier for the forward part of the root motion; 1 is normal.</summary>
    [FieldOffset(0x240)]
    [Source("time act event 800 stores its first value through 3E7AB0; 3E7A10 multiplies the z part of the movement with it")]
    public float ForwardMotionRate;

    /// <summary>Multiplier for the sideways part of the root motion; 1 is normal.</summary>
    [FieldOffset(0x244)]
    [Source("time act event 800 stores its second value through 3E7AB0; 3E7A10 multiplies the x part of the movement with it")]
    public float SideMotionRate;

    /// <summary>Multiplier for the vertical part of the root motion; 1 is normal.</summary>
    [FieldOffset(0x248)]
    [Source("time act event 800 stores its third value through 3E7AB0; 3E7A10 multiplies the y part of the movement with it")]
    public float VerticalMotionRate;

    /// <summary>Behaviour judge ID of the current guard; -1 is none.</summary>
    [FieldOffset(0x24C)]
    [Source("time act event 0 type 3 sets it (40D44D); hit code 439E80 looks the guard behaviour up with it")]
    public int GuardBehaviorJudgeId;

    /// <summary>Multiplier for how fast stance refills.</summary>
    [FieldOffset(0x250)]
    [Source("time act event 342 sets it in percent; stance update 48E720 multiplies the recovery by it; reset to 1 each frame")]
    public float SuperArmorRecoveryRate;

    /// <summary>How deep in water the animation says the character is, for effects that depend on it.</summary>
    [FieldOffset(0x258)]
    [Source("special effect check 50C6C0 compares SpEffectParam.wetConditionDepth with it; reset to 0 each frame")]
    public byte WetConditionDepth;

    /// <summary>Time in seconds the attacker is pushed back for when the distance to the hit character has to grow, used while HasKnockBackPushTime is set.</summary>
    [FieldOffset(0x264)]
    [Source("time act event 0 type 72 stores its argument when it is above 0, else 0; 438DD0 divides the distance by it and hands it to 453EB0 as the time of the push")]
    public float KnockBackPushTime;

    /// <summary>
    /// Flags collected during this frame; they are read from Flags_26C in the next one.<br/>
    /// Bit 3: IsLadderSlideCanceled. Ends sliding down a ladder (behaviour script act 2021 LadderSlideDownCancel (mask 8))<br/>
    /// </summary>
    [FieldOffset(0x268)]
    [Source("function 3E8850 moves it to Flags_26C each frame and clears it")]
    public uint NextFlags;
    public readonly bool IsLadderSlideCanceled => (NextFlags >> 3 & 1) != 0;

    /// <summary>Bit 4: LadderSlideFinished (state machine 353 はしご滑り降り完了)</summary>
    [FieldOffset(0x26C)]
    public uint Flags_26C;
    public readonly bool LadderSlideFinished => (Flags_26C >> 4 & 1) != 0;
}
