using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::PlayerStatusCalculator. Works out the numbers shown on the status page from a player's data and effects</summary>
[GameClass("CS::PlayerStatusCalculator", Vtable = 0x2AB3BB0, Size = 0xF8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF8)]
public unsafe struct PlayerStatusCalculator
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Current HP.</summary>
    [FieldOffset(0x8)]
    [Source("7CC9B0 copies PlayerGameData Hp; status page 7C96D0 shows it")]
    public int Hp;

    /// <summary>Maximum HP.</summary>
    [FieldOffset(0xC)]
    [Source("7CC9B0 copies PlayerGameData MaxHp")]
    public int MaxHp;

    /// <summary>Current FP.</summary>
    [FieldOffset(0x10)]
    [Source("7CC9B0 copies PlayerGameData Fp")]
    public int Fp;

    /// <summary>Maximum FP.</summary>
    [FieldOffset(0x14)]
    [Source("7CC9B0 copies PlayerGameData MaxFp")]
    public int MaxFp;

    /// <summary>Maximum stamina.</summary>
    [FieldOffset(0x18)]
    [Source("7CC9B0 copies PlayerGameData MaxStamina")]
    public int MaxStamina;

    /// <summary>Weight of everything equipped.</summary>
    [FieldOffset(0x1C)]
    [Source("247B80 adds up the weights of armor, weapons and talismans")]
    public float EquipLoad;

    /// <summary>Most weight the player can carry.</summary>
    [FieldOffset(0x20)]
    [Source("copied from PlayerGameData, where the Endurance graph 220 times the SpEffect rate is stored")]
    public float MaxEquipLoad;

    /// <summary>How heavy the load is: 0 and 1 light, 2 medium, 3 heavy, 4 overloaded.</summary>
    [FieldOffset(0x24)]
    [Source("68D930 divides the two loads and compares with 0.3, 0.7 and 1.0")]
    public int EquipLoadLevel;

    /// <summary>Most weight of all items together. The status page doesn't show it.</summary>
    [FieldOffset(0x2C)]
    [Source("copied from PlayerGameData, 68E340 gives 10000 times the SpEffect rate for all items")]
    public float MaxItemWeight;

    /// <summary>Poise.</summary>
    [FieldOffset(0x30)]
    [Source("68A060 adds up EquipParamProtector.toughnessCorrectRate")]
    public float Poise;

    /// <summary>Item discovery.</summary>
    [FieldOffset(0x34)]
    [Source("6877E0, 100 times the Arcane graph value and the SpEffect rates")]
    public float ItemDiscovery;

    /// <summary>Vigor with effects.</summary>
    [FieldOffset(0x38)]
    [Source("688 family of getters, base stat plus effects, at most 99")]
    public int Vigor;

    /// <summary>Mind with effects.</summary>
    [FieldOffset(0x3C)]
    [Source("same as Vigor")]
    public int Mind;

    /// <summary>Endurance with effects.</summary>
    [FieldOffset(0x40)]
    [Source("same as Vigor")]
    public int Endurance;

    /// <summary>Vitality with effects; not used by the retail game.</summary>
    [FieldOffset(0x44)]
    [Source("same as Vigor")]
    public int Vitality;

    /// <summary>Strength with effects.</summary>
    [FieldOffset(0x48)]
    [Source("same as Vigor")]
    public int Strength;

    /// <summary>Dexterity with effects.</summary>
    [FieldOffset(0x4C)]
    [Source("same as Vigor")]
    public int Dexterity;

    /// <summary>Intelligence with effects.</summary>
    [FieldOffset(0x50)]
    [Source("same as Vigor")]
    public int Intelligence;

    /// <summary>Faith with effects.</summary>
    [FieldOffset(0x54)]
    [Source("same as Vigor")]
    public int Faith;

    /// <summary>Arcane with effects.</summary>
    [FieldOffset(0x58)]
    [Source("same as Vigor")]
    public int Arcane;

    /// <summary>Attack power of the first left hand weapon, -1 for none.</summary>
    [FieldOffset(0x5C)]
    [Source("7CC140 with weapon slot 0")]
    public int LeftWeapon1Attack;

    /// <summary>Attack power of the second left hand weapon, -1 for none.</summary>
    [FieldOffset(0x60)]
    [Source("7CC140 with weapon slot 2")]
    public int LeftWeapon2Attack;

    /// <summary>Attack power of the third left hand weapon, -1 for none.</summary>
    [FieldOffset(0x64)]
    [Source("7CC140 with weapon slot 4")]
    public int LeftWeapon3Attack;

    /// <summary>Attack power of the first right hand weapon, -1 for none.</summary>
    [FieldOffset(0x68)]
    [Source("7CC140 with weapon slot 1")]
    public int RightWeapon1Attack;

    /// <summary>Attack power of the second right hand weapon, -1 for none.</summary>
    [FieldOffset(0x6C)]
    [Source("7CC140 with weapon slot 3")]
    public int RightWeapon2Attack;

    /// <summary>Attack power of the third right hand weapon, -1 for none.</summary>
    [FieldOffset(0x70)]
    [Source("7CC140 with weapon slot 5")]
    public int RightWeapon3Attack;

    /// <summary>Defense against physical damage.</summary>
    [FieldOffset(0x74)]
    [Source("7CC340 with type 3")]
    public int PhysicalDefense;

    /// <summary>Defense against slash damage.</summary>
    [FieldOffset(0x78)]
    [Source("7CC340 with type 0, 688D60 then reads defenseSlash")]
    public int SlashDefense;

    /// <summary>Defense against strike damage.</summary>
    [FieldOffset(0x7C)]
    [Source("7CC340 with type 1, 688D60 then reads defenseBlow")]
    public int StrikeDefense;

    /// <summary>Defense against pierce damage.</summary>
    [FieldOffset(0x80)]
    [Source("7CC340 with type 2, 688D60 then reads defenseThrust")]
    public int PierceDefense;

    /// <summary>Defense against magic damage.</summary>
    [FieldOffset(0x84)]
    [Source("688D60 reads defenseMagic")]
    public int MagicDefense;

    /// <summary>Defense against fire damage.</summary>
    [FieldOffset(0x88)]
    [Source("688D60 reads defenseFire")]
    public int FireDefense;

    /// <summary>Defense against lightning damage.</summary>
    [FieldOffset(0x8C)]
    [Source("688D60 reads defenseThunder")]
    public int LightningDefense;

    /// <summary>Defense against holy damage.</summary>
    [FieldOffset(0x90)]
    [Source("688D60 reads defenseDark")]
    public int HolyDefense;

    /// <summary>Damage negation for physical damage, in percent.</summary>
    [FieldOffset(0x94)]
    [Source("7CC610, 68B1C0 then reads neutralDamageCutRate")]
    public float PhysicalNegation;

    /// <summary>Damage negation for slash damage, in percent.</summary>
    [FieldOffset(0x98)]
    [Source("68B1C0 reads slashDamageCutRate")]
    public float SlashNegation;

    /// <summary>Damage negation for strike damage, in percent.</summary>
    [FieldOffset(0x9C)]
    [Source("68B1C0 reads blowDamageCutRate")]
    public float StrikeNegation;

    /// <summary>Damage negation for pierce damage, in percent.</summary>
    [FieldOffset(0xA0)]
    [Source("68B1C0 reads thrustDamageCutRate")]
    public float PierceNegation;

    /// <summary>Damage negation for magic damage, in percent.</summary>
    [FieldOffset(0xA4)]
    [Source("68B1C0 reads magicDamageCutRate")]
    public float MagicNegation;

    /// <summary>Damage negation for fire damage, in percent.</summary>
    [FieldOffset(0xA8)]
    [Source("68B1C0 reads fireDamageCutRate")]
    public float FireNegation;

    /// <summary>Damage negation for lightning damage, in percent.</summary>
    [FieldOffset(0xAC)]
    [Source("68B1C0 reads thunderDamageCutRate")]
    public float LightningNegation;

    /// <summary>Damage negation for holy damage, in percent.</summary>
    [FieldOffset(0xB0)]
    [Source("68B1C0 reads darkDamageCutRate")]
    public float HolyNegation;

    /// <summary>Resistance to hemorrhage.</summary>
    [FieldOffset(0xB4)]
    [Source("7CC7E0 with ailment 2")]
    public int BleedResistance;

    /// <summary>Resistance to poison.</summary>
    [FieldOffset(0xB8)]
    [Source("7CC7E0 with ailment 0")]
    public int PoisonResistance;

    /// <summary>Resistance to frostbite.</summary>
    [FieldOffset(0xBC)]
    [Source("7CC7E0 with ailment 4")]
    public int FrostResistance;

    /// <summary>Resistance to death blight.</summary>
    [FieldOffset(0xC0)]
    [Source("7CC7E0 with ailment 3")]
    public int DeathBlightResistance;

    /// <summary>Resistance to scarlet rot.</summary>
    [FieldOffset(0xC4)]
    [Source("7CC7E0 with ailment 1")]
    public int ScarletRotResistance;

    /// <summary>Resistance to sleep.</summary>
    [FieldOffset(0xC8)]
    [Source("7CC7E0 with ailment 5")]
    public int SleepResistance;

    /// <summary>Resistance to madness.</summary>
    [FieldOffset(0xCC)]
    [Source("7CC7E0 with ailment 6")]
    public int MadnessResistance;

    /// <summary>Part of the hemorrhage resistance that comes from armor.</summary>
    [FieldOffset(0xD0)]
    [Source("7CC700 with ailment 2, 68B4E0 adds up the armor only")]
    public int ArmorBleedResistance;

    /// <summary>Part of the poison resistance that comes from armor.</summary>
    [FieldOffset(0xD4)]
    [Source("7CC700 with ailment 0")]
    public int ArmorPoisonResistance;

    /// <summary>Part of the frostbite resistance that comes from armor.</summary>
    [FieldOffset(0xD8)]
    [Source("7CC700 with ailment 4")]
    public int ArmorFrostResistance;

    /// <summary>Part of the death blight resistance that comes from armor.</summary>
    [FieldOffset(0xDC)]
    [Source("7CC700 with ailment 3")]
    public int ArmorDeathBlightResistance;

    /// <summary>Part of the scarlet rot resistance that comes from armor.</summary>
    [FieldOffset(0xE0)]
    [Source("7CC700 with ailment 1")]
    public int ArmorScarletRotResistance;

    /// <summary>Part of the sleep resistance that comes from armor.</summary>
    [FieldOffset(0xE4)]
    [Source("7CC700 with ailment 5")]
    public int ArmorSleepResistance;

    /// <summary>Part of the madness resistance that comes from armor.</summary>
    [FieldOffset(0xE8)]
    [Source("7CC700 with ailment 6")]
    public int ArmorMadnessResistance;

    /// <summary>Memory slots for spells.</summary>
    [FieldOffset(0xEC)]
    [Source("250580, at most 14")]
    public int MagicSlots;

    /// <summary>Runes held.</summary>
    [FieldOffset(0xF0)]
    [Source("7CC9B0 copies PlayerGameData Runes")]
    public int Runes;

    /// <summary>The numbers are filled in.</summary>
    [FieldOffset(0xF4)]
    [Source("7CC970 sets it after the numbers are worked out, 7CC0D0 clears it with them")]
    public bool IsCalculated;
}
