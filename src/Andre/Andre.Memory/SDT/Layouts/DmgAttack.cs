using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::DmgManImpl points to at 0x8. It has no vtable, so the game doesn't tell its name. One active attack hitbox</summary>
[GameClass("NS_SPRJ::DmgManImpl+8", Size = 0x2B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2B0)]
public unsafe struct DmgAttack
{
    /// <summary>Number of the attack, kept by bullets and characters to find it again</summary>
    [FieldOffset(0x0)]
    [Source("9A0F70 makes it for an attack beyond the pool, 9979F0 stores the place in the pool in its upper half; 9A15F0 finds the attack with it")]
    public uint Handle;

    /// <summary>Havok shape the attack is tested with, null when the attack is unused</summary>
    [FieldOffset(0x8)]
    [Source("9987D0 stores the shape it is given, Shape or SphereShape; 99C530 skips an attack without one")]
    public nint ActiveShape;

    /// <summary>Havok shape used when the attack is a ball around one point</summary>
    [FieldOffset(0x10)]
    [Source("constructor 9979F0 makes a hknpSphereShape; 998980 writes the radius into it and uses it when the attack has no second dummy poly")]
    public nint SphereShape;

    /// <summary>Havok shape used when the attack reaches from one point to another, a capsule</summary>
    [FieldOffset(0x18)]
    [Source("constructor 9979F0 and 998980 make a hknpCapsuleShape")]
    public nint Shape;

    /// <summary>Memory Shape is built in</summary>
    [FieldOffset(0x20)]
    [Source("constructor 9979F0 allocates it, 998980 builds the capsule of Shape in it")]
    public nint ShapeMemory;

    /// <summary>What the hitbox can hit, as a Havok collision filter</summary>
    [FieldOffset(0x28)]
    [Source("99C530 works it out once with 99D190, from the bullet's and the attacker's settings; -1 until then")]
    public int CollisionFilter;

    /// <summary>Handle of the character or bullet that attacks</summary>
    [FieldOffset(0x2C)]
    [Source("9987D0 copies the handle of the attacker, -1 when there is none; 99C530 looks a bullet up with it")]
    public uint OwnerHandle;

    /// <summary>Physical attack power</summary>
    [FieldOffset(0x30)]
    [Source("83DEA0 works it out, for an enemy from AtkParam.atkPhys")]
    public float PhysicsAttack;

    /// <summary>Magic attack power</summary>
    [FieldOffset(0x34)]
    [Source("83DEA0 works it out, for an enemy from AtkParam.atkMag")]
    public float MagicAttack;

    /// <summary>Fire attack power</summary>
    [FieldOffset(0x38)]
    [Source("83DEA0 works it out, for an enemy from AtkParam.atkFire")]
    public float FireAttack;

    /// <summary>Lightning attack power</summary>
    [FieldOffset(0x3C)]
    [Source("83DEA0 works it out, for an enemy from AtkParam.atkThun")]
    public float LightningAttack;

    /// <summary>Dark attack power</summary>
    [FieldOffset(0x40)]
    [Source("83DEA0 works it out, for an enemy from AtkParam.atkDark")]
    public float DarkAttack;

    /// <summary>Factor for the physical attack power, in percent</summary>
    [FieldOffset(0x44)]
    [Source("10B6680 stores the factor times 100; debug text 99A300 shows 44, 46 and 48 as the attack rates P, M and F")]
    public short PhysicsAttackRate;

    /// <summary>Factor for the magic attack power, in percent</summary>
    [FieldOffset(0x46)]
    [Source("10B6680 stores the factor times 100; debug text 99A300")]
    public short MagicAttackRate;

    /// <summary>Factor for the fire attack power, in percent</summary>
    [FieldOffset(0x48)]
    [Source("10B6680 stores the factor times 100; debug text 99A300")]
    public short FireAttackRate;

    /// <summary>Factor for the lightning attack power, in percent</summary>
    [FieldOffset(0x4A)]
    [Source("10B6680 stores the factor times 100; the victim's function B6C880 multiplies the lightning factor with it")]
    public short LightningAttackRate;

    /// <summary>Factor for the dark attack power, in percent</summary>
    [FieldOffset(0x4C)]
    [Source("10B6680 stores the factor times 100; the victim's function B6C880 multiplies the dark factor with it")]
    public short DarkAttackRate;

    /// <summary>Damage dealt to breakable objects</summary>
    [FieldOffset(0x50)]
    [Source("10B6880 copies AtkParam.atkObj")]
    public float ObjectDamage;

    /// <summary>How strongly the target reacts to the hit, numbered differently from AtkParam.dmgLevel: 0 to 12 there are -1, 0, 8, 1, 2, 3, 7, 4, 6, 9, 5, 10 and 11 here</summary>
    [FieldOffset(0x54)]
    [Source("10B6880 takes AtkParam.dmgLevel, or a level that the caller asks for, and 10B5100 turns it into another number by the table 2B979E8; B6F690 reacts only above 0")]
    public int DamageLevel;

    /// <summary>Kind of physical damage, as in AtkParam.atkAttribute</summary>
    [FieldOffset(0x58)]
    [Source("841EE0 takes AtkParam.atkAttribute, or the bullet's own value")]
    public int AttackAttribute;

    /// <summary>Kind of physical damage used for the posture damage, as in AtkParam.staminaPhysicsAttribute</summary>
    [FieldOffset(0x5C)]
    [Source("841EE0 takes AtkParam.staminaPhysicsAttribute, or the bullet's own value")]
    public int StaminaPhysicsAttribute;

    /// <summary>Element of the attack, as in AtkParam.spAttribute</summary>
    [FieldOffset(0x60)]
    [Source("841EE0 takes AtkParam.spAttribute, or EquipParamWeapon.spAttribute when the row says so")]
    public int SpecialAttribute;

    /// <summary>Posture damage to a target that deflects the attack</summary>
    [FieldOffset(0x64)]
    [Source("847860 works it out from AtkParam.atkStam; the victim's function 8439A0 uses it when the attack is deflected")]
    public float StaminaDamage;

    /// <summary>Posture damage to a target that guards without a deflect</summary>
    [FieldOffset(0x68)]
    [Source("8476F0 reads AtkParam.repelLostStamDamage; the victim's function 8439A0 uses it for a guard that is no deflect")]
    public float RepelLostStaminaDamage;

    /// <summary>Posture damage to a target that is hit without guarding</summary>
    [FieldOffset(0x6C)]
    [Source("the attacker's functions A12B20 and A24420 work it out from AtkParam.atkStam and directAtkStamDamage; the victim's function 844070 uses it")]
    public float DirectStaminaDamage;

    /// <summary>Power of the attack against the guard of the target</summary>
    [FieldOffset(0x70)]
    [Source("84C650 works it out from AtkParam.guardAtkRate")]
    public int GuardRepelPower;

    /// <summary>Power of a parry, from NpcParam.parryAttack</summary>
    [FieldOffset(0x74)]
    [Source("enemy function A12E20 reads NpcParam.parryAttack; worked out for attacks of kind 40h only")]
    public float ParryAttack;

    /// <summary>BehaviorParam row that led to the attack</summary>
    [FieldOffset(0x7C)]
    [Source("10B6880 stores the ID it looks the BehaviorParam row up with (10B5CF0)")]
    public int BehaviorParamId;

    /// <summary>AtkParam row of the attack</summary>
    [FieldOffset(0x80)]
    [Source("10B6880 takes it from the row it looked up (10B5160)")]
    public int AtkParamId;

    /// <summary>Table of AtkParamId: 0 AtkParam_Npc, 1 AtkParam_Pc</summary>
    [FieldOffset(0x84)]
    [Source("10B5160 takes table 7 plus this")]
    public int AtkParamTable;

    /// <summary>How long the hitbox stays active, in seconds; 0 or less lasts one update, attacks without a limit get 10000</summary>
    [FieldOffset(0x8C)]
    [Source("10B6880 stores the time the caller gives it; 9987D0 copies it to TimeLeft")]
    public float Lifetime;

    /// <summary>Radius of the hitbox in metres</summary>
    [FieldOffset(0x90)]
    [Source("10B6210 stores the radius it is given; 998980 gives the shape its size")]
    public float Radius;

    /// <summary>Which part of the weapon the hitbox is, as in AtkParam.hit0_hitType: 0 tip, 1 middle, 2 root</summary>
    [FieldOffset(0x94)]
    [Source("10B6760 stores the hitType of the AtkParam hit; 99D190 picks AtkParam.mapHitType_Normal, Middle or Root by it")]
    public int HitType;

    /// <summary>Factor for the damage reduction of a player who guards: 1 is normal, lower lets more damage through</summary>
    [FieldOffset(0x9C)]
    [Source("enemy function A12D60 works it out as (100 + AtkParam.guardCutCancelRate) percent, A24BA0 also with that of EquipParamWeapon; 8460D0 multiplies the damage reduction of a guarding player with it")]
    public float GuardCutCancelRate;

    /// <summary>Material of the attack, which chooses the SFX of a hit</summary>
    [FieldOffset(0xA0)]
    [Source("10B6880 copies AtkParam.atkMaterial_forSfx, or the weapon's or bullet's material")]
    public byte SfxMaterial;

    /// <summary>Material of the attack, which chooses the sound of a hit</summary>
    [FieldOffset(0xA1)]
    [Source("10B6880 copies AtkParam.atkMaterial_forSe, or the weapon's or bullet's material")]
    public byte SoundMaterial;

    /// <summary>Size of the attack, which chooses the effects of a hit</summary>
    [FieldOffset(0xA4)]
    [Source("10B6880 copies AtkParam.atkSize; Bullet.Material_Size replaces it")]
    public int AttackSize;

    /// <summary>Type of the attack, which chooses the effects of a hit</summary>
    [FieldOffset(0xA8)]
    [Source("10B6880 copies AtkParam.atkType; Bullet.Material_AttackType replaces it")]
    public int AttackType;

    /// <summary>Strength of the hit SFX, as in AtkParam.atkPow_forSfx</summary>
    [FieldOffset(0xAC)]
    [Source("10B6880 copies AtkParam.atkPow_forSfx")]
    public sbyte SfxPower;

    /// <summary>Strength of the hit sound, as in AtkParam.atkPow_forSe</summary>
    [FieldOffset(0xAD)]
    [Source("10B6880 copies AtkParam.atkPow_forSe")]
    public sbyte SoundPower;

    /// <summary>Direction of the hit SFX, as in AtkParam.atkDir_forSfx</summary>
    [FieldOffset(0xAE)]
    [Source("10B6880 copies AtkParam.atkDir_forSfx")]
    public sbyte SfxDirection;

    /// <summary>SpEffects the hit gives to the target, -1 where there is none</summary>
    [FieldOffset(0xBC)]
    [Source("10B6880 stores five of the attack and then three of the weapon; all -1 with AtkParam.disableHitSpEffect")]
    public fixed int SpEffectIds[8];

    /// <summary>Dummy poly the hitbox starts at, or -1</summary>
    [FieldOffset(0x100)]
    [Source("998980 puts the first end of the shape at this dummy poly")]
    public int DummyPolyId1;

    /// <summary>Dummy poly the hitbox reaches to, or -1 for a ball around the first</summary>
    [FieldOffset(0x104)]
    [Source("998980 puts the other end of the capsule at this dummy poly and uses a ball when it is below 0")]
    public int DummyPolyId2;

    /// <summary>Where the dummy polys come from, as in AtkParam.hitSourceType: 0 the weapon, 1 the body</summary>
    [FieldOffset(0x108)]
    [Source("10B6760 copies AtkParam.hitSourceType")]
    public byte HitSourceType;

    /// <summary>Part the hit plays in a throw, as in AtkParam.throwFlag: 0 none, 1 and 3 start a throw, 2 is the damage dealt inside one</summary>
    [FieldOffset(0x109)]
    [Source("10B6880 copies AtkParam.throwFlag; B68FF0 and B6E150 treat 1 and 3 alike, B6C880 and B6E6A0 test for 2")]
    public byte ThrowFlag;

    /// <summary>How much a hit on a character that holds somebody lowers the HP of the grab</summary>
    [FieldOffset(0x10C)]
    [Source("83DEA0 reads AtkParam.atkThrowEscape; B68FF0 takes it off the EscapeHp of the character that is hit while that one holds somebody in a throw")]
    public float ThrowEscapePower;

    /// <summary>Poise taken from the target</summary>
    [FieldOffset(0x110)]
    [Source("8482F0 works it out from AtkParam.atkSuperArmor")]
    public float PoiseDamage;

    /// <summary>Bullet row that made the attack, or -1</summary>
    [FieldOffset(0x118)]
    [Source("99FA30 stores the ID it looks the Bullet row up with; the constructor leaves -1")]
    public int BulletId;

    /// <summary>
    /// Bit 0: SkipsDamageDelay. The damage of this attack isn't held back by DmgMan.DamageDelayMode (99CBE0 works out no damage delay while it is set; 99FA30 copies it from the row for bullets)<br/>
    /// Bit 1: IsStaminaDamageDisabled. The guard is tested with StaminaDamage, but no posture is taken (10B6880 copies AtkParam.disableStaminaAttack)<br/>
    /// Bit 4: HasNoDummyPoly. The hitbox isn't tied to a dummy poly, its place is set from outside (10B6880 sets it from an argument, which 10B6210 fills with whether the dummy poly ID is below 0; 99C530 then leaves Transform as it is given)<br/>
    /// Bit 5: IsOwnerOptional. The attack may exist without an attacker (998980 refuses an attack without an owner unless it is set)<br/>
    /// Bit 6: IsGhostAttack. The attack is meant to hit ghosts, as in AtkParam.isGhostAtk (10B6880 copies AtkParam.isGhostAtk)<br/>
    /// Bit 7: IsVersusGhostWeapon. The weapon can hit ghosts, as in EquipParamWeapon.isVersusGhostWep (10B6880 copies EquipParamWeapon.isVersusGhostWep)<br/>
    /// </summary>
    [FieldOffset(0x11C)]
    public byte Flags_11C;
    public readonly bool SkipsDamageDelay => (Flags_11C >> 0 & 1) != 0;
    public readonly bool IsStaminaDamageDisabled => (Flags_11C >> 1 & 1) != 0;
    public readonly bool HasNoDummyPoly => (Flags_11C >> 4 & 1) != 0;
    public readonly bool IsOwnerOptional => (Flags_11C >> 5 & 1) != 0;
    public readonly bool IsGhostAttack => (Flags_11C >> 6 & 1) != 0;
    public readonly bool IsVersusGhostWeapon => (Flags_11C >> 7 & 1) != 0;

    /// <summary>Bit 0: IgnoresNoDamage. The hit counts even against a target that is dodging, as in AtkParam.isDisableNoDamage (10B6880 copies AtkParam.isDisableNoDamage; B68A50 then lets the hit count although the target's action flag IsDodging is set, but not when IsInvincible is)</summary>
    [FieldOffset(0x11D)]
    public byte Flags_11D;
    public readonly bool IgnoresNoDamage => (Flags_11D >> 0 & 1) != 0;

    /// <summary>
    /// Bit 0: ChecksDoors. Before a hit of the local player counts it is checked whether the map, such as a door, stands before the target (10B6880 copies AtkParam.isCheckDoorPenetration; 99B3F0 and 99B0E0 act on it only when the attacker is the main player (9F3430))<br/>
    /// Bit 1: IsChargeAttack. The attack is a charged one, as in AtkParam.isChargeAtk (10B6880 copies AtkParam.isChargeAtk)<br/>
    /// Bit 2: IsParryDisabled. The attack can't be parried, as in AtkParam.isDisableParry (10B6880 copies AtkParam.isDisableParry, 1 without a row)<br/>
    /// Bit 4: IsDropAttack. The attack is a plunging one, as in AtkParam.isDamageDropAttack (10B6880 copies AtkParam.isDamageDropAttack)<br/>
    /// </summary>
    [FieldOffset(0x124)]
    public byte Flags_124;
    public readonly bool ChecksDoors => (Flags_124 >> 0 & 1) != 0;
    public readonly bool IsChargeAttack => (Flags_124 >> 1 & 1) != 0;
    public readonly bool IsParryDisabled => (Flags_124 >> 2 & 1) != 0;
    public readonly bool IsDropAttack => (Flags_124 >> 4 & 1) != 0;

    /// <summary>AiSoundParam row of the noise the AI hears on a hit</summary>
    [FieldOffset(0x128)]
    [Source("10B6880 copies AtkParam.HitAiSoundId")]
    public int HitAiSoundId;

    /// <summary>Side of the session that works out a bullet's damage, as in Bullet.dmgCalcSide</summary>
    [FieldOffset(0x12C)]
    [Source("99FA30 copies two bits of Bullet that start at dmgCalcSide")]
    public byte DamageCalcSide;

    /// <summary>Once a target was hit, a further attack on it counts only with a lower number than all before. A negative number always counts.</summary>
    [FieldOffset(0x12D)]
    [Source("time act event 1 hands over its byte at 0Ch (B50AE0), other callers such as B50CC0 and B55510 give -1; 99FC00 stores it and 99B3F0 hands it to the CSDamagePriorityCtrl of the attacker")]
    public sbyte Priority;

    /// <summary>Factor for the status build-up of all SpEffects of the attack</summary>
    [FieldOffset(0x144)]
    [Source("83DEA0 stores AtkParam.statusAilmentAtkPowerCorrectRate divided by 100; A00F60 uses it for SpEffects with isUseStatusAilmentAtkPowerCorrect")]
    public float AilmentRate;

    /// <summary>Extra factor for the status build-up of the SpEffects that don't come from the weapon</summary>
    [FieldOffset(0x148)]
    [Source("83DEA0 stores AtkParam.statusAilmentAtkPowerCorrectRate_byPoint divided by 100; A00F60 leaves it out for the SpEffects of the attacker's weapon")]
    public float AtkParamAilmentRate;

    /// <summary>Weapon the attack was made with, an EquipParamWeapon ID</summary>
    [FieldOffset(0x14C)]
    [Source("10B6880 takes the weapon it looks EquipParamWeapon up with (10D3120), or another one if the caller gives it at 134 of its data; B6C880 reads EquipParamWeapon.levelSyncCorrectId with it")]
    public int WeaponId;

    /// <summary>The one target the attack hits for sure, null for an ordinary attack</summary>
    [FieldOffset(0x158)]
    [Source("debug menu 99D850 calls the attack a forced damage while it isn't null; 99B3F0 tests it")]
    public nint ForcedTarget;

    /// <summary>Time the hitbox stays active, in seconds</summary>
    [FieldOffset(0x160)]
    [Source("9987D0 starts it at Lifetime, 99C530 counts it down and ends the attack at 0 or below; debug menu 99D850 labels it as the lifetime")]
    public float TimeLeft;

    /// <summary>-1 while the attack runs, 0 or more once it is ending</summary>
    [FieldOffset(0x164)]
    [Source("99AED0 sets 1 to end the attack; 99B3F0 makes no more hits and 99C530 ends the attack once it isn't negative")]
    public int FramesLeft;

    /// <summary>Where the hitbox is now</summary>
    [FieldOffset(0x170)]
    [Source("99C530 moves the shape with it and copies its place to Position")]
    public Matrix4x4 Transform;

    /// <summary>Rotation of the hitbox in the previous frame</summary>
    [FieldOffset(0x1B0)]
    [Source("99B3F0 stores the rotation of Transform here after the sweep")]
    public Quaternion PreviousRotation;

    /// <summary>Position of the hitbox in this frame; the shape is swept up to here</summary>
    [FieldOffset(0x1C0)]
    [Source("99C530 copies it to PreviousPosition first and then stores the place of Transform here")]
    public Vector4 Position;

    /// <summary>Position of the hitbox in the previous frame; the shape is swept from here</summary>
    [FieldOffset(0x1D0)]
    [Source("99C530 copies Position here, or the position of the linked attack; 99B3F0 starts the sweep here and 99CBE0 takes the movement from it")]
    public Vector4 PreviousPosition;

    /// <summary>Handle of the attack this one goes on from</summary>
    [FieldOffset(0x1E0)]
    [Source("9987D0 looks an attack up with it and shares that attack's HitRecord and SecondHitRecord; 99C530 starts the sweep from it and sets -1")]
    public uint LinkedAttackHandle;

    /// <summary>PreviousPosition and PreviousRotation are known</summary>
    [FieldOffset(0x1E4)]
    [Source("99C530 sets it once Position was stored and tests it")]
    public bool HasPreviousTransform;

    /// <summary>Which of the dummy polys with the same ID the hitbox uses</summary>
    [FieldOffset(0x1E8)]
    [Source("inferred: 99D3C0 gives the number of dummy polys with the ID and 99C530 takes entry number 1E8 of them")]
    public int DummyPolyIndex;

    /// <summary>Memory source of FoundHits</summary>
    [FieldOffset(0x208)]
    [Source("vector allocator; 99B3F0 fills the list through 99E3B0")]
    public nint FoundHitsAllocator;

    /// <summary>First of the hits found in this frame, 30h bytes each</summary>
    [FieldOffset(0x210)]
    [Source("99B3F0 adds what the sweep touched, 99B0E0 hands each to 99CBE0 and empties the list")]
    public nint FoundHitsBegin;

    /// <summary>End of the hits found in this frame</summary>
    [FieldOffset(0x218)]
    [Source("99B0E0 stops there")]
    public nint FoundHitsEnd;

    /// <summary>End of the memory reserved for the hits found</summary>
    [FieldOffset(0x220)]
    [Source("vector end of storage")]
    public nint FoundHitsCapacityEnd;

    /// <summary>The attack hits with its sweet spot now</summary>
    [FieldOffset(0x228)]
    [Source("debug text 99A300 calls it sweet; B6A940 sets it from bit 11 of the attacker's action flags, 99B030 stores it")]
    public bool IsSweetSpot;

    /// <summary>The attack hits with its weak spot now</summary>
    [FieldOffset(0x229)]
    [Source("debug text 99A300 calls it weak; B6A940 sets it from bit 12 of the attacker's action flags, 99B030 stores it")]
    public bool IsWeakSpot;

    /// <summary>Factor of the attacker's SpEffects for the sweet spot or, without one, for any other hit; -1 when no effect sets one</summary>
    [FieldOffset(0x22C)]
    [Source("B6A940 takes the product of SpEffectParam.vitalSpotChangeRate (BFD040) on the attacker while the sweet spot hits and of normalSpotChangeRate (BFD5E0) otherwise; 99B030 stores it")]
    public float SpotDamageRate;

    /// <summary>Second factor for the physical attack power; for a bullet it falls during the flight</summary>
    [FieldOffset(0x230)]
    [Source("debug text 99A300 shows 230 to 23C as the extra attack rates P, M, F and T; B142E0 lowers it with Bullet.damageDamp")]
    public float ExtraPhysicsAttackRate;

    /// <summary>Second factor for the magic attack power</summary>
    [FieldOffset(0x234)]
    [Source("debug text 99A300; B142E0 lowers it with Bullet.spelDamageDamp")]
    public float ExtraMagicAttackRate;

    /// <summary>Second factor for the fire attack power</summary>
    [FieldOffset(0x238)]
    [Source("debug text 99A300; B142E0 lowers it with Bullet.fireDamageDamp")]
    public float ExtraFireAttackRate;

    /// <summary>Second factor for the lightning attack power</summary>
    [FieldOffset(0x23C)]
    [Source("debug text 99A300; B142E0 lowers it with Bullet.thunderDamageDamp")]
    public float ExtraLightningAttackRate;

    /// <summary>Second factor for the dark attack power</summary>
    [FieldOffset(0x240)]
    [Source("B142E0 lowers it with Bullet.darkDamageDamp, B686A0 multiplies the dark rate with it")]
    public float ExtraDarkAttackRate;

    /// <summary>Factor for the posture damage; for a bullet it falls during the flight</summary>
    [FieldOffset(0x244)]
    [Source("debug text 99A300 calls it the extra stamina attack rate; B142E0 lowers it with Bullet.staminaDamp, B686A0 multiplies the three posture damages with it")]
    public float ExtraStaminaDamageRate;

    /// <summary>Factor for the knockback; for a bullet it falls during the flight</summary>
    [FieldOffset(0x248)]
    [Source("debug text 99A300 calls it the knockback rate; B142E0 lowers it with Bullet.knockbackDamp")]
    public float KnockbackRate;

    /// <summary>What this attack has hit already</summary>
    [FieldOffset(0x250)]
    [Source("9987D0 shares the record of the linked attack and counts its users, 99CB60 adds each target")]
    public DmgHitRecord* HitRecord;

    /// <summary>What this attack has handled in the current frame</summary>
    [FieldOffset(0x258)]
    [Source("99C530 empties it every frame, 99CBE0 adds each target it handles")]
    public DmgHitRecord* FrameHitRecord;

    /// <summary>A second record of what was hit, kept beside HitRecord</summary>
    [FieldOffset(0x260)]
    [Source("9987D0 shares it from the linked attack like HitRecord; 9958A0 leaves out the map and some objects")]
    public DmgHitRecord* SecondHitRecord;

    /// <summary>Attack this one belongs to</summary>
    [FieldOffset(0x268)]
    [Source("998220 stores it when it hangs the attack below another")]
    public DmgAttack* Parent;

    /// <summary>Next attack that belongs to the same parent</summary>
    [FieldOffset(0x270)]
    [Source("998220 appends to it, 99CB60 walks it")]
    public DmgAttack* NextSibling;

    /// <summary>First of the attacks that belong to this one</summary>
    [FieldOffset(0x278)]
    [Source("998220 fills it, 99CB60 adds a target to the record of each attack in this list")]
    public DmgAttack* FirstChild;

    /// <summary>Debug menu of this attack</summary>
    [FieldOffset(0x280)]
    [Source("99A920 takes the attack's menu out of the debug menu when it ends")]
    public nint DebugMenu;

    /// <summary>Debug: contacts found in this frame, whether they count as hits or not</summary>
    [FieldOffset(0x288)]
    [Source("debug menu 99D850 labels it as the number of hits; 99B3F0 clears it each frame and counts what the sweep touched before any check")]
    public int HitCount;

    /// <summary>Debug: draws the path of the hitbox, null otherwise</summary>
    [FieldOffset(0x290)]
    [Source("99D5D0 allocates 3F8h bytes for it while DmgMan.DebugDrawSpheres2 is on")]
    public nint DebugDraw;

    /// <summary>Next attack in the active list or the free list</summary>
    [FieldOffset(0x2A0)]
    [Source("9A0DC0 walks the active attacks through it, 9A0F70 the free ones")]
    public DmgAttack* Next;
}
