using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrActionFlagModule. What the character's animation and the last hit allow or ask for this frame</summary>
[GameClass("CS::CSChrActionFlagModule", Vtable = 0x37E9F60, Size = 0x1270)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1270)]
public unsafe struct CSChrActionFlagModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>
    /// What is reported about the character in this frame.<br/>
    /// Bit 8: IsShootingDisabled. The current action doesn't let the character shoot (debug text 7604E0 prints it as "action that can't shoot")<br/>
    /// </summary>
    [FieldOffset(0x10)]
    [Source("75E3D0 and 75E640 belong to the reset of each frame; the debug text 7604E0 prints bit 8")]
    public uint BehaviorFlags;
    public readonly bool IsShootingDisabled => (BehaviorFlags >> 8 & 1) != 0;

    /// <summary>How strongly the hits of this frame make the character react; 0 is no hit in this frame.</summary>
    [FieldOffset(0x18)]
    [Source("hit code 870780 stores it, debug text 7604E0 prints it as \"DmgLv\"; 75E3D0 clears it each frame")]
    public sbyte DamageLevel;

    /// <summary>Guard level of the last hit.</summary>
    [FieldOffset(0x1C)]
    [Source("hit code 870780 stores it, debug text 7604E0 prints it as \"GuardLv\"")]
    public int GuardLevel;

    /// <summary>Physical attribute of the last hit.</summary>
    [FieldOffset(0x28)]
    [Source("hit code 870780 stores it, debug text 7604E0 prints it as \"atkAttr\" (physical attribute)")]
    public byte AttackAttribute;

    /// <summary>Special attribute of the last hit.</summary>
    [FieldOffset(0x29)]
    [Source("hit code 870780 stores it, debug text 7604E0 prints it as \"spAttr\"")]
    public byte SpecialAttribute;

    /// <summary>Smallest stagger value the last hit leads to; probably always 0.</summary>
    [FieldOffset(0x2C)]
    [Source("debug text 7604E0 prints it as \"minStagger\"; only code that sets it to 0 was found (870780, 75E3D0)")]
    public int MinStagger;

    /// <summary>Stagger value the last hit adds; probably always 0.</summary>
    [FieldOffset(0x30)]
    [Source("debug text 7604E0 prints it as \"addStagger\" (stagger added up); only code that sets it to 0 was found (870780, 75E3D0)")]
    public int AddStagger;

    /// <summary>Largest stagger value the last hit leads to; probably always 0.</summary>
    [FieldOffset(0x34)]
    [Source("debug text 7604E0 prints it as \"maxStagger\"; only code that sets it to 0 was found (870780, 75E3D0)")]
    public int MaxStagger;

    /// <summary>Not named yet. Seen: bits 1 tested; and FFFFFFFFFFFFFFBFh; or 8.</summary>
    [FieldOffset(0x80)]
    public uint Unk_80;

    /// <summary>Not named yet. Seen: compared with 1869Fh; compared with 9; compared with 2.</summary>
    [FieldOffset(0x108)]
    public uint Unk_108;

    /// <summary>Damage level of the last hit, kept after the frame.</summary>
    [FieldOffset(0x130)]
    [Source("870780 stores the same value as in DamageLevel; the reset of the frame 75E3D0 doesn't clear it")]
    public sbyte LastDamageLevel;

    /// <summary>How long the additive damage animation has been blended, counted up to 5 for the full blend.</summary>
    [FieldOffset(0x13C)]
    [Source("75F050 divides it by 5 to fade the blend in from a half to full")]
    public int AdditiveDamageFrames;

    /// <summary>An additive damage animation is playing.</summary>
    [FieldOffset(0x140)]
    [Source("75F050 returns 1 for the blend without it")]
    public bool HasAdditiveDamage;

    /// <summary>
    /// What the current animation allows or switches on in this frame. Cleared every frame.<br/>
    /// Bit 0: IsInvincible. Every hit is ignored (time act event 0 type 94 sets it (7787AE); hit test 86E770 lets nothing through while it is set)<br/>
    /// Bit 1: IsDodging. The current animation dodges: hits that don't pierce a dodge are ignored (time act event 0 type 8 sets it (7778CF); hit test 86E770 ignores the hit unless the attack is marked to hit dodging characters (hit 17D.0))<br/>
    /// Bit 4: IsThrowInvincible. Ordinary hits don't lower the character's AP. During a throw they wear down the throw instead (time act event 0 type 68 sets it (778578); damage code 86EAB0 then gives the damage to the throw (8F4B90) and leaves AP alone)<br/>
    /// Bit 5: IsThrownInvincible. Ordinary hits do nothing while the character is held in a throw (time act event 0 type 67 sets it (77856B); damage code 86EAB0 then lets only the hit's kind 2 through)<br/>
    /// Bit 8: HasThrusterEvent. Thrusters are lit by the animation or the boost in this frame (time act events 80 and 81 set it after they light a thruster (7753FE, 7754B5), the boost update 78FE00 sets it too and 78F430 returns it)<br/>
    /// Bit 9: HasKnockBackPushTime. KnockBackPushTime counts for this frame (time act event 0 type 72 sets it with KnockBackPushTime (778658); 888370 tests it before it uses the time)<br/>
    /// Bit 13: IsWallBounceDisabled. The attack doesn't bounce off walls (time act event 0 type 56 sets it (778467); 8874C0 and 888370 return before the wall reaction while it or bit 14 is set)<br/>
    /// Bit 14: IsWallBounceDisabled2. Same effect as IsWallBounceDisabled, set by another time act flag (time act event 0 type 57 sets it for characters whose virtual 178 is true (77848B); 8874C0 and 888370 return before the wall reaction while it or bit 13 is set)<br/>
    /// Bit 15: IsTurningDisabled. The current animation doesn't let the character turn (time act event 0 type 7 sets it (77789B); the turn code 718920 goes on only while it is clear)<br/>
    /// Bit 24: BreaksSuperArmorWhenHit. A hit breaks the character's super armor at once during this part of the animation (time act event 0 type 102 sets it (7787E7); 8F2C90 reads it from the character that is hit and then breaks its super armor with a hit that wears it down, whatever is left)<br/>
    /// Bit 25: HasAimYawOffset. AimYawOffset counts for this frame (8FCC76 adds AimYawOffset to the direction only while it is set)<br/>
    /// Bit 26: IsFadedByAnim. The animation fades the character out or in (inferred: 8FDEA0 updates no body effects while it is set, as bit 25 does in Elden Ring; the time act event that sets it is packed)<br/>
    /// Bit 34: IsAdditiveDamageBlendDisabled. Damage of body parts isn't blended into the animation (time act event 791 sets it (78486F); 75F050 returns 0 for the blend while it is set)<br/>
    /// Bit 35: IsDirectionChangeDisabled. The animation keeps the character from changing its direction (inferred: time act event 0 type 110 sets it (778293))<br/>
    /// Bit 39: IsAiParrySignal. The animation tells the AI of others about itself (inferred: time act event 0 type 63 sets it (77853E); the AI update 823BE0 calls 53A6E0 while it is set)<br/>
    /// Bit 46: IsGrabWindow. Other characters or objects can be grabbed in this part of the animation (897620 and 897980 refuse the grab while it is clear)<br/>
    /// Bit 47: IsBlownWallHitEnabled. A character that is blown away takes the hit when it meets a wall (time act event 247 sets it (783B59); 8D46A0 works out the hit on a wall (GameSystemParam.blowWallHit) only while it is set)<br/>
    /// Bit 52: HasAdditiveDamageRate. AdditiveDamageRate was set in this frame (time act event 786 sets it together with AdditiveDamageRate (779595))<br/>
    /// Bit 53: IsMoveInputDisabled. The animation takes the movement and boost inputs away from the character (time act event 15 sets it (783528); the manipulators 711F10, 712240 and 712A20 skip the movement and 765A60 drops the requests 1, 5, 38 and 62 while it is set)<br/>
    /// </summary>
    [FieldOffset(0x148)]
    [Source("75E640 clears all 8 bytes each frame, time act events (777710 for event 0, 7832E0 for the others) set the bits")]
    public ulong AnimFlags;
    public readonly bool IsInvincible => (AnimFlags >> 0 & 1) != 0;
    public readonly bool IsDodging => (AnimFlags >> 1 & 1) != 0;
    public readonly bool IsThrowInvincible => (AnimFlags >> 4 & 1) != 0;
    public readonly bool IsThrownInvincible => (AnimFlags >> 5 & 1) != 0;
    public readonly bool HasThrusterEvent => (AnimFlags >> 8 & 1) != 0;
    public readonly bool HasKnockBackPushTime => (AnimFlags >> 9 & 1) != 0;
    public readonly bool IsWallBounceDisabled => (AnimFlags >> 13 & 1) != 0;
    public readonly bool IsWallBounceDisabled2 => (AnimFlags >> 14 & 1) != 0;
    public readonly bool IsTurningDisabled => (AnimFlags >> 15 & 1) != 0;
    public readonly bool BreaksSuperArmorWhenHit => (AnimFlags >> 24 & 1) != 0;
    public readonly bool HasAimYawOffset => (AnimFlags >> 25 & 1) != 0;
    public readonly bool IsFadedByAnim => (AnimFlags >> 26 & 1) != 0;
    public readonly bool IsAdditiveDamageBlendDisabled => (AnimFlags >> 34 & 1) != 0;
    public readonly bool IsDirectionChangeDisabled => (AnimFlags >> 35 & 1) != 0;
    public readonly bool IsAiParrySignal => (AnimFlags >> 39 & 1) != 0;
    public readonly bool IsGrabWindow => (AnimFlags >> 46 & 1) != 0;
    public readonly bool IsBlownWallHitEnabled => (AnimFlags >> 47 & 1) != 0;
    public readonly bool HasAdditiveDamageRate => (AnimFlags >> 52 & 1) != 0;
    public readonly bool IsMoveInputDisabled => (AnimFlags >> 53 & 1) != 0;

    /// <summary>How strongly the damage of body parts is blended into the animation, 1 is full.</summary>
    [FieldOffset(0x184)]
    [Source("time act event 786 stores it (77958D), 75E640 resets it to 1 each frame; 75F050 multiplies the blend with it")]
    public float AdditiveDamageRate;

    /// <summary>Turn speed the current animation asks for; -1 is none.</summary>
    [FieldOffset(0x18C)]
    [Source("time act event 224 stores it (781C1C, 781C36), the turn update 8FB560 copies it; 75E640 resets it to -1")]
    public float TurnSpeed;

    /// <summary>Turn speed the current animation asks for while locked on; -1 is none.</summary>
    [FieldOffset(0x194)]
    [Source("time act event 706 stores it (784344); 8FD1C0 uses it only while the target is locked on; 75E640 resets it to -1")]
    public float LockOnTurnSpeed;

    /// <summary>Angle in radians added to the direction the character faces.</summary>
    [FieldOffset(0x1A8)]
    [Source("8FCC76 adds it to the angle while HasAimYawOffset is set")]
    public float AimYawOffset;

    /// <summary>Playback speed set for the animation of each weapon slot, 1 is normal.</summary>
    [FieldOffset(0x1F4)]
    [Source("time act event 607 stores the wanted speed for the weapon slot of the event (779A8A); below 32")]
    public fixed float WeaponSlotAnimSpeed[32];

    /// <summary>One bit for each weapon slot the animation marks in this frame.</summary>
    [FieldOffset(0x414)]
    [Source("time act event 729 sets the bit of its weapon slot (77C48D); 75E640 clears it each frame")]
    public uint FlaggedWeaponSlots;

    /// <summary>Not named yet. Seen: shufps CS::CSChrActionFlagModule+440; used in shufps with CS::CSChrActionFlagModule+440.</summary>
    [FieldOffset(0x440)]
    public Vector4 Unk_440;

    /// <summary>Not named yet. Seen: copied to another object; set to 0.</summary>
    [FieldOffset(0x4B0)]
    public ushort Unk_4B0;

    /// <summary>Not named yet. Seen: copied to another object; set to 0.</summary>
    [FieldOffset(0x4B2)]
    public byte Unk_4B2;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 760370.</summary>
    [FieldOffset(0x4B8)]
    public ulong Unk_4B8;

    /// <summary>Not named yet. Seen: set to the result of 760370; points to an object: reads its +0 (UInt64); passed as r9 to 761100.</summary>
    [FieldOffset(0x4C0)]
    public ulong Unk_4C0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x5D0)]
    public ulong Unk_5D0;

    /// <summary>Not named yet. Seen: points to a table of 8-byte steps (UInt32); used in sub with CS::CSChrActionFlagModule+5E0; tested for 0.</summary>
    [FieldOffset(0x5D8)]
    public ulong Unk_5D8;

    /// <summary>Not named yet. Seen: sub CS::CSChrActionFlagModule+5D8; set to 0.</summary>
    [FieldOffset(0x5E0)]
    public ulong Unk_5E0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 760E30.</summary>
    [FieldOffset(0x5F0)]
    public ulong Unk_5F0;

    /// <summary>Not named yet. Seen: set to the result of 7603C0; points to an object: reads its +0 (UInt64); passed as r9 to 7615C0.</summary>
    [FieldOffset(0x5F8)]
    public ulong Unk_5F8;

    /// <summary>How the added animation for held weapons is blended in this frame.</summary>
    [FieldOffset(0x62C)]
    [Source("75EFF0 returns the address to 76CDC0, which plays the animations for held weapons with it")]
    public CSWeaponHoldAnimRequest WeaponHoldAnimRequest;

    /// <summary>Which of its weapon stance animations an NPC changes to; -1 keeps the one it has.</summary>
    [FieldOffset(0x648)]
    [Source("75F100 returns it to 76CDC0, which stores it in NpcAnimSlot of the module for held weapons when it isn't below 0")]
    public sbyte WeaponHoldAnimSlot;

    /// <summary>Not named yet. Seen: passed as xmm0 to 761C70; copied to another object.</summary>
    [FieldOffset(0x64C)]
    public Vector4 Unk_64C;

    /// <summary>First of ten requests for an animation laid over the current one.</summary>
    [FieldOffset(0x65C)]
    [Source("75F880 fills one of ten entries of 10 bytes; 75EF30 and 75EFB0 read them for the added animations")]
    public CSAddAnimRequest FirstAddAnimRequest;

    /// <summary>Not named yet. Seen: copied to CS::CSChrActionFlagModule+700; set to 0.</summary>
    [FieldOffset(0x6FC)]
    public uint Unk_6FC;

    /// <summary>Number of behaviour graph variables the animation has set.</summary>
    [FieldOffset(0xD20)]
    [Source("DLFixedVector: 760200 looks for the ID time act event 605 names in the entries of 12 bytes from 718 on")]
    public long BehaviorVariableCount;

    /// <summary>Number of bones the animation holds in place.</summary>
    [FieldOffset(0xE30)]
    [Source("DLFixedVector: 75FAB0 (time act event 771) looks for the bone in the entries of 16 bytes from D28 on, at most 16")]
    public long BoneFixCount;

    /// <summary>Multiplier for the forward part of the root motion; 1 is normal.</summary>
    [FieldOffset(0xED0)]
    [Source("time act event 800; 75EDD0 and 75EE10 multiply the z part of the movement with it")]
    public float ForwardMotionRate;

    /// <summary>Multiplier for the sideways part of the root motion; 1 is normal.</summary>
    [FieldOffset(0xED4)]
    [Source("time act event 800; 75EDD0 and 75EE10 multiply the x part of the movement with it")]
    public float SideMotionRate;

    /// <summary>Multiplier for the vertical part of the root motion; 1 is normal.</summary>
    [FieldOffset(0xED8)]
    [Source("time act event 800; 75EDD0 and 75EE10 multiply the y part of the movement with it")]
    public float VerticalMotionRate;

    /// <summary>Time in seconds the attacker is pushed back for when the attack is stopped.</summary>
    [FieldOffset(0xF10)]
    [Source("time act event 0 type 72 stores its argument when it is above 0, else 0 (778650); 888370 uses it for the push")]
    public float KnockBackPushTime;

    /// <summary>Flags collected during this frame; they are read from Flags in the next one.</summary>
    [FieldOffset(0xF14)]
    [Source("760350 moves it to Flags each frame and clears it")]
    public uint NextFlags;

    /// <summary>Flags collected during the frame before.</summary>
    [FieldOffset(0xF18)]
    [Source("760350 fills it from NextFlags; 8AF0A0 reads it")]
    public uint Flags;

    /// <summary>Speed of time the animation asks for.</summary>
    [FieldOffset(0xF50)]
    [Source("inferred: time act event 9700 stores it (784B14); 753A60 passes it on together with the effect of a defeat")]
    public float WorldTimeRate;

    /// <summary>Not named yet. Seen: compared with -1; passed as rcx to B907D0.</summary>
    [FieldOffset(0xF54)]
    public uint Unk_F54;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xF58)]
    public byte Unk_F58;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xF59)]
    public byte Unk_F59;

    /// <summary>Number of hits the character's own attacks landed in this frame.</summary>
    [FieldOffset(0x1240)]
    [Source("DLFixedVector: 75F700, called for the attacker when its attack hits (87C570, 672580, 673120), adds one entry of 8 bytes from 1138 on, at most 32; 75E3D0 empties it")]
    public long LandedHitCount;

    /// <summary>ENAutoRecoveryControlParam row of the current animation; FF is none.</summary>
    [FieldOffset(0x1248)]
    [Source("time act event 223 stores it (783AAA), the constructor 75D690 sets it to FF; the EN update 88BCF0 reads the ENAutoRecoveryControlParam row with it")]
    public byte EnRecoveryControlId;

    /// <summary>An event lets the character attack or forbids it.</summary>
    [FieldOffset(0x1249)]
    [Source("inferred: AF6EB0, called for EMEVD 2004[1020], writes it for the player's character; no reader found")]
    public bool CanAttack;

    [FieldOffset(0x124B)]
    public byte Unk_124B;

    /// <summary>Last guard level above 0, kept for display.</summary>
    [FieldOffset(0x1250)]
    [Source("75E3D0 copies GuardLevel into it when that is above 0")]
    public int LastGuardLevel;

    /// <summary>Physical attribute of the last hit, kept for display.</summary>
    [FieldOffset(0x1254)]
    [Source("75E3D0 copies AttackAttribute into it when that is not 0")]
    public int LastAttackAttribute;

    /// <summary>Special attribute of the last hit, kept for display.</summary>
    [FieldOffset(0x1258)]
    [Source("75E3D0 copies SpecialAttribute into it when that is not 0")]
    public int LastSpecialAttribute;

    /// <summary>Last MinStagger above 0, kept for display.</summary>
    [FieldOffset(0x125C)]
    [Source("75E3D0 copies MinStagger into it when that is above 0")]
    public int LastMinStagger;

    /// <summary>Last AddStagger above 0, kept for display.</summary>
    [FieldOffset(0x1260)]
    [Source("75E3D0 copies AddStagger into it when that is above 0")]
    public int LastAddStagger;

    /// <summary>Last MaxStagger above 0, kept for display.</summary>
    [FieldOffset(0x1264)]
    [Source("75E3D0 copies MaxStagger into it when that is above 0")]
    public int LastMaxStagger;
}
