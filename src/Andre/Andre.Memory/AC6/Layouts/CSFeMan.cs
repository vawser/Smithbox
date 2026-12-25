using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSFeManImp. HUD manager: gathers what the HUD shows each frame. The block at 0x90 is handed to the HUD window every frame; members from 0x3600 on hold what the game asked for</summary>
[GameClass("CS::CSFeManImp", Vtable = 0x38FC2B0, Size = 0x5480)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5480)]
public unsafe struct CSFeMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +18 (UInt64); set through CE8DA0 to argument rdx, by CD2C80; set to argument rdx.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>The menu manager</summary>
    [FieldOffset(0x18)]
    [Source("ctor argument, used as the menu manager")]
    public CSMenuMan* MenuMan;

    /// <summary>Not named yet. Seen: compared with 0; address passed as rcx to D5B440; set to 0.</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>Menu job that runs the HUD window and the system messages</summary>
    [FieldOffset(0x80)]
    [Source("constructor CE8DA0 makes it with 01_000_FE and 01_SystemAnnounce, destructor CEE740")]
    public MenuJob* HudJob;

    /// <summary>HUD mode asked for by the game; 0 hidden, 4 normal</summary>
    [FieldOffset(0x88)]
    [Source("CF2030 returns it when nothing hides the HUD; CF3770 sets it, 0 from D835B0, 4 again from D85FF0")]
    public byte WantedHudMode;

    /// <summary>True while there is a player to show the HUD for</summary>
    [FieldOffset(0x90)]
    [Source("CFC1C0 sets it once the player and the player's equipment are found")]
    public bool IsPlayerHudShown;

    /// <summary>AP of the player's AC on the HUD</summary>
    [FieldOffset(0x94)]
    [Source("CFC1C0 copies the Hp of the player's data module")]
    public int PlayerAp;

    /// <summary>Maximum AP of the player's AC on the HUD</summary>
    [FieldOffset(0x98)]
    [Source("CFC1C0 copies the MaxHp of the player's data module")]
    public int PlayerMaxAp;

    /// <summary>True when the AP gauge has values to show</summary>
    [FieldOffset(0x9C)]
    [Source("CFC1C0 sets it with PlayerAp")]
    public bool IsApGaugeShown;

    /// <summary>Strength left in the pulse armor of the player's AC</summary>
    [FieldOffset(0xA4)]
    [Source("CFC1C0 copies the value at 84 of CSChrPaModule")]
    public int PulseArmor;

    /// <summary>Full strength of the pulse armor of the player's AC</summary>
    [FieldOffset(0xA8)]
    [Source("CFC1C0 copies the value at 60 of CSChrPaModule")]
    public int PulseArmorMax;

    /// <summary>True when the pulse armor values are filled</summary>
    [FieldOffset(0xAC)]
    [Source("CFC1C0 sets it when CSChrPaModule exists")]
    public bool HasPulseArmor;

    /// <summary>Energy (EN) of the player's AC on the HUD</summary>
    [FieldOffset(0xB4)]
    [Source("CFC1C0, 88A390 of the energy module")]
    public int PlayerEn;

    /// <summary>Maximum energy (EN) of the player's AC on the HUD</summary>
    [FieldOffset(0xB8)]
    [Source("CFC1C0, 88A3A0 of the energy module; 5E1CA0 divides EN by it")]
    public int PlayerMaxEn;

    /// <summary>True when the energy gauge has values to show</summary>
    [FieldOffset(0xBC)]
    [Source("CFC1C0 sets it when the energy module exists")]
    public bool IsEnGaugeShown;

    /// <summary>Percentage the charge of Assault Armor is full</summary>
    [FieldOffset(0xC4)]
    [Source("CFC1C0, gauge 6 of the SpEffect gauges, held to 0 to 100; E71E00 sets the flag for the charge finished sound once it is full")]
    public int AssaultArmorCharge;

    /// <summary>Full value of AssaultArmorCharge, always 100</summary>
    [FieldOffset(0xC8)]
    [Source("CFC1C0 sets 100")]
    public int AssaultArmorChargeMax;

    /// <summary>True when AssaultArmorCharge is shown</summary>
    [FieldOffset(0xCC)]
    [Source("CFC1C0 sets it when gauge 6 has a value")]
    public bool IsAssaultArmorGaugeShown;

    /// <summary>Strength left in the barrier around the player that takes damage before the AP and comes back by itself</summary>
    [FieldOffset(0xD4)]
    [Source("CFC1C0, 89ACE0 of CSChrFpsBarrierModule (its Barrier)")]
    public int PlayerBarrier;

    /// <summary>Full strength of the player's barrier</summary>
    [FieldOffset(0xD8)]
    [Source("CFC1C0, 89AD00 of CSChrFpsBarrierModule (its MaxBarrier)")]
    public int PlayerBarrierMax;

    /// <summary>True when the player's barrier is active</summary>
    [FieldOffset(0xDC)]
    [Source("CFC1C0, 89AE50 of CSChrFpsBarrierModule (its IsActive)")]
    public bool IsPlayerBarrierShown;

    /// <summary>True when the compass is shown</summary>
    [FieldOffset(0x26C)]
    [Source("FE50E0 shows the compass with it")]
    public bool IsCompassShown;

    /// <summary>Direction of the camera on the compass, in degrees</summary>
    [FieldOffset(0x270)]
    [Source("CFC1C0 brings it to 0 to 360, FE50E0 divides it by 360")]
    public float CompassHeading;

    /// <summary>True when the values at 0x618 were filled this frame</summary>
    [FieldOffset(0x670)]
    [Source("CFC1C0 sets it after copying the values at 618")]
    public bool HasPlayerModel;

    /// <summary>True when the bar over the first enemy is shown; 9 entries of 0x118 bytes follow each other from here</summary>
    [FieldOffset(0x680)]
    [Source("first of 9 entries of 0x118 bytes filled by CFA900, shown as EnemyTag%d by FD8E40")]
    public bool IsEnemyTagShown;

    /// <summary>Character of the first enemy bar</summary>
    [FieldOffset(0x688)]
    [Source("CFA900 copies the handle of the enemy")]
    public ulong EnemyTagHandle;

    /// <summary>Screen position of the first enemy bar as the HUD window gets it</summary>
    [FieldOffset(0x690)]
    [Source("CFA900 fills it with the entry at 680, turned into whole numbers")]
    public fixed int EnemyTagScreenPosition[2];

    /// <summary>AP on the first enemy bar</summary>
    [FieldOffset(0x698)]
    [Source("CFA900 fills it with the entry at 680")]
    public int EnemyTagAp;

    /// <summary>Maximum AP on the first enemy bar</summary>
    [FieldOffset(0x69C)]
    [Source("CFA900 fills it with the entry at 680")]
    public int EnemyTagMaxAp;

    /// <summary>Not named yet. Seen: set to a calculation with CS::CSFeManImp+6A4; compared with 0; set to 0.</summary>
    [FieldOffset(0x6A0)]
    public uint Unk_6A0;

    /// <summary>Not named yet. Seen: set to the result of 8F29D0; sub the result of 8F2AD0.</summary>
    [FieldOffset(0x6A4)]
    public uint Unk_6A4;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; address passed as rcx to 247320.</summary>
    [FieldOffset(0x6B8)]
    public ulong Unk_6B8;

    /// <summary>Damage number shown on the first enemy bar</summary>
    [FieldOffset(0x78C)]
    [Source("copy of EnemyTagDamage (CFA900)")]
    public int EnemyTagDamageShown;

    /// <summary>Character of the first boss gauge; 3 entries of 0x40 bytes follow each other from here</summary>
    [FieldOffset(0x1058)]
    [Source("first of 3 entries of 0x40 bytes filled by CF9F60, shown by FBDE70")]
    public ulong ShownBossHandle;

    /// <summary>True when the first boss gauge is shown</summary>
    [FieldOffset(0x1060)]
    [Source("CF9F60 sets it for a used entry, FBDE70 shows the gauge with it")]
    public bool IsBossGaugeShown;

    /// <summary>True when the first boss is the locked target</summary>
    [FieldOffset(0x1061)]
    [Source("CF9F60 compares the boss with the locked target")]
    public bool IsBossLockTarget;

    /// <summary>AP of the first boss, 0 to 1</summary>
    [FieldOffset(0x1064)]
    [Source("CF9F60, 829D00 of the boss' data module")]
    public float BossApRate;

    /// <summary>Text id of the name on the first boss gauge</summary>
    [FieldOffset(0x1068)]
    [Source("CF9F60 copies BossNameId")]
    public int ShownBossNameId;

    /// <summary>Not named yet. Seen: passed as rcx to E3EA60; passed as rcx to D0C430.</summary>
    [FieldOffset(0x1070)]
    public ulong Unk_1070;

    /// <summary>Not named yet. Seen: passed as rcx to 2CCAD0E; passed as rcx to D0C0F0.</summary>
    [FieldOffset(0x1078)]
    public ulong Unk_1078;

    /// <summary>Part of the first boss gauge that drops with a delay after a hit, 0 to 1</summary>
    [FieldOffset(0x1090)]
    [Source("FBDE70 shows it behind BossApRate")]
    public float BossDelayedApRate;

    /// <summary>True when the name tag of the first other player is shown; 7 entries of 0x118 bytes follow each other from here</summary>
    [FieldOffset(0x1118)]
    [Source("set for each used entry (D002E0); the entries end where the status gauges at 18C0 begin")]
    public bool IsPlayerTagShown;

    /// <summary>Character of the first player tag</summary>
    [FieldOffset(0x1120)]
    [Source("copy of PlayerTagChrHandle (D002E0)")]
    public ulong PlayerTagHandle;

    /// <summary>AP on the first player tag</summary>
    [FieldOffset(0x1130)]
    [Source("copy of PlayerTagHp (D002E0)")]
    public int PlayerTagHpShown;

    /// <summary>Maximum AP on the first player tag</summary>
    [FieldOffset(0x1134)]
    [Source("copy of PlayerTagMaxHp (D002E0)")]
    public int PlayerTagMaxHpShown;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; address passed as rcx to 247320.</summary>
    [FieldOffset(0x1150)]
    public ulong Unk_1150;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; address passed as rcx to 247320.</summary>
    [FieldOffset(0x1190)]
    public ulong Unk_1190;

    /// <summary>Damage number shown on the first player tag</summary>
    [FieldOffset(0x1224)]
    [Source("copy of PlayerTagDamage (D002E0)")]
    public int PlayerTagDamageShown;

    /// <summary>True once the first status has taken effect and its gauge counts down; false while it still builds up</summary>
    [FieldOffset(0x1918)]
    [Source("D00720 sets it when the remaining time at 18 of the gauge is above 0; FE0D70 shows the other of two pictures with it")]
    public bool IsStatusEffectActive;

    /// <summary>True when the first status build-up gauge is shown; 4 entries of 0x70 bytes start at 0x18C0</summary>
    [FieldOffset(0x1919)]
    [Source("D00720 sets it for a used gauge, FE0D70 shows the gauge with it")]
    public bool IsStatusGaugeShown;

    /// <summary>Length of the first status build-up gauge, 0 to 1920</summary>
    [FieldOffset(0x191C)]
    [Source("D00720 and 6122785, rate of the gauge times 1920; 1920 stands beside it as the maximum")]
    public int StatusGaugeValue;

    /// <summary>Notices of picked up items that are shown</summary>
    [FieldOffset(0x2118)]
    [Source("length of the list of up to 5 notices of 0x150 bytes at 1A80; CFB2C0 fills it")]
    public long ItemNoticeCount;

    /// <summary>True when the prompt of an action, such as opening a door, is shown</summary>
    [FieldOffset(0x2120)]
    [Source("CF9E60 fills it, FBC8E0 shows the ActionButton part with it")]
    public bool IsActionPromptShown;

    /// <summary>True when the prompt is shown dimmed because the action isn't possible</summary>
    [FieldOffset(0x2121)]
    [Source("CF9E60 copies IsPromptDimmed of CSActionButtonMan")]
    public bool IsActionPromptDimmed;

    /// <summary>Button icon of the shown action prompt</summary>
    [FieldOffset(0x2124)]
    [Source("CF9E60 copies AskedActionPromptIcon")]
    public int ActionPromptIcon;

    /// <summary>Id of the first target marker, -1 when unused; 8 entries of 0x90 bytes follow each other from here</summary>
    [FieldOffset(0x22F0)]
    [Source("first of 8 entries of 0x90 bytes, shown as TargetSpotMarker%d (FE2220); CF15C0 sets -1")]
    public int TargetSpotId;

    /// <summary>True when the first target marker is shown</summary>
    [FieldOffset(0x22F4)]
    [Source("FE2220 shows the marker with it")]
    public bool IsTargetSpotShown;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x22F5)]
    public byte Unk_22F5;

    /// <summary>Screen position of the first target marker</summary>
    [FieldOffset(0x22F8)]
    [Source("FE2220 moves the marker there")]
    public Vector2 TargetSpotPosition;

    /// <summary>Angle of the arrow on the first target marker when the target is off the screen; 2 pi for no arrow</summary>
    [FieldOffset(0x2300)]
    [Source("FE2220 hides the arrow at 2 pi")]
    public float TargetSpotArrowAngle;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; address passed as rcx to 247320.</summary>
    [FieldOffset(0x2310)]
    public ulong Unk_2310;

    /// <summary>True when the weapon panel at the lock-on sight is shown</summary>
    [FieldOffset(0x2778)]
    [Source("CFA800 sets it with a locked target")]
    public bool IsLockPanelShown;

    /// <summary>Screen position of the weapon panel at the lock-on sight</summary>
    [FieldOffset(0x277C)]
    [Source("CFA800")]
    public Vector2 LockPanelPosition;

    /// <summary>Sight state of the left hand weapon, 2 at most; 4 entries of 0x40 bytes follow each other from here, one per weapon slot</summary>
    [FieldOffset(0x2788)]
    [Source("CEF710 fills 4 entries of 0x40 bytes in the order left hand, right hand, left back, right back (FDA730)")]
    public int LeftHandReticleState;

    /// <summary>EquipParamWeapon row in the left hand slot</summary>
    [FieldOffset(0x278C)]
    [Source("CEF710 stores the row of the weapon")]
    public int LeftHandWeaponId;

    /// <summary>Equipment slot of the left hand weapon</summary>
    [FieldOffset(0x2790)]
    [Source("CEF710 stores the equipment slot it read")]
    public int LeftHandSlot;

    /// <summary>How far the reload of the left hand weapon is, 0 to 1; 0 when it isn't reloading</summary>
    [FieldOffset(0x2794)]
    [Source("CEF710, 903760 returns the slot's reload progress, which 908940 sets to 0 when the reload ends")]
    public float LeftHandReloadRate;

    /// <summary>What stands in place of the loaded rounds of the left hand weapon; 0 is the number</summary>
    [FieldOffset(0x2798)]
    [Source("CEF710; FE6040 shows a number at 0, reload and overheat texts at 1 and 2 and nothing at 3")]
    public int LeftHandMagazineKind;

    /// <summary>Rounds loaded in the left hand weapon</summary>
    [FieldOffset(0x279C)]
    [Source("CEF710, 902040; FE6040 shows it")]
    public int LeftHandMagazineAmmo;

    /// <summary>What stands in place of the remaining rounds of the left hand weapon; 0 is the number</summary>
    [FieldOffset(0x27A0)]
    [Source("CEF710; FE6040 shows a number at 0 and nothing at 3")]
    public int LeftHandReserveKind;

    /// <summary>Rounds left for the left hand weapon</summary>
    [FieldOffset(0x27A4)]
    [Source("CEF710, 901F30; FE6040 shows it")]
    public int LeftHandReserveAmmo;

    /// <summary>Rounds left for the left hand weapon, 0 to 1; -1 when it uses none</summary>
    [FieldOffset(0x27A8)]
    [Source("CEF710, 9020F0")]
    public float LeftHandAmmoRate;

    /// <summary>True when the left hand weapon has no rounds left</summary>
    [FieldOffset(0x27AC)]
    [Source("CEF710 sets it when no rounds are left, or when IsDebugOutOfAmmo is on")]
    public bool IsLeftHandOutOfAmmo;

    /// <summary>Character the left hand weapon is locked on to</summary>
    [FieldOffset(0x27B0)]
    [Source("CEF710, D0D750; -1 for none")]
    public ulong LeftHandLockTarget;

    /// <summary>True when the left hand weapon has a full lock on its target and its aim has fully moved there</summary>
    [FieldOffset(0x27B8)]
    [Source("CEF710 sets it when IsWeaponLocked of LockTgtMan (C2EDD0) is set for the slot and the aim weight from 73CD80 is at least 1; shown as SecondLocked")]
    public bool IsLeftHandFullyLocked;

    /// <summary>True while the left hand weapon is overheated</summary>
    [FieldOffset(0x27BA)]
    [Source("CEF710, 904BF0")]
    public bool IsLeftHandOverheated;

    /// <summary>Charge levels the left hand weapon has; 0 for none, up to 2</summary>
    [FieldOffset(0x27BB)]
    [Source("CEF710, 902F00")]
    public byte LeftHandChargeKind;

    /// <summary>Charge of the left hand weapon; 1 is the first level, 2 the second</summary>
    [FieldOffset(0x27BC)]
    [Source("CEF710, 902490; FE6040 shows level 1 from 1 and level 2 from 2")]
    public float LeftHandChargeRate;

    /// <summary>Heat of the left hand weapon, 0 to 1; -1 when it has no heat</summary>
    [FieldOffset(0x27C0)]
    [Source("CEF710, 902A10")]
    public float LeftHandHeatRate;

    /// <summary>How far the missile lock of the left hand weapon is, 0 to 1</summary>
    [FieldOffset(0x27C4)]
    [Source("CEF710, C2ED10")]
    public float LeftHandMissileLockRate;

    /// <summary>Sight state of the right hand weapon, 2 at most; same members as the left hand entry before it</summary>
    [FieldOffset(0x27C8)]
    [Source("second of the entries CEF710 fills")]
    public int RightHandReticleState;

    /// <summary>Sight state of the left back weapon, 2 at most; same members as the left hand entry</summary>
    [FieldOffset(0x2808)]
    [Source("third of the entries CEF710 fills")]
    public int LeftBackReticleState;

    /// <summary>Sight state of the right back weapon, 2 at most; same members as the left hand entry</summary>
    [FieldOffset(0x2848)]
    [Source("fourth of the entries CEF710 fills")]
    public int RightBackReticleState;

    /// <summary>True when the sight of rockets and other unguided shots is shown</summary>
    [FieldOffset(0x2888)]
    [Source("CF34B0 stores it, FDF1E0 shows RocketReticle with it")]
    public bool IsRocketReticleShown;

    /// <summary>Screen position of the rocket sight</summary>
    [FieldOffset(0x288C)]
    [Source("CF34B0")]
    public Vector2 RocketReticlePosition;

    /// <summary>Seconds the small message has been shown</summary>
    [FieldOffset(0x2CD8)]
    [Source("counts up while a message shows, the next one follows after 3 seconds (CFA160)")]
    public float SmallMessageTime;

    /// <summary>True when the small message is shown</summary>
    [FieldOffset(0x2CDC)]
    [Source("set with the message (CFA160)")]
    public bool IsSmallMessageShown;

    /// <summary>Bits of the big text effects that must stop</summary>
    [FieldOffset(0x2DD0)]
    [Source("FD97xx reads it with the 10 text effect requests of 0x18 bytes at 2CE0")]
    public int TextEffectStopBits;

    /// <summary>True when the frame in which missiles lock on is shown</summary>
    [FieldOffset(0x2E20)]
    [Source("CF3420 stores it, FDF520 shows MissileLockRange with it")]
    public bool IsMissileLockRangeShown;

    /// <summary>True when the missile lock frame is in use</summary>
    [FieldOffset(0x2E21)]
    [Source("CF2320 sets it")]
    public bool IsMissileLockRangeActive;

    /// <summary>Screen position of the middle of the missile lock frame</summary>
    [FieldOffset(0x2E24)]
    [Source("CF3420")]
    public Vector2 MissileLockRangeCentre;

    /// <summary>Rectangle the missile lock frame takes up on the screen</summary>
    [FieldOffset(0x2E3C)]
    [Source("FDF520 writes it after placing the frame")]
    public Vector4 MissileLockRangeRect;

    /// <summary>True when the first mark on a flying missile is shown; 18 entries of 0xC bytes (flag, x, y) follow each other from here</summary>
    [FieldOffset(0x2E4C)]
    [Source("first of 18 entries of 0xC bytes filled by D14480 from the positions of a list of bullets, shown as MissileLockCur%d")]
    public bool IsMissileLockCursorShown;

    /// <summary>True when the window with the data of a scanned enemy is shown</summary>
    [FieldOffset(0x35C0)]
    [Source("D11CA0 fills it, FE1120 shows ScanModeWindow with it")]
    public bool IsScanWindowShown;

    /// <summary>AP of the scanned enemy in the scan window</summary>
    [FieldOffset(0x35E0)]
    [Source("D11CA0 copies the Hp of the character's data module")]
    public int ScannedChrAp;

    /// <summary>Event flag that must be on for the scan window to tell the enemy's data</summary>
    [FieldOffset(0x35E8)]
    [Source("D11CA0 copies it from NpcParam; FE1120 shows Unknown while the flag is off")]
    public int ScanUnknownEventFlagId;

    /// <summary>Character whose data the scan window shows</summary>
    [FieldOffset(0x35F0)]
    [Source("D11CA0")]
    public ulong ScannedChrHandle;

    /// <summary>True when the HUD's second small window is shown</summary>
    [FieldOffset(0x3600)]
    [Source("D12000 fills it, the view shows SubWindow with it")]
    public bool IsSubWindowShown;

    /// <summary>Same object as HudData, as the HUD window gets it</summary>
    [FieldOffset(0x3608)]
    [Source("CFC1C0 reads it back from the view data; copy of HudData")]
    public FeHudData* ShownHudData;

    /// <summary>True when the save icon is shown</summary>
    [FieldOffset(0x3610)]
    [Source("copy of IsSaveIconAsked, shown as AutoSaveIcon")]
    public bool IsSaveIconShown;

    /// <summary>The rest of the player's HUD: gauges, speed, match scores, markers and alerts</summary>
    [FieldOffset(0x3620)]
    [Source("E5BDE0 makes it, CFC1C0 fills it every frame")]
    public FeHudData* HudData;

    /// <summary>Gauges of the status build-up of the player</summary>
    [FieldOffset(0x36D8)]
    [Source("D208F0 constructs it inside CE8DA0, D00720 reads it")]
    public MenuResistGauge ResistGauges;

    /// <summary>Small messages waiting to be shown, a ring of ids; -1 is empty</summary>
    [FieldOffset(0x3700)]
    [Source("CF25F0 adds an id unless it is already queued; -1 marks a free entry")]
    public fixed int MessageQueue[6];

    /// <summary>Position in MessageQueue of the next message to show</summary>
    [FieldOffset(0x3718)]
    [Source("index of the next message to show (CFA160)")]
    public int MessageQueueReadIndex;

    /// <summary>Position in MessageQueue where the next message is put</summary>
    [FieldOffset(0x371C)]
    [Source("index CF25F0 writes to")]
    public int MessageQueueWriteIndex;

    /// <summary>Text id of the action prompt the game asked for</summary>
    [FieldOffset(0x3720)]
    [Source("CF3450 and CF3480 store it for the action button manager, CF9E60 shows it")]
    public int AskedActionPromptText;

    /// <summary>Button icon of the action prompt the game asked for</summary>
    [FieldOffset(0x3728)]
    [Source("CF3450 and CF3480 store it, CF9E60 copies it")]
    public int AskedActionPromptIcon;

    [FieldOffset(0x3734)]
    public float Unk_3734;

    /// <summary>Horizontal position of the lock-on marker on a 1920x1080 screen</summary>
    [FieldOffset(0x3740)]
    [Source("CF3750 stores it from D14220")]
    public float LockOnScreenX;

    /// <summary>Vertical position of the lock-on marker on a 1920x1080 screen</summary>
    [FieldOffset(0x3744)]
    [Source("CF3750 stores it from D14220")]
    public float LockOnScreenY;

    /// <summary>True when the lock-on marker is shown</summary>
    [FieldOffset(0x3754)]
    [Source("CF3750 stores it from D14220")]
    public bool IsLockMarkerShown;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x3757)]
    public byte Unk_3757;

    /// <summary>Character of the first enemy bar; 9 entries of 0x50 bytes follow each other from here</summary>
    [FieldOffset(0x3760)]
    [Source("D151F0 sets -1 in 9 entries of 0x50 bytes; CFA900 reads them")]
    public ulong EnemyTagChrHandle;

    /// <summary>Screen position of the first enemy bar</summary>
    [FieldOffset(0x3770)]
    [Source("CFA900 stores the screen position")]
    public Vector4 EnemyTagPosition;

    /// <summary>Damage number of the first enemy bar</summary>
    [FieldOffset(0x3784)]
    [Source("CFA900 keeps the bar while it isn't 0")]
    public int EnemyTagDamage;

    /// <summary>Text id of the name on the first boss bar, -1 when unused; 3 entries of 0x20 bytes follow each other from here</summary>
    [FieldOffset(0x3A30)]
    [Source("first of 3 entries of 0x20 bytes written by CF1570")]
    public int BossNameId;

    /// <summary>Character of the first boss bar</summary>
    [FieldOffset(0x3A38)]
    [Source("set with BossNameId (CF1570)")]
    public ulong BossChrHandle;

    /// <summary>Damage number of the first boss bar, summed over hits that follow each other quickly, at most 99999</summary>
    [FieldOffset(0x3A40)]
    [Source("878790 stores what 869AB0 returns and sets BossDamageTime to 0; 869AB0 adds the hit to CSChrDamageModule+228, at most 99999, and starts its timer with MenuParam.FE_ShowDamageAccumulationTimeSec; CEFE00 shows it")]
    public int BossDamage;

    /// <summary>Seconds since the first boss was last hurt</summary>
    [FieldOffset(0x3A48)]
    [Source("D10E10 counts it up each frame")]
    public float BossDamageTime;

    /// <summary>Horizontal screen position of the first other player's name; 7 entries of 0xE0 bytes follow each other from here</summary>
    [FieldOffset(0x3A90)]
    [Source("first of 7 entries of 0xE0 bytes (CF1FD0), written by D11380")]
    public float PlayerTagScreenX;

    [FieldOffset(0x3A94)]
    public float Unk_3A94;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x3AA0)]
    public byte Unk_3AA0;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x3AA2)]
    public byte Unk_3AA2;

    /// <summary>Not named yet. Seen: copied to CS::CSFeManImp+122C.</summary>
    [FieldOffset(0x3AA3)]
    public byte Unk_3AA3;

    /// <summary>Not named yet. Seen: copied to CS::CSFeManImp+1188.</summary>
    [FieldOffset(0x3AA8)]
    public ulong Unk_3AA8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; address passed as rdx to 24B2A0.</summary>
    [FieldOffset(0x3AB0)]
    public ulong Unk_3AB0;

    /// <summary>Not named yet. Seen: copied to CS::CSFeManImp+11B8.</summary>
    [FieldOffset(0x3AD8)]
    public byte Unk_3AD8;

    /// <summary>Not named yet. Seen: copied to CS::CSFeManImp+11C0.</summary>
    [FieldOffset(0x3AE0)]
    public ulong Unk_3AE0;

    /// <summary>Not named yet. Seen: copied to CS::CSFeManImp+1148.</summary>
    [FieldOffset(0x3AE8)]
    public ulong Unk_3AE8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; address passed as rdx to 247320.</summary>
    [FieldOffset(0x3AF0)]
    public ulong Unk_3AF0;

    /// <summary>Not named yet. Seen: copied to CS::CSFeManImp+1178.</summary>
    [FieldOffset(0x3B18)]
    public byte Unk_3B18;

    /// <summary>Not named yet. Seen: copied to CS::CSFeManImp+1180.</summary>
    [FieldOffset(0x3B20)]
    public ulong Unk_3B20;

    /// <summary>Maximum AP of the first other player</summary>
    [FieldOffset(0x3B28)]
    [Source("D11380 copies MaxHp of the player's data module")]
    public int PlayerTagMaxHp;

    /// <summary>AP of the first other player</summary>
    [FieldOffset(0x3B2C)]
    [Source("D11380 copies Hp of the player's data module")]
    public int PlayerTagHp;

    /// <summary>Damage number shown on the first other player</summary>
    [FieldOffset(0x3B30)]
    [Source("D002E0 sets 0 once PlayerTagDamageTime passes DamageResetTime")]
    public int PlayerTagDamage;

    /// <summary>Seconds since the first other player was last hurt</summary>
    [FieldOffset(0x3B34)]
    [Source("compared with DamageResetTime (D002E0)")]
    public float PlayerTagDamageTime;

    /// <summary>Not named yet. Seen: passed as rdx to C7D1D0.</summary>
    [FieldOffset(0x3B38)]
    public uint Unk_3B38;

    /// <summary>Character of the first other player</summary>
    [FieldOffset(0x3B40)]
    [Source("written by D11380")]
    public ulong PlayerTagChrHandle;

    /// <summary>Not named yet. Seen: copied to CS::CSFeManImp+1220.</summary>
    [FieldOffset(0x3B60)]
    public byte Unk_3B60;

    /// <summary>Seconds without a hit after which the damage number of a player starts from 0 again</summary>
    [FieldOffset(0x40B0)]
    [Source("compared with PlayerTagDamageTime (D002E0); 1.5 in the constructor")]
    public float DamageResetTime;

    /// <summary>Not named yet. Seen: passed as r9 to D154F0.</summary>
    [FieldOffset(0x40B4)]
    public uint Unk_40B4;

    /// <summary>How far the HUD effect of a coral weakness has moved</summary>
    [FieldOffset(0x40F4)]
    [Source("CFA2B0 moves it with the CoralFeWeak values of MenuParam")]
    public float CoralWarningScroll;

    /// <summary>Multiplayer messages waiting to be shown</summary>
    [FieldOffset(0x4238)]
    [Source("E7C400 constructs it, CF2EA0 adds to it")]
    public SummonMsgQueue SummonMessages;

    /// <summary>True to show the save icon this frame</summary>
    [FieldOffset(0x53B0)]
    [Source("CFB0B0 copies it to IsSaveIconShown and clears it each frame")]
    public bool IsSaveIconAsked;

    /// <summary>True while the scan mode is on</summary>
    [FieldOffset(0x53B1)]
    [Source("C38C30 switches it, C38B70 clears it, D11CA0 tests it")]
    public bool IsScanModeOn;

    /// <summary>True for one frame after a hit of the player was guarded</summary>
    [FieldOffset(0x53B2)]
    [Source("875580 and 8A6D30 set it when a hit of the player is guarded; shown as Hit_Guarded; CFC1C0 clears it")]
    public bool IsOwnHitGuarded;

    /// <summary>True for one frame after the player guarded a hit</summary>
    [FieldOffset(0x53B3)]
    [Source("875580 sets it when the player's guard takes a hit; CFC1C0 clears it")]
    public bool IsHitOnPlayerGuarded;

    /// <summary>True for one frame after a hit of the player ricocheted</summary>
    [FieldOffset(0x53B4)]
    [Source("CF3380 sets it for hit kind 1 when 875580 handles a hit of the player; shown as Hit_Ricocheted; CFC1C0 clears it")]
    public bool IsOwnHitRicocheted;

    /// <summary>True for one frame after a hit of the player got the second kind of ricochet mark, which the HUD calls a fake ricochet</summary>
    [FieldOffset(0x53B5)]
    [Source("CF3380 sets it for hit kind 2 when 875580 handles a hit of the player; shown as Hit_FakeRicocheted; CFC1C0 clears it")]
    public bool IsOwnHitFakeRicocheted;

    /// <summary>True for one frame after a hit on the player ricocheted</summary>
    [FieldOffset(0x53B6)]
    [Source("875580 sets it when a hit on the player has hit kind 1 or 2; shown as Hit_Ricocheted; CFC1C0 clears it")]
    public bool IsHitOnPlayerRicocheted;

    /// <summary>True for one frame after a hit of the player hit a weakness of the target</summary>
    [FieldOffset(0x53B7)]
    [Source("CC33C0, called by 878AB0 when the target has the SpEffect state its NpcParam row names; shown as Hit_Effective; CFC1C0 clears it")]
    public bool IsOwnHitEffective;

    /// <summary>True for one frame after a hit on the player got the effective mark</summary>
    [FieldOffset(0x53B8)]
    [Source("CC33E0, called by BAC700 for hits on the main player; shown as Hit_Effective; CFC1C0 clears it")]
    public bool IsHitOnPlayerEffective;

    /// <summary>True when an event gave the altimeter a scale other than 1</summary>
    [FieldOffset(0x53B9)]
    [Source("CF3120, asked for by event command 2003[1050]")]
    public bool IsAltimeterScaled;

    /// <summary>Number the height is multiplied with on the altimeter</summary>
    [FieldOffset(0x53BC)]
    [Source("CF3120, asked for by event command 2003[1050]; 1 in the constructor")]
    public float AltimeterScale;

    /// <summary>Height at which the altimeter scale was set</summary>
    [FieldOffset(0x53C0)]
    [Source("CFC1C0 scales only the height above it")]
    public float AltimeterScaleStartHeight;

    /// <summary>Altimeter value kept from earlier scales</summary>
    [FieldOffset(0x53C4)]
    [Source("CF3120 adds what the earlier scale gave; CFC1C0 adds it")]
    public int AltimeterCarriedOffset;

    /// <summary>Number an event adds to the altimeter</summary>
    [FieldOffset(0x53C8)]
    [Source("event command 2003[1049]; CFC1C0 adds it")]
    public int AltimeterOffset;

    /// <summary>Not named yet. Seen: returned by CF18B0; passed as rdx to FE1110; passed as xmm0 to FDB400.</summary>
    [FieldOffset(0x53D8)]
    public ulong Unk_53D8;

    /// <summary>Debug: HUD mode to use whatever the game asks for, -1 for none</summary>
    [FieldOffset(0x53E0)]
    [Source("CF2030 returns it when it isn't negative; -1 in the constructor")]
    public sbyte ForcedHudMode;

    /// <summary>Debug: number of boss gauges filled with test values</summary>
    [FieldOffset(0x53E4)]
    [Source("CF9F60 shows the entry at 53E8 in that many boss gauges")]
    public int DebugBossGaugeCount;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x53E8)]
    public nint DLNonCopyable;

    /// <summary>Debug: lock mark of the test boss gauge</summary>
    [FieldOffset(0x53F1)]
    [Source("same place in the entry at 53E8 as IsBossLockTarget")]
    public bool IsDebugBossLockTarget;

    /// <summary>Debug: AP of the test boss gauge, 0 to 1</summary>
    [FieldOffset(0x53F4)]
    [Source("same place in the entry at 53E8 as BossApRate")]
    public float DebugBossApRate;

    /// <summary>Debug: text id of the name on the test boss gauge</summary>
    [FieldOffset(0x53F8)]
    [Source("same place in the entry at 53E8 as ShownBossNameId")]
    public int DebugBossNameId;

    /// <summary>Not named yet. Seen: passed as rdx to E3EA60.</summary>
    [FieldOffset(0x5400)]
    public ulong Unk_5400;

    /// <summary>Not named yet. Seen: passed as rdx to 2CCAD0E.</summary>
    [FieldOffset(0x5408)]
    public ulong Unk_5408;

    /// <summary>Debug: degrees added to the compass</summary>
    [FieldOffset(0x5428)]
    [Source("CFC1C0 adds it to the compass heading")]
    public int DebugCompassOffset;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x5438)]
    public uint Unk_5438;

    /// <summary>Debug: charge levels every weapon shows, -1 for the real ones</summary>
    [FieldOffset(0x5452)]
    [Source("CEF710 uses it when it isn't -1")]
    public sbyte DebugChargeKind;

    /// <summary>Debug: charge every weapon shows, -1 for the real one</summary>
    [FieldOffset(0x5454)]
    [Source("CEF710 uses it when it isn't -1")]
    public float DebugChargeRate;

    /// <summary>Debug: True to show every weapon as overheated</summary>
    [FieldOffset(0x5458)]
    [Source("CEF710 uses it when DebugHeatRate is at least 0")]
    public bool IsDebugOverheated;

    /// <summary>Debug: heat every weapon shows, -1 for the real one</summary>
    [FieldOffset(0x545C)]
    [Source("CEF710 uses it when it is at least 0")]
    public float DebugHeatRate;

    /// <summary>Debug: missile lock every weapon shows, 0 for the real one</summary>
    [FieldOffset(0x5460)]
    [Source("CEF710 uses it when it isn't 0")]
    public float DebugMissileLockRate;

    /// <summary>Debug: True to show every weapon and item as used up</summary>
    [FieldOffset(0x546A)]
    [Source("CEF710 sets the out of ammo flag with it, CFC1C0 shows 0 rounds and 0 uses")]
    public bool IsDebugOutOfAmmo;
}
