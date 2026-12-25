using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::DmgManImpl points to at 0x10. It has no vtable, so the game doesn't tell its name. One active attack hitbox</summary>
[GameClass("CS::DmgManImpl+10")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x388)]
public unsafe struct DmgAttack
{
    /// <summary>Number of the attack, kept by bullets and characters to find it</summary>
    [FieldOffset(0x0)]
    [Source("functions 539AC0 and 539920 find the attack with it; the upper half is its place in the pool")]
    public uint Handle;

    /// <summary>Handle of the attack whose list of hit targets this one shares</summary>
    [FieldOffset(0x4)]
    [Source("537010 looks an attack up with it and shares that attack's HitRecord and SecondHitRecord")]
    public uint LinkedAttackHandle;

    /// <summary>Havok shape the attack is tested with, null when the attack is unused</summary>
    [FieldOffset(0x8)]
    [Source("537010 stores the shape it is given, Shape or SphereShape; 538750 skips an attack without one")]
    public nint ActiveShape;

    /// <summary>Havok shape used when the attack is a ball around one point</summary>
    [FieldOffset(0x10)]
    [Source("constructor 530B90 makes it with a centre and the radius 1; 5318D0 writes the radius into it and hands it to 537010 when the attack has no second dummy poly")]
    public nint SphereShape;

    /// <summary>Havok shape of the hitbox</summary>
    [FieldOffset(0x18)]
    [Source("function 5318D0 makes it, a capsule in 537010, and 531000 deletes it")]
    public nint Shape;

    /// <summary>Memory Shape is built in</summary>
    [FieldOffset(0x20)]
    [Source("5318D0 builds the capsule of Shape in it, 531000 frees it")]
    public nint ShapeMemory;

    /// <summary>Handle of the character that attacks</summary>
    [FieldOffset(0x30)]
    [Source("function 537010 copies the handle of the attacking character, -1 when there is none")]
    public ulong OwnerHandle;

    /// <summary>Physical attack power</summary>
    [FieldOffset(0x38)]
    [Source("6C2DD0 works it out, for a character without a weapon from AtkParam.atkPhys")]
    public float PhysicsAttack;

    /// <summary>Magic attack power</summary>
    [FieldOffset(0x3C)]
    [Source("6C2DD0 works it out, for a character without a weapon from AtkParam.atkMag")]
    public float MagicAttack;

    /// <summary>Fire attack power</summary>
    [FieldOffset(0x40)]
    [Source("6C2DD0 works it out, for a character without a weapon from AtkParam.atkFire")]
    public float FireAttack;

    /// <summary>Lightning attack power</summary>
    [FieldOffset(0x44)]
    [Source("6C2DD0 works it out, for a character without a weapon from AtkParam.atkThun")]
    public float LightningAttack;

    /// <summary>Holy attack power, called dark in the params</summary>
    [FieldOffset(0x48)]
    [Source("6C2DD0 works it out, for a character without a weapon from AtkParam.atkDark")]
    public float DarkAttack;

    /// <summary>Damage dealt to breakable assets</summary>
    [FieldOffset(0x58)]
    [Source("E70350 copies AtkParam.atkObj")]
    public float ObjectDamage;

    /// <summary>How strongly the target reacts to the hit, as in AtkParam.dmgLevel</summary>
    [FieldOffset(0x5C)]
    [Source("E70350 copies AtkParam.dmgLevel, or takes a level that the caller asks for")]
    public byte DamageLevel;

    /// <summary>Kind of physical damage, as in AtkParam.atkAttribute</summary>
    [FieldOffset(0x5D)]
    [Source("6C6BB0 takes AtkParam.atkAttribute, or EquipParamWeapon.atkAttribute when the row says so")]
    public byte AttackAttribute;

    /// <summary>Element of the attack, as in AtkParam.spAttribute</summary>
    [FieldOffset(0x5E)]
    [Source("6C6BB0 takes AtkParam.spAttribute, or EquipParamWeapon.spAttribute when the row says so")]
    public byte SpecialAttribute;

    /// <summary>Stamina taken from a target that guards</summary>
    [FieldOffset(0x60)]
    [Source("6CDD10 works it out from AtkParam.atkStam")]
    public float StaminaDamage;

    /// <summary>Power of the attack against the guard of the target</summary>
    [FieldOffset(0x64)]
    [Source("6CF040 works it out from AtkParam.guardAtkRate")]
    public int GuardRepelPower;

    /// <summary>BehaviorParam row that led to the attack</summary>
    [FieldOffset(0x70)]
    [Source("5395C0 looks the row up with this ID; E70350 copies it")]
    public int BehaviorParamId;

    /// <summary>AtkParam row of the attack</summary>
    [FieldOffset(0x78)]
    [Source("E70350 stores the ID it looks the AtkParam row up with (E6D630)")]
    public int AtkParamId;

    /// <summary>Radius of the hitbox in metres</summary>
    [FieldOffset(0x88)]
    [Source("5318D0 and 538470 give the shape this radius")]
    public float Radius;

    /// <summary>How far the hit pushes the target back, in metres</summary>
    [FieldOffset(0x90)]
    [Source("E70350 copies AtkParam.knockbackDist")]
    public float KnockbackDistance;

    /// <summary>Material of the attack, which chooses the effects of a hit</summary>
    [FieldOffset(0x98)]
    [Source("E70350 copies AtkParam.atkMaterial; the bullet's or the weapon's own value replaces it")]
    public int AttackMaterial;

    /// <summary>Type of the attack, which chooses the effects of a hit</summary>
    [FieldOffset(0x9C)]
    [Source("E70350 copies AtkParam.atkType; Bullet.Material_AttackType replaces it")]
    public byte AttackType;

    /// <summary>Strength of the hit SFX, as in AtkParam.atkPow_forSfx</summary>
    [FieldOffset(0x9D)]
    [Source("E70350 copies AtkParam.atkPow_forSfx")]
    public byte SfxPower;

    /// <summary>Strength of the hit sound, as in AtkParam.atkPow_forSe</summary>
    [FieldOffset(0x9E)]
    [Source("E70350 copies AtkParam.atkPow_forSe")]
    public byte SoundPower;

    /// <summary>Direction of the hit SFX, as in AtkParam.atkDir_forSfx</summary>
    [FieldOffset(0x9F)]
    [Source("E70350 copies AtkParam.atkDir_forSfx")]
    public byte SfxDirection;

    /// <summary>First decal a hit leaves, or -1</summary>
    [FieldOffset(0xA0)]
    [Source("E70350 copies AtkParam.decalId1")]
    public int DecalId1;

    /// <summary>Second decal a hit leaves, or -1</summary>
    [FieldOffset(0xA4)]
    [Source("E70350 copies AtkParam.decalId2")]
    public int DecalId2;

    /// <summary>SpEffects the hit gives to the target, -1 where there is none</summary>
    [FieldOffset(0xA8)]
    [Source("E70350 stores AtkParam.spEffectId0 to 4 and then those of the weapon; all -1 with AtkParam.disableHitSpEffect")]
    public fixed int SpEffectIds[23];

    /// <summary>Factor of the weapon for critical hits; 1 for other attacks</summary>
    [FieldOffset(0x12C)]
    [Source("E70350 takes EquipParamWeapon.criticalAtkRate when its caller asks for it, otherwise 1")]
    public float CriticalAttackRate;

    /// <summary>Dummy poly the hitbox starts at, or -1</summary>
    [FieldOffset(0x150)]
    [Source("5318D0 puts the first end of the shape at this dummy poly")]
    public int DummyPolyId1;

    /// <summary>Dummy poly the hitbox reaches to, or -1 for a ball around the first</summary>
    [FieldOffset(0x154)]
    [Source("5318D0 puts the other end of the capsule at this dummy poly and uses a ball when it is -1")]
    public int DummyPolyId2;

    /// <summary>Whether the hit starts a throw, as in AtkParam.throwFlag</summary>
    [FieldOffset(0x159)]
    [Source("E70350 copies AtkParam.throwFlag")]
    public byte ThrowFlag;

    /// <summary>How much the attack helps to get out of a throw</summary>
    [FieldOffset(0x17C)]
    [Source("6C2EB0 reads AtkParam.atkThrowEscape")]
    public float ThrowEscapePower;

    /// <summary>Poise taken from the target</summary>
    [FieldOffset(0x180)]
    [Source("6CE170 works it out from AtkParam.atkSuperArmor")]
    public float PoiseDamage;

    /// <summary>Damage to the downed state of an ally, which brings the ally back up</summary>
    [FieldOffset(0x188)]
    [Source("6CD530 works it out from AtkParam.reviveDamage")]
    public float ReviveDamage;

    /// <summary>
    /// Bit 0: IgnoresGuard. The attack cannot be guarded (E70350 copies AtkParam.disableGuard)<br/>
    /// Bit 1: IsStaminaDamageDisabled. The guard is tested with StaminaDamage, but no stamina is taken (E70350 copies AtkParam.disableStaminaAttack)<br/>
    /// Bit 5: IsOwnerOptional. The attack may exist without an attacking character (537010 refuses an attack without an owner unless it is set; 5395C0 sets it)<br/>
    /// </summary>
    [FieldOffset(0x198)]
    public byte Flags_198;
    public readonly bool IgnoresGuard => (Flags_198 >> 0 & 1) != 0;
    public readonly bool IsStaminaDamageDisabled => (Flags_198 >> 1 & 1) != 0;
    public readonly bool IsOwnerOptional => (Flags_198 >> 5 & 1) != 0;

    /// <summary>
    /// Bit 2: ChecksDoors. Before a hit counts it is checked whether the target is behind a door (E70350 copies AtkParam.isCheckDoorPenetration)<br/>
    /// Bit 4: IsParryDisabled. The attack cannot be parried (E70350 copies AtkParam.isDisableParry)<br/>
    /// Bit 7: DamagesBushes. The attack breaks assets that only break from bush damage (E70350 sets it when AtkParam.isEnableCalcDamageForBushesObj is not 0)<br/>
    /// </summary>
    [FieldOffset(0x199)]
    public byte Flags_199;
    public readonly bool ChecksDoors => (Flags_199 >> 2 & 1) != 0;
    public readonly bool IsParryDisabled => (Flags_199 >> 4 & 1) != 0;
    public readonly bool DamagesBushes => (Flags_199 >> 7 & 1) != 0;

    /// <summary>AiSoundParam row of the noise the AI hears on a hit</summary>
    [FieldOffset(0x19C)]
    [Source("E70350 copies AtkParam.HitAiSoundId")]
    public int HitAiSoundId;

    /// <summary>Factor for the status build-up of all SpEffects of the attack</summary>
    [FieldOffset(0x1C0)]
    [Source("E70350 stores AtkParam.statusAilmentAtkPowerCorrectRate divided by 100")]
    public float AilmentRate;

    /// <summary>Extra factor for the status build-up of the AtkParam row's own SpEffects</summary>
    [FieldOffset(0x1C4)]
    [Source("E70350 stores AtkParam.statusAilmentAtkPowerCorrectRate_byPoint divided by 100")]
    public float AtkParamAilmentRate;

    /// <summary>Factor for how much of the lost HP the target can win back by attacking</summary>
    [FieldOffset(0x1CC)]
    [Source("E70350 copies AtkParam.regainableHpRateScale")]
    public float RegainableHpRate;

    /// <summary>Factor for how long the target can win that HP back</summary>
    [FieldOffset(0x1D0)]
    [Source("E70350 copies AtkParam.regainableTimeScale")]
    public float RegainableTimeRate;

    /// <summary>HP the attacker can win back with this hit</summary>
    [FieldOffset(0x1D4)]
    [Source("E70350 adds AtkParam.atkRegainHp and the scaled EquipParamWeapon.wepRegainHp")]
    public float RegainHp;

    /// <summary>Hits with the same ID of 0 or more count as one attack for the HP to win back; -1 for none</summary>
    [FieldOffset(0x1D8)]
    [Source("E70350 copies AtkParam.regainableSlotId")]
    public sbyte RegainableSlotId;

    /// <summary>Where a guard is measured from: 0 the attacker, 1 the point that was hit</summary>
    [FieldOffset(0x1DA)]
    [Source("E70350 copies AtkParam.guardRangeType")]
    public byte GuardRangeType;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x280)]
    public ulong Unk_280;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x288)]
    public ulong Unk_288;

    /// <summary>What this attack has hit already</summary>
    [FieldOffset(0x2C8)]
    [Source("functions 537010 and 534410 share the record and count its users, 531000 gives it back")]
    public DmgHitRecord* HitRecord;

    /// <summary>A second record of what was hit, kept beside HitRecord</summary>
    [FieldOffset(0x2D0)]
    [Source("function 537010 shares it from the linked attack like HitRecord, 531000 gives it back")]
    public DmgHitRecord* SecondHitRecord;

    /// <summary>Priority record shared by attacks that belong together</summary>
    [FieldOffset(0x2D8)]
    [Source("function 534390 stores it and counts its users, 531000 gives it back with 52DBF0")]
    public nint PriorityRecord;

    /// <summary>Handle of the second attack of the same bullet, or -1</summary>
    [FieldOffset(0x2E4)]
    [Source("538970 makes two attacks for a bullet whose param has a second radius (8Ch) and stores in each the handle of the other")]
    public uint PairedAttackHandle;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x2E8)]
    public nint DLNonCopyable;

    /// <summary>Attack this one belongs to</summary>
    [FieldOffset(0x318)]
    [Source("5312A0 stores it when it hangs the attack below another")]
    public DmgAttack* Parent;

    /// <summary>Next attack that belongs to the same parent</summary>
    [FieldOffset(0x320)]
    [Source("function 534390 walks the child attacks through it")]
    public DmgAttack* NextSibling;

    /// <summary>First of the attacks that belong to this one</summary>
    [FieldOffset(0x328)]
    [Source("function 534390 hands the priority record on to each attack in this list")]
    public DmgAttack* FirstChild;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x340)]
    public ulong Unk_340;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x348)]
    public nint DLNonCopyable_348;

    /// <summary>Next attack in the active list or the free list</summary>
    [FieldOffset(0x380)]
    [Source("functions 539B20 and 538470 walk both lists through it")]
    public DmgAttack* Next;
}
