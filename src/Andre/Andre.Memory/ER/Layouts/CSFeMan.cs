using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFeManImp. HUD manager: gathers what the HUD shows each frame. Members up to 0x4E60 are the view data rebuilt every frame; later ones hold what the game asked for</summary>
[GameClass("CS::CSFeManImp", Vtable = 0x2AA2AF8, Size = 0x8420)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8420)]
public unsafe struct CSFeMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>The menu manager</summary>
    [FieldOffset(0x18)]
    [Source("ctor argument, used as the menu manager")]
    public CSMenuMan* MenuMan;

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

    /// <summary>Maximum HP of the player as shown</summary>
    [FieldOffset(0x90)]
    [Source("read from the player data max HP in 773DB0")]
    public int PlayerMaxHp;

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

    /// <summary>True when the shown spell cannot be cast now</summary>
    [FieldOffset(0x211)]
    [Source("set in the spell slot block when the spell cannot be cast")]
    public bool IsSpellUnusable;

    /// <summary>True when the shown quick item cannot be used now</summary>
    [FieldOffset(0x401)]
    [Source("set in the quick item slot block like the spell slot")]
    public bool IsQuickItemUnusable;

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

    /// <summary>True when the player lacks the FP for the weapon skill</summary>
    [FieldOffset(0x106A)]
    [Source("set when the FP of the player is below the cost worked out for the skill (773DB0)")]
    public bool HasTooLittleFpForSkill;

    /// <summary>Direction the camera looks in, in degrees, for the compass</summary>
    [FieldOffset(0x1074)]
    [Source("view angle turned into degrees and wrapped with fmodf")]
    public float CompassHeading;

    [FieldOffset(0x1080)]
    public ulong Unk_1080;

    [FieldOffset(0x1088)]
    public ulong Unk_1088;

    [FieldOffset(0x10A0)]
    public ulong Unk_10A0;

    [FieldOffset(0x10A8)]
    public ulong Unk_10A8;

    /// <summary>True when the compass shows a destination</summary>
    [FieldOffset(0x10B8)]
    [Source("set when the marker below is filled")]
    public bool HasCompassDestination;

    /// <summary>Angle between the direction the camera looks in and the destination, in degrees</summary>
    [FieldOffset(0x10BC)]
    [Source("CompassHeading minus the direction of the destination, wrapped to 360 (777950)")]
    public float CompassDestinationAngle;

    [FieldOffset(0x1110)]
    public ulong Unk_1110;

    [FieldOffset(0x1118)]
    public ulong Unk_1118;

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

    [FieldOffset(0x1280)]
    public ulong Unk_1280;

    [FieldOffset(0x12B8)]
    public ulong Unk_12B8;

    [FieldOffset(0x1BC0)]
    public ulong Unk_1BC0;

    [FieldOffset(0x1F38)]
    public ulong Unk_1F38;

    [FieldOffset(0x1F70)]
    public ulong Unk_1F70;

    [FieldOffset(0x3638)]
    public long Unk_3638;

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

    /// <summary>True when the status icons are shown</summary>
    [FieldOffset(0x4332)]
    [Source("set with the status icon list")]
    public bool AreStatusIconsShown;

    [FieldOffset(0x4338)]
    public byte Unk_4338;

    /// <summary>Number of distant view marks on the HUD</summary>
    [FieldOffset(0x4D50)]
    [Source("count of the list filled by UpdateDistViewMarkPos")]
    public ulong DistantMarkCount;

    /// <summary>How the quick item was switched this frame; 0 not at all, 1 to another one, 2 back to the first by holding the button</summary>
    [FieldOffset(0x4E68)]
    [Source("set by the shortcut control, which then changes the selected slot (7769E0)")]
    public byte QuickItemSwitch;

    /// <summary>How the spell was switched this frame; 0 not at all, 1 to another one, 2 back to the first by holding the button</summary>
    [FieldOffset(0x4E69)]
    [Source("set by the shortcut control, which then changes the selected slot (7769E0)")]
    public byte SpellSwitch;

    [FieldOffset(0x4E6A)]
    public byte Unk_4E6A;

    [FieldOffset(0x4E6D)]
    public byte Unk_4E6D;

    /// <summary>vtable of an embedded CS::CSFeAutoHideCtrl, whose own fields aren't traced</summary>
    [FieldOffset(0x4E70)]
    public nint FeAutoHideCtrl;

    [FieldOffset(0x5978)]
    public MenuResistGauge MenuResistGauge;

    [FieldOffset(0x59A0)]
    public float Unk_59A0;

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

    [FieldOffset(0x59E4)]
    public byte Unk_59E4;

    [FieldOffset(0x59E5)]
    public byte Unk_59E5;

    /// <summary>Character of the first enemy HP bar; 8 entries of 0x40 bytes follow each other from here</summary>
    [FieldOffset(0x59F0)]
    [Source("first of 8 entries of 0x40 bytes written by 777D60")]
    public ulong EnemyTagChrHandle;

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

    [FieldOffset(0x5C70)]
    public byte Unk_5C70;

    [FieldOffset(0x5C72)]
    public byte Unk_5C72;

    [FieldOffset(0x5C73)]
    public byte Unk_5C73;

    [FieldOffset(0x5C80)]
    public ulong Unk_5C80;

    [FieldOffset(0x5C90)]
    public ulong Unk_5C90;

    [FieldOffset(0x5C98)]
    public ulong Unk_5C98;

    [FieldOffset(0x5CA0)]
    public byte Unk_5CA0;

    [FieldOffset(0x5CB0)]
    public ulong Unk_5CB0;

    [FieldOffset(0x5CC0)]
    public ulong Unk_5CC0;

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

    [FieldOffset(0x5CE4)]
    public uint Unk_5CE4;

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

    [FieldOffset(0x5D03)]
    public byte Unk_5D03;

    [FieldOffset(0x5D04)]
    public byte Unk_5D04;

    [FieldOffset(0x5D05)]
    public byte Unk_5D05;

    /// <summary>Seconds without a hit after which the damage number of a player starts from 0 again</summary>
    [FieldOffset(0x6130)]
    [Source("compared with PlayerTagDamageTime (775480)")]
    public float DamageResetTime;

    [FieldOffset(0x6134)]
    public uint Unk_6134;

    /// <summary>vtable of an embedded CS::FeMenuChrStateData, whose own fields aren't traced</summary>
    [FieldOffset(0x6148)]
    public nint FeMenuChrStateData;

    [FieldOffset(0x62A8)]
    public uint Unk_62A8;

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

    [FieldOffset(0x82A8)]
    public byte Unk_82A8;

    [FieldOffset(0x82B0)]
    public ClockView* Unk_82B0;

    /// <summary>True to stop the HUD from being updated</summary>
    [FieldOffset(0x82C0)]
    [Source("76FAF0 leaves out the HUD update 772F00 when set; 0 from the constructor")]
    public bool IsUpdateStopped;

    /// <summary>Debug: HUD layout to use whatever the game asks for; -1 for none</summary>
    [FieldOffset(0x82C1)]
    [Source("used in place of RequestedHudMode when not negative (776650, 776480); starts at -1")]
    public sbyte ForcedHudMode;

    [FieldOffset(0x82C8)]
    public byte Unk_82C8;

    [FieldOffset(0x83F0)]
    public uint Unk_83F0;

    [FieldOffset(0x83FC)]
    public byte Unk_83FC;

    [FieldOffset(0x83FD)]
    public byte Unk_83FD;

    [FieldOffset(0x8400)]
    public uint Unk_8400;

    [FieldOffset(0x8404)]
    public byte Unk_8404;

    /// <summary>False to turn the place name banners off</summary>
    [FieldOffset(0x841C)]
    [Source("tested before a place name banner is shown")]
    public bool IsPlaceNameEnabled;
}
