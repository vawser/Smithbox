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
    /// Bit 0: IsInvincible. Every hit is ignored (time act event 0 type 94 sets it; hit test 3F3DC0 returns true for it before any other check of the animation)<br/>
    /// Bit 1: IsDodging. The current animation dodges: hits that don't pierce a dodge are ignored (time act event 0 type 8 sets it; hit test 3F3DC0 ignores the hit for it unless the attack is marked to hit dodging characters)<br/>
    /// Bit 2: IsThrowInvincible. Ordinary hits don't lower the character's HP. During a throw they wear down the throw instead (time act event 0 type 68 sets it; damage code 444BD0 then skips the HP damage and lowers the throw's EscapeHp instead; env 205)<br/>
    /// Bit 3: IsThrownInvincible. Ordinary hits do nothing while the character is held in a throw (time act event 0 type 67 sets it, beside type 68 for IsThrowInvincible)<br/>
    /// Bit 6: IsGuardWindow. The current animation guards (time act event 0 type 3 sets it; hit code 446540 and 4478F0 test the guard only while it is set)<br/>
    /// Bit 8: DamageAnimDisabled (state machine 349 ダメージモーション無効か)<br/>
    /// Bit 9: HasKnockBackPushTime. KnockBackPushTime counts for this frame (time act event 0 type 72 sets it and stores the time at 218; 446D90 tests it)<br/>
    /// Bit 13: IsWallBounceDisabled. The attack doesn't bounce off walls (time act event 0 type 56 sets it; 4469A0 returns before the wall reaction while it or bit 14 is set)<br/>
    /// Bit 14: IsWallBounceDisabled2. Same effect as IsWallBounceDisabled, set by another time act flag (time act event 0 type 57 sets it for characters whose virtual 130 is true; 4469A0 returns before the wall reaction while it or bit 13 is set)<br/>
    /// Bit 15: IsTurningDisabled. The current animation doesn't let the character turn (time act event 0 type 7 sets it; the movement update 3CC000 leaves the turning speed out while it is set)<br/>
    /// Bit 17: IsUnableToDieByAnim. HP stops at 1 during this part of the animation (time act event 0 type 96 sets it; can't-die check 437D30 reads it)<br/>
    /// Bit 18: IsPreciseShootingPossible. Precision aiming is allowed (behaviour script act 2012 SetIsPreciseShootingPossible)<br/>
    /// Bit 21: StanceBreaksWhenHit. A hit breaks the character's stance at once during this part of the animation, whatever is left of it (time act event 0 type 102 sets it; the stance damage code 47E4E0 reads it from the owner of the super armor module, the character that is hit)<br/>
    /// Bit 24: HasAimYawOffset. AimYawOffset counts for this frame (time act event 705 (42BE00) sets it with AimYawOffset; the debug drawing 3EA4D0 uses that only while it is set)<br/>
    /// Bit 25: IsFadedByAnim. The animation fades the character out or in (time act event 197 (429FC0) sets it together with the opacity it works out; 488B80 updates no body effects while it is set)<br/>
    /// Bit 26: CanDualCast (state machine 331 二重詠唱可能か)<br/>
    /// Bit 29: IsBuddyWarpAllowed. A spirit ash may warp to its summoner (behaviour script act 2040 AllowBuddyWarp)<br/>
    /// Bit 31: AdditiveDamageBlendDisabled (state machine 336 部位・ダメージ加算ブレンド無効か)<br/>
    /// </summary>
    [FieldOffset(0x40)]
    [Source("function 406140 clears all 8 bytes each frame, time act event 0 and behaviour script acts set its bits")]
    public ulong AnimFlags;
    public readonly bool IsInvincible => (AnimFlags >> 0 & 1) != 0;
    public readonly bool IsDodging => (AnimFlags >> 1 & 1) != 0;
    public readonly bool IsThrowInvincible => (AnimFlags >> 2 & 1) != 0;
    public readonly bool IsThrownInvincible => (AnimFlags >> 3 & 1) != 0;
    public readonly bool IsGuardWindow => (AnimFlags >> 6 & 1) != 0;
    public readonly bool DamageAnimDisabled => (AnimFlags >> 8 & 1) != 0;
    public readonly bool HasKnockBackPushTime => (AnimFlags >> 9 & 1) != 0;
    public readonly bool IsWallBounceDisabled => (AnimFlags >> 13 & 1) != 0;
    public readonly bool IsWallBounceDisabled2 => (AnimFlags >> 14 & 1) != 0;
    public readonly bool IsTurningDisabled => (AnimFlags >> 15 & 1) != 0;
    public readonly bool IsUnableToDieByAnim => (AnimFlags >> 17 & 1) != 0;
    public readonly bool IsPreciseShootingPossible => (AnimFlags >> 18 & 1) != 0;
    public readonly bool StanceBreaksWhenHit => (AnimFlags >> 21 & 1) != 0;
    public readonly bool HasAimYawOffset => (AnimFlags >> 24 & 1) != 0;
    public readonly bool IsFadedByAnim => (AnimFlags >> 25 & 1) != 0;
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

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x78)]
    public byte Unk_78;

    /// <summary>Turn speed the current animation asks for; -1 is none.</summary>
    [FieldOffset(0x84)]
    [Source("time act event 224 (42CA60) stores it through 407020; 406140 resets it to -1")]
    public float TurnSpeed;

    /// <summary>Turn speed the current animation asks for while locked on; -1 is none.</summary>
    [FieldOffset(0x88)]
    [Source("time act event 706 (42A270) stores it through 406D00; 406140 resets it to -1")]
    public float LockOnTurnSpeed;

    /// <summary>Turn speed the current animation asks for the turning of the joints; -1 is none.</summary>
    [FieldOffset(0x8C)]
    [Source("function 406BB0 stores the turn speed of the joints; 406140 resets it to -1")]
    public float JointTurnSpeed;

    /// <summary>Lowest priority value any of the three turn speeds came with in this frame; 99 is none.</summary>
    [FieldOffset(0x90)]
    [Source("functions 407020, 406D00 and 406BB0 lower it with their own priority; 406140 resets it to 99")]
    public sbyte TurnSpeedPriority;

    /// <summary>Priority value TurnSpeed was set with; lower wins, 99 is none.</summary>
    [FieldOffset(0x91)]
    [Source("function 407020 replaces TurnSpeed only when the new value isn't higher")]
    public sbyte NormalTurnSpeedPriority;

    /// <summary>Priority value LockOnTurnSpeed was set with; lower wins, 99 is none.</summary>
    [FieldOffset(0x92)]
    [Source("function 406D00 replaces LockOnTurnSpeed only when the new value isn't higher")]
    public sbyte LockOnTurnSpeedPriority;

    /// <summary>Priority value JointTurnSpeed was set with; lower wins, 99 is none.</summary>
    [FieldOffset(0x93)]
    [Source("function 406BB0 replaces JointTurnSpeed only when the new value isn't higher")]
    public sbyte JointTurnSpeedPriority;

    /// <summary>Angle in radians between the direction the character faces and the one the animation aims in, while HasAimYawOffset is set.</summary>
    [FieldOffset(0xA8)]
    [Source("time act event 705 (42BE00) stores it, turned from degrees into radians; only the debug drawing 3EA4D0 is seen reading it, which turns the drawn direction by it")]
    public float AimYawOffset;

    /// <summary>Number of bones held in place (BoneFixOn and BoneFixPos in the behaviour graph).</summary>
    [FieldOffset(0x1C8)]
    [Source("DLFixedVector: function 406140 counts it down when it removes an entry; the entries start at C0 with 16 bytes each")]
    public long BoneFixCount;

    /// <summary>Angle in degrees of the cone below the character in which it can't be locked on to. 0 is none.</summary>
    [FieldOffset(0x1E0)]
    [Source("time act event 522 stores its argument; 406140 resets it each frame to NpcParam.disableLockOnAng")]
    public float DisableLockOnAngle;

    /// <summary>Not named yet. Seen: copied to CS::CSChrActionFlagModule+1E8; set to the result of 4B3490; set to 0.</summary>
    [FieldOffset(0x1EC)]
    public uint Unk_1EC;

    /// <summary>Not named yet. Seen: copied to CS::CSChrActionFlagModule+1F0; set to the result of 4B3490; asked for through 407070 by 401930 virtual CS::ChrIns[C8].</summary>
    [FieldOffset(0x1F4)]
    public uint Unk_1F4;

    /// <summary>Multiplier for the forward part of the root motion; 1 is normal.</summary>
    [FieldOffset(0x1F8)]
    [Source("time act event 800 stores its first value through 406620; 406570 multiplies the z part of the movement with it")]
    public float ForwardMotionRate;

    /// <summary>Multiplier for the sideways part of the root motion; 1 is normal.</summary>
    [FieldOffset(0x1FC)]
    [Source("time act event 800 stores its second value through 406620; 406570 multiplies the x part of the movement with it")]
    public float SideMotionRate;

    /// <summary>Multiplier for the vertical part of the root motion; 1 is normal.</summary>
    [FieldOffset(0x200)]
    [Source("time act event 800 stores its third value through 406620; 406570 multiplies the y part of the movement with it")]
    public float VerticalMotionRate;

    /// <summary>Behaviour judge ID of the current guard.</summary>
    [FieldOffset(0x204)]
    [Source("time act event 0 type 3 sets it, 446540 looks the guard behaviour up with it")]
    public int GuardBehaviorJudgeId;

    /// <summary>Multiplier for how fast stance refills.</summary>
    [FieldOffset(0x208)]
    [Source("the enemy super armor update multiplies the recovery by it; reset to 1 each frame")]
    public float SuperArmorRecoveryRate;

    /// <summary>How deep in water the animation says the character is, for effects that depend on it.</summary>
    [FieldOffset(0x20C)]
    [Source("time act event 511 stores it; special effect check 4FD390 gets it from 406A80 and compares it with SpEffectParam.wetConditionDepth; reset to 0 each frame")]
    public byte WetConditionDepth;

    /// <summary>Time in seconds the attacker is pushed back for when the distance to the hit character has to grow, used while HasKnockBackPushTime is set.</summary>
    [FieldOffset(0x218)]
    [Source("time act event 0 type 72 stores its argument when it is above 0, else 0; 446D90 divides the distance by it and hands it to 450CE0 as the time of the push")]
    public float KnockBackPushTime;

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
