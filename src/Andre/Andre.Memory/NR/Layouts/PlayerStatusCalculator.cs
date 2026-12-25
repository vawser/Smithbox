using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::PlayerStatusCalculator. Works out the numbers shown on the status page from a player's data and effects</summary>
[GameClass("CS::PlayerStatusCalculator", Vtable = 0x2C3F068, Size = 0x148)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x148)]
public unsafe struct PlayerStatusCalculator
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Current HP.</summary>
    [FieldOffset(0x8)]
    [Source("830460 copies PlayerGameData Hp; status page 827FA0 shows it")]
    public int Hp;

    /// <summary>Maximum HP.</summary>
    [FieldOffset(0xC)]
    [Source("830460, PlayerGameData MaxHp or 6C90E0")]
    public int MaxHp;

    /// <summary>Current FP.</summary>
    [FieldOffset(0x10)]
    [Source("830460 copies PlayerGameData Fp")]
    public int Fp;

    /// <summary>Maximum FP.</summary>
    [FieldOffset(0x14)]
    [Source("830460, PlayerGameData MaxFp or 6C9180")]
    public int MaxFp;

    /// <summary>Maximum stamina.</summary>
    [FieldOffset(0x18)]
    [Source("830460, PlayerGameData MaxStamina or 6C9290")]
    public int MaxStamina;

    /// <summary>Weight of everything equipped.</summary>
    [FieldOffset(0x1C)]
    [Source("1F21D0 adds up the weights of armor, weapons and talismans")]
    public float EquipLoad;

    /// <summary>Most weight the player can carry.</summary>
    [FieldOffset(0x20)]
    [Source("830460 copies PlayerGameData MaxEquipLoad")]
    public float MaxEquipLoad;

    /// <summary>How heavy the load is: 0 and 1 light, 2 medium, 3 heavy, 4 overloaded.</summary>
    [FieldOffset(0x24)]
    [Source("6CF6A0 compares the share of the two loads with 0.3, 0.7 and 1")]
    public int EquipLoadLevel;

    /// <summary>Most weight of all items together. The status page doesn't show it.</summary>
    [FieldOffset(0x2C)]
    [Source("830460 copies PlayerGameData MaxItemWeight")]
    public float MaxItemWeight;

    /// <summary>Poise.</summary>
    [FieldOffset(0x30)]
    [Source("6CBDD0 reads EquipParamProtector.toughnessCorrectRate")]
    public float Poise;

    /// <summary>Item discovery.</summary>
    [FieldOffset(0x34)]
    [Source("6C7E40")]
    public float ItemDiscovery;

    /// <summary>Vigor with effects.</summary>
    [FieldOffset(0x38)]
    [Source("830460 copies EffectiveVigor")]
    public int Vigor;

    /// <summary>Mind with effects.</summary>
    [FieldOffset(0x3C)]
    [Source("same as Vigor")]
    public int Mind;

    /// <summary>Endurance with effects.</summary>
    [FieldOffset(0x40)]
    [Source("same as Vigor")]
    public int Endurance;

    /// <summary>Strength with effects.</summary>
    [FieldOffset(0x44)]
    [Source("same as Vigor")]
    public int Strength;

    /// <summary>Dexterity with effects.</summary>
    [FieldOffset(0x48)]
    [Source("same as Vigor")]
    public int Dexterity;

    /// <summary>Intelligence with effects.</summary>
    [FieldOffset(0x4C)]
    [Source("same as Vigor")]
    public int Intelligence;

    /// <summary>Faith with effects.</summary>
    [FieldOffset(0x50)]
    [Source("same as Vigor")]
    public int Faith;

    /// <summary>Arcane with effects.</summary>
    [FieldOffset(0x54)]
    [Source("same as Vigor")]
    public int Arcane;

    /// <summary>Attack power of the first left hand weapon.</summary>
    [FieldOffset(0x58)]
    [Source("82F500 with weapon slot 0")]
    public int LeftWeapon1Attack;

    /// <summary>Attack power of the second left hand weapon.</summary>
    [FieldOffset(0x5C)]
    [Source("82F500 with weapon slot 2")]
    public int LeftWeapon2Attack;

    /// <summary>Attack power of the third left hand weapon.</summary>
    [FieldOffset(0x60)]
    [Source("82F500 with weapon slot 4")]
    public int LeftWeapon3Attack;

    /// <summary>Attack power of the first right hand weapon.</summary>
    [FieldOffset(0x64)]
    [Source("82F500 with weapon slot 1")]
    public int RightWeapon1Attack;

    /// <summary>Attack power of the second right hand weapon.</summary>
    [FieldOffset(0x68)]
    [Source("82F500 with weapon slot 3")]
    public int RightWeapon2Attack;

    /// <summary>Attack power of the third right hand weapon.</summary>
    [FieldOffset(0x6C)]
    [Source("82F500 with weapon slot 5")]
    public int RightWeapon3Attack;

    /// <summary>Attack power of the first spell of the first left hand weapon, -1 for none.</summary>
    [FieldOffset(0x70)]
    [Source("82F920 with mode 0 and slot 0: for staves the attack power of the weapon's first spell")]
    public int LeftWeapon1SpellAttack;

    /// <summary>Same for the second left hand weapon.</summary>
    [FieldOffset(0x74)]
    [Source("82F920, mode 0, slot 2")]
    public int LeftWeapon2SpellAttack;

    /// <summary>Same for the third left hand weapon.</summary>
    [FieldOffset(0x78)]
    [Source("82F920, mode 0, slot 4")]
    public int LeftWeapon3SpellAttack;

    /// <summary>Same for the first right hand weapon.</summary>
    [FieldOffset(0x7C)]
    [Source("82F920, mode 0, slot 1")]
    public int RightWeapon1SpellAttack;

    /// <summary>Same for the second right hand weapon.</summary>
    [FieldOffset(0x80)]
    [Source("82F920, mode 0, slot 3")]
    public int RightWeapon2SpellAttack;

    /// <summary>Same for the third right hand weapon.</summary>
    [FieldOffset(0x84)]
    [Source("82F920, mode 0, slot 5")]
    public int RightWeapon3SpellAttack;

    /// <summary>Attack power of the second spell of the first left hand weapon, -1 for none.</summary>
    [FieldOffset(0x88)]
    [Source("82F920 with mode 1 and slot 0")]
    public int LeftWeapon1SpellAttack2;

    /// <summary>Same for the second left hand weapon.</summary>
    [FieldOffset(0x8C)]
    [Source("82F920, mode 1, slot 2")]
    public int LeftWeapon2SpellAttack2;

    /// <summary>Same for the third left hand weapon.</summary>
    [FieldOffset(0x90)]
    [Source("82F920, mode 1, slot 4")]
    public int LeftWeapon3SpellAttack2;

    /// <summary>Same for the first right hand weapon.</summary>
    [FieldOffset(0x94)]
    [Source("82F920, mode 1, slot 1")]
    public int RightWeapon1SpellAttack2;

    /// <summary>Same for the second right hand weapon.</summary>
    [FieldOffset(0x98)]
    [Source("82F920, mode 1, slot 3")]
    public int RightWeapon2SpellAttack2;

    /// <summary>Same for the third right hand weapon.</summary>
    [FieldOffset(0x9C)]
    [Source("82F920, mode 1, slot 5")]
    public int RightWeapon3SpellAttack2;

    /// <summary>Defense against physical damage.</summary>
    [FieldOffset(0xA0)]
    [Source("830460")]
    public int PhysicalDefense;

    /// <summary>Defense against slash damage.</summary>
    [FieldOffset(0xA4)]
    [Source("830460")]
    public int SlashDefense;

    /// <summary>Defense against strike damage.</summary>
    [FieldOffset(0xA8)]
    [Source("830460")]
    public int StrikeDefense;

    /// <summary>Defense against pierce damage.</summary>
    [FieldOffset(0xAC)]
    [Source("830460")]
    public int PierceDefense;

    /// <summary>Defense against magic damage.</summary>
    [FieldOffset(0xB0)]
    [Source("830460")]
    public int MagicDefense;

    /// <summary>Defense against fire damage.</summary>
    [FieldOffset(0xB4)]
    [Source("830460")]
    public int FireDefense;

    /// <summary>Defense against lightning damage.</summary>
    [FieldOffset(0xB8)]
    [Source("830460")]
    public int LightningDefense;

    /// <summary>Defense against holy damage.</summary>
    [FieldOffset(0xBC)]
    [Source("830460")]
    public int HolyDefense;

    /// <summary>Damage negation for physical damage, in percent.</summary>
    [FieldOffset(0xC0)]
    [Source("830460, same order as the defenses")]
    public float PhysicalNegation;

    /// <summary>Damage negation for slash damage, in percent.</summary>
    [FieldOffset(0xC4)]
    [Source("830460")]
    public float SlashNegation;

    /// <summary>Damage negation for strike damage, in percent.</summary>
    [FieldOffset(0xC8)]
    [Source("830460")]
    public float StrikeNegation;

    /// <summary>Damage negation for pierce damage, in percent.</summary>
    [FieldOffset(0xCC)]
    [Source("830460")]
    public float PierceNegation;

    /// <summary>Damage negation for magic damage, in percent.</summary>
    [FieldOffset(0xD0)]
    [Source("830460")]
    public float MagicNegation;

    /// <summary>Damage negation for fire damage, in percent.</summary>
    [FieldOffset(0xD4)]
    [Source("830460")]
    public float FireNegation;

    /// <summary>Damage negation for lightning damage, in percent.</summary>
    [FieldOffset(0xD8)]
    [Source("830460")]
    public float LightningNegation;

    /// <summary>Damage negation for holy damage, in percent.</summary>
    [FieldOffset(0xDC)]
    [Source("830460")]
    public float HolyNegation;

    /// <summary>Resistance to hemorrhage.</summary>
    [FieldOffset(0xE0)]
    [Source("830460 with ailment 2")]
    public int BleedResistance;

    /// <summary>Resistance to poison.</summary>
    [FieldOffset(0xE4)]
    [Source("830460 with ailment 0")]
    public int PoisonResistance;

    /// <summary>Resistance to frostbite.</summary>
    [FieldOffset(0xE8)]
    [Source("830460 with ailment 4")]
    public int FrostResistance;

    /// <summary>Resistance to death blight.</summary>
    [FieldOffset(0xEC)]
    [Source("830460 with ailment 3")]
    public int DeathBlightResistance;

    /// <summary>Resistance to scarlet rot.</summary>
    [FieldOffset(0xF0)]
    [Source("830460 with ailment 1")]
    public int ScarletRotResistance;

    /// <summary>Resistance to sleep.</summary>
    [FieldOffset(0xF4)]
    [Source("830460 with ailment 5")]
    public int SleepResistance;

    /// <summary>Resistance to madness.</summary>
    [FieldOffset(0xF8)]
    [Source("830460 with ailment 6")]
    public int MadnessResistance;

    /// <summary>Part of the hemorrhage resistance that comes from armor.</summary>
    [FieldOffset(0xFC)]
    [Source("6CD260 with ailment 2")]
    public int ArmorBleedResistance;

    /// <summary>Part of the poison resistance that comes from armor.</summary>
    [FieldOffset(0x100)]
    [Source("6CD260 with ailment 0")]
    public int ArmorPoisonResistance;

    /// <summary>Part of the frostbite resistance that comes from armor.</summary>
    [FieldOffset(0x104)]
    [Source("6CD260 with ailment 4")]
    public int ArmorFrostResistance;

    /// <summary>Part of the death blight resistance that comes from armor.</summary>
    [FieldOffset(0x108)]
    [Source("6CD260 with ailment 3")]
    public int ArmorDeathBlightResistance;

    /// <summary>Part of the scarlet rot resistance that comes from armor.</summary>
    [FieldOffset(0x10C)]
    [Source("6CD260 with ailment 1")]
    public int ArmorScarletRotResistance;

    /// <summary>Part of the sleep resistance that comes from armor.</summary>
    [FieldOffset(0x110)]
    [Source("6CD260 with ailment 5")]
    public int ArmorSleepResistance;

    /// <summary>Part of the madness resistance that comes from armor.</summary>
    [FieldOffset(0x114)]
    [Source("6CD260 with ailment 6")]
    public int ArmorMadnessResistance;

    /// <summary>Memory slots for spells. Always 0.</summary>
    [FieldOffset(0x118)]
    [Source("830460 always stores 0")]
    public int MagicSlots;

    /// <summary>Runes held.</summary>
    [FieldOffset(0x11C)]
    [Source("830460 copies PlayerGameData Runes")]
    public int Runes;

    [FieldOffset(0x120)]
    [Source("first member of the vector at 128")]
    public nint PermanentBuffsAllocator;

    /// <summary>List of the player's permanent buffs, 44 bytes each.</summary>
    [FieldOffset(0x128)]
    [Source("830EA0 fills it from the player's effects (50A660)")]
    public nint PermanentBuffsBegin;

    [FieldOffset(0x130)]
    [Source("end of the same vector")]
    public nint PermanentBuffsEnd;

    [FieldOffset(0x138)]
    [Source("vector end of storage")]
    public nint PermanentBuffsCapacityEnd;

    /// <summary>Groups of numbers that are filled in, one bit each.</summary>
    [FieldOffset(0x140)]
    [Source("830300 works out only the parts whose bits are missing and adds them; the pages ask for FFFh")]
    public uint CalculatedPartBits;

    /// <summary>The numbers come from the player's data instead of being worked out.</summary>
    [FieldOffset(0x144)]
    [Source("830460 takes maximum HP, attack powers and others from PlayerGameData while it is set")]
    public bool UseStoredNumbers;
}
