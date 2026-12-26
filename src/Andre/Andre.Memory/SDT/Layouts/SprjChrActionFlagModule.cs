using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjChrActionFlagModule. What the character's animation and the last hit allow or ask for this frame</summary>
[GameClass("NS_SPRJ::SprjChrActionFlagModule", Vtable = 0x2A72158, Size = 0xE18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE18)]
public unsafe struct SprjChrActionFlagModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>
    /// Bit 0: IsIdle. The behaviour script is in a standing state (HKS act 9100; HKS env 1105 IsStayState reads it)<br/>
    /// Bit 1: IsEventAnim. The current animation was asked for by an event (HKS act 9102 SetIsEventAnim)<br/>
    /// Bit 2: IsTurnAnim. The current animation turns the character (HKS act 9104 SetIsTurnAnimInProgress)<br/>
    /// Bit 4: IsSpecialTurn. The character turns in the special way of the current state (HKS act 2009 SpecialTurn)<br/>
    /// Bit 5: IsSpecialGuard. The character is in a special guard (HKS act 2010 SetInSpecialGuard)<br/>
    /// Bit 14: IsItemAnim. The animation of an item is playing (HKS act 150 SetIsItemAnimationPlaying)<br/>
    /// Bit 15: IsEventAnimDenied. Animations asked for by events aren't started; BD81B0 tests it (HKS act 152 DenyEventAnimPlaybackRequest)<br/>
    /// Bit 16: IsLockOnAngleFree. The character needn't face the lock-on target (HKS act 2018 LockonFixedAngleCancel)<br/>
    /// Bit 18: IsMagicSwitchDisabled. The selected ninjutsu can't be changed (HKS act 2022 DisableMagicIDSwitching)<br/>
    /// Bit 19: IsToolSwitchDisabled. The selected item can't be changed (HKS act 2023 DisableToolIDSwitching)<br/>
    /// Bit 20: IsUnderwater. The character is diving (HKS act 3011 SetUnderwater; debug text "IsDivingState" (B2A120))<br/>
    /// Bit 21: IsWireActionActive. The behaviour script is in a state of the grappling hook (HKS act 3018)<br/>
    /// Bit 23: IsUserEdgeHomingActive. The character homes in on an edge (HKS act 3022 (B33FBF))<br/>
    /// Bit 24: IsAlwaysCancelable. Any action may interrupt the current state (HKS act 3024 SetAlwaysCancelable; debug text "IsEnableAlwaysCancelState" (B2A120))<br/>
    /// Bit 25: IsUpdateLevel30Disabled. The character isn't updated less often, whatever the distance (HKS act 3031 DisableUpdateLevel30)<br/>
    /// Bit 26: IsPullDisabled. Effects that pull characters in don't move it (HKS act 3032 DisablePull; 966FF0 tests it)<br/>
    /// Bit 27: IsTurnDisabledByScript. The state doesn't let the character turn (HKS act 3033 SetTurnDisabled; 7E2400 tests it)<br/>
    /// Bit 28: IsEventActionPossible. Actions of events may start (HKS act 138 SetIsEventActionPossible)<br/>
    /// Bit 29: PrefersWireEdges. Edges that take the grappling hook are chosen first (HKS act 3035 PreferWireEdges)<br/>
    /// Bit 30: IsFloorSnapExtensionDisabled. The feet aren't pulled further down to the floor when the character moves fast (HKS act 3036 DisableHighSpeedFloorSnapExtension)<br/>
    /// Bit 31: IsOnWaterSurface. The character swims at the surface (HKS act 3037 SetOnWaterSurface)<br/>
    /// </summary>
    [FieldOffset(0x10)]
    public uint Flags_10;
    public readonly bool IsIdle => (Flags_10 >> 0 & 1) != 0;
    public readonly bool IsEventAnim => (Flags_10 >> 1 & 1) != 0;
    public readonly bool IsTurnAnim => (Flags_10 >> 2 & 1) != 0;
    public readonly bool IsSpecialTurn => (Flags_10 >> 4 & 1) != 0;
    public readonly bool IsSpecialGuard => (Flags_10 >> 5 & 1) != 0;
    public readonly bool IsItemAnim => (Flags_10 >> 14 & 1) != 0;
    public readonly bool IsEventAnimDenied => (Flags_10 >> 15 & 1) != 0;
    public readonly bool IsLockOnAngleFree => (Flags_10 >> 16 & 1) != 0;
    public readonly bool IsMagicSwitchDisabled => (Flags_10 >> 18 & 1) != 0;
    public readonly bool IsToolSwitchDisabled => (Flags_10 >> 19 & 1) != 0;
    public readonly bool IsUnderwater => (Flags_10 >> 20 & 1) != 0;
    public readonly bool IsWireActionActive => (Flags_10 >> 21 & 1) != 0;
    public readonly bool IsUserEdgeHomingActive => (Flags_10 >> 23 & 1) != 0;
    public readonly bool IsAlwaysCancelable => (Flags_10 >> 24 & 1) != 0;
    public readonly bool IsUpdateLevel30Disabled => (Flags_10 >> 25 & 1) != 0;
    public readonly bool IsPullDisabled => (Flags_10 >> 26 & 1) != 0;
    public readonly bool IsTurnDisabledByScript => (Flags_10 >> 27 & 1) != 0;
    public readonly bool IsEventActionPossible => (Flags_10 >> 28 & 1) != 0;
    public readonly bool PrefersWireEdges => (Flags_10 >> 29 & 1) != 0;
    public readonly bool IsFloorSnapExtensionDisabled => (Flags_10 >> 30 & 1) != 0;
    public readonly bool IsOnWaterSurface => (Flags_10 >> 31 & 1) != 0;

    /// <summary>Attack state the behaviour script reports to the AI.</summary>
    [FieldOffset(0x14)]
    [Source("HKS act 9103 SetAIAttackState")]
    public int AiAttackState;

    /// <summary>AiAttackState of the frame before.</summary>
    [FieldOffset(0x18)]
    [Source("B27D40 copies AiAttackState into it each frame")]
    public int PreviousAiAttackState;

    /// <summary>IsUnderwater of the frame before.</summary>
    [FieldOffset(0x1C)]
    [Source("B27D40 copies IsUnderwater into it each frame")]
    public bool WasUnderwater;

    /// <summary>What kinds of fall prevention the state asks for, one bit each.</summary>
    [FieldOffset(0x20)]
    [Source("HKS act 3016 SetFallPreventionAssist sets the bit of its number")]
    public uint FallAssistBits;

    /// <summary>IsUserEdgeHomingActive of the frame before.</summary>
    [FieldOffset(0x24)]
    [Source("B27D40 copies IsUserEdgeHomingActive into it each frame (B27DAE)")]
    public bool WasUserEdgeHomingActive;

    /// <summary>Action buttons that may be used in this state, one bit each.</summary>
    [FieldOffset(0x28)]
    [Source("HKS act 3034 SetActionButtonExecutable sets the bit of its number (B322F0)")]
    public fixed ulong ExecutableActionButtons[2];

    /// <summary>How hard the character was hit in this update, 0 when it was not. LastDamageLevel keeps it.</summary>
    [FieldOffset(0x38)]
    [Source("B68D00 stores it on the character that is hit; B27C20 sets 0 at the next update; HKS env 236")]
    public int DamageLevel;

    /// <summary>How hard the guarded hit of this update was, 0 when there was none. LastGuardLevel keeps it.</summary>
    [FieldOffset(0x3C)]
    [Source("B68D00 stores it on the character that is hit; B27C20 sets 0 at the next update; HKS env 258")]
    public int GuardLevel;

    /// <summary>First number that a hit hands to the behaviour script of the character that is hit.</summary>
    [FieldOffset(0x40)]
    [Source("B68D00 stores AtkParam.atkBehaviorId of the hit; B27C20 sets 0 at the next update")]
    public int DamageBehaviorId1;

    /// <summary>Second number that a hit hands to the behaviour script of the character that is hit.</summary>
    [FieldOffset(0x44)]
    [Source("B68D00 stores AtkParam.atkBehaviorId_2 of the hit; B27C20 sets 0 at the next update")]
    public int DamageBehaviorId2;

    /// <summary>Physical attribute of the hit the character took in this update.</summary>
    [FieldOffset(0x48)]
    [Source("B68D00 stores it on the character that is hit; B27C20 sets 0 at the next update while the character lives; HKS env 284")]
    public int PhysicalAttribute;

    /// <summary>Special attribute of the hit, or of the HP change by special effects, that the character took in this update.</summary>
    [FieldOffset(0x4C)]
    [Source("B68D00 stores it on the character that is hit, B658B0 (B65B09) when special effects change the HP; B27C20 sets 0 at the next update while the character lives; HKS env 285")]
    public int SpecialAttribute;

    /// <summary>Not named yet. Seen: returned by B28B90; passed as xmm0 to B295C0; set through B295C0 to argument xmm1, by 5AA930.</summary>
    [FieldOffset(0x50)]
    public float Unk_50;

    /// <summary>
    /// Bit 0: HasGenerateRequest. The animation with which the character appears is asked for (9F4360 sets it; HKS env 254 IsGenerateAction reads it, B46CA6 clears it)<br/>
    /// Bit 1: IsTurnAnimRequested. An animation that turns the character is asked for (HKS env 259 reads it)<br/>
    /// Bit 2: HasTakenDamage. A hit did damage to the character in this update (B68D00 sets it together with WasLastHitDamaging when any kind of damage is above 0; B27C20 clears it at the next update; HKS env 256)<br/>
    /// Bit 4: WasSuperArmorBroken. A hit of this update broke the super armor, or the toughness during the toughness part of the animation (BDBB80 sets it on the character that is hit when its super armor breaks, BDBC30 when its toughness breaks (BE5BF0); B27C20 clears it at the next update)<br/>
    /// Bit 5: HasEventAnimStarted. An animation asked for by an event has started (BD81B0 sets it when it starts the animation of an event)<br/>
    /// </summary>
    [FieldOffset(0x54)]
    public byte Flags_54;
    public readonly bool HasGenerateRequest => (Flags_54 >> 0 & 1) != 0;
    public readonly bool IsTurnAnimRequested => (Flags_54 >> 1 & 1) != 0;
    public readonly bool HasTakenDamage => (Flags_54 >> 2 & 1) != 0;
    public readonly bool WasSuperArmorBroken => (Flags_54 >> 4 & 1) != 0;
    public readonly bool HasEventAnimStarted => (Flags_54 >> 5 & 1) != 0;

    /// <summary>
    /// Bit 0: WasLastHitDamaging. The last hit the character took did damage. It stays until the next hit or the end of a throw (B68D00 stores it on the character that is hit; B27C20 leaves it, unlike HasTakenDamage; B27C10 clears it when a throw ends (BE16B0); HKS env 287)<br/>
    /// Bit 3: IsWhiffPossible. The behaviour script says that the attack of the character may miss (HKS act 132 WhiffPossibility sets it; B68D00 clears it when the character is hit)<br/>
    /// Bit 4: HasSwingHit. A swing of this character has hit something during the current action (9E5FD0 sets it on the attacker beside HitSwingMaterial; B28980 clears it at the next event of the behaviour graph (B42390) and for HKS act 9101; HKS env 2004 IsSwingHitTarget)<br/>
    /// </summary>
    [FieldOffset(0x58)]
    public byte Flags_58;
    public readonly bool WasLastHitDamaging => (Flags_58 >> 0 & 1) != 0;
    public readonly bool IsWhiffPossible => (Flags_58 >> 3 & 1) != 0;
    public readonly bool HasSwingHit => (Flags_58 >> 4 & 1) != 0;

    /// <summary>Reaction the behaviour script is to play; 99999 is none.</summary>
    [FieldOffset(0x5C)]
    [Source("B68D00 stores it on the character that is hit, B698D0 on an attacker whose attack was guarded or deflected, 9E5FD0 on one that parries with its attack, B71EF0 and B70470 when an attack strikes the map, 9F7070 on one that dies; B27C20 sets 99999 at the next update, except for 8; HKS env 202")]
    public int DamageReaction;

    /// <summary>How the character reacts when its attack is guarded; -1 none.</summary>
    [FieldOffset(0x60)]
    [Source("B698D0 stores AtkParam.deflectedAction on the attacker; B27C20 sets -1 at the next update; HKS env 3018")]
    public short GuardDeflectedReaction;

    /// <summary>How the character reacts when its attack is deflected; -1 none.</summary>
    [FieldOffset(0x62)]
    [Source("B698D0 stores AtkParam.justDeflectedAction on the attacker; B27C20 sets -1 at the next update; HKS env 3019 GetJustGuardDeflectedReaction")]
    public short DeflectedReaction;

    /// <summary>How the character reacts when it guards an attack; -1 none.</summary>
    [FieldOffset(0x64)]
    [Source("B68D00 stores AtkParam.deflectAction on the character that is hit; B27C20 sets -1 at the next update; HKS env 3056 GetGuardDeflectReaction")]
    public short GuardReaction;

    /// <summary>How the character reacts when it deflects an attack; -1 none.</summary>
    [FieldOffset(0x66)]
    [Source("B68D00 stores AtkParam.justDeflectAction on the character that is hit; B27C20 sets -1 at the next update; HKS env 3057 GetJustGuardDeflectReaction")]
    public short DeflectReaction;

    /// <summary>Side the last hit came from.</summary>
    [FieldOffset(0x68)]
    [Source("B68D00 stores it on the character that is hit; HKS env 3032 reads it; debug text \"DamageDir\" (B69DE0)")]
    public int DamageDirection;

    /// <summary>
    /// What the current animation allows or switches on in this frame.<br/>
    /// Bit 0: IsInvincible. Every hit is ignored (time act event 0 type 94; 9F3250 and B68A50 test it)<br/>
    /// Bit 1: IsDodging. The animation dodges: hits that don't pierce a dodge are ignored (time act event 0 type 8; B68A50 tests it)<br/>
    /// Bit 2: IsGuarding. The animation guards (time act event 0 type 3; debug text "IsGuard" (B2A120))<br/>
    /// Bit 3: IsParrySuccessWindow. A parry by this character in this part of the animation sets HasParried. The change to the animation for a successful parry waits until this part is over (time act event 0 type 18; B69D80 tests it on the character that parries before it sets HasParried; HKS env 217 answers no while it is set)<br/>
    /// Bit 4: IsThrowInvincible. Ordinary hits don't lower HP. During a throw they wear down the throw instead (time act event 0 type 68; B68FF0 then lowers the throw's EscapeHp instead of HP)<br/>
    /// Bit 9: HasKnockBackPushTime. KnockBackPushTime counts for this frame (B51B70 sets it with KnockBackPushTime; B6BFE0 tests it)<br/>
    /// Bit 10: IsParryable. The character's attack can be parried now (time act event 0 type 5; B69350 tests it on its own character, the attacker, before a parry takes effect; 9E5FD0 tests it on the one hit by a parry attack)<br/>
    /// Bit 11: IsSweetSpot. The attack is in its strongest part (time act event 0 type 42; debug text (B2A120))<br/>
    /// Bit 15: IsTurningDisabled. The animation doesn't let the character turn (time act event 0 type 7; 7E2400 tests it)<br/>
    /// Bit 17: HasDelayTurnOverride. DelayTurnOverride counts for this frame (B54240 sets it with the three floats at 320; 7E7970 tests it)<br/>
    /// Bit 19: IsPreciseShootingPossible. Precision aiming is allowed (HKS act 2012 SetIsPreciseShootingPossible; 7EF960 tests it)<br/>
    /// Bit 22: IsRagdoll. The body hangs limp (time act event 0 type 101; B290B0 tests it for "CultRagdollKeyframe")<br/>
    /// Bit 23: HasCameraLimits. The camera limits at 338 count for this frame (B293A0 sets it with the floats at 338; 7F0A70 tests it)<br/>
    /// Bit 27: HidesSfx. Effects on the character and its weapons aren't shown (7D1350, 9DA950 and BD1E00 update no effects while it is set)<br/>
    /// Bit 34: IsToughnessWindow. The animation has toughness now (the toughness time act event sets it (B57180); the toughness update BE5BF0 tests it)<br/>
    /// Bit 35: IsFootIkDisabled. The feet aren't fitted to the ground (time act event 0 type 113; B3F920 ("L_Foot_Target") and 7E1C20 test it)<br/>
    /// Bit 39: ParriesHits. The animation parries hits that reach the character now, if the attacker is IsParryable (time act event 0 type 125; 9E5FD0 tests it on the character that is hit (9E62C1))<br/>
    /// Bit 43: CanTurnInThrow. The character may turn while it is in a throw (time act event 0 type 126; 7E2400 and BE17C0 test it)<br/>
    /// Bit 52: IsLandingDamageDisabled. Landing does no fall damage (time act event 0 type 155; B97B30 tests it)<br/>
    /// Bit 53: KeepsThrowWhenHit. A hit doesn't end the throw (time act event 0 type 156; B6F690 tests it)<br/>
    /// </summary>
    [FieldOffset(0x70)]
    [Source("B27D40 clears it each frame; time act event 0 (B51B70) and behaviour script acts set its bits")]
    public ulong AnimFlags;
    public readonly bool IsInvincible => (AnimFlags >> 0 & 1) != 0;
    public readonly bool IsDodging => (AnimFlags >> 1 & 1) != 0;
    public readonly bool IsGuarding => (AnimFlags >> 2 & 1) != 0;
    public readonly bool IsParrySuccessWindow => (AnimFlags >> 3 & 1) != 0;
    public readonly bool IsThrowInvincible => (AnimFlags >> 4 & 1) != 0;
    public readonly bool HasKnockBackPushTime => (AnimFlags >> 9 & 1) != 0;
    public readonly bool IsParryable => (AnimFlags >> 10 & 1) != 0;
    public readonly bool IsSweetSpot => (AnimFlags >> 11 & 1) != 0;
    public readonly bool IsTurningDisabled => (AnimFlags >> 15 & 1) != 0;
    public readonly bool HasDelayTurnOverride => (AnimFlags >> 17 & 1) != 0;
    public readonly bool IsPreciseShootingPossible => (AnimFlags >> 19 & 1) != 0;
    public readonly bool IsRagdoll => (AnimFlags >> 22 & 1) != 0;
    public readonly bool HasCameraLimits => (AnimFlags >> 23 & 1) != 0;
    public readonly bool HidesSfx => (AnimFlags >> 27 & 1) != 0;
    public readonly bool IsToughnessWindow => (AnimFlags >> 34 & 1) != 0;
    public readonly bool IsFootIkDisabled => (AnimFlags >> 35 & 1) != 0;
    public readonly bool ParriesHits => (AnimFlags >> 39 & 1) != 0;
    public readonly bool CanTurnInThrow => (AnimFlags >> 43 & 1) != 0;
    public readonly bool IsLandingDamageDisabled => (AnimFlags >> 52 & 1) != 0;
    public readonly bool KeepsThrowWhenHit => (AnimFlags >> 53 & 1) != 0;

    /// <summary>Three values for the delayed turning of the body.</summary>
    [FieldOffset(0x320)]
    [Source("B54240 stores three floats of the time act event; 7E7970 uses them instead of its own")]
    public fixed float DelayTurnOverride[3];

    /// <summary>Dummy point used as the position of the character this frame; -1 none.</summary>
    [FieldOffset(0x330)]
    [Source("9F0890 takes the character's position from this dummy point; B27D40 sets -1")]
    public int PositionDmypolyId;

    /// <summary>Multiplier on the toughness damage taken this frame.</summary>
    [FieldOffset(0x350)]
    [Source("the toughness time act event stores it (B57180); BE5E60 multiplies it into the toughness damage; B27D40 sets 1")]
    public float ToughnessDamageRate;

    /// <summary>Item that decides whether the character has toughness: 1 the weapon, 2 the magic, 3 the virtual weapon of the item.</summary>
    [FieldOffset(0x354)]
    [Source("the toughness time act event stores it (B571E1); BE4E30 chooses by it")]
    public byte ToughnessType;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::SprjChrActionFlagModule+35C; set to 0.</summary>
    [FieldOffset(0x358)]
    public uint Unk_358;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::SprjChrActionFlagModule+388; is an index into a table; points to a table of 1-byte steps (UInt32).</summary>
    [FieldOffset(0x384)]
    public uint Unk_384;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::SprjChrActionFlagModule+3A0; set to 0.</summary>
    [FieldOffset(0x39C)]
    public uint Unk_39C;

    [FieldOffset(0xAFC)]
    public float Unk_AFC;

    /// <summary>Guard level the animation asks for.</summary>
    [FieldOffset(0xB08)]
    [Source("B51B70 stores the argument of time act event 0 type 3")]
    public int GuardLevelIndex;

    /// <summary>Which of the numbered ratios of StaminaControlParam the animation uses for posture recovery and for the limits of the posture; -1 none.</summary>
    [FieldOffset(0xB0C)]
    [Source("a time act event stores it (B5A11D); A04850 and BD4E20 look up StaminaControlParam with it")]
    public int PostureControlType;

    /// <summary>Landing did no fall damage in the frame before.</summary>
    [FieldOffset(0xBB8)]
    [Source("B27D40 copies IsLandingDamageDisabled of the frame before")]
    public bool WasLandingDamageDisabled;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::SprjChrActionFlagModule+BBA.</summary>
    [FieldOffset(0xBB9)]
    public byte Unk_BB9;

    /// <summary>Bit 0: HasParried. The character has parried a hit. It stays set until the next action begins; meanwhile the character does not guard and further hits do not count (B69D80 sets it on the character that parries; HKS env 217 IsChangeToAfterParrySuccess reads it; A2BC60, B6AB40 and B68A50 test it; B28980 clears it, called by HKS act 9101)</summary>
    [FieldOffset(0xC0C)]
    public byte Flags_C0C;
    public readonly bool HasParried => (Flags_C0C >> 0 & 1) != 0;

    /// <summary>Material that the character's swing has hit.</summary>
    [FieldOffset(0xC10)]
    [Source("debug text \"Hit Swing Material\" (B28E80); 9E5FD0 stores it")]
    public int HitSwingMaterial;

    /// <summary>Seconds in which this character, as the attacker, is pushed back by what the character it hits is not pushed; 0 or less is not at all.</summary>
    [FieldOffset(0xC1C)]
    [Source("B51B70 stores the argument on the attacker; B6BFE0 takes it from the attacker and hands it to the knockback of the character that is hit (BA3490)")]
    public float KnockBackPushTime;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::SprjChrActionFlagModule+C24; returned by B2A0F0; passed as xmm0 to virtual 1A8 of NS_SPRJ::ChrIns.</summary>
    [FieldOffset(0xC20)]
    public uint Unk_C20;

    /// <summary>DamageLevel of the last hit that had one.</summary>
    [FieldOffset(0xDF8)]
    [Source("B27C20 copies DamageLevel into it when that is above 0, before it clears it")]
    public int LastDamageLevel;

    /// <summary>GuardLevel of the last hit that had one.</summary>
    [FieldOffset(0xDFC)]
    [Source("B27C20 copies GuardLevel into it when that is above 0")]
    public int LastGuardLevel;

    /// <summary>DamageBehaviorId1 of the last hit that had one.</summary>
    [FieldOffset(0xE00)]
    [Source("B27C20 copies DamageBehaviorId1 into it when that is above 0")]
    public int LastDamageBehaviorId1;

    /// <summary>DamageBehaviorId2 of the last hit that had one.</summary>
    [FieldOffset(0xE04)]
    [Source("B27C20 copies DamageBehaviorId2 into it when that is above 0")]
    public int LastDamageBehaviorId2;

    /// <summary>PhysicalAttribute of the last hit that had one.</summary>
    [FieldOffset(0xE08)]
    [Source("B27C20 copies PhysicalAttribute into it when that is above 0")]
    public int LastPhysicalAttribute;

    /// <summary>Last SpecialAttribute that was not 0, of a hit or of an HP change by special effects.</summary>
    [FieldOffset(0xE0C)]
    [Source("B27C20 copies SpecialAttribute into it when that is above 0")]
    public int LastSpecialAttribute;

    /// <summary>Whether the last hit that came while this character was guarding was deflected. Only the next such hit changes it; nothing resets it in between.</summary>
    [FieldOffset(0xE10)]
    [Source("B6C880 stores it on the character that is hit (B6D2BF); debug text \"IsSucceededJustGuard\" (B2A120)")]
    public bool HasDeflected;
}
