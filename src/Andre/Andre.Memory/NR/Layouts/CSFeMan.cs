using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFeManImp. HUD manager: gathers what the HUD shows each frame. Members from 0x80 up to about 0xC1B0 are the view data rebuilt every frame; later ones hold what the game asked for</summary>
[GameClass("CS::CSFeManImp", Vtable = 0x2C3B3C0, Size = 0x10070)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10070)]
public unsafe struct CSFeMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +10 (UInt64); set through 7BEE60 to argument rdx, by 7B5210; set to argument rdx.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>The menu manager</summary>
    [FieldOffset(0x18)]
    [Source("ctor argument, used as the menu manager")]
    public CSMenuMan* MenuMan;

    /// <summary>Not named yet. Seen: compared with 0; address passed as rcx to 80D540; address passed as rcx to 80D6C0.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>HUD layout asked for by the open menu; 8 is the normal HUD</summary>
    [FieldOffset(0x78)]
    [Source("set by the popup menus (7C5700), 8 from the constructor; 7C4B10 works out the mode in use")]
    public sbyte RequestedHudMode;

    /// <summary>True when the bars of the player are shown</summary>
    [FieldOffset(0x80)]
    [Source("set by 7CBDF0 when it fills in the player, cleared by 7D0100")]
    public bool IsPlayerStatusShown;

    /// <summary>True when the level of the player is shown</summary>
    [FieldOffset(0x84)]
    [Source("set with PlayerLevel (7CBDF0), cleared by 7D0100")]
    public bool IsPlayerLevelShown;

    /// <summary>Level of the player as shown</summary>
    [FieldOffset(0x88)]
    [Source("level of the player game data (7CBDF0)")]
    public int PlayerLevel;

    /// <summary>True when the level is below the highest one reached in this expedition, as after a death</summary>
    [FieldOffset(0x8C)]
    [Source("PlayerLevel is below PlayerGameData.MaxLevel, the highest level of the expedition (7CBDF0)")]
    public bool IsLevelReduced;

    /// <summary>True in the frame the level went up</summary>
    [FieldOffset(0x8E)]
    [Source("set when the level is above the one shown last frame (7CBDF0)")]
    public bool HasLevelRisen;

    /// <summary>True when the player holds enough runes for the next level</summary>
    [FieldOffset(0x8F)]
    [Source("runes cover the cost of the next level (6C7CD0) and PlayerCommonParam.heroLevelMax is not reached (7CBDF0)")]
    public bool CanLevelUp;

    /// <summary>HP of the player as shown</summary>
    [FieldOffset(0x90)]
    [Source("read from the player data HP in 7CBDF0")]
    public int PlayerHp;

    /// <summary>End of the recoverable part of the HP bar: HP plus what can be won back</summary>
    [FieldOffset(0x94)]
    [Source("HP plus the recoverable HP of the player data (426E00)")]
    public int PlayerRecoverableHp;

    /// <summary>Part of the maximum HP the player has lost for now, shown as a blocked piece of the bar</summary>
    [FieldOffset(0x98)]
    [Source("unreduced maximum HP minus maximum HP (7CBDF0)")]
    public int PlayerMaxHpLoss;

    /// <summary>Maximum HP of the player before any reduction, the full length of the bar</summary>
    [FieldOffset(0x9C)]
    [Source("unreduced maximum HP of the player data (7CBDF0)")]
    public int PlayerMaxHp;

    /// <summary>True when the HP bar is shown</summary>
    [FieldOffset(0xA0)]
    [Source("set beside the HP values, cleared by 7D0100")]
    public bool IsHpShown;

    /// <summary>True when an effect lets the player win back lost HP</summary>
    [FieldOffset(0xA1)]
    [Source("tests special effect state 449, the rally effect, on the player (7CBDF0)")]
    public bool HasRecoverableHpEffect;

    /// <summary>Where the player is with regard to the play area; 1 inside, 2 outside in the Night's Tide</summary>
    [FieldOffset(0xA4)]
    [Source("1 or 2 from 68C5F0, which looks the player up in WorldPlayAreaManagerImp.PlayerInsideMap (7CBDF0)")]
    public byte PlayerCircleState;

    /// <summary>FP of the player as shown</summary>
    [FieldOffset(0xA8)]
    [Source("read from the player data FP (7CBDF0)")]
    public int PlayerFp;

    /// <summary>Maximum FP of the player as shown</summary>
    [FieldOffset(0xB4)]
    [Source("read from the player data max FP (7CBDF0)")]
    public int PlayerMaxFp;

    /// <summary>True when the FP bar is shown</summary>
    [FieldOffset(0xB8)]
    [Source("set beside the FP values, cleared by 7D0100")]
    public bool IsFpShown;

    /// <summary>Stamina of the player as shown</summary>
    [FieldOffset(0xBC)]
    [Source("read from the player data stamina (7CBDF0)")]
    public int PlayerStamina;

    /// <summary>Maximum stamina of the player as shown</summary>
    [FieldOffset(0xC8)]
    [Source("read from the player data max stamina (7CBDF0)")]
    public int PlayerMaxStamina;

    /// <summary>True when the stamina bar is shown</summary>
    [FieldOffset(0xCC)]
    [Source("set beside the stamina values, cleared by 7D0100")]
    public bool IsStaminaShown;

    /// <summary>True when the icon in the colour of the player is shown</summary>
    [FieldOffset(0xD0)]
    [Source("set beside the image 787110 makes from the player id")]
    public bool IsPlayerIconShown;

    /// <summary>True when the quick item slot is shown</summary>
    [FieldOffset(0x118)]
    [Source("cleared by 7D0100 with the other parts of the HUD; the slot behind it is filled by 7CA260")]
    public bool IsQuickItemShown;

    /// <summary>True when the quick item slot holds an item</summary>
    [FieldOffset(0x120)]
    [Source("7CA260 sets it when the slot's item ID isn't -1")]
    public bool HasQuickItem;

    /// <summary>Number of the shown quick item the player has</summary>
    [FieldOffset(0x268)]
    [Source("7CA260 stores the count of the slot's item, 999 for a negative one")]
    public int QuickItemCount;

    /// <summary>Name of the shown quick item</summary>
    [FieldOffset(0x270)]
    [Source("menu text of the slot's item (8BBC20 in 7CA260)")]
    public nint QuickItemName;

    /// <summary>True when the player's level is too low to use the quick item</summary>
    [FieldOffset(0x2B1)]
    [Source("EquipParamGoods.useLevel is above the player level (7CBDF0)")]
    public bool IsQuickItemLevelTooLow;

    /// <summary>True when the player lacks the FP for the quick item</summary>
    [FieldOffset(0x2B2)]
    [Source("7CA260 sets it when the player's FP is below the item's cost (8BA320)")]
    public bool HasTooLittleFpForItem;

    /// <summary>True while only the current and next quick items are shown</summary>
    [FieldOffset(0x348)]
    [Source("inverse of IsQuickItemListOpen (7CBDF0)")]
    public bool IsQuickItemListClosed;

    /// <summary>True while the list of all quick items is spread out</summary>
    [FieldOffset(0x470)]
    [Source("set while QuickItemListTime is above 0 (7CBDF0)")]
    public bool IsQuickItemListOpen;

    /// <summary>Direction the quick item list moves in</summary>
    [FieldOffset(0x474)]
    [Source("copied from QuickItemSwitchDirection (7CBDF0)")]
    public int QuickItemScrollDirection;

    /// <summary>Seconds the list of quick items stays open</summary>
    [FieldOffset(0xAA8)]
    [Source("set from MenuCommonParam when the quick item is switched, then counted down (7CBDF0)")]
    public float QuickItemListTime;

    /// <summary>True when the left weapon slot is shown</summary>
    [FieldOffset(0xAB0)]
    [Source("cleared by 7D0100; the slot behind it is filled by 7CFBE0 with the left weapon in use")]
    public bool IsLeftWeaponShown;

    /// <summary>True when the left weapon slot holds an item</summary>
    [FieldOffset(0xAB8)]
    [Source("7CFBE0, called for the slot at AB8 by 7CBDF0, sets it when the slot's item ID isn't -1")]
    public bool HasLeftWeapon;

    /// <summary>Name of the shown left weapon</summary>
    [FieldOffset(0xC08)]
    [Source("menu text of the slot's item (8BBC20 in 7CFBE0)")]
    public nint LeftWeaponName;

    [FieldOffset(0xC98)]
    public uint Unk_C98;

    /// <summary>True when the left weapon slot also shows the icon of its spell, or of its skill if it has no spell</summary>
    [FieldOffset(0xC9C)]
    [Source("cleared when the right weapon is held in both hands (7CBDF0)")]
    public bool IsLeftSkillIconShown;

    /// <summary>True when the spell or skill of that icon can't be used now</summary>
    [FieldOffset(0xC9E)]
    [Source("set beside IsLeftSkillIconShown (7CBDF0)")]
    public bool IsLeftSkillUnusable;

    /// <summary>True when the name of the spell or skill of the left weapon is shown</summary>
    [FieldOffset(0xCE8)]
    [Source("set to 1 before the text of the spell or skill is looked up (7CBDF0)")]
    public bool IsLeftSkillNameShown;

    /// <summary>True when the named spell or skill of the left weapon can't be used now</summary>
    [FieldOffset(0xCE9)]
    [Source("set in the same block (7CBDF0)")]
    public bool IsLeftSkillNameUnusable;

    /// <summary>True when the player lacks the FP for the named spell or skill of the left weapon</summary>
    [FieldOffset(0xCEA)]
    [Source("FP of the player is below the cost (7CBDF0)")]
    public bool HasTooLittleFpForLeft;

    /// <summary>Name of the spell or skill of the left weapon</summary>
    [FieldOffset(0xCF0)]
    [Source("text of the Magic or SwordArtsParam row (7CBDF0)")]
    public nint LeftSkillName;

    /// <summary>Seconds the name for the left weapon stays highlighted after a change</summary>
    [FieldOffset(0xD30)]
    [Source("starts at MenuCommonParam.hudUpdateHighlightTime (7CBDF0)")]
    public float LeftHighlightTime;

    /// <summary>True while the name for the left weapon is highlighted</summary>
    [FieldOffset(0xD34)]
    [Source("set while LeftHighlightTime runs (7CBDF0)")]
    public bool IsLeftHighlighted;

    /// <summary>Not named yet. Seen: set to CS::CSFeManImp+D34 IsLeftHighlighted; compared with 0; set to 1.</summary>
    [FieldOffset(0xD38)]
    public byte Unk_D38;

    /// <summary>True in the frame the left weapon was switched</summary>
    [FieldOffset(0xD39)]
    [Source("copied from LeftWeaponSwitch (7CBDF0)")]
    public bool IsLeftWeaponSwitched;

    /// <summary>True when the right weapon slot is shown</summary>
    [FieldOffset(0xD80)]
    [Source("cleared by 7D0100; the slot behind it is filled by 7CFBE0 with the right weapon in use")]
    public bool IsRightWeaponShown;

    /// <summary>True when the right weapon slot holds an item</summary>
    [FieldOffset(0xD88)]
    [Source("like HasLeftWeapon, for the slot at D88 (7CFBE0 called by 7CBDF0)")]
    public bool HasRightWeapon;

    /// <summary>Name of the shown right weapon</summary>
    [FieldOffset(0xED8)]
    [Source("menu text of the slot's item (8BBC20 in 7CFBE0)")]
    public nint RightWeaponName;

    [FieldOffset(0xF68)]
    public uint Unk_F68;

    /// <summary>True when the right weapon slot also shows the icon of its spell, or of its skill if it has no spell</summary>
    [FieldOffset(0xF6C)]
    [Source("cleared when the left weapon is held in both hands (7CBDF0)")]
    public bool IsRightSkillIconShown;

    /// <summary>Not named yet. Seen: compared with 1; set to 0.</summary>
    [FieldOffset(0xF6D)]
    public byte Unk_F6D;

    /// <summary>True when the spell or skill of that icon can't be used now</summary>
    [FieldOffset(0xF6E)]
    [Source("set beside IsRightSkillIconShown (7CBDF0)")]
    public bool IsRightSkillUnusable;

    /// <summary>True when the name of the spell or skill of the right weapon is shown</summary>
    [FieldOffset(0xFB8)]
    [Source("same block as IsLeftSkillNameShown, for the right hand (7CBDF0)")]
    public bool IsRightSkillNameShown;

    /// <summary>True when the named spell or skill of the right weapon can't be used now</summary>
    [FieldOffset(0xFB9)]
    [Source("set in the same block (7CBDF0)")]
    public bool IsRightSkillNameUnusable;

    /// <summary>True when the player lacks the FP for the named spell or skill of the right weapon</summary>
    [FieldOffset(0xFBA)]
    [Source("FP of the player is below the cost (7CBDF0)")]
    public bool HasTooLittleFpForRight;

    /// <summary>Name of the spell or skill of the right weapon</summary>
    [FieldOffset(0xFC0)]
    [Source("text of the Magic or SwordArtsParam row (7CBDF0)")]
    public nint RightSkillName;

    /// <summary>Seconds the name for the right weapon stays highlighted after a change</summary>
    [FieldOffset(0x1000)]
    [Source("starts at MenuCommonParam.hudUpdateHighlightTime (7CBDF0)")]
    public float RightHighlightTime;

    /// <summary>True while the name for the right weapon is highlighted</summary>
    [FieldOffset(0x1004)]
    [Source("set while RightHighlightTime runs (7CBDF0)")]
    public bool IsRightHighlighted;

    /// <summary>Not named yet. Seen: set to CS::CSFeManImp+1004 IsRightHighlighted; compared with 0; set to 1.</summary>
    [FieldOffset(0x1008)]
    public byte Unk_1008;

    /// <summary>True in the frame the right weapon was switched</summary>
    [FieldOffset(0x1009)]
    [Source("copied from RightWeaponSwitch (7CBDF0)")]
    public bool IsRightWeaponSwitched;

    /// <summary>True when the gauge of the character skill is shown</summary>
    [FieldOffset(0x10F8)]
    [Source("cleared by 7D0100 with the other parts of the HUD")]
    public bool IsCharacterSkillShown;

    /// <summary>True when the character skill can be used</summary>
    [FieldOffset(0x10F9)]
    [Source("48BA80: at least one charge left (7CBDF0)")]
    public bool IsCharacterSkillReady;

    /// <summary>True when the character skill is greyed out</summary>
    [FieldOffset(0x10FA)]
    [Source("set in the same block, also by the debug switch (7CBDF0)")]
    public bool IsCharacterSkillGreyed;

    /// <summary>True in the frame the character skill was recharged</summary>
    [FieldOffset(0x10FE)]
    [Source("set when the skill became ready or gained a charge (7CBDF0)")]
    public bool HasSkillJustRecharged;

    /// <summary>How far the character skill has recharged, in milliseconds</summary>
    [FieldOffset(0x1104)]
    [Source("seconds times 1000 of the hero skill data (7CBDF0)")]
    public int SkillCooldownProgress;

    /// <summary>Time the character skill needs to recharge, in milliseconds</summary>
    [FieldOffset(0x1108)]
    [Source("seconds times 1000 of the hero skill data (7CBDF0)")]
    public int SkillCooldownLength;

    /// <summary>True when the character skill has more than one charge</summary>
    [FieldOffset(0x110C)]
    [Source("the maximum number of charges is 2 or more (7CBDF0)")]
    public bool HasSeveralSkillCharges;

    /// <summary>Charges of the character skill left</summary>
    [FieldOffset(0x1110)]
    [Source("charge count of the hero skill data (7CBDF0)")]
    public int SkillCharges;

    /// <summary>True when the gauge of the ultimate art is shown</summary>
    [FieldOffset(0x1158)]
    [Source("cleared by 7D0100 with the other parts of the HUD")]
    public bool IsUltimateArtShown;

    /// <summary>True when the ultimate art can be used</summary>
    [FieldOffset(0x1159)]
    [Source("48BB00: the gauge has reached its maximum (7CBDF0)")]
    public bool IsUltimateArtReady;

    /// <summary>True when the ultimate art is greyed out</summary>
    [FieldOffset(0x115A)]
    [Source("set in the same block, also by the debug switch (7CBDF0)")]
    public bool IsUltimateArtGreyed;

    /// <summary>True when the ultimate art can be used</summary>
    [FieldOffset(0x115D)]
    [Source("ready result of 48BB00; cleared while the Undertaker has special effect 0xAD2B4 (7CBDF0)")]
    public bool IsUltimateGaugeFull;

    /// <summary>True in the frame the ultimate art became ready</summary>
    [FieldOffset(0x115E)]
    [Source("set when the ultimate art became ready (7CBDF0)")]
    public bool HasUltimateJustFilled;

    /// <summary>Not named yet. Seen: set to 1; set to 0.</summary>
    [FieldOffset(0x115F)]
    public byte Unk_115F;

    /// <summary>Fill of the ultimate art gauge, times 1000</summary>
    [FieldOffset(0x1164)]
    [Source("gauge of the hero skill data times 1000 (7CBDF0)")]
    public int UltimateGauge;

    /// <summary>Maximum of the ultimate art gauge, times 1000</summary>
    [FieldOffset(0x1168)]
    [Source("gauge maximum of the hero skill data times 1000 (7CBDF0)")]
    public int UltimateGaugeMax;

    /// <summary>True when the compass is shown</summary>
    [FieldOffset(0x11B8)]
    [Source("cleared by 7D0100 when IsCompassEnabled is false and when WorldMapView.IsOutsideMap is set")]
    public bool IsCompassShown;

    /// <summary>Direction the camera looks in, in degrees from 0 to 360, for the compass</summary>
    [FieldOffset(0x11BC)]
    [Source("camera yaw turned into degrees and wrapped to 360 (7D8210)")]
    public float CompassHeading;

    /// <summary>True when the compass shows a destination</summary>
    [FieldOffset(0x11C0)]
    [Source("set when the world map holds a destination (7D8210)")]
    public bool HasCompassDestination;

    /// <summary>Angle between the direction the camera looks in and the destination, in degrees</summary>
    [FieldOffset(0x11C4)]
    [Source("CompassHeading minus the direction of the destination (7D8210)")]
    public float CompassDestinationAngle;

    /// <summary>Players shown on the compass, entries of 0x98 bytes</summary>
    [FieldOffset(0x1258)]
    [Source("list of 0x98-byte entries filled from the players of the world map (7D8210)")]
    public nint CompassPlayersBegin;

    /// <summary>End of the entries at CompassPlayersBegin</summary>
    [FieldOffset(0x1260)]
    [Source("end of that list (7D8210)")]
    public nint CompassPlayersEnd;

    /// <summary>Not named yet. Seen: compared with CS::CSFeManImp+1260 CompassPlayersEnd.</summary>
    [FieldOffset(0x1268)]
    public ulong Unk_1268;

    /// <summary>Map pins shown on the compass, entries of 0x90 bytes</summary>
    [FieldOffset(0x1278)]
    [Source("list of 0x90-byte entries filled from the pins of the world map (7D8210)")]
    public nint CompassPinsBegin;

    /// <summary>End of the entries at CompassPinsBegin</summary>
    [FieldOffset(0x1280)]
    [Source("end of that list (7D8210)")]
    public nint CompassPinsEnd;

    /// <summary>Not named yet. Seen: compared with CS::CSFeManImp+12A0; add A0h.</summary>
    [FieldOffset(0x1298)]
    public ulong Unk_1298;

    /// <summary>Not named yet. Seen: compared with a calculation with CS::CSFeManImp+1298; compared with CS::CSFeManImp+1298.</summary>
    [FieldOffset(0x12A0)]
    public ulong Unk_12A0;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x1340)]
    public byte Unk_1340;

    /// <summary>Runes the player holds, as shown</summary>
    [FieldOffset(0x13D0)]
    [Source("rune count of the player game data (7CBDF0)")]
    public int Runes;

    /// <summary>True when the rune counter is shown</summary>
    [FieldOffset(0x13D5)]
    [Source("set beside Runes, cleared by 7D0100")]
    public bool AreRunesShown;

    /// <summary>Murk the player owns, as shown</summary>
    [FieldOffset(0x13D8)]
    [Source("PlayerGameData value that the shop code uses for cost type 4, Murk (7E9AC0)")]
    public int Murk;

    /// <summary>True when the Murk counter should be shown now</summary>
    [FieldOffset(0x13DC)]
    [Source("cleared unless a special effect or AreCurrenciesAsked is there (7CBDF0)")]
    public bool IsMurkCounterAsked;

    /// <summary>Sovereign Sigils the player owns, as shown</summary>
    [FieldOffset(0x13E0)]
    [Source("PlayerGameData value that the shop code uses for cost type 5, Sovereign Sigil (7E9AC0)")]
    public int SovereignSigils;

    /// <summary>True when the Sovereign Sigil counter should be shown now</summary>
    [FieldOffset(0x13E4)]
    [Source("cleared unless a special effect or AreCurrenciesAsked is there (7CBDF0)")]
    public bool IsSigilCounterAsked;

    /// <summary>True when the healing flask is shown</summary>
    [FieldOffset(0x13E8)]
    [Source("cleared by 7D0100 with the other parts of the HUD")]
    public bool IsFlaskShown;

    /// <summary>Charges of the healing flask left</summary>
    [FieldOffset(0x1430)]
    [Source("amount in the flask slot, 999 when flasks are free (7CBDF0)")]
    public int FlaskCount;

    /// <summary>Charges the healing flask can hold</summary>
    [FieldOffset(0x1434)]
    [Source("maximum number of flask charges of the player game data (7CBDF0)")]
    public int FlaskCountMax;

    /// <summary>True in the frame the flask gained a charge for good</summary>
    [FieldOffset(0x1438)]
    [Source("set when FlaskCountMax went up (7CBDF0)")]
    public bool HasFlaskMaxRisen;

    /// <summary>State of the flask; 0 normal, 1 full, 2 blocked by an effect</summary>
    [FieldOffset(0x143C)]
    [Source("picked in 7CBDF0")]
    public int FlaskState;

    /// <summary>True when the voice chat icon of the player is shown</summary>
    [FieldOffset(0x1480)]
    [Source("set beside the icon taken from the voice chat manager (7CBDF0)")]
    public bool IsVoiceIconShown;

    /// <summary>State of the player; 0 near death, 1 near death and just hit by a rescuer, 2 being raised, 3 dead, 4 none of these</summary>
    [FieldOffset(0x1489)]
    [Source("result of 825C40 for the player (7CBDF0)")]
    public byte NearDeathState;

    /// <summary>Time until the player dies while near death, in milliseconds</summary>
    [FieldOffset(0x148C)]
    [Source("rescue timer of the player times 1000 (7CBDF0)")]
    public float NearDeathTimeLeft;

    /// <summary>Full length of the near death timer in a boss fight, in milliseconds</summary>
    [FieldOffset(0x1490)]
    [Source("GameSystemCommonParam.BossArenaNearDeathDuration times 1000 (7CBDF0)")]
    public float NearDeathDuration;

    /// <summary>Size of the list of pieces of the rescue gauge; unused pieces are 0</summary>
    [FieldOffset(0x14D0)]
    [Source("loop limit over the 16-byte pieces from 1498; the gauge is split over the first few, one for each near death level, and the others get 0 (7CE883, 7CE8BF)")]
    public int RescueSegmentCapacity;

    /// <summary>True when the rescue gauge of the player is shown</summary>
    [FieldOffset(0x14D8)]
    [Source("set beside the pieces of the gauge (7CBDF0)")]
    public bool IsRescueGaugeShown;

    /// <summary>How many pieces the rescue takes, raised by each near death</summary>
    [FieldOffset(0x14E4)]
    [Source("near death level of the player; GameSystemCommonParam.RequiredReviveProgress_Level1 to 3 belong to it (7CBDF0)")]
    public int NearDeathLevel;

    /// <summary>True when the first enemy HP bar is shown; 8 entries of 0xA8 bytes follow each other from here</summary>
    [FieldOffset(0x14E8)]
    [Source("first of 8 entries of 0xA8 bytes filled by 7C8A90")]
    public bool IsEnemyTagShown;

    /// <summary>Character of the first enemy HP bar shown</summary>
    [FieldOffset(0x14F0)]
    [Source("copied from EnemyTagChrHandle (7C8A90)")]
    public ulong EnemyTagHandle;

    /// <summary>Horizontal position of the first enemy HP bar</summary>
    [FieldOffset(0x14F8)]
    [Source("whole number of EnemyTagScreenX (7C8A90)")]
    public int EnemyTagX;

    /// <summary>Vertical position of the first enemy HP bar</summary>
    [FieldOffset(0x14FC)]
    [Source("whole number of EnemyTagScreenY (7C8A90)")]
    public int EnemyTagY;

    /// <summary>HP on the first enemy HP bar</summary>
    [FieldOffset(0x1500)]
    [Source("HP of the character (7C8A90)")]
    public int EnemyTagHp;

    /// <summary>Part of the maximum HP the first enemy has lost for now</summary>
    [FieldOffset(0x1508)]
    [Source("unreduced maximum HP minus maximum HP (7C8A90)")]
    public int EnemyTagMaxHpLoss;

    /// <summary>Full length of the first enemy HP bar</summary>
    [FieldOffset(0x150C)]
    [Source("unreduced maximum HP of the character (7C8A90)")]
    public int EnemyTagMaxHp;

    /// <summary>Name on the first enemy HP bar</summary>
    [FieldOffset(0x1518)]
    [Source("name text of the character (7C8A90)")]
    public nint EnemyTagName;

    /// <summary>Damage number shown on the first enemy HP bar</summary>
    [FieldOffset(0x1558)]
    [Source("copied from EnemyTagDamage (7C8A90)")]
    public int EnemyTagDamageShown;

    /// <summary>HP the first enemy had when its bar came up</summary>
    [FieldOffset(0x155C)]
    [Source("copy of EnemyTagStartHp (7C8A90)")]
    public int EnemyTagStartHpShown;

    /// <summary>Status icons of the first enemy HP bar</summary>
    [FieldOffset(0x1570)]
    [Source("copy of the icon list of the tag (7C8A90)")]
    public nint EnemyTagStatusIconsBegin;

    /// <summary>End of the icons at EnemyTagStatusIconsBegin</summary>
    [FieldOffset(0x1578)]
    [Source("copy of the icon list of the tag (7C8A90)")]
    public nint EnemyTagStatusIconsEnd;

    /// <summary>Not named yet. Seen: passed as rdx to 7BAB70.</summary>
    [FieldOffset(0x1588)]
    public uint Unk_1588;

    /// <summary>True when the first boss bar is shown; 3 entries of 0xA8 bytes follow each other from here</summary>
    [FieldOffset(0x1A28)]
    [Source("first of 3 entries of 0xA8 bytes filled by 7C8070")]
    public bool IsBossBarShown;

    /// <summary>Character of the first boss bar</summary>
    [FieldOffset(0x1A30)]
    [Source("first character of the bar (7C8070)")]
    public ulong BossBarHandle;

    /// <summary>HP on the first boss bar, of all its characters together</summary>
    [FieldOffset(0x1A40)]
    [Source("summed over all characters of the bar (7C8070)")]
    public int BossBarHp;

    /// <summary>Part of the maximum HP lost for now, on the first boss bar</summary>
    [FieldOffset(0x1A48)]
    [Source("summed over all characters of the bar (7C8070)")]
    public int BossBarMaxHpLoss;

    /// <summary>Full length of the first boss bar</summary>
    [FieldOffset(0x1A4C)]
    [Source("unreduced maximum HP summed over all characters of the bar (7C8070)")]
    public int BossBarMaxHp;

    /// <summary>Name on the first boss bar</summary>
    [FieldOffset(0x1A58)]
    [Source("text of BossNameId (7C8070)")]
    public nint BossBarName;

    /// <summary>Damage number shown on the first boss bar</summary>
    [FieldOffset(0x1A98)]
    [Source("sum of the two damage numbers of the bar (7C8070)")]
    public int BossBarDamage;

    /// <summary>Not named yet. Seen: copied to CS::CSFeManImp+1AB8; is an index into a table; compared with CS::CSFeManImp+1AB8.</summary>
    [FieldOffset(0x1AB0)]
    public ulong Unk_1AB0;

    /// <summary>Not named yet. Seen: compared with CS::CSFeManImp+1AB0; passed as rdx to 2695450; set to CS::CSFeManImp+1AB0.</summary>
    [FieldOffset(0x1AB8)]
    public ulong Unk_1AB8;

    /// <summary>Not named yet. Seen: passed as rdx to 7BAB70; set to CS::CSFeManImp+FFF8.</summary>
    [FieldOffset(0x1AC8)]
    public uint Unk_1AC8;

    /// <summary>True when the first party member is shown; 7 entries of 0x178 bytes follow each other from here</summary>
    [FieldOffset(0x1C20)]
    [Source("first of 7 entries of 0x178 bytes filled by 7CECA0")]
    public bool IsPartyMemberShown;

    /// <summary>Character of the first party member shown</summary>
    [FieldOffset(0x1C28)]
    [Source("copied from PartyChrHandle (7CECA0)")]
    public ulong PartyMemberHandle;

    /// <summary>HP of the first party member as shown</summary>
    [FieldOffset(0x1C30)]
    [Source("copied from PartyHp (7CECA0)")]
    public int PartyMemberHp;

    /// <summary>End of the recoverable part of the first party member's HP bar</summary>
    [FieldOffset(0x1C34)]
    [Source("copied from PartyRecoverableHp (7CECA0)")]
    public int PartyMemberRecoverableHp;

    /// <summary>Part of the maximum HP the first party member has lost for now</summary>
    [FieldOffset(0x1C38)]
    [Source("copied from PartyMaxHpLoss (7CECA0)")]
    public int PartyMemberMaxHpLoss;

    /// <summary>Full length of the first party member's HP bar</summary>
    [FieldOffset(0x1C3C)]
    [Source("copied from PartyMaxHp (7CECA0)")]
    public int PartyMemberMaxHp;

    /// <summary>Where the first party member is; 1 inside the play area, 2 outside in the Night's Tide</summary>
    [FieldOffset(0x1C40)]
    [Source("1 or 2 from 68C5F0, like PlayerCircleState (7CECA0)")]
    public byte PartyMemberCircleState;

    /// <summary>Name of the first party member as shown</summary>
    [FieldOffset(0x1C90)]
    [Source("name text of the party entry (7CECA0)")]
    public nint PartyMemberName;

    /// <summary>True when the near death values of the first party member are filled in</summary>
    [FieldOffset(0x1CD4)]
    [Source("set when the near death state of the member is known (7CECA0)")]
    public bool HasPartyNearDeathData;

    /// <summary>State of the first party member, same values as NearDeathState</summary>
    [FieldOffset(0x1CD5)]
    [Source("result of 825C40 (7CECA0)")]
    public byte PartyNearDeathState;

    /// <summary>Time until the first party member dies while near death, in milliseconds</summary>
    [FieldOffset(0x1CD8)]
    [Source("rescue timer times 1000 (7CECA0)")]
    public float PartyNearDeathTimeLeft;

    /// <summary>Full length of the near death timer in a boss fight, in milliseconds</summary>
    [FieldOffset(0x1CDC)]
    [Source("GameSystemCommonParam.BossArenaNearDeathDuration times 1000 (7CECA0)")]
    public float PartyNearDeathDuration;

    /// <summary>True when the name tag of the first other player is shown; 7 entries of 0xB8 bytes follow each other from here</summary>
    [FieldOffset(0x2668)]
    [Source("first of 7 entries of 0xB8 bytes filled by 7CEFC0")]
    public bool IsPlayerTagShown;

    /// <summary>Name on the first player tag</summary>
    [FieldOffset(0x2670)]
    [Source("name text of the tag (7CEFC0)")]
    public nint PlayerTagName;

    /// <summary>Horizontal position of the first player tag</summary>
    [FieldOffset(0x26B0)]
    [Source("whole number of PlayerTagScreenX (7CEFC0)")]
    public int PlayerTagX;

    /// <summary>Vertical position of the first player tag</summary>
    [FieldOffset(0x26B4)]
    [Source("whole number of PlayerTagScreenY (7CEFC0)")]
    public int PlayerTagY;

    /// <summary>Distance given to the first player tag for drawing</summary>
    [FieldOffset(0x26B8)]
    [Source("7CEFC0 copies PlayerTagDistance here")]
    public float PlayerTagShownDistance;

    /// <summary>Direction given to the first player tag for drawing</summary>
    [FieldOffset(0x26BC)]
    [Source("7CEFC0 copies PlayerTagDirection here")]
    public float PlayerTagShownDirection;

    /// <summary>Not named yet. Seen: set to the result of 825C40; compared with 1.</summary>
    [FieldOffset(0x26C1)]
    public byte Unk_26C1;

    /// <summary>Not named yet. Seen: shl 4.</summary>
    [FieldOffset(0x2708)]
    public ulong Unk_2708;

    /// <summary>True while the first status effect is running, False while it builds up</summary>
    [FieldOffset(0x2BB0)]
    [Source("first of 7 entries of 68h bytes; 7CF3B0 sets it while time is left on the status effect")]
    public bool IsResistGaugeActive;

    /// <summary>True when the first status effect gauge is shown</summary>
    [FieldOffset(0x2BB1)]
    [Source("7CF3B0 sets it for every gauge in use")]
    public bool IsResistGaugeShown;

    /// <summary>Filled length of the first status effect gauge</summary>
    [FieldOffset(0x2BB4)]
    [Source("7CF3B0, share of the gauge times its length")]
    public int ResistGaugeFill;

    /// <summary>Length of the first status effect gauge</summary>
    [FieldOffset(0x2BC4)]
    [Source("7CF3B0, from the maximum of the gauge")]
    public int ResistGaugeLength;

    /// <summary>True when an action button prompt is shown</summary>
    [FieldOffset(0x3660)]
    [Source("set by 7C67E0 when there is a prompt to show")]
    public bool IsActionPromptShown;

    /// <summary>Not named yet. Seen: used in subss with CS::CSFeManImp+366C.</summary>
    [FieldOffset(0x3664)]
    public float Unk_3664;

    /// <summary>Not named yet. Seen: subss CS::CSFeManImp+3664.</summary>
    [FieldOffset(0x366C)]
    public float Unk_366C;

    /// <summary>True when ActionPromptText holds the text of a prompt</summary>
    [FieldOffset(0x3678)]
    [Source("7C67E0 clears it and sets it once ActionPromptText is stored")]
    public bool HasPromptText;

    /// <summary>Text of the action button prompt</summary>
    [FieldOffset(0x3680)]
    [Source("text looked up by 7C67E0")]
    public nint ActionPromptText;

    /// <summary>Not named yet. Seen: compared with 0; set to 1.</summary>
    [FieldOffset(0x36C2)]
    public byte Unk_36C2;

    /// <summary>Not named yet. Seen: compared with 0; set to 1.</summary>
    [FieldOffset(0x36C3)]
    public byte Unk_36C3;

    /// <summary>True when the player can switch between several prompts</summary>
    [FieldOffset(0x3748)]
    [Source("set when more than one prompt can be chosen (7C67E0)")]
    public bool HasSeveralPrompts;

    /// <summary>Text telling that the prompt can be switched</summary>
    [FieldOffset(0x3750)]
    [Source("menu text; 7C67E0 stores it (773F00) next to HasSeveralPrompts")]
    public nint SwitchPromptText;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x3790)]
    public byte Unk_3790;

    [FieldOffset(0x3794)]
    public ulong Unk_3794;

    /// <summary>True when the key guide of the distant view is shown</summary>
    [FieldOffset(0x37A0)]
    [Source("set by 7C7A20")]
    public bool IsDistantViewGuideShown;

    /// <summary>Text of the key guide of the distant view</summary>
    [FieldOffset(0x37A8)]
    [Source("text looked up by 7C7A20")]
    public nint DistantViewGuideText;

    /// <summary>True when the lock-on marker is shown</summary>
    [FieldOffset(0x37EC)]
    [Source("set from HasLockOnMarker (7C8F20)")]
    public bool IsLockOnMarkerShown;

    /// <summary>Horizontal screen position of the lock-on marker</summary>
    [FieldOffset(0x37F0)]
    [Source("whole number of LockOnScreenX (7C8F20)")]
    public int LockOnMarkerX;

    /// <summary>Vertical screen position of the lock-on marker</summary>
    [FieldOffset(0x37F4)]
    [Source("whole number of LockOnScreenY (7C8F20)")]
    public int LockOnMarkerY;

    /// <summary>True when the marker of the Recluse's target is shown</summary>
    [FieldOffset(0x3848)]
    [Source("only for hero type 7, the Recluse (7C8F20)")]
    public bool IsRecluseMarkerShown;

    /// <summary>Horizontal screen position of the marker of the Recluse's target</summary>
    [FieldOffset(0x384C)]
    [Source("whole number of RecluseTargetScreenX (7C8F20)")]
    public int RecluseMarkerX;

    /// <summary>Vertical screen position of the marker of the Recluse's target</summary>
    [FieldOffset(0x3850)]
    [Source("whole number of RecluseTargetScreenY (7C8F20)")]
    public int RecluseMarkerY;

    /// <summary>True when the marker of a nearby friend is shown</summary>
    [FieldOffset(0x3854)]
    [Source("set from HasFriendMarker (7C8F20)")]
    public bool IsFriendMarkerShown;

    /// <summary>Horizontal screen position of the friend marker</summary>
    [FieldOffset(0x3858)]
    [Source("whole number of FriendScreenX (7C8F20)")]
    public int FriendMarkerX;

    /// <summary>Vertical screen position of the friend marker</summary>
    [FieldOffset(0x385C)]
    [Source("whole number of FriendScreenY (7C8F20)")]
    public int FriendMarkerY;

    /// <summary>First of the player's status icons on the HUD</summary>
    [FieldOffset(0x3868)]
    [Source("7CFE40 empties the list and fills it from WantedStatusIcons")]
    public nint StatusIcons;

    /// <summary>End of the status icons on the HUD</summary>
    [FieldOffset(0x3870)]
    [Source("end of the list at StatusIcons (7CFE40)")]
    public nint StatusIconsEnd;

    /// <summary>True when the status icons of the player are shown</summary>
    [FieldOffset(0x3884)]
    [Source("set and cleared with the other parts of the HUD (7D0100)")]
    public bool AreStatusIconsShown;

    /// <summary>True when the save icon is shown</summary>
    [FieldOffset(0x3888)]
    [Source("copied from IsSaveIconAsked each frame (7C8F20)")]
    public bool IsSaveIconShown;

    /// <summary>True while the player looks through the distant view</summary>
    [FieldOffset(0x3890)]
    [Source("asked from CSDistViewManagerImp (7C8860)")]
    public bool IsDistantViewActive;

    /// <summary>Number of entries in the item log</summary>
    [FieldOffset(0x43A0)]
    [Source("count of the 0x58-byte entries before it (7C5470)")]
    public ulong ItemLogCount;

    /// <summary>True when the list of picked up items is shown</summary>
    [FieldOffset(0x43A8)]
    [Source("set and cleared with the other parts of the HUD (7D0100, 7D03F0)")]
    public bool IsItemLogShown;

    /// <summary>True when the family summons of the Revenant are shown</summary>
    [FieldOffset(0x44B0)]
    [Source("filled only for the Revenant (7CBA80), cleared by 7D0100")]
    public bool IsRevenantPanelShown;

    /// <summary>Not named yet. Seen: set to the result of 66D5F0; compared with 0; set to 0.</summary>
    [FieldOffset(0x44B1)]
    public byte Unk_44B1;

    /// <summary>True when the first summon is shown; 3 entries of 0xA8 bytes follow each other from here</summary>
    [FieldOffset(0x44B8)]
    [Source("first of 3 entries of 0xA8 bytes, one per summon of the Revenant (7CBA80)")]
    public bool IsSummonShown;

    /// <summary>True when the first summon is greyed out</summary>
    [FieldOffset(0x4500)]
    [Source("set in the same block (7CBA80)")]
    public bool IsSummonGreyed;

    /// <summary>HP of the first summon</summary>
    [FieldOffset(0x4504)]
    [Source("HP of the summon (7CBA80)")]
    public int SummonHp;

    /// <summary>Part of the maximum HP the first summon has lost for now</summary>
    [FieldOffset(0x450C)]
    [Source("unreduced maximum HP minus maximum HP (7CBA80)")]
    public int SummonMaxHpLoss;

    /// <summary>Full length of the first summon's HP bar</summary>
    [FieldOffset(0x4510)]
    [Source("unreduced maximum HP of the summon (7CBA80)")]
    public int SummonMaxHp;

    /// <summary>Text that tells how to call the first summon</summary>
    [FieldOffset(0x4518)]
    [Source("text of BuddyParam.usageShortcutTextId (7CBA80)")]
    public nint SummonShortcutText;

    /// <summary>True when the gathered elements of the Recluse are shown</summary>
    [FieldOffset(0x46B0)]
    [Source("filled only for the Recluse (7CB740), cleared by 7D0100")]
    public bool IsReclusePanelShown;

    /// <summary>True when mixing the elements is greyed out</summary>
    [FieldOffset(0x46B1)]
    [Source("set in the same block, also by the debug switch (7CB740)")]
    public bool IsRecluseMixGreyed;

    /// <summary>True when the elements gathered make a spell</summary>
    [FieldOffset(0x46B2)]
    [Source("a spell was found for the three elements (7CB740)")]
    public bool HasRecluseMixSpell;

    /// <summary>True when the three elements gathered are all different</summary>
    [FieldOffset(0x46B3)]
    [Source("set to 1 once three elements are gathered and cleared when any two of them are equal (7CB740)")]
    public bool AreRecluseElementsDistinct;

    /// <summary>The three elements gathered by the Recluse, in order</summary>
    [FieldOffset(0x46B5)]
    [Source("copied from the elements the player has gathered (7CB740)")]
    public fixed byte RecluseElements[3];

    [FieldOffset(0x46B8)]
    public Vector4 Unk_46B8;

    /// <summary>True when the matchmaking panel is shown</summary>
    [FieldOffset(0x46F8)]
    [Source("filled by 7CB320 from the MatchingViewModel of the popup menus")]
    public bool IsMatchingPanelShown;

    /// <summary>True when the panel of a Remembrance is shown</summary>
    [FieldOffset(0x4908)]
    [Source("text \"_UpdateRecollectionPanel\" (7CE920)")]
    public bool IsRemembrancePanelShown;

    /// <summary>First line of the Remembrance panel</summary>
    [FieldOffset(0x4910)]
    [Source("text looked up by 7CE920")]
    public nint RemembranceText;

    /// <summary>True when the Remembrance panel has a second line</summary>
    [FieldOffset(0x4950)]
    [Source("set beside the second text (7CE920)")]
    public bool HasRemembranceSecondLine;

    /// <summary>Second line of the Remembrance panel</summary>
    [FieldOffset(0x4958)]
    [Source("one of two texts, picked by an event flag (7CE920)")]
    public nint RemembranceSecondText;

    /// <summary>Number of map pins shown on the HUD</summary>
    [FieldOffset(0xC1A8)]
    [Source("count of the pin list before it, filled by 7CA940")]
    public ulong MapPinCount;

    /// <summary>How the quick item was switched this frame; 0 not at all, 1 to the item before or after or when the item list opens, 2 back to the first item</summary>
    [FieldOffset(0xC1C0)]
    [Source("set by the shortcut control (7D1490); with 2 it calls 1F7540, which picks the first usable slot")]
    public byte QuickItemSwitch;

    /// <summary>Direction the quick item was switched in this frame; -1 to the item before, 1 to the next one</summary>
    [FieldOffset(0xC1C1)]
    [Source("copied to QuickItemScrollDirection when the item is switched (7CBDF0)")]
    public sbyte QuickItemSwitchDirection;

    /// <summary>Not 0 in the frame the left weapon was switched</summary>
    [FieldOffset(0xC1C3)]
    [Source("handed to the left weapon slot (7CBDF0)")]
    public byte LeftWeaponSwitch;

    /// <summary>Not 0 in the frame the right weapon was switched</summary>
    [FieldOffset(0xC1C6)]
    [Source("handed to the right weapon slot (7CBDF0)")]
    public byte RightWeaponSwitch;

    /// <summary>Gauges of the status build-up of the player</summary>
    [FieldOffset(0xC988)]
    [Source("constructor 7E0930")]
    public MenuResistGauge ResistGauges;

    /// <summary>True to show the Murk and Sovereign Sigil counters this frame</summary>
    [FieldOffset(0xC9B0)]
    [Source("set each frame by the character change window (949670), cleared by 7CBDF0")]
    public bool AreCurrenciesAsked;

    /// <summary>Horizontal position of the lock-on marker on a 1920x1080 screen</summary>
    [FieldOffset(0xC9C0)]
    [Source("written after the lock target update (7D9150)")]
    public float LockOnScreenX;

    /// <summary>Vertical position of the lock-on marker on a 1920x1080 screen</summary>
    [FieldOffset(0xC9C4)]
    [Source("written after the lock target update (7D9150)")]
    public float LockOnScreenY;

    /// <summary>True when the locked-on target is on the screen</summary>
    [FieldOffset(0xC9D4)]
    [Source("written by 7D9150, copied to IsLockOnMarkerShown")]
    public bool HasLockOnMarker;

    [FieldOffset(0xC9D5)]
    public byte Unk_C9D5;

    /// <summary>Weak point markers to draw, entries of 0x40 bytes</summary>
    [FieldOffset(0xC9E8)]
    [Source("list of 0x40-byte entries made from the weak points of LockTgtManImp (7DB2F0)")]
    public nint WeakPointMarkersBegin;

    /// <summary>End of the entries at WeakPointMarkersBegin</summary>
    [FieldOffset(0xC9F0)]
    [Source("end of that list (7DB2F0)")]
    public nint WeakPointMarkersEnd;

    /// <summary>End of the memory at WeakPointMarkersBegin</summary>
    [FieldOffset(0xC9F8)]
    [Source("end of the memory of that list (7DB2F0)")]
    public nint WeakPointMarkersCapacity;

    /// <summary>Horizontal position of the Recluse's target on a 1920x1080 screen</summary>
    [FieldOffset(0xCA00)]
    [Source("written by 7D92F0, laid out like the lock-on marker")]
    public float RecluseTargetScreenX;

    /// <summary>Vertical position of the Recluse's target on a 1920x1080 screen</summary>
    [FieldOffset(0xCA04)]
    [Source("written by 7D92F0")]
    public float RecluseTargetScreenY;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xCA10)]
    public Vector4 Unk_CA10;

    /// <summary>Horizontal position of the marker of a transformed player on a 1920x1080 screen</summary>
    [FieldOffset(0xCA20)]
    [Source("written by 7DBA10")]
    public float FriendScreenX;

    /// <summary>Vertical position of the marker of a transformed player on a 1920x1080 screen</summary>
    [FieldOffset(0xCA24)]
    [Source("written by 7DBA10")]
    public float FriendScreenY;

    /// <summary>True when a nearby player with special effect state 508 is on the screen</summary>
    [FieldOffset(0xCA30)]
    [Source("7DBA10 sets it for a player, or a creature of theirs, that has special effect state 508 and is nearer than MenuCommonParam.compassFriendGuestInnerDistance; copied to IsFriendMarkerShown")]
    public bool HasFriendMarker;

    /// <summary>Not named yet. Seen: set to argument rdx; set to FFh.</summary>
    [FieldOffset(0xCA40)]
    public byte Unk_CA40;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 72D39BA.</summary>
    [FieldOffset(0xCA48)]
    public ulong Unk_CA48;

    /// <summary>Characters shown by the analysis camera of the Scholar, a tree</summary>
    [FieldOffset(0xCA50)]
    [Source("tree head, filled by 7D76C0 for hero type 9, the Scholar")]
    public nint AnalyzedCharacters;

    /// <summary>Number of entries in AnalyzedCharacters</summary>
    [FieldOffset(0xCA58)]
    [Source("size of that tree (7D76C0)")]
    public ulong AnalyzedCharacterCount;

    /// <summary>Character of the first enemy HP bar; 8 entries of 0x70 bytes follow each other from here</summary>
    [FieldOffset(0xCA60)]
    [Source("first of 8 entries of 0x70 bytes written by 7D8C40, all bits set when free")]
    public ulong EnemyTagChrHandle;

    /// <summary>Horizontal position of the first enemy HP bar on a 1920x1080 screen</summary>
    [FieldOffset(0xCA70)]
    [Source("screen position worked out by 7D8C40")]
    public float EnemyTagScreenX;

    /// <summary>Vertical position of the first enemy HP bar on a 1920x1080 screen</summary>
    [FieldOffset(0xCA74)]
    [Source("screen position worked out by 7D8C40")]
    public float EnemyTagScreenY;

    /// <summary>Damage number of the first enemy HP bar, summed over quick hits</summary>
    [FieldOffset(0xCA84)]
    [Source("raised by each hit (7DD520), cleared by EnemyTagDamageTime")]
    public int EnemyTagDamage;

    /// <summary>HP the first enemy had when its bar came up</summary>
    [FieldOffset(0xCA88)]
    [Source("7C8A90 copies it next to EnemyTagDamage into the shown values")]
    public int EnemyTagStartHp;

    /// <summary>Seconds since the first enemy was last seen or hurt</summary>
    [FieldOffset(0xCA8C)]
    [Source("frame time is added; the entry is freed at 1.5 seconds (7D8C40)")]
    public float EnemyTagIdleTime;

    /// <summary>Seconds since the first enemy was last hurt</summary>
    [FieldOffset(0xCA90)]
    [Source("frame time is added; the damage is cleared at 1.5 seconds (7D8C40)")]
    public float EnemyTagDamageTime;

    /// <summary>True when the first enemy HP bar can be drawn</summary>
    [FieldOffset(0xCA94)]
    [Source("set when the position is on the screen (7D8C40)")]
    public bool IsEnemyTagVisible;

    /// <summary>Status icons of the first enemy</summary>
    [FieldOffset(0xCAA8)]
    [Source("list of status icons of the entry (7D8C40)")]
    public nint EnemyTagIconsBegin;

    /// <summary>End of the icons at EnemyTagIconsBegin</summary>
    [FieldOffset(0xCAB0)]
    [Source("end of that list (7D8C40)")]
    public nint EnemyTagIconsEnd;

    /// <summary>Text id of the name on the first boss bar, -1 when unused; 3 entries of 0x68 bytes follow each other from here</summary>
    [FieldOffset(0xCDE0)]
    [Source("first of 3 entries of 0x68 bytes; set by 608090 for the event command that shows a boss bar, -1 from 5FF5C0 and 7C3BB0")]
    public int BossNameId;

    /// <summary>Entity group id of the characters on the first boss bar; 0 when the bar is for a single character</summary>
    [FieldOffset(0xCDE4)]
    [Source("608090 writes it only when the argument of the event command is a group id (5DF490); 5FF650 finds the bar again by it")]
    public uint BossEntityId;

    /// <summary>Characters whose HP the first boss bar adds up</summary>
    [FieldOffset(0xCDF0)]
    [Source("list of character handles, read by 7C8070 to sum their HP")]
    public nint BossHandlesBegin;

    /// <summary>End of the handles at BossHandlesBegin</summary>
    [FieldOffset(0xCDF8)]
    [Source("end of that list")]
    public nint BossHandlesEnd;

    /// <summary>Damage number of the first boss bar, summed over quick hits</summary>
    [FieldOffset(0xCE08)]
    [Source("raised by each hit, cleared 2.3 seconds after the last one (7D8020)")]
    public int BossDamage;

    /// <summary>Not named yet. Seen: add CS::CSFeManImp+CE08 BossDamage.</summary>
    [FieldOffset(0xCE0C)]
    public uint Unk_CE0C;

    /// <summary>True when damage was added to the first boss bar</summary>
    [FieldOffset(0xCE10)]
    [Source("set by each hit, cleared by 7D8020 once BossDamageTime was set back")]
    public bool HasBossNewDamage;

    /// <summary>Seconds since the first boss was last hurt</summary>
    [FieldOffset(0xCE14)]
    [Source("the damage is cleared at 2.3 seconds (7D8020)")]
    public float BossDamageTime;

    /// <summary>Status icons of the first boss bar</summary>
    [FieldOffset(0xCE28)]
    [Source("list of status icons of the entry (7D8020)")]
    public nint BossIconsBegin;

    /// <summary>End of the icons at BossIconsBegin</summary>
    [FieldOffset(0xCE30)]
    [Source("end of that list (7D8020)")]
    public nint BossIconsEnd;

    /// <summary>True when the first party slot holds a player; 7 entries of 0x98 bytes follow each other from here</summary>
    [FieldOffset(0xCF28)]
    [Source("first of 7 entries of 0x98 bytes written by 7DA8B0")]
    public bool IsPartySlotUsed;

    /// <summary>Not named yet. Seen: tested for 0.</summary>
    [FieldOffset(0xCF38)]
    public ulong Unk_CF38;

    /// <summary>Not named yet. Seen: compared with 8.</summary>
    [FieldOffset(0xCF50)]
    public ulong Unk_CF50;

    /// <summary>Player id of the first party member</summary>
    [FieldOffset(0xCF60)]
    [Source("player id of the member (7DA8B0)")]
    public int PartyPlayerId;

    /// <summary>Character the first party member plays, a HERO_TYPE value</summary>
    [FieldOffset(0xCF64)]
    [Source("virtual 178 of the player, the hero type (7DA8B0)")]
    public byte PartyHeroType;

    /// <summary>Maximum HP of the first party member before any reduction</summary>
    [FieldOffset(0xCF68)]
    [Source("unreduced maximum HP (7DA8B0)")]
    public int PartyMaxHp;

    /// <summary>HP of the first party member</summary>
    [FieldOffset(0xCF6C)]
    [Source("HP of the player data (7DA8B0)")]
    public int PartyHp;

    /// <summary>HP of the first party member plus what can be won back</summary>
    [FieldOffset(0xCF70)]
    [Source("HP plus recoverable HP (7DA8B0)")]
    public int PartyRecoverableHp;

    /// <summary>Part of the maximum HP the first party member has lost for now</summary>
    [FieldOffset(0xCF74)]
    [Source("unreduced maximum HP minus maximum HP (7DA8B0)")]
    public int PartyMaxHpLoss;

    /// <summary>Character of the first party member</summary>
    [FieldOffset(0xCF78)]
    [Source("written by 7DA8B0")]
    public ulong PartyChrHandle;

    /// <summary>True when the first party slot is a made-up entry for debugging</summary>
    [FieldOffset(0xCFB8)]
    [Source("set for the debug entries, whose name is the Japanese word for debug (7DA8B0)")]
    public bool IsPartySlotDummy;

    /// <summary>Horizontal screen position of the first other player's name; 7 entries of 0x60 bytes follow each other from here</summary>
    [FieldOffset(0xD350)]
    [Source("first of 7 entries of 0x60 bytes written by 7D9F80")]
    public float PlayerTagScreenX;

    /// <summary>Vertical screen position of the first other player's name</summary>
    [FieldOffset(0xD354)]
    [Source("written by 7D9F80")]
    public float PlayerTagScreenY;

    /// <summary>Distance from the camera to the first other player</summary>
    [FieldOffset(0xD360)]
    [Source("result of the screen projection; a tag off the screen is only kept within a MenuCommonParam distance (7D9F80)")]
    public float PlayerTagDistance;

    /// <summary>Direction the first other player is in, for tags held at the screen edge</summary>
    [FieldOffset(0xD364)]
    [Source("angle from the middle of the screen in degrees, 0 to 360 (7D9F80)")]
    public float PlayerTagDirection;

    /// <summary>True when the first player tag is in use</summary>
    [FieldOffset(0xD368)]
    [Source("cleared for free entries (7D9F80)")]
    public bool IsPlayerTagUsed;

    /// <summary>True when the first other player is on the screen</summary>
    [FieldOffset(0xD369)]
    [Source("the position lies on the screen and in front of the camera (7D9F80)")]
    public bool IsPlayerTagOnScreen;

    /// <summary>Not named yet. Seen: tested for 0.</summary>
    [FieldOffset(0xD378)]
    public ulong Unk_D378;

    /// <summary>Not named yet. Seen: compared with 8.</summary>
    [FieldOffset(0xD390)]
    public ulong Unk_D390;

    /// <summary>Character of the first other player</summary>
    [FieldOffset(0xD3A0)]
    [Source("written by 7D9F80")]
    public ulong PlayerTagChrHandle;

    /// <summary>Not named yet. Seen: copied to CS::CSFeManImp+2718.</summary>
    [FieldOffset(0xD3A8)]
    public byte Unk_D3A8;

    /// <summary>HP of the two other players at the last update</summary>
    [FieldOffset(0xD5F0)]
    [Source("7C5710 compares each with the HP of the other player's data, shows the loss as damage (7DD3F0) and stores the new HP")]
    public fixed int NetPlayerLastHps[2];

    /// <summary>First of the status icons the player has</summary>
    [FieldOffset(0xD608)]
    [Source("7CFE40 sorts and copies the list into StatusIcons")]
    public nint WantedStatusIcons;

    /// <summary>End of the status icons the player has</summary>
    [FieldOffset(0xD610)]
    [Source("end of the list at WantedStatusIcons (7CFE40)")]
    public nint WantedStatusIconsEnd;

    /// <summary>Place name of the area the player is in. A negative id is shown whenever it changes, a positive one only when nothing was shown before</summary>
    [FieldOffset(0xD8A8)]
    [Source("set by the map area code; compared with LastPlaceNameId (7CA750)")]
    public int MapPlaceNameId;

    /// <summary>Place name last shown as a banner</summary>
    [FieldOffset(0xD8AC)]
    [Source("written when the banner is shown (7CA750)")]
    public int LastPlaceNameId;

    /// <summary>Place name last reported to the sound system</summary>
    [FieldOffset(0xD8B0)]
    [Source("last id handed to the sound system")]
    public int SoundPlaceNameId;

    /// <summary>Place name of the current area, also kept in the save slot</summary>
    [FieldOffset(0xD8B4)]
    [Source("read for the save slot summary")]
    public int CurrentPlaceNameId;

    /// <summary>True to leave out one update of the place name banner, after an arrival</summary>
    [FieldOffset(0xD8B8)]
    [Source("set on arrival after a warp (C3CAF0); 7CA750 clears it and does nothing else that frame")]
    public bool IsPlaceNameSkipped;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xD8B9)]
    public byte Unk_D8B9;

    /// <summary>True to drop the next place name banner</summary>
    [FieldOffset(0xD8BA)]
    [Source("EMEVD 2012[08] Set Area Welcome Message State writes the inverse of its argument; 7CA750 then marks the next place name as shown without showing it and clears the flag")]
    public bool IsNextPlaceNameHidden;

    /// <summary>Place name text of a one-time banner asked for by the game; -1 for none</summary>
    [FieldOffset(0xD8C0)]
    [Source("set by 7C52C0; 7CA750 shows it when no place name banner is up and sets it back to -1")]
    public int BannerTextId;

    /// <summary>Kind of the banner asked for, 0 or 1; 0 wins over 1</summary>
    [FieldOffset(0xD8C4)]
    [Source("7C52C0 takes a new text only when its value is not above this one; back to 1 after use (7CA750)")]
    public byte BannerPriority;

    /// <summary>Text of the map point the player just discovered; -1 for none</summary>
    [FieldOffset(0xD8C8)]
    [Source("same use as in ER, function 7BEE60")]
    public int DiscoveredPointTextId;

    /// <summary>True to keep DiscoveredPointTextId for one more frame</summary>
    [FieldOffset(0xD8CC)]
    [Source("written by EMEVD 2012[08] together with IsNextPlaceNameHidden; cleared each frame (7C8F20)")]
    public bool IsDiscoveredPointKept;

    /// <summary>Item pickup entry last copied to the HUD</summary>
    [FieldOffset(0xD8D0)]
    [Source("7C9280 compares it with CSItemGetMenuManImpl.FirstEntry and stores that entry after copying it (7C9595)")]
    public nint LastItemGetEntry;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 50; address passed as rcx to 7BEB70.</summary>
    [FieldOffset(0xD8D8)]
    public ulong Unk_D8D8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); tested for 0; set to 0.</summary>
    [FieldOffset(0xD8E0)]
    public ulong Unk_D8E0;

    /// <summary>Not named yet. Seen: is an index into a table; points to a table of 8-byte steps (UInt64); set to 0.</summary>
    [FieldOffset(0xD8E8)]
    public ulong Unk_D8E8;

    /// <summary>Not named yet. Seen: is an index into a table; used in sub with a calculation with CS::CSFeManImp+D8F0; tested for 0.</summary>
    [FieldOffset(0xD8F0)]
    public ulong Unk_D8F0;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (and CS::CSFeManImp+D8F8); is an index into a table; set to 0.</summary>
    [FieldOffset(0xD8F8)]
    public ulong Unk_D8F8;

    /// <summary>Number of gained permanent buffs waiting to be announced</summary>
    [FieldOffset(0xD900)]
    [Source("size of the queue 7C5080 adds permanent buff ids to; 7C9A00 shows them one after another")]
    public ulong GainedBuffCount;

    /// <summary>Log of game messages on the HUD</summary>
    [FieldOffset(0xD908)]
    [Source("constructor")]
    public TextLogViewModel TextLog;

    /// <summary>Big text effects such as a boss defeated</summary>
    [FieldOffset(0xEBD0)]
    [Source("constructor")]
    public TextEffectViewModel TextEffect;

    /// <summary>Summary of an item just picked up</summary>
    [FieldOffset(0xEDA8)]
    [Source("constructor")]
    public ItemSummaryViewModel ItemSummary;

    /// <summary>Not named yet. Seen: compared with 0; address passed as rcx to 80D540; address passed as rcx to 80D6C0.</summary>
    [FieldOffset(0xEF38)]
    public ulong Unk_EF38;

    /// <summary>Number of map pins the game asks the HUD to show</summary>
    [FieldOffset(0xFE50)]
    [Source("count of the 0x40-byte entries before it (7CA940)")]
    public ulong RequestedMapPinCount;

    /// <summary>Source of the map pins on the HUD</summary>
    [FieldOffset(0xFE58)]
    [Source("vtable of an embedded CS::FeMapPinViewModel, whose own fields aren't traced")]
    public nint MapPins;

    /// <summary>True to show the save icon this frame</summary>
    [FieldOffset(0xFE78)]
    [Source("inferred: set by the save step (C383C0, C3A900) when a save was started or is running, copied to the view and cleared each frame (7C8F20)")]
    public bool IsSaveIconAsked;

    /// <summary>Clock shown on the HUD while time passes</summary>
    [FieldOffset(0xFE80)]
    [Source("made elsewhere, 0 from the constructor")]
    public ClockView* Clock;

    /// <summary>Key guide on the HUD</summary>
    [FieldOffset(0xFE90)]
    [Source("vtable of an embedded CS::OperationGuideViewModel, whose own fields aren't traced")]
    public nint OperationGuide;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xFEB1)]
    public byte Unk_FEB1;

    [FieldOffset(0xFEC8)]
    public float Unk_FEC8;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +8 (UInt8); points to an object: reads its +14 (Float32).</summary>
    [FieldOffset(0xFED8)]
    public ulong Unk_FED8;

    /// <summary>Not named yet. Seen: compared with 0; address passed as rcx to 6028B0.</summary>
    [FieldOffset(0xFEE0)]
    public uint Unk_FEE0;

    /// <summary>Not named yet. Seen: address passed as rdx to 518F30; address passed as rdx to 5F7FB0; shr 1Ch.</summary>
    [FieldOffset(0xFEE8)]
    public uint Unk_FEE8;

    /// <summary>Not named yet. Seen: tested for 0.</summary>
    [FieldOffset(0xFEF0)]
    public ulong Unk_FEF0;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xFF40)]
    public ulong Unk_FF40;

    /// <summary>Debug: True to grey out everything the character can do</summary>
    [FieldOffset(0xFF48)]
    [Source("greys out the character skill, ultimate art, summons and element mix (7CBDF0, 7CBA80, 7CB740); 0 from the constructor and never written")]
    public bool AreSkillsGreyed;

    /// <summary>Debug: True to stop the HUD from being updated</summary>
    [FieldOffset(0xFF49)]
    [Source("7C5710 leaves out the HUD update 7C8F20 when set; 0 from the constructor")]
    public bool IsUpdateStopped;

    /// <summary>Debug: HUD layout to use whatever the game asks for; -1 for none</summary>
    [FieldOffset(0xFF4A)]
    [Source("used in place of RequestedHudMode when not negative (7C4B10); starts at -1")]
    public sbyte ForcedHudMode;

    /// <summary>Debug: True to show made-up boss bars</summary>
    [FieldOffset(0xFF58)]
    [Source("the entry that begins here replaces all three boss bars (7C8070)")]
    public bool IsBossBarForced;

    /// <summary>Not named yet. Seen: copied to CS::CSFeManImp+1A29.</summary>
    [FieldOffset(0xFF59)]
    public byte Unk_FF59;

    /// <summary>Not named yet. Seen: copied to CS::CSFeManImp+1A2A.</summary>
    [FieldOffset(0xFF5A)]
    public byte Unk_FF5A;

    /// <summary>Not named yet. Seen: copied to CS::CSFeManImp+1A30 BossBarHandle.</summary>
    [FieldOffset(0xFF60)]
    public ulong Unk_FF60;

    /// <summary>Not named yet. Seen: copied to CS::CSFeManImp+1A38.</summary>
    [FieldOffset(0xFF68)]
    public uint Unk_FF68;

    /// <summary>Not named yet. Seen: copied to CS::CSFeManImp+1A3C.</summary>
    [FieldOffset(0xFF6C)]
    public uint Unk_FF6C;

    /// <summary>Not named yet. Seen: copied to CS::CSFeManImp+1A40 BossBarHp; passed as xmm0 to 114AC0.</summary>
    [FieldOffset(0xFF70)]
    public Vector4 Unk_FF70;

    /// <summary>Not named yet. Seen: copied to CS::CSFeManImp+1A50.</summary>
    [FieldOffset(0xFF80)]
    public byte Unk_FF80;

    /// <summary>Not named yet. Seen: copied to CS::CSFeManImp+1A58 BossBarName.</summary>
    [FieldOffset(0xFF88)]
    public ulong Unk_FF88;

    /// <summary>Not named yet. Seen: copied to CS::CSFeManImp+1A90.</summary>
    [FieldOffset(0xFFC0)]
    public ulong Unk_FFC0;

    /// <summary>Not named yet. Seen: copied to CS::CSFeManImp+1A98 BossBarDamage.</summary>
    [FieldOffset(0xFFC8)]
    public uint Unk_FFC8;

    /// <summary>Not named yet. Seen: copied to CS::CSFeManImp+1A9C.</summary>
    [FieldOffset(0xFFCC)]
    public uint Unk_FFCC;

    /// <summary>Not named yet. Seen: copied to CS::CSFeManImp+1AA0.</summary>
    [FieldOffset(0xFFD0)]
    public byte Unk_FFD0;

    /// <summary>Not named yet. Seen: passed as rdx to 8124B5.</summary>
    [FieldOffset(0xFFE0)]
    public ulong Unk_FFE0;

    /// <summary>Not named yet. Seen: passed as r8 to 8124B5.</summary>
    [FieldOffset(0xFFE8)]
    public ulong Unk_FFE8;

    /// <summary>Not named yet. Seen: copied to CS::CSFeManImp+1AC8.</summary>
    [FieldOffset(0xFFF8)]
    public uint Unk_FFF8;

    /// <summary>Not named yet. Seen: copied to CS::CSFeManImp+1ACC; returned by 7C8070; passed as xmm0 to 7CECA0.</summary>
    [FieldOffset(0xFFFC)]
    public byte Unk_FFFC;

    /// <summary>False to turn the compass off</summary>
    [FieldOffset(0x10000)]
    [Source("7D0100 hides the compass when it is 0")]
    public bool IsCompassEnabled;

    /// <summary>Degrees that all markers on the compass are turned by</summary>
    [FieldOffset(0x10004)]
    [Source("added to the direction of every marker before CompassHeading is taken off (7D8210)")]
    public int CompassNorthOffset;

    /// <summary>Debug: True to show a test icon among the status icons</summary>
    [FieldOffset(0x10010)]
    [Source("7CFE40 adds TestIconId to the status icons when set; no code of the game sets it")]
    public bool IsTestIconShown;

    /// <summary>Debug: True to fill all places with the test icon</summary>
    [FieldOffset(0x10011)]
    [Source("53AA9A1 goes on filling the places of the status icons while it is set")]
    public bool IsTestIconRepeated;

    /// <summary>Debug: Icon shown by IsTestIconShown</summary>
    [FieldOffset(0x10014)]
    [Source("7CFE40 loads this icon; 4E26h by default")]
    public int TestIconId;

    /// <summary>False to turn the place name banners off</summary>
    [FieldOffset(0x10030)]
    [Source("tested before a place name banner is shown")]
    public bool IsPlaceNameEnabled;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x10031)]
    public byte Unk_10031;

    /// <summary>Not named yet. Seen: tested for 0; set to -1.</summary>
    [FieldOffset(0x10034)]
    public ulong Unk_10034;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x1003C)]
    public byte Unk_1003C;

    /// <summary>Not named yet. Seen: compared with 74h; tested for 0; set to -1.</summary>
    [FieldOffset(0x10040)]
    public ulong Unk_10040;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x10048)]
    public ushort Unk_10048;

    /// <summary>Not named yet. Seen: compared with 0; compared with 1; passed as rdx to 786710.</summary>
    [FieldOffset(0x1004C)]
    public uint Unk_1004C;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x10050)]
    public uint Unk_10050;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x10054)]
    public byte Unk_10054;

    /// <summary>Debug: True to always show the friend marker</summary>
    [FieldOffset(0x1005D)]
    [Source("puts the friend marker at 960, 300 (7C8F20)")]
    public bool IsFriendMarkerForced;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x1005E)]
    public byte Unk_1005E;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x1005F)]
    public byte Unk_1005F;

    /// <summary>Not named yet. Seen: copied to CS::CSFeManImp+4950 HasRemembranceSecondLine; tested for 0; set to 0.</summary>
    [FieldOffset(0x10060)]
    public ushort Unk_10060;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x10062)]
    public byte Unk_10062;

    /// <summary>Not named yet. Seen: compared with 2; compared with -1; compared with 1.</summary>
    [FieldOffset(0x10064)]
    public ulong Unk_10064;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x1006C)]
    public byte Unk_1006C;
}
