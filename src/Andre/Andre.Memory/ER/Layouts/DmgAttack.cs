using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::DmgManImpl points to at 0x10. It has no vtable, so the game doesn't tell its name. One active attack hitbox</summary>
[GameClass("CS::DmgManImpl+10", Size = 0x300)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x300)]
public unsafe struct DmgAttack
{
    /// <summary>Number of the attack, kept by bullets and characters to find it</summary>
    [FieldOffset(0x0)]
    [Source("528690 makes it for an attack beyond the pool, constructor 51F600 stores the place in the pool in its upper half; 528190 finds the attack with it")]
    public uint Handle;

    /// <summary>Handle of the attack whose list of hit targets this one shares</summary>
    [FieldOffset(0x4)]
    [Source("5254A0 looks an attack up with it and shares that attack's HitRecord and SecondHitRecord")]
    public uint LinkedAttackHandle;

    /// <summary>Havok shape the attack is tested with, null when the attack is unused</summary>
    [FieldOffset(0x8)]
    [Source("5254A0 stores the shape it is given, Shape or SphereShape; 527280 skips an attack without one")]
    public nint ActiveShape;

    /// <summary>Havok shape used when the attack is a ball around one point</summary>
    [FieldOffset(0x10)]
    [Source("constructor 51F600 makes a hknpSphereShape; 520340 writes the radius into it and uses it when the attack has no second dummy poly")]
    public nint SphereShape;

    /// <summary>Havok shape used when the attack reaches from one point to another, a capsule</summary>
    [FieldOffset(0x18)]
    [Source("constructor 51F600 and 520340 make a hknpCapsuleShape, 51FA80 deletes it")]
    public nint Shape;

    /// <summary>Memory Shape is built in</summary>
    [FieldOffset(0x20)]
    [Source("520340 builds the capsule of Shape in it, 51FA80 frees it")]
    public nint ShapeMemory;

    /// <summary>Handle of the character that attacks</summary>
    [FieldOffset(0x30)]
    [Source("5254A0 copies the handle of the attacking character, -1 when there is none")]
    public ulong OwnerHandle;

    /// <summary>Physical attack power</summary>
    [FieldOffset(0x38)]
    [Source("684320 works it out, for a character without a weapon from AtkParam.atkPhys")]
    public float PhysicsAttack;

    /// <summary>Magic attack power</summary>
    [FieldOffset(0x3C)]
    [Source("684320 works it out, for a character without a weapon from AtkParam.atkMag")]
    public float MagicAttack;

    /// <summary>Fire attack power</summary>
    [FieldOffset(0x40)]
    [Source("684320 works it out, for a character without a weapon from AtkParam.atkFire")]
    public float FireAttack;

    /// <summary>Lightning attack power</summary>
    [FieldOffset(0x44)]
    [Source("684320 works it out, for a character without a weapon from AtkParam.atkThun")]
    public float LightningAttack;

    /// <summary>Holy attack power, called dark in the params</summary>
    [FieldOffset(0x48)]
    [Source("684320 works it out, for a character without a weapon from AtkParam.atkDark")]
    public float DarkAttack;

    /// <summary>Damage dealt to breakable assets</summary>
    [FieldOffset(0x58)]
    [Source("D27980 copies AtkParam.atkObj")]
    public float ObjectDamage;

    /// <summary>How strongly the target reacts to the hit, as in AtkParam.dmgLevel</summary>
    [FieldOffset(0x5C)]
    [Source("D27980 copies AtkParam.dmgLevel, or takes a level that the caller asks for")]
    public byte DamageLevel;

    /// <summary>Kind of physical damage, as in AtkParam.atkAttribute</summary>
    [FieldOffset(0x5D)]
    [Source("686D90 takes AtkParam.atkAttribute, or EquipParamWeapon.atkAttribute when the row says so")]
    public byte AttackAttribute;

    /// <summary>Element of the attack, as in AtkParam.spAttribute</summary>
    [FieldOffset(0x5E)]
    [Source("686D90 takes AtkParam.spAttribute, or EquipParamWeapon.spAttribute when the row says so")]
    public byte SpecialAttribute;

    /// <summary>Stamina taken from a target that guards</summary>
    [FieldOffset(0x60)]
    [Source("68BBF0 works it out from AtkParam.atkStam")]
    public float StaminaDamage;

    /// <summary>Power of the attack against the guard of the target</summary>
    [FieldOffset(0x64)]
    [Source("68D220 works it out from AtkParam.guardAtkRate")]
    public int GuardRepelPower;

    /// <summary>BehaviorParam row that led to the attack</summary>
    [FieldOffset(0x70)]
    [Source("527E40 looks the row up with this ID; D27980 copies it")]
    public int BehaviorParamId;

    /// <summary>AtkParam row of the attack</summary>
    [FieldOffset(0x78)]
    [Source("D27980 stores the ID it looks the AtkParam row up with (D25EC0)")]
    public int AtkParamId;

    /// <summary>Radius of the hitbox in metres</summary>
    [FieldOffset(0x88)]
    [Source("520340 and 5270D0 give the shape this radius")]
    public float Radius;

    /// <summary>How far the hit pushes the target back, in metres</summary>
    [FieldOffset(0x90)]
    [Source("D27980 copies AtkParam.knockbackDist")]
    public float KnockbackDistance;

    /// <summary>Material of the attack, which chooses the effects of a hit</summary>
    [FieldOffset(0x98)]
    [Source("D27980 copies AtkParam.atkMaterial; the bullet's or the weapon's own value replaces it")]
    public int AttackMaterial;

    /// <summary>Type of the attack, which chooses the effects of a hit</summary>
    [FieldOffset(0x9C)]
    [Source("D27980 copies AtkParam.atkType; Bullet.Material_AttackType replaces it")]
    public byte AttackType;

    /// <summary>Strength of the hit SFX, as in AtkParam.atkPow_forSfx</summary>
    [FieldOffset(0x9D)]
    [Source("D27980 copies AtkParam.atkPow_forSfx")]
    public byte SfxPower;

    /// <summary>Strength of the hit sound, as in AtkParam.atkPow_forSe</summary>
    [FieldOffset(0x9E)]
    [Source("D27980 copies AtkParam.atkPow_forSe")]
    public byte SoundPower;

    /// <summary>Direction of the hit SFX, as in AtkParam.atkDir_forSfx</summary>
    [FieldOffset(0x9F)]
    [Source("D27980 copies AtkParam.atkDir_forSfx")]
    public byte SfxDirection;

    /// <summary>First decal a hit leaves, or -1</summary>
    [FieldOffset(0xA0)]
    [Source("D27980 copies AtkParam.decalId1")]
    public int DecalId1;

    /// <summary>Second decal a hit leaves, or -1</summary>
    [FieldOffset(0xA4)]
    [Source("D27980 copies AtkParam.decalId2")]
    public int DecalId2;

    /// <summary>SpEffects the hit gives to the target, -1 where there is none</summary>
    [FieldOffset(0xAC)]
    [Source("D27980 stores AtkParam.spEffectId0 to 4 and then those of the weapon; all -1 with AtkParam.disableHitSpEffect")]
    public fixed int SpEffectIds[13];

    /// <summary>Dummy poly the hitbox starts at, or -1</summary>
    [FieldOffset(0x108)]
    [Source("520340 puts the first end of the shape at this dummy poly")]
    public int DummyPolyId1;

    /// <summary>Dummy poly the hitbox reaches to, or -1 for a ball around the first</summary>
    [FieldOffset(0x10C)]
    [Source("520340 puts the other end of the capsule at this dummy poly and uses a ball when it is -1")]
    public int DummyPolyId2;

    /// <summary>Whether the hit starts a throw, as in AtkParam.throwFlag</summary>
    [FieldOffset(0x111)]
    [Source("D27980 copies AtkParam.throwFlag")]
    public byte ThrowFlag;

    /// <summary>How much the attack helps to get out of a throw</summary>
    [FieldOffset(0x134)]
    [Source("684400 reads AtkParam.atkThrowEscape")]
    public float ThrowEscapePower;

    /// <summary>Poise taken from the target</summary>
    [FieldOffset(0x138)]
    [Source("68C090 works it out from AtkParam.atkSuperArmor")]
    public float PoiseDamage;

    /// <summary>
    /// Bit 0: IgnoresGuard. The attack cannot be guarded (D27980 copies AtkParam.disableGuard)<br/>
    /// Bit 1: IsStaminaDamageDisabled. The guard is tested with StaminaDamage, but no stamina is taken (D27980 copies AtkParam.disableStaminaAttack)<br/>
    /// Bit 5: IsOwnerOptional. The attack may exist without an attacking character (5254A0 refuses an attack without an owner unless it is set; 527E40 sets it)<br/>
    /// </summary>
    [FieldOffset(0x14C)]
    public byte Flags_14C;
    public readonly bool IgnoresGuard => (Flags_14C >> 0 & 1) != 0;
    public readonly bool IsStaminaDamageDisabled => (Flags_14C >> 1 & 1) != 0;
    public readonly bool IsOwnerOptional => (Flags_14C >> 5 & 1) != 0;

    /// <summary>
    /// Bit 2: ChecksDoors. Before a hit counts it is checked whether the target is behind a door (D27980 copies AtkParam.isCheckDoorPenetration)<br/>
    /// Bit 4: IsParryDisabled. The attack cannot be parried (D27980 copies AtkParam.isDisableParry)<br/>
    /// Bit 7: DamagesBushes. The attack breaks assets that only break from bush damage (D27980 sets it when AtkParam.isEnableCalcDamageForBushesObj is not 0)<br/>
    /// </summary>
    [FieldOffset(0x14D)]
    public byte Flags_14D;
    public readonly bool ChecksDoors => (Flags_14D >> 2 & 1) != 0;
    public readonly bool IsParryDisabled => (Flags_14D >> 4 & 1) != 0;
    public readonly bool DamagesBushes => (Flags_14D >> 7 & 1) != 0;

    /// <summary>AiSoundParam row of the noise the AI hears on a hit</summary>
    [FieldOffset(0x150)]
    [Source("D27980 copies AtkParam.HitAiSoundId")]
    public int HitAiSoundId;

    /// <summary>Factor for the status build-up of all SpEffects of the attack</summary>
    [FieldOffset(0x174)]
    [Source("D27980 stores AtkParam.statusAilmentAtkPowerCorrectRate divided by 100")]
    public float AilmentRate;

    /// <summary>Extra factor for the status build-up of the AtkParam row's own SpEffects</summary>
    [FieldOffset(0x178)]
    [Source("D27980 stores AtkParam.statusAilmentAtkPowerCorrectRate_byPoint divided by 100")]
    public float AtkParamAilmentRate;

    /// <summary>Factor for how much of the lost HP the target can win back by attacking</summary>
    [FieldOffset(0x180)]
    [Source("D27980 copies AtkParam.regainableHpRateScale")]
    public float RegainableHpRate;

    /// <summary>Factor for how long the target can win that HP back</summary>
    [FieldOffset(0x184)]
    [Source("D27980 copies AtkParam.regainableTimeScale")]
    public float RegainableTimeRate;

    /// <summary>HP the attacker can win back with this hit</summary>
    [FieldOffset(0x188)]
    [Source("D27980 adds AtkParam.atkRegainHp and the scaled EquipParamWeapon.wepRegainHp")]
    public float RegainHp;

    /// <summary>Hits with the same ID of 0 or more count as one attack for the HP to win back; -1 for none</summary>
    [FieldOffset(0x18C)]
    [Source("D27980 copies AtkParam.regainableSlotId")]
    public sbyte RegainableSlotId;

    /// <summary>Where a guard is measured from: 0 the attacker, 1 the point that was hit</summary>
    [FieldOffset(0x18E)]
    [Source("D27980 copies AtkParam.guardRangeType")]
    public byte GuardRangeType;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x230)]
    public ulong Unk_230;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x238)]
    public ulong Unk_238;

    /// <summary>What this attack has hit already</summary>
    [FieldOffset(0x278)]
    [Source("5254A0 shares the record of the linked attack and counts its users, 51FA80 gives it back")]
    public DmgHitRecord* HitRecord;

    /// <summary>A second record of what was hit, kept beside HitRecord</summary>
    [FieldOffset(0x280)]
    [Source("5254A0 shares it from the linked attack like HitRecord, 51FA80 gives it back")]
    public DmgHitRecord* SecondHitRecord;

    /// <summary>Priority record shared by attacks that belong together</summary>
    [FieldOffset(0x288)]
    [Source("522A10 stores it and counts its users, 51FA80 gives it back")]
    public nint PriorityRecord;

    /// <summary>Attack this one belongs to</summary>
    [FieldOffset(0x290)]
    [Source("51FD30 stores it when it hangs the attack below another")]
    public DmgAttack* Parent;

    /// <summary>Next attack that belongs to the same parent</summary>
    [FieldOffset(0x298)]
    [Source("522A10 walks the child attacks through it, 51FD30 appends to it")]
    public DmgAttack* NextSibling;

    /// <summary>First of the attacks that belong to this one</summary>
    [FieldOffset(0x2A0)]
    [Source("522A10 hands the priority record on to each attack in this list, 51FD30 fills it")]
    public DmgAttack* FirstChild;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x2B8)]
    public ulong Unk_2B8;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x2C0)]
    public nint DLNonCopyable;

    /// <summary>Next attack in the active list or the free list</summary>
    [FieldOffset(0x2F0)]
    [Source("527280 walks the active attacks through it, 528690 the free ones")]
    public DmgAttack* Next;
}
