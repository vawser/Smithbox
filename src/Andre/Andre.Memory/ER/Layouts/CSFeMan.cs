using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFeManImp. HUD manager: gathers what the HUD shows each frame. Members up to 0x4E60 are the view data rebuilt every frame; later ones hold what the game asked for</summary>
[GameClass("CS::CSFeManImp", Vtable = 0x2AA2AF8, Size = 0x8420)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8420)]
public unsafe struct CSFeMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +18 (UInt64); set through 76B9E0 to argument rdx, by 767340; set to argument rdx.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>The menu manager</summary>
    [FieldOffset(0x18)]
    [Source("ctor argument, used as the menu manager")]
    public CSMenuMan* MenuMan;

    /// <summary>Not named yet. Seen: compared with 0; address passed as rcx to 7AA930; address passed as rcx to 1BCBF0.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>HUD layout asked for; 3 is the normal HUD, 1 is used by the world map, 0 hides nearly everything</summary>
    [FieldOffset(0x78)]
    [Source("set by the popup menus (76FAE0), switched on in 776650; 3 from the constructor")]
    public sbyte RequestedHudMode;

    /// <summary>True when the bars of the player are shown</summary>
    [FieldOffset(0x80)]
    [Source("first member of the player block filled by 773DB0")]
    public bool IsPlayerStatusShown;

    /// <summary>HP of the player as shown</summary>
    [FieldOffset(0x84)]
    [Source("read from the player data HP in 773DB0")]
    public int PlayerHp;

    /// <summary>End of the recoverable part of the HP bar: HP plus what can be won back</summary>
    [FieldOffset(0x88)]
    [Source("HP plus the recoverable HP of the player data")]
    public int PlayerRecoverableHp;

    /// <summary>Part of the maximum HP the player has lost for now, shown as a blocked piece of the bar</summary>
    [FieldOffset(0x8C)]
    [Source("unreduced maximum HP minus maximum HP (773DB0)")]
    public int PlayerMaxHpLoss;

    /// <summary>Maximum HP of the player as shown</summary>
    [FieldOffset(0x90)]
    [Source("read from the player data max HP in 773DB0")]
    public int PlayerMaxHp;

    /// <summary>True when the HP bar is shown</summary>
    [FieldOffset(0x94)]
    [Source("set beside the HP values (773DB0); 7692A0 clears it when the auto-hide of the HP bar runs")]
    public bool IsHpShown;

    /// <summary>True when an effect lets the player win back lost HP</summary>
    [FieldOffset(0x95)]
    [Source("tests special effect state 449 on the player")]
    public bool HasRecoverableHpEffect;

    /// <summary>FP of the player as shown</summary>
    [FieldOffset(0x98)]
    [Source("read from the player data FP")]
    public int PlayerFp;

    /// <summary>Maximum FP of the player as shown</summary>
    [FieldOffset(0xA4)]
    [Source("read from the player data max FP")]
    public int PlayerMaxFp;

    /// <summary>True when the FP bar is shown</summary>
    [FieldOffset(0xA8)]
    [Source("filled beside the FP values")]
    public bool IsFpShown;

    /// <summary>Stamina of the player as shown</summary>
    [FieldOffset(0xAC)]
    [Source("read from the player data stamina")]
    public int PlayerStamina;

    /// <summary>Maximum stamina of the player as shown</summary>
    [FieldOffset(0xB8)]
    [Source("read from the player data max stamina")]
    public int PlayerMaxStamina;

    /// <summary>True when the stamina bar is shown</summary>
    [FieldOffset(0xBC)]
    [Source("filled beside the stamina values")]
    public bool IsStaminaShown;

    /// <summary>True while the pouch button is held</summary>
    [FieldOffset(0xC0)]
    [Source("773DB0 sets it while PouchButtonTime is above 0; the view 8D1F50 then swaps the quick slots for the pouch")]
    public bool IsPouchButtonHeld;

    /// <summary>True when the spell slot is shown</summary>
    [FieldOffset(0xC8)]
    [Source("cleared with the spell slot in 776650, 7692A0 and 76B750")]
    public bool IsSpellShown;

    /// <summary>True when the spell slot holds a spell</summary>
    [FieldOffset(0xD0)]
    [Source("775E40 sets it when the slot's item ID is not -1; 8D37C0 shows the item of the slot with it")]
    public bool HasSpell;

    /// <summary>Name of the shown spell</summary>
    [FieldOffset(0x1A0)]
    [Source("menu text of the slot's item (84AAB0 in 775E40), shown by 8D37C0")]
    public nint SpellName;

    /// <summary>True when the shown spell cannot be cast now</summary>
    [FieldOffset(0x211)]
    [Source("set in the spell slot block when the spell cannot be cast")]
    public bool IsSpellUnusable;

    /// <summary>True when the player lacks the FP for the shown spell</summary>
    [FieldOffset(0x212)]
    [Source("775E40 compares the FP with the cost of the item (slot at D0)")]
    public bool HasTooLittleFpForSpell;

    /// <summary>True when the first of the next spells is shown; 2 entries of 0x50 bytes follow each other from here</summary>
    [FieldOffset(0x218)]
    [Source("773DB0 fills two entries of 0x50 bytes from the spells after the current one (250EE0)")]
    public bool IsNextSpellShown;

    /// <summary>True when the quick item slot is shown</summary>
    [FieldOffset(0x2B8)]
    [Source("cleared with the quick item slot in 776650, 7692A0 and 76B750")]
    public bool IsQuickItemShown;

    /// <summary>True when the quick item slot holds an item</summary>
    [FieldOffset(0x2C0)]
    [Source("like HasSpell, for the slot at 2C0 (775E40)")]
    public bool HasQuickItem;

    /// <summary>Number of the shown quick item the player holds</summary>
    [FieldOffset(0x388)]
    [Source("775E40 copies the count of the item, 999 for a negative one (slot at 2C0)")]
    public int QuickItemCount;

    /// <summary>Name of the shown quick item</summary>
    [FieldOffset(0x390)]
    [Source("menu text of the slot's item (84AAB0 in 775E40)")]
    public nint QuickItemName;

    /// <summary>True when the shown quick item cannot be used now</summary>
    [FieldOffset(0x401)]
    [Source("set in the quick item slot block like the spell slot")]
    public bool IsQuickItemUnusable;

    /// <summary>True when the player lacks the FP for the shown quick item</summary>
    [FieldOffset(0x402)]
    [Source("775E40 compares the FP with the cost of the item (slot at 2C0)")]
    public bool HasTooLittleFpForItem;

    /// <summary>True when the first of the next quick items is shown; 2 entries of 0x50 bytes follow each other from here</summary>
    [FieldOffset(0x408)]
    [Source("773DB0 fills two entries of 0x50 bytes from the quick items after the current one")]
    public bool IsNextQuickItemShown;

    /// <summary>True when the left weapon slot is shown</summary>
    [FieldOffset(0x4A8)]
    [Source("slot of ChrAsm slot -2, greyed when ArmStyle is 3 (773DB0, 771500); cleared in 776650")]
    public bool IsLeftWeaponShown;

    /// <summary>True when the left weapon slot holds an item</summary>
    [FieldOffset(0x4B0)]
    [Source("like HasSpell, for the slot at 4B0 (775E40)")]
    public bool HasLeftWeapon;

    /// <summary>Name of the shown left weapon</summary>
    [FieldOffset(0x580)]
    [Source("menu text of the slot's item (84AAB0 in 775E40)")]
    public nint LeftWeaponName;

    /// <summary>True when the left weapon cannot be used now</summary>
    [FieldOffset(0x5F1)]
    [Source("set like IsQuickItemUnusable for the slot at 4B0 (773DB0)")]
    public bool IsLeftWeaponUnusable;

    /// <summary>True when the right weapon slot is shown</summary>
    [FieldOffset(0x5F8)]
    [Source("slot of ChrAsm slot -1, greyed when ArmStyle is 2 (773DB0); cleared in 776650")]
    public bool IsRightWeaponShown;

    /// <summary>True when the right weapon slot holds an item</summary>
    [FieldOffset(0x600)]
    [Source("like HasSpell, for the slot at 600 (775E40)")]
    public bool HasRightWeapon;

    /// <summary>Name of the shown right weapon</summary>
    [FieldOffset(0x6D0)]
    [Source("menu text of the slot's item (84AAB0 in 775E40)")]
    public nint RightWeaponName;

    /// <summary>True when the right weapon cannot be used now</summary>
    [FieldOffset(0x741)]
    [Source("set like IsQuickItemUnusable for the slot at 600 (773DB0)")]
    public bool IsRightWeaponUnusable;

    /// <summary>True when the arrow and bolt slots are shown</summary>
    [FieldOffset(0x748)]
    [Source("76FE70 looks for bows and crossbows (weapon categories 10 and 11) in the hands, 773DB0 then fills two slots")]
    public bool IsAmmoShown;

    /// <summary>True when the first ammo slot holds arrows or bolts</summary>
    [FieldOffset(0x750)]
    [Source("like HasSpell, for the first ammo slot (775E40)")]
    public bool HasAmmo;

    /// <summary>Number of arrows or bolts in the first ammo slot; the second slot follows 0x148 bytes later</summary>
    [FieldOffset(0x818)]
    [Source("count of the first ammo slot (775E40); 769650 keeps a copy to see shots")]
    public int AmmoCount;

    /// <summary>Name of the arrows or bolts in the first ammo slot</summary>
    [FieldOffset(0x820)]
    [Source("menu text of the slot's item (84AAB0 in 775E40)")]
    public nint AmmoName;

    /// <summary>True when the first pouch slot is shown; 4 entries of 0x150 bytes follow each other from here</summary>
    [FieldOffset(0x9E0)]
    [Source("773DB0 fills four entries of 0x150 bytes from item slots 0x20 to 0x23; set by 76B750, cleared by 776650")]
    public bool IsPouchItemShown;

    /// <summary>True when the first pouch slot holds an item</summary>
    [FieldOffset(0x9E8)]
    [Source("like HasSpell, for the first pouch slot (775E40)")]
    public bool HasPouchItem;

    /// <summary>Number of the item in the first pouch slot the player holds</summary>
    [FieldOffset(0xAB0)]
    [Source("775E40 copies the count of the item, 999 for a negative one (slot at 9E8)")]
    public int PouchItemCount;

    /// <summary>Name of the item in the first pouch slot</summary>
    [FieldOffset(0xAB8)]
    [Source("menu text of the slot's item (84AAB0 in 775E40)")]
    public nint PouchItemName;

    /// <summary>True when the item in the first pouch slot cannot be used now</summary>
    [FieldOffset(0xB29)]
    [Source("set like IsQuickItemUnusable for the first pouch slot (773DB0)")]
    public bool IsPouchItemUnusable;

    /// <summary>True when the name of the weapon skill is shown</summary>
    [FieldOffset(0xF20)]
    [Source("gates the skill block")]
    public bool IsWeaponSkillShown;

    /// <summary>True when the weapon has a skill to show</summary>
    [FieldOffset(0xF28)]
    [Source("set when the SwordArtsParam row was found (773DB0)")]
    public bool HasWeaponSkill;

    /// <summary>Name of the weapon skill as shown</summary>
    [FieldOffset(0x1038)]
    [Source("text of SwordArtsParam.textId")]
    public nint WeaponSkillName;

    /// <summary>True when the weapon skill cannot be used now</summary>
    [FieldOffset(0x1068)]
    [Source("1 when the skill is blocked or 770F90 finds it cannot be used (774D7E)")]
    public bool IsWeaponSkillUnusable;

    /// <summary>True when the player lacks the FP for the weapon skill</summary>
    [FieldOffset(0x106A)]
    [Source("set when the FP of the player is below the cost worked out for the skill (773DB0)")]
    public bool HasTooLittleFpForSkill;

    /// <summary>True when the compass is shown</summary>
    [FieldOffset(0x1070)]
    [Source("part 11 of the auto-hide list, right before the compass heading (7692A0); cleared by 76B750")]
    public bool IsCompassShown;

    /// <summary>Direction the camera looks in, in degrees, for the compass</summary>
    [FieldOffset(0x1074)]
    [Source("view angle turned into degrees and wrapped with fmodf")]
    public float CompassHeading;

    /// <summary>Map markers shown on the compass, entries of 0x50 bytes</summary>
    [FieldOffset(0x1080)]
    [Source("776FD0 fills the list at 1078 from the marker list at WorldMapViewModel+300; entries of 0x50 bytes (777950)")]
    public nint CompassMarkersBegin;

    /// <summary>End of the entries at CompassMarkersBegin</summary>
    [FieldOffset(0x1088)]
    [Source("end of the entries, compared in 777950")]
    public nint CompassMarkersEnd;

    /// <summary>Memo markers near enough to be shown on the compass, entries of 0x50 bytes</summary>
    [FieldOffset(0x10A0)]
    [Source("filled like the markers from WorldMapViewModel+340 with MenuCommonParam.compassMemoDispDistance (777950)")]
    public nint CompassMemosBegin;

    /// <summary>End of the entries at CompassMemosBegin</summary>
    [FieldOffset(0x10A8)]
    [Source("end of the entries, compared in 777950")]
    public nint CompassMemosEnd;

    /// <summary>True when the compass shows a destination</summary>
    [FieldOffset(0x10B8)]
    [Source("set when the marker below is filled")]
    public bool HasCompassDestination;

    /// <summary>Angle between the direction the camera looks in and the destination, in degrees</summary>
    [FieldOffset(0x10BC)]
    [Source("CompassHeading minus the direction of the destination, wrapped to 360 (777950)")]
    public float CompassDestinationAngle;

    /// <summary>Players shown on the compass, entries of 0x50 bytes</summary>
    [FieldOffset(0x1110)]
    [Source("777260 fills it from the list of the other players with the MenuCommonParam compass distances; entries of 0x50 bytes")]
    public nint CompassPlayersBegin;

    /// <summary>End of the entries at CompassPlayersBegin</summary>
    [FieldOffset(0x1118)]
    [Source("end of the entries (777260)")]
    public nint CompassPlayersEnd;

    /// <summary>Runes the player holds, as shown</summary>
    [FieldOffset(0x1128)]
    [Source("read from the player game data soul count")]
    public int Runes;

    /// <summary>True when the rune counter is shown</summary>
    [FieldOffset(0x112C)]
    [Source("filled beside Runes")]
    public bool AreRunesShown;

    /// <summary>True when the rune arc icon is shown</summary>
    [FieldOffset(0x1130)]
    [Source("filled beside the rune counter from the rune arc state")]
    public bool IsRuneArcShown;

    /// <summary>True when the voice chat icon of the player is shown</summary>
    [FieldOffset(0x11F8)]
    [Source("set after the voice chat icon at 11B8 was filled (773DB0, CSVoiceChatManager)")]
    public bool IsVoiceIconShown;

    /// <summary>True when the points of a colosseum match are shown</summary>
    [FieldOffset(0x1200)]
    [Source("set in 76B750, cleared with the HP bar in 7692A0; 8D2E20 shows ColosseumScore only with it")]
    public bool IsColosseumScoreShown;

    /// <summary>Points of the player's side in the colosseum match, -1 outside one</summary>
    [FieldOffset(0x1204)]
    [Source("first result of A43430, made from PlayerGameData ColosseumScore; -1 when no match runs (7753FD)")]
    public int ColosseumScore;

    /// <summary>True when the icon of the player's colosseum rank is shown</summary>
    [FieldOffset(0x1208)]
    [Source("set in 76B750, cleared with the HP bar in 7692A0; the rank icon from 73E220 follows at 1210")]
    public bool IsColosseumRankShown;

    /// <summary>True when the first enemy HP bar is shown; 8 entries of 0x128 bytes follow each other from here</summary>
    [FieldOffset(0x1250)]
    [Source("7729A0 copies IsEnemyTagVisible; 776480 clears 8 entries of 0x128 bytes")]
    public bool IsEnemyTagShown;

    /// <summary>Character of the first enemy HP bar shown</summary>
    [FieldOffset(0x1258)]
    [Source("copy of EnemyTagChrHandle (7729A0)")]
    public ulong EnemyTagHandle;

    /// <summary>Horizontal position of the first enemy HP bar</summary>
    [FieldOffset(0x1260)]
    [Source("EnemyTagScreenX as a whole number (7729A0)")]
    public int EnemyTagX;

    /// <summary>Vertical position of the first enemy HP bar</summary>
    [FieldOffset(0x1264)]
    [Source("EnemyTagScreenY as a whole number (7729A0)")]
    public int EnemyTagY;

    /// <summary>HP on the first enemy HP bar</summary>
    [FieldOffset(0x1268)]
    [Source("HP of the character (7729A0)")]
    public int EnemyTagHp;

    /// <summary>Part of the maximum HP the first enemy has lost for now</summary>
    [FieldOffset(0x1270)]
    [Source("unreduced maximum HP minus maximum HP (7729A0)")]
    public int EnemyTagMaxHpLoss;

    /// <summary>Full length of the first enemy HP bar</summary>
    [FieldOffset(0x1274)]
    [Source("unreduced maximum HP (7729A0)")]
    public int EnemyTagMaxHp;

    /// <summary>Name on the first enemy HP bar</summary>
    [FieldOffset(0x1278)]
    [Source("menu text from 760A50 (7729A0)")]
    public nint EnemyTagName;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; address passed as rcx to 116C70.</summary>
    [FieldOffset(0x1280)]
    public ulong Unk_1280;

    /// <summary>Name of the role of the first enemy, for invaders and the like</summary>
    [FieldOffset(0x12B0)]
    [Source("menu text from RoleParam.roleNameId (D4B9D0 in 7729A0)")]
    public nint EnemyTagRoleName;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; address passed as rcx to 116C70.</summary>
    [FieldOffset(0x12B8)]
    public ulong Unk_12B8;

    /// <summary>Damage number shown on the first enemy HP bar</summary>
    [FieldOffset(0x132C)]
    [Source("copy of EnemyTagDamage (7729A0)")]
    public int EnemyTagDamageShown;

    /// <summary>HP the first enemy had when its bar came up</summary>
    [FieldOffset(0x1330)]
    [Source("copy of EnemyTagStartHp (7729A0)")]
    public int EnemyTagStartHpShown;

    /// <summary>Colour of the role name of the first enemy</summary>
    [FieldOffset(0x1334)]
    [Source("RoleParam.roleNameColor (D4BCF0 in 7729A0)")]
    public byte EnemyTagRoleColor;

    /// <summary>True when the first boss bar is shown; 3 entries of 0x128 bytes follow each other from here</summary>
    [FieldOffset(0x1B90)]
    [Source("set when the boss character exists (771C10); 776480 clears 3 entries of 0x128 bytes")]
    public bool IsBossBarShown;

    /// <summary>Character of the first boss bar</summary>
    [FieldOffset(0x1B98)]
    [Source("copy of BossChrHandle (771C10)")]
    public ulong BossBarHandle;

    /// <summary>HP on the first boss bar</summary>
    [FieldOffset(0x1BA8)]
    [Source("HP of the character (771C10)")]
    public int BossBarHp;

    /// <summary>Part of the maximum HP lost for now, on the first boss bar</summary>
    [FieldOffset(0x1BB0)]
    [Source("unreduced maximum HP minus maximum HP (771C10)")]
    public int BossBarMaxHpLoss;

    /// <summary>Full length of the first boss bar</summary>
    [FieldOffset(0x1BB4)]
    [Source("unreduced maximum HP (771C10)")]
    public int BossBarMaxHp;

    /// <summary>Name on the first boss bar</summary>
    [FieldOffset(0x1BB8)]
    [Source("menu text of BossNameId (762190 in 771C10)")]
    public nint BossBarName;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; address passed as rcx to 116C70.</summary>
    [FieldOffset(0x1BC0)]
    public ulong Unk_1BC0;

    /// <summary>Damage number shown on the first boss bar</summary>
    [FieldOffset(0x1C6C)]
    [Source("BossDamage plus the value after it (771C10)")]
    public int BossBarDamage;

    /// <summary>True when the name tag of the first other player is shown; 7 entries of 0x128 bytes follow each other from here</summary>
    [FieldOffset(0x1F08)]
    [Source("set for each used entry (775480); 776480 clears 7 entries of 0x128 bytes")]
    public bool IsPlayerTagShown;

    /// <summary>Character of the first player tag</summary>
    [FieldOffset(0x1F10)]
    [Source("copy of PlayerTagChrHandle (775480)")]
    public ulong PlayerTagHandle;

    /// <summary>Horizontal position of the first player tag</summary>
    [FieldOffset(0x1F18)]
    [Source("PlayerTagScreenX as a whole number (775480)")]
    public int PlayerTagX;

    /// <summary>Vertical position of the first player tag</summary>
    [FieldOffset(0x1F1C)]
    [Source("PlayerTagScreenY as a whole number (775480)")]
    public int PlayerTagY;

    /// <summary>HP on the first player tag</summary>
    [FieldOffset(0x1F20)]
    [Source("copy of PlayerTagHp (775480)")]
    public int PlayerTagHpShown;

    /// <summary>End of the recoverable part of the HP bar on the first player tag</summary>
    [FieldOffset(0x1F24)]
    [Source("copy of PlayerTagRecoverableHp (775480)")]
    public int PlayerTagRecoverableHpShown;

    /// <summary>Part of the maximum HP the first other player has lost for now, as shown</summary>
    [FieldOffset(0x1F28)]
    [Source("copy of PlayerTagMaxHpLoss (775480)")]
    public int PlayerTagMaxHpLossShown;

    /// <summary>Full length of the HP bar on the first player tag</summary>
    [FieldOffset(0x1F2C)]
    [Source("copy of PlayerTagMaxHp (775480)")]
    public int PlayerTagMaxHpShown;

    /// <summary>Name on the first player tag</summary>
    [FieldOffset(0x1F30)]
    [Source("menu text made from the text at 5CB0 (775480), same place as EnemyTagName")]
    public nint PlayerTagName;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; address passed as rcx to 116C70.</summary>
    [FieldOffset(0x1F38)]
    public ulong Unk_1F38;

    /// <summary>Name of the role of the first other player</summary>
    [FieldOffset(0x1F68)]
    [Source("menu text made from the text at 5C80 (775480), same place as EnemyTagRoleName")]
    public nint PlayerTagRoleName;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; address passed as rcx to 116C70.</summary>
    [FieldOffset(0x1F70)]
    public ulong Unk_1F70;

    /// <summary>Damage number shown on the first player tag</summary>
    [FieldOffset(0x1FE4)]
    [Source("copy of PlayerTagDamage (775480)")]
    public int PlayerTagDamageShown;

    /// <summary>True while the first status gauge counts down after the status took effect</summary>
    [FieldOffset(0x2760)]
    [Source("set when the time left of the MenuResistGauge entry is above 0 (775B60)")]
    public bool IsResistGaugeActive;

    /// <summary>True when the first status gauge is shown; 7 entries of 0x68 bytes follow each other from here</summary>
    [FieldOffset(0x2761)]
    [Source("set for each gauge with a fill above 0 (775B60); 776480 clears 7 entries of 0x68 bytes")]
    public bool IsResistGaugeShown;

    /// <summary>Filled length of the first status gauge, 1920 at most</summary>
    [FieldOffset(0x2764)]
    [Source("fill ratio times the gauge length (775B60)")]
    public int ResistGaugeFill;

    /// <summary>Full length of the first status gauge</summary>
    [FieldOffset(0x2774)]
    [Source("length from the resistance, times 1920 (77B980 in 775B60)")]
    public int ResistGaugeLength;

    /// <summary>True when the notices of picked up items are shown</summary>
    [FieldOffset(0x29F8)]
    [Source("set each frame by 7730A0, cleared in HUD mode 2 (776650)")]
    public bool IsItemPickupShown;

    /// <summary>Number of entries in the item log</summary>
    [FieldOffset(0x3638)]
    [Source("7730A0 adds entries of 0x138 bytes behind 2A00 up to 10")]
    public ulong ItemLogCount;

    /// <summary>True in a frame with new picked up items</summary>
    [FieldOffset(0x3640)]
    [Source("LastItemGetEntry differs from the head of the item-get list (7730A0)")]
    public bool HasItemLogChanged;

    /// <summary>True when an action button prompt is shown</summary>
    [FieldOffset(0x3648)]
    [Source("set with the prompt texts (771600)")]
    public bool IsActionPromptShown;

    /// <summary>True when the line with the action is shown</summary>
    [FieldOffset(0x3650)]
    [Source("set after ActionPromptText was filled (771600)")]
    public bool HasPromptText;

    /// <summary>Text of the action button prompt</summary>
    [FieldOffset(0x3658)]
    [Source("menu text of CSActionButtonManImp.DisplayedTextId (771600)")]
    public nint ActionPromptText;

    /// <summary>True when the player can switch between several prompts</summary>
    [FieldOffset(0x3690)]
    [Source("set when A64C80 counts two prompts or more (771600)")]
    public bool HasSeveralPrompts;

    /// <summary>True when the player cannot switch between the prompts now</summary>
    [FieldOffset(0x3691)]
    [Source("taken from CSActionButtonManImp.IsSwitchAllowed (771600)")]
    public bool IsPromptSwitchGreyed;

    /// <summary>Text of the key guide that switches between prompts</summary>
    [FieldOffset(0x3698)]
    [Source("GR_KeyGuide text 130005 (771600)")]
    public nint SwitchPromptText;

    /// <summary>True when the key guide of the distant view is shown</summary>
    [FieldOffset(0x36D0)]
    [Source("set while CSDistViewManagerImp is active (771A40)")]
    public bool IsDistantViewGuideShown;

    /// <summary>Text of the key guide of the distant view</summary>
    [FieldOffset(0x36D8)]
    [Source("GR_KeyGuide text (771A40)")]
    public nint DistantViewGuideText;

    /// <summary>State of the lock-on marker; 0 hidden, 1 shown, 2 precision aiming</summary>
    [FieldOffset(0x3710)]
    [Source("set in the lock-on block")]
    public int LockOnMarkerState;

    /// <summary>Horizontal screen position of the lock-on marker</summary>
    [FieldOffset(0x3714)]
    [Source("converted from the float screen position")]
    public int LockOnMarkerX;

    /// <summary>Vertical screen position of the lock-on marker</summary>
    [FieldOffset(0x3718)]
    [Source("converted from the float screen position")]
    public int LockOnMarkerY;

    /// <summary>Small message shown at the bottom of the HUD</summary>
    [FieldOffset(0x3728)]
    [Source("text from GR_MenuText chosen by the message queue")]
    public nint SmallMessage;

    /// <summary>Seconds the small message has been shown</summary>
    [FieldOffset(0x3758)]
    [Source("counts up while a message shows, the next one follows after 3 seconds")]
    public float SmallMessageTime;

    /// <summary>True when the small message is shown</summary>
    [FieldOffset(0x375C)]
    [Source("set with the message")]
    public bool IsSmallMessageShown;

    /// <summary>FeTextEffectParam row of the big text effect to play</summary>
    [FieldOffset(0x3760)]
    [Source("FeTextEffectParam id from the ESD command and 7676A0")]
    public int TextEffectId;

    /// <summary>Place name banner to show</summary>
    [FieldOffset(0x3768)]
    [Source("menu text of MapPlaceNameId (7738A0)")]
    public nint PlaceNameText;

    /// <summary>One-time banner of priority 0 to show</summary>
    [FieldOffset(0x37A0)]
    [Source("menu text of BannerTextId when BannerPriority is 0 (7738A0)")]
    public nint UrgentBannerText;

    /// <summary>One-time banner of priority 1 to show</summary>
    [FieldOffset(0x37D8)]
    [Source("menu text of BannerTextId when BannerPriority is 1 (7738A0)")]
    public nint BannerText;

    /// <summary>True when the status icons are shown</summary>
    [FieldOffset(0x4332)]
    [Source("set with the status icon list")]
    public bool AreStatusIconsShown;

    /// <summary>True when the save icon is shown</summary>
    [FieldOffset(0x4338)]
    [Source("copied from IsSaveIconAsked each frame (772F00), read by the view 9B26E0")]
    public bool IsSaveIconShown;

    /// <summary>True while the player looks through the distant view</summary>
    [FieldOffset(0x4340)]
    [Source("set while CSDistViewManagerImp is active (7726A0)")]
    public bool IsDistantViewActive;

    /// <summary>Number of distant view marks on the HUD</summary>
    [FieldOffset(0x4D50)]
    [Source("count of the list filled by UpdateDistViewMarkPos")]
    public ulong DistantMarkCount;

    /// <summary>True when the panel of the spirit ashes is shown</summary>
    [FieldOffset(0x4D58)]
    [Source("set when a summon is possible or running (771ED0), cleared by 776480")]
    public bool IsSummonPanelShown;

    /// <summary>True when the panel tells that spirits can be summoned here</summary>
    [FieldOffset(0x4D59)]
    [Source("set when the player can summon and has no spirits yet (4B76F0 and 4B7BF0 in 771ED0)")]
    public bool IsSummonPossible;

    /// <summary>Name of the summoned spirit ash</summary>
    [FieldOffset(0x4DA0)]
    [Source("name of the used spirit ash (8756B0), empty without spirits (771ED0)")]
    public nint SummonName;

    /// <summary>Number of spirits the player has</summary>
    [FieldOffset(0x4DD8)]
    [Source("number of spirits of the player (4B7320 in 771ED0)")]
    public int SummonCount;

    /// <summary>Character of the first spirit; 5 entries of 0x18 bytes follow each other from here</summary>
    [FieldOffset(0x4DE0)]
    [Source("771ED0 fills five entries of 0x18 bytes, all ones for an unused one")]
    public ulong SummonHandle;

    /// <summary>HP of the first spirit</summary>
    [FieldOffset(0x4DE8)]
    [Source("HP of the spirit (771ED0)")]
    public int SummonHp;

    /// <summary>Part of the maximum HP the first spirit has lost for now</summary>
    [FieldOffset(0x4DF0)]
    [Source("unreduced maximum HP minus maximum HP (771ED0)")]
    public int SummonMaxHpLoss;

    /// <summary>Full length of the first spirit's HP bar</summary>
    [FieldOffset(0x4DF4)]
    [Source("unreduced maximum HP (771ED0)")]
    public int SummonMaxHp;

    /// <summary>True when the player is in a place where attacks and items are blocked</summary>
    [FieldOffset(0x4E58)]
    [Source("tests special effect state 457 on the player (773CE0)")]
    public bool IsNoAttackIconShown;

    /// <summary>How the quick item was switched this frame; 0 not at all, 1 to another one, 2 back to the first by holding the button</summary>
    [FieldOffset(0x4E68)]
    [Source("set by the shortcut control, which then changes the selected slot (7769E0)")]
    public byte QuickItemSwitch;

    /// <summary>How the spell was switched this frame; 0 not at all, 1 to another one, 2 back to the first by holding the button</summary>
    [FieldOffset(0x4E69)]
    [Source("set by the shortcut control, which then changes the selected slot (7769E0)")]
    public byte SpellSwitch;

    /// <summary>Not 0 in the frame the left weapon was switched</summary>
    [FieldOffset(0x4E6A)]
    [Source("set by the shortcut control (7769E0), handed to the left weapon slot (773DB0)")]
    public byte LeftWeaponSwitch;

    /// <summary>Not 0 in the frame the right weapon was switched</summary>
    [FieldOffset(0x4E6D)]
    [Source("set by the shortcut control (7769E0), handed to the right weapon slot (773DB0)")]
    public byte RightWeaponSwitch;

    /// <summary>Decides which parts of the HUD are hidden when nothing happens</summary>
    [FieldOffset(0x4E70)]
    [Source("constructor 769190 in 76B9E0")]
    public CSFeAutoHideCtrl AutoHide;

    /// <summary>Gauges of the status build-up of the player</summary>
    [FieldOffset(0x5978)]
    [Source("constructor 77B800 in 76B9E0; 775B60 walks its entries")]
    public MenuResistGauge ResistGauges;

    /// <summary>Seconds the pouch button has been held</summary>
    [FieldOffset(0x59A0)]
    [Source("773DB0 counts it up while the button is down and no menu is open")]
    public float PouchButtonTime;

    /// <summary>Small messages waiting to be shown, a ring of ids; -1 is empty</summary>
    [FieldOffset(0x59A4)]
    [Source("76F4B0 adds an id unless it is already queued; -1 marks a free entry")]
    public fixed int MessageQueue[6];

    /// <summary>Position in MessageQueue of the next message to show</summary>
    [FieldOffset(0x59BC)]
    [Source("index of the next message to show")]
    public int MessageQueueReadIndex;

    /// <summary>Position in MessageQueue where the next message is put</summary>
    [FieldOffset(0x59C0)]
    [Source("index 76F4B0 writes to")]
    public int MessageQueueWriteIndex;

    /// <summary>Horizontal position of the lock-on marker on a 1920x1080 screen</summary>
    [FieldOffset(0x59D0)]
    [Source("written after the lock target update (778430)")]
    public float LockOnScreenX;

    /// <summary>Vertical position of the lock-on marker on a 1920x1080 screen</summary>
    [FieldOffset(0x59D4)]
    [Source("written after the lock target update (778430)")]
    public float LockOnScreenY;

    /// <summary>True when the locked-on target is on the screen</summary>
    [FieldOffset(0x59E4)]
    [Source("with it 7725C0 shows the marker at LockOnScreenX and LockOnScreenY")]
    public bool HasLockOnMarker;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x59E5)]
    public byte Unk_59E5;

    /// <summary>Character of the first enemy HP bar; 8 entries of 0x40 bytes follow each other from here</summary>
    [FieldOffset(0x59F0)]
    [Source("first of 8 entries of 0x40 bytes written by 777D60")]
    public ulong EnemyTagChrHandle;

    /// <summary>Horizontal position of the first enemy HP bar on a 1920x1080 screen</summary>
    [FieldOffset(0x5A00)]
    [Source("written by 777D60 from the projected position")]
    public float EnemyTagScreenX;

    /// <summary>Vertical position of the first enemy HP bar on a 1920x1080 screen</summary>
    [FieldOffset(0x5A04)]
    [Source("written by 777D60 from the projected position")]
    public float EnemyTagScreenY;

    /// <summary>Damage number of the first enemy HP bar, summed over quick hits</summary>
    [FieldOffset(0x5A14)]
    [Source("779EE0 adds each hit, cleared 1.5 seconds after the last (777D60)")]
    public int EnemyTagDamage;

    /// <summary>HP the first enemy had when its bar came up</summary>
    [FieldOffset(0x5A18)]
    [Source("HP before the hit, handed in when the entry is made (779EE0)")]
    public int EnemyTagStartHp;

    /// <summary>Seconds since the first enemy was last seen or hurt</summary>
    [FieldOffset(0x5A1C)]
    [Source("the entry is freed at 1.5 seconds (777D60)")]
    public float EnemyTagIdleTime;

    /// <summary>Seconds since the first enemy was last hurt</summary>
    [FieldOffset(0x5A20)]
    [Source("EnemyTagDamage is cleared at 1.5 seconds (777D60)")]
    public float EnemyTagDamageTime;

    /// <summary>True when the first enemy HP bar can be drawn</summary>
    [FieldOffset(0x5A24)]
    [Source("set when the position is on the screen (777D60)")]
    public bool IsEnemyTagVisible;

    /// <summary>Text id of the name on the first boss bar, -1 when unused; 3 entries of 0x20 bytes follow each other from here</summary>
    [FieldOffset(0x5BF0)]
    [Source("first of 3 entries of 0x20 bytes written by 777850")]
    public int BossNameId;

    /// <summary>Character of the first boss bar</summary>
    [FieldOffset(0x5BF8)]
    [Source("set with BossNameId (777850)")]
    public ulong BossChrHandle;

    /// <summary>Damage number shown on the first boss bar, summed over quick hits</summary>
    [FieldOffset(0x5C00)]
    [Source("raised by each hit (76F9A0), cleared 2.3 seconds after the last one (777850)")]
    public int BossDamage;

    /// <summary>Not named yet. Seen: add CS::CSFeManImp+5C00 BossDamage.</summary>
    [FieldOffset(0x5C04)]
    public uint Unk_5C04;

    /// <summary>True when damage was added to the first boss bar</summary>
    [FieldOffset(0x5C08)]
    [Source("set by each hit (76F9A0), cleared by 777850 once BossDamageTime was set back")]
    public bool HasBossNewDamage;

    /// <summary>Seconds since the first boss was last hurt</summary>
    [FieldOffset(0x5C0C)]
    [Source("BossDamage is cleared at 2.3 seconds (777850)")]
    public float BossDamageTime;

    /// <summary>Horizontal screen position of the first other player's name; 7 entries of 0xB0 bytes follow each other from here</summary>
    [FieldOffset(0x5C60)]
    [Source("first of 7 entries of 0xB0 bytes (76F190), written by 7786B0")]
    public float PlayerTagScreenX;

    /// <summary>Vertical screen position of the first other player's name</summary>
    [FieldOffset(0x5C64)]
    [Source("written by 7786B0")]
    public float PlayerTagScreenY;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x5C70)]
    public byte Unk_5C70;

    /// <summary>Not named yet. Seen: copied to CS::CSFeManImp+1F0A; compared with 0.</summary>
    [FieldOffset(0x5C72)]
    public byte Unk_5C72;

    /// <summary>Not named yet. Seen: copied to CS::CSFeManImp+1FEC.</summary>
    [FieldOffset(0x5C73)]
    public byte Unk_5C73;

    /// <summary>Not named yet. Seen: address passed as rdx to 11E360; passed as rdx to 11E360.</summary>
    [FieldOffset(0x5C80)]
    public ulong Unk_5C80;

    /// <summary>Not named yet. Seen: passed as r8 to 11E360.</summary>
    [FieldOffset(0x5C90)]
    public ulong Unk_5C90;

    /// <summary>Not named yet. Seen: compared with 8.</summary>
    [FieldOffset(0x5C98)]
    public ulong Unk_5C98;

    [FieldOffset(0x5CA0)]
    public byte Unk_5CA0;

    /// <summary>Not named yet. Seen: address passed as rdx to 11E360.</summary>
    [FieldOffset(0x5CB0)]
    public ulong Unk_5CB0;

    [FieldOffset(0x5CC0)]
    public ulong Unk_5CC0;

    /// <summary>Not named yet. Seen: compared with 8.</summary>
    [FieldOffset(0x5CC8)]
    public ulong Unk_5CC8;

    [FieldOffset(0x5CD0)]
    public byte Unk_5CD0;

    /// <summary>Maximum HP of the first other player</summary>
    [FieldOffset(0x5CD8)]
    [Source("shown as the maximum of the bar (775480)")]
    public int PlayerTagMaxHp;

    /// <summary>HP of the first other player</summary>
    [FieldOffset(0x5CDC)]
    [Source("shown as the value of the bar (775480)")]
    public int PlayerTagHp;

    /// <summary>End of the recoverable part of the first other player's HP bar</summary>
    [FieldOffset(0x5CE0)]
    [Source("HP plus recoverable HP, like PlayerRecoverableHp")]
    public int PlayerTagRecoverableHp;

    /// <summary>Part of the maximum HP the first other player has lost for now</summary>
    [FieldOffset(0x5CE4)]
    [Source("unreduced maximum HP minus maximum HP (7786B0)")]
    public int PlayerTagMaxHpLoss;

    /// <summary>Damage number shown on the first other player</summary>
    [FieldOffset(0x5CE8)]
    [Source("total reset once PlayerTagDamageTime passes DamageResetTime")]
    public int PlayerTagDamage;

    /// <summary>Seconds since the first other player was last hurt</summary>
    [FieldOffset(0x5CEC)]
    [Source("compared with DamageResetTime (775480)")]
    public float PlayerTagDamageTime;

    /// <summary>Voice chat state of the first other player, for the speaker icon</summary>
    [FieldOffset(0x5CF0)]
    [Source("taken from CSVoiceChatManager (7786B0)")]
    public int PlayerTagVoiceState;

    /// <summary>Character of the first other player</summary>
    [FieldOffset(0x5CF8)]
    [Source("written by 7786B0")]
    public ulong PlayerTagChrHandle;

    /// <summary>Not named yet. Seen: copied to CS::CSFeManImp+1FE0.</summary>
    [FieldOffset(0x5D03)]
    public byte Unk_5D03;

    /// <summary>Not named yet. Seen: copied to CS::CSFeManImp+1FED.</summary>
    [FieldOffset(0x5D04)]
    public byte Unk_5D04;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x5D05)]
    public byte Unk_5D05;

    /// <summary>Seconds without a hit after which the damage number of a player starts from 0 again</summary>
    [FieldOffset(0x6130)]
    [Source("compared with PlayerTagDamageTime (775480)")]
    public float DamageResetTime;

    /// <summary>HP of the other players in the last frame</summary>
    [FieldOffset(0x6134)]
    [Source("773B50 compares each with the HP of CSNetMan player data and shows the loss as damage")]
    public fixed int NetPlayerLastHps[5];

    /// <summary>Status icons the player should have</summary>
    [FieldOffset(0x6148)]
    [Source("vtable in 76B9E0; 776080 makes the status icons from it")]
    public FeMenuChrStateData StatusIcons;

    [FieldOffset(0x62B0)]
    public SummonMsgQueue SummonMsgQueue;

    /// <summary>Place name of the area the player is in. A negative id is shown whenever it changes, a positive one only when nothing was shown before</summary>
    [FieldOffset(0x6530)]
    [Source("set by the map area code; compared with LastPlaceNameId (7738A0)")]
    public int MapPlaceNameId;

    /// <summary>Place name last shown as a banner</summary>
    [FieldOffset(0x6534)]
    [Source("written when the banner is shown (7738A0)")]
    public int LastPlaceNameId;

    /// <summary>Place name last reported to the sound system</summary>
    [FieldOffset(0x6538)]
    [Source("last id handed to the sound system")]
    public int SoundPlaceNameId;

    /// <summary>Place name of the current area, also kept in the save slot</summary>
    [FieldOffset(0x653C)]
    [Source("read for the save slot summary")]
    public int CurrentPlaceNameId;

    /// <summary>True to leave out one update of the place name banner, after an arrival</summary>
    [FieldOffset(0x6540)]
    [Source("set on arrival after a warp (B037B0); 7738A0 clears it and does nothing else that frame")]
    public bool IsPlaceNameSkipped;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x6541)]
    public byte Unk_6541;

    /// <summary>True to drop the next place name banner</summary>
    [FieldOffset(0x6542)]
    [Source("EMEVD 2012[08] Set Area Welcome Message State writes the inverse of its argument; 7738A0 then marks the next place name as shown without showing it and clears the flag")]
    public bool IsNextPlaceNameHidden;

    /// <summary>Place name text of a one-time banner asked for by the game; -1 for none</summary>
    [FieldOffset(0x6548)]
    [Source("asked for by the world map point manager and an event command (76F560), taken by 7738A0")]
    public int BannerTextId;

    /// <summary>Kind of the banner asked for, 0 or 1; 0 wins over 1</summary>
    [FieldOffset(0x654C)]
    [Source("a new banner is taken only if its value is not higher (76F560); picks one of two banner texts (7738A0)")]
    public byte BannerPriority;

    /// <summary>Text of the map point the player just discovered; -1 for none</summary>
    [FieldOffset(0x6550)]
    [Source("set by _DiscoverMapPoint through 76F520, cleared again by the HUD update (772F00)")]
    public int DiscoveredPointTextId;

    /// <summary>True to keep DiscoveredPointTextId for one more frame</summary>
    [FieldOffset(0x6554)]
    [Source("written by EMEVD 2012[08] together with IsNextPlaceNameHidden; cleared each frame (772F00)")]
    public bool IsDiscoveredPointKept;

    /// <summary>Item pickup entry last copied to the HUD</summary>
    [FieldOffset(0x6558)]
    [Source("compared with the head of the item-get list (7730A0)")]
    public nint LastItemGetEntry;

    /// <summary>True when the list of picked up items is shown</summary>
    [FieldOffset(0x6568)]
    [Source("set beside the item log view model")]
    public bool IsItemLogShown;

    /// <summary>True to show the save icon this frame</summary>
    [FieldOffset(0x82A8)]
    [Source("set by the save steps AFD060 and AFD2B0; copied and cleared each frame (772F00)")]
    public bool IsSaveIconAsked;

    /// <summary>Clock shown on the HUD while time passes</summary>
    [FieldOffset(0x82B0)]
    [Source("made elsewhere, 0 from the constructor (76B9E0), used by 60FA70")]
    public ClockView* Clock;

    /// <summary>True to stop the HUD from being updated</summary>
    [FieldOffset(0x82C0)]
    [Source("76FAF0 leaves out the HUD update 772F00 when set; 0 from the constructor")]
    public bool IsUpdateStopped;

    /// <summary>Debug: HUD layout to use whatever the game asks for; -1 for none</summary>
    [FieldOffset(0x82C1)]
    [Source("used in place of RequestedHudMode when not negative (776650, 776480); starts at -1")]
    public sbyte ForcedHudMode;

    /// <summary>Debug: True to show the boss bar kept here</summary>
    [FieldOffset(0x82C8)]
    [Source("771C10 copies the made-up bar at 82C8 over the first boss bar when it is set")]
    public bool IsBossBarForced;

    /// <summary>Degrees that all markers on the compass are turned by</summary>
    [FieldOffset(0x83F0)]
    [Source("777950 adds it to the direction of each marker before the heading is taken off")]
    public int CompassNorthOffset;

    /// <summary>Debug: True to add a status icon for testing</summary>
    [FieldOffset(0x83FC)]
    [Source("776080 then adds an icon with TestIconId")]
    public bool IsTestIconShown;

    /// <summary>Debug: True to fill all places with the test icon</summary>
    [FieldOffset(0x83FD)]
    [Source("776080 then goes on until all 42 places are full")]
    public bool IsTestIconRepeated;

    /// <summary>Debug: icon to add for testing</summary>
    [FieldOffset(0x8400)]
    [Source("constructor sets 20006; looked up like the real icons (73E1B0 in 776080)")]
    public int TestIconId;

    /// <summary>Debug: True to show every status icon in its active state</summary>
    [FieldOffset(0x8404)]
    [Source("776080 stores it as the state of the test icon and in place of a false state of real ones")]
    public bool AreIconsForced;

    /// <summary>False to turn the place name banners off</summary>
    [FieldOffset(0x841C)]
    [Source("tested before a place name banner is shown")]
    public bool IsPlaceNameEnabled;
}
