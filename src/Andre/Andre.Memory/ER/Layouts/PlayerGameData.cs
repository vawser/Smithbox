using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::PlayerGameData. Data of one player: stats, runes, name, equipment, inventory, face.</summary>
[GameClass("CS::PlayerGameData", Vtable = 0x29EAFA8, Size = 0xAF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xAF0)]
public unsafe struct PlayerGameData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>ID of the player, -1 for none; 10000000 to 10000039 for the NPC player slots.</summary>
    [FieldOffset(0x8)]
    [Source("constructor argument, saved; NPC player slots set it to 10000000 plus the slot number; set to -1 when a net player slot is freed")]
    public int PlayerId;

    /// <summary>HP the character is loaded with.</summary>
    [FieldOffset(0x10)]
    [Source("written on spawn from the maximum; saved")]
    public int Hp;

    /// <summary>Maximum HP.</summary>
    [FieldOffset(0x14)]
    [Source("copied from the base value when a class is applied; Hp is filled from it")]
    public int MaxHp;

    /// <summary>Maximum HP from the stats alone.</summary>
    [FieldOffset(0x18)]
    [Source("result of the maximum HP calculation from the stats")]
    public int BaseMaxHp;

    /// <summary>FP the character is loaded with.</summary>
    [FieldOffset(0x1C)]
    [Source("written on spawn from the maximum; saved")]
    public int Fp;

    /// <summary>Maximum FP.</summary>
    [FieldOffset(0x20)]
    [Source("copied from the base value when a class is applied; Fp is filled from it")]
    public int MaxFp;

    /// <summary>Maximum FP from the stats alone.</summary>
    [FieldOffset(0x24)]
    [Source("result of the maximum FP calculation from the stats")]
    public int BaseMaxFp;

    /// <summary>Stamina the character is loaded with.</summary>
    [FieldOffset(0x2C)]
    [Source("written with Hp and Fp; saved")]
    public int Stamina;

    /// <summary>Maximum stamina.</summary>
    [FieldOffset(0x30)]
    [Source("copied from the base value when a class is applied")]
    public int MaxStamina;

    /// <summary>Maximum stamina from the stats alone.</summary>
    [FieldOffset(0x34)]
    [Source("result of the maximum stamina calculation from the stats")]
    public int BaseMaxStamina;

    [FieldOffset(0x3C)]
    [Source("base stat, read when the effective stats are computed")]
    public int Vigor;

    [FieldOffset(0x40)]
    [Source("base stat, read when the effective stats are computed")]
    public int Mind;

    [FieldOffset(0x44)]
    [Source("base stat, read when the effective stats are computed")]
    public int Endurance;

    [FieldOffset(0x48)]
    [Source("base stat, read when the effective stats are computed")]
    public int Strength;

    [FieldOffset(0x4C)]
    [Source("base stat, read when the effective stats are computed")]
    public int Dexterity;

    [FieldOffset(0x50)]
    [Source("base stat, read when the effective stats are computed")]
    public int Intelligence;

    [FieldOffset(0x54)]
    [Source("base stat, read when the effective stats are computed")]
    public int Faith;

    [FieldOffset(0x58)]
    [Source("base stat, read when the effective stats are computed")]
    public int Arcane;

    /// <summary>Starting value of Humanity; not used by the retail game.</summary>
    [FieldOffset(0x5C)]
    [Source("CharaInitParam.baseHeroPoint is written here with the other base stats")]
    public int BaseHumanity;

    [FieldOffset(0x60)]
    [Source("state machine player stat getter")]
    public int Humanity;

    [FieldOffset(0x64)]
    [Source("base stat, read when the effective stats are computed")]
    public int Vitality;

    [FieldOffset(0x68)]
    [Source("state machine player stat getter")]
    public int Level;

    [FieldOffset(0x6C)]
    [Source("state machine player stat getter")]
    public int Runes;

    [FieldOffset(0x70)]
    [Source("state machine player stat getter")]
    public int TotalRunes;

    /// <summary>Remaining gauge of the 7 status ailments kept over a load, -1 for full.</summary>
    [FieldOffset(0x78)]
    [Source("state trace of the player's status ailment slots; -1 when a class is applied; saved")]
    public fixed int StatusBuildup[7];

    /// <summary>Runes earned from bosses that are still to be paid out.</summary>
    [FieldOffset(0x94)]
    [Source("GameAreaParam trace: rune rewards are added here before they are paid out")]
    public int RuneMemory;

    /// <summary>Kind of player: host, white phantom, invader and so on.</summary>
    [FieldOffset(0x98)]
    [Source("read by every \"what kind of player is this\" check, -1 or 0 to 22; restored by the return routine")]
    public int CharacterType;

    /// <summary>Name of the character.</summary>
    [FieldOffset(0x9C)]
    [Source("wide string of 16 letters and an end mark, set from the character menu")]
    public fixed ushort CharacterName[17];

    [FieldOffset(0xBE)]
    [Source("state machine player stat getter")]
    public byte Gender;

    /// <summary>Starting class of the character.</summary>
    [FieldOffset(0xBF)]
    [Source("last two digits of the CharaInitParam ID of the class; checked against the save")]
    public byte StartingClass;

    /// <summary>Covenant of the player; not used by the retail game.</summary>
    [FieldOffset(0xC0)]
    [Source("CharaInitParam.vowType; passed to the RoleParam lookup as the vow")]
    public byte Covenant;

    /// <summary>Voice of the character.</summary>
    [FieldOffset(0xC2)]
    [Source("CharaInitParam.voiceType")]
    public byte VoiceType;

    /// <summary>Number of Memory Stones the player has had.</summary>
    [FieldOffset(0xC5)]
    [Source("raised to the number of goods 10030 in the inventory by the inventory load; never lowered there")]
    public byte MemoryStoneCount;

    /// <summary>Talisman slots gained from Talisman Pouches, on top of the base number.</summary>
    [FieldOffset(0xC6)]
    [Source("added to PlayerCommonParam.baseAccSlotNum, sum capped at 4; raised to the number of goods 10040 owned")]
    public byte ExtraTalismanSlots;

    [FieldOffset(0xDF)]
    [Source("state info trace")]
    public byte FurlcallingFingerRemedyActive;

    /// <summary>White cipher ring is on in the own world.</summary>
    [FieldOffset(0xE3)]
    [Source("A5EB50 sets it for a player in the own world; elsewhere CSNetManImp+B8 holds it")]
    public bool IsWhiteCipherRingActive;

    /// <summary>Blue cipher ring is on in the own world.</summary>
    [FieldOffset(0xE4)]
    [Source("A5E9E0 sets it for a player in the own world; elsewhere CSNetManImp+B8 holds it")]
    public bool IsBlueCipherRingActive;

    /// <summary>How the player joined the current world.</summary>
    [FieldOffset(0xE5)]
    [Source("written from the join role when the map starts; 14 selects the Yellow Monk flask rates")]
    public byte JoinType;

    /// <summary>Points that allow being invaded while alone.</summary>
    [FieldOffset(0xF4)]
    [Source("GameAreaParam soloBreakInPoint values are added, up to GameSystemCommonParam.soloBreakInMaxPoint")]
    public uint SoloInvasionPoints;

    /// <summary>Scadutree Blessing level.</summary>
    [FieldOffset(0xFC)]
    [Source("CharaInitParam.scadutreeBlessing")]
    public byte ScadutreeBlessing;

    /// <summary>Revered Spirit Ash Blessing level.</summary>
    [FieldOffset(0xFD)]
    [Source("CharaInitParam.reveredSpiritAshBlessing")]
    public byte SpiritAshBlessing;

    /// <summary>Number of curse-resisting items the player carries.</summary>
    [FieldOffset(0xFE)]
    [Source("written with the number of PlayerCommonParam.resistCurseItemId items owned; the player's effects are then refreshed")]
    public byte ResistCurseItemCount;

    [FieldOffset(0xFF)]
    [Source("state info trace")]
    public byte RuneArcActive;

    /// <summary>Crimson flask charges assigned to the player.</summary>
    [FieldOffset(0x101)]
    [Source("flask allocation menu and CharaInitParam.HpEstMax apply it")]
    public byte MaxHpFlasks;

    /// <summary>Cerulean flask charges assigned to the player.</summary>
    [FieldOffset(0x102)]
    [Source("flask allocation menu and CharaInitParam.MpEstMax apply it")]
    public byte MaxFpFlasks;

    [FieldOffset(0x109)]
    [Source("set when TotalRunes equals its limit")]
    public bool IsTotalRunesCapped;

    /// <summary>HP kept while the player is in another world.</summary>
    [FieldOffset(0x110)]
    [Source("taken with the world return state, put back on return")]
    public int StoredHp;

    /// <summary>FP kept while the player is in another world.</summary>
    [FieldOffset(0x114)]
    [Source("taken with the world return state, put back on return")]
    public int StoredFp;

    /// <summary>Multiplayer password, 8 letters and an end mark.</summary>
    [FieldOffset(0x118)]
    [Source("wide string set by the multiplayer settings; a change resets the player's signs")]
    public fixed ushort MultiplayPassword[9];

    /// <summary>Five group passwords of 8 letters and an end mark each.</summary>
    [FieldOffset(0x12A)]
    [Source("the setter takes an index 0 to 4 and copies 8 letters")]
    public fixed ushort GroupPasswords[45];

    /// <summary>Crimson flask charges kept while the player is in another world.</summary>
    [FieldOffset(0x184)]
    [Source("taken with StoredHp")]
    public byte StoredHpFlasks;

    /// <summary>Cerulean flask charges kept while the player is in another world.</summary>
    [FieldOffset(0x185)]
    [Source("taken with StoredHp")]
    public byte StoredFpFlasks;

    [FieldOffset(0x288)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveVigor;

    [FieldOffset(0x28C)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveMind;

    [FieldOffset(0x290)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveEndurance;

    [FieldOffset(0x294)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveVitality;

    [FieldOffset(0x298)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveStrength;

    [FieldOffset(0x29C)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveDexterity;

    [FieldOffset(0x2A0)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveIntelligence;

    [FieldOffset(0x2A4)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveFaith;

    [FieldOffset(0x2A8)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveArcane;

    [FieldOffset(0x2B0)]
    public EquipGameData EquipGameData;

    [FieldOffset(0x760)]
    public FaceData FaceData;

    /// <summary>Items in the storage box at a grace.</summary>
    [FieldOffset(0x8D0)]
    [Source("the state trace of item counting reads the inventory first and this second")]
    public EquipInventoryData* StorageBox;

    [FieldOffset(0x8D8)]
    [Source("class name of the object created here")]
    public GestureGameData* GestureGameData;

    /// <summary>
    /// Saved state of the mount.<br/>
    /// Points to a CS::CSRideGameData<br/>
    /// </summary>
    [FieldOffset(0x8E0)]
    [Source("class name of the object created here")]
    public nint RideGameData;

    [FieldOffset(0x8E8)]
    public ulong Unk_8E8;

    /// <summary>True for the player's own data, false for net and NPC players.</summary>
    [FieldOffset(0x8F0)]
    [Source("the constructor is given 1 only for the player's own data")]
    public bool IsLocalPlayer;

    [FieldOffset(0x8F8)]
    public ulong Unk_8F8;

    /// <summary>Share of the crimson flask charges that may be used in this world.</summary>
    [FieldOffset(0x924)]
    [Source("PlayerCommonParam Yellow Monk flask allocation rate; charges are MaxHpFlasks x rate + offset")]
    public float HpFlaskRate;

    /// <summary>Charges added after HpFlaskRate.</summary>
    [FieldOffset(0x928)]
    [Source("PlayerCommonParam Yellow Monk flask allocation offset")]
    public int HpFlaskOffset;

    /// <summary>Share of the cerulean flask charges that may be used in this world.</summary>
    [FieldOffset(0x92C)]
    [Source("PlayerCommonParam Yellow Monk flask allocation rate for FP")]
    public float FpFlaskRate;

    /// <summary>Charges added after FpFlaskRate.</summary>
    [FieldOffset(0x930)]
    [Source("PlayerCommonParam Yellow Monk flask allocation offset for FP")]
    public int FpFlaskOffset;

    [FieldOffset(0x938)]
    public ulong Unk_938;

    [FieldOffset(0x940)]
    public ulong Unk_940;

    [FieldOffset(0x948)]
    public ulong Unk_948;

    /// <summary>First of three effect lists the status menu calculates with.</summary>
    [FieldOffset(0xA80)]
    [Source("class name of the object created here; refreshed from the player's effects")]
    public MenuRefSpecialEffect* MenuSpecialEffect1;

    /// <summary>Second of three effect lists the status menu calculates with.</summary>
    [FieldOffset(0xA88)]
    [Source("class name of the object created here; refreshed with the first")]
    public MenuRefSpecialEffect* MenuSpecialEffect2;

    /// <summary>Third of three effect lists the status menu calculates with.</summary>
    [FieldOffset(0xA90)]
    [Source("class name of the object created here")]
    public MenuRefSpecialEffect* MenuSpecialEffect3;

    [FieldOffset(0xAB8)]
    [Source("CharaInitParam.isSyncTarget")]
    public bool IsSyncTarget;

    /// <summary>Scadutree Blessing level used in the host's world.</summary>
    [FieldOffset(0xABC)]
    [Source("returned in place of ScadutreeBlessing while the flag after it is set; cleared when the player's own clear count is restored")]
    public byte HostScadutreeBlessing;

    /// <summary>True while the host's Scadutree Blessing level is used.</summary>
    [FieldOffset(0xABD)]
    [Source("chooses HostScadutreeBlessing over ScadutreeBlessing")]
    public bool IsUsingHostBlessing;

    [FieldOffset(0xAD0)]
    [Source("class name of the object created here")]
    public CSExtparamResolver_forPlayerGameData* ExtparamResolver;

    /// <summary>True keeps Covenant from being changed.</summary>
    [FieldOffset(0xAE7)]
    [Source("the covenant setter does nothing when set")]
    public bool IsCovenantLocked;
}
