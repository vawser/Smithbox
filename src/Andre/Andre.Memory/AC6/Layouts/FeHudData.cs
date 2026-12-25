using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSFeManImp points to at 0x3620. It has no vtable, so the game doesn't tell its name. Part of the HUD that only this game has: gauges, speed, altitude, match scores, markers, alerts and hit effects of the player's AC</summary>
[GameClass("CS::CSFeManImp+3620")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x17E6)]
public unsafe struct FeHudData
{
    /// <summary>Points to a bool that stops the updates</summary>
    [FieldOffset(0x0)]
    [Source("CFC1C0 leaves the values alone while the bool it points to is set")]
    public nint IsUpdateStopped;

    /// <summary>Whether an event hides the HUD; 1 shows it</summary>
    [FieldOffset(0x8)]
    [Source("1 at the start, CC30E0 sets 0, event command 2003[1047] sets 2; E3F290 tests it")]
    public byte DisplayState;

    /// <summary>How visible the HUD is, 0 to 1</summary>
    [FieldOffset(0xC)]
    [Source("CFC1C0 moves it towards 0 or 1")]
    public float Opacity;

    /// <summary>Visibility of the parts that stay in HUD mode 3, 0 to 1</summary>
    [FieldOffset(0x10)]
    [Source("inferred: CFC1C0 moves it like Opacity but also to 1 in HUD mode 3")]
    public float MapHudOpacity;

    /// <summary>True when the player only watches the match</summary>
    [FieldOffset(0x14)]
    [Source("inferred: CC3140 sets it when the player's own team number is 2, which is neither side")]
    public bool IsSpectating;

    /// <summary>True while the player waits to come back into the match</summary>
    [FieldOffset(0x20)]
    [Source("CFC1C0, B69200; the part at 18 feeds the Respawn element")]
    public bool IsRespawnWaitRunning;

    /// <summary>How far the wait before coming back is, 0 to 1</summary>
    [FieldOffset(0x24)]
    [Source("CFC1C0, B67FC0")]
    public float RespawnWaitRate;

    /// <summary>True during an arena match</summary>
    [FieldOffset(0x58)]
    [Source("CFC1C0 sets it when the arena manager has a match")]
    public bool IsInMatch;

    /// <summary>Number of the player's team in the match</summary>
    [FieldOffset(0x59)]
    [Source("CFC1C0")]
    public byte OwnTeam;

    /// <summary>Number of the opposing team in the match</summary>
    [FieldOffset(0x5A)]
    [Source("CFC1C0")]
    public byte OtherTeam;

    /// <summary>Gauge of the player's team, 0 to 1</summary>
    [FieldOffset(0x5C)]
    [Source("CFC1C0, AF9970 of the arena manager")]
    public float OwnTeamRate;

    /// <summary>Gauge of the opposing team, 0 to 1</summary>
    [FieldOffset(0x60)]
    [Source("CFC1C0, AF9970 of the arena manager")]
    public float OtherTeamRate;

    /// <summary>True in a team match</summary>
    [FieldOffset(0x64)]
    [Source("CFC1C0 sets it for match type 1")]
    public bool IsTeamMatch;

    [FieldOffset(0xD8)]
    public DLReferenceCountObject DLReferenceCountObject;

    [FieldOffset(0x148)]
    public DLReferenceCountObject DLReferenceCountObject_148;

    /// <summary>True in a one-on-one match; OwnTeamScore and OtherTeamScore are only filled then</summary>
    [FieldOffset(0x1C0)]
    [Source("CFC1C0 sets it for match type 0")]
    public bool IsOneOnOneMatch;

    /// <summary>Score of the player's side</summary>
    [FieldOffset(0x1C4)]
    [Source("CFC1C0, AF9D40 of the arena manager, only in a one-on-one match")]
    public int OwnTeamScore;

    /// <summary>Score of the opposing side</summary>
    [FieldOffset(0x1C8)]
    [Source("CFC1C0, AF9D40 of the arena manager, only in a one-on-one match")]
    public int OtherTeamScore;

    /// <summary>Points the player earned in this team match, or those of the watched player while spectating</summary>
    [FieldOffset(0x1FC)]
    [Source("CFC1C0, 48ED90 returns ArenaScore of the game data; D0CD80 takes it from the watched player while spectating")]
    public int OwnArenaScore;

    /// <summary>Not named yet. Seen: compared with ; points to an object: reads its +8 (UInt64); points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x228)]
    public ulong Unk_228;

    /// <summary>Not named yet. Seen: compared with FeHudData&lt;CS::CSFeManImp+3620&gt;+280; points to an object: reads its +0 (UInt64); add 8.</summary>
    [FieldOffset(0x278)]
    public ulong Unk_278;

    /// <summary>Not named yet. Seen: compared with a calculation with FeHudData&lt;CS::CSFeManImp+3620&gt;+278; compared with FeHudData&lt;CS::CSFeManImp+3620&gt;+278; passed as rcx to EADDA5.</summary>
    [FieldOffset(0x280)]
    public ulong Unk_280;

    /// <summary>Not named yet. Seen: compared with ; points to an object: reads its +8 (UInt64); points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x2F8)]
    public ulong Unk_2F8;

    /// <summary>Direction of the camera in degrees</summary>
    [FieldOffset(0x3D0)]
    [Source("CFC1C0 brings it to 0 to 359")]
    public float CameraHeading;

    /// <summary>Which weapon of the left weapon bay is in the hand</summary>
    [FieldOffset(0x5C0)]
    [Source("CFC1C0, 9028B0; FCF240 plays ToArmUnit1 and ToArmUnit2 from it")]
    public byte LeftHangerState;

    /// <summary>Which weapon of the right weapon bay is in the hand</summary>
    [FieldOffset(0x5E0)]
    [Source("CFC1C0, 9028B0; FCF240 plays ToArmUnit1 and ToArmUnit2 from it")]
    public byte RightHangerState;

    /// <summary>Character the player is locked on to</summary>
    [FieldOffset(0x600)]
    [Source("CFC1C0")]
    public ulong LockTargetHandle;

    /// <summary>Character the player was locked on to before</summary>
    [FieldOffset(0x608)]
    [Source("CFC1C0 copies LockTargetHandle before it changes")]
    public ulong LastLockTargetHandle;

    /// <summary>True while the player aims by hand</summary>
    [FieldOffset(0x611)]
    [Source("CFC1C0, C33620 reads the manual aim flag of LockTgtMan")]
    public bool IsManualAim;

    /// <summary>Screen position of the lock-on marker</summary>
    [FieldOffset(0x618)]
    [Source("CFC1C0 copies LockOnScreenX and LockOnScreenY")]
    public Vector2 LockMarkerPosition;

    /// <summary>Seconds left in the mission, -1 when there is no limit</summary>
    [FieldOffset(0x760)]
    [Source("CFC1C0, AF9830 and AF9850; event command 2003[1039] starts it")]
    public int MissionTimeLeft;

    /// <summary>True while a repair kit works</summary>
    [FieldOffset(0x808)]
    [Source("CFC1C0, 825F90 looks for goods 25; FCFDC0 plays Loop on the Repair element with it")]
    public bool IsRepairKitInUse;

    /// <summary>How far the repair kits are ready again, 0 to 1; 0 when none is left</summary>
    [FieldOffset(0x80C)]
    [Source("CFC1C0, 825B20 for goods 25; FCFDC0 shows Disabled below 1")]
    public float RepairKitReload;

    /// <summary>Repair kits left</summary>
    [FieldOffset(0x810)]
    [Source("CFC1C0, 825B30 counts goods 25 in the inventory; FCFDC0 shows the number on the Repair element")]
    public int RepairKitCount;

    /// <summary>How far the scan is ready again, 0 to 1; 1 when there is nothing to reload</summary>
    [FieldOffset(0x840)]
    [Source("inferred: CFC1C0, reload of weapon slot 8; FD01B0 shows it on the WallHack element")]
    public float ScanReload;

    /// <summary>State of the pulse armor on the core expansion gauge; 0 ready, 1 active, 2 just broken with an empty gauge, 3 recovering after that or no use left</summary>
    [FieldOffset(0x868)]
    [Source("CFC1C0 sets 3 when no use is left or when the armor is broken and its gauge is above 0, 2 when it is broken and the gauge is 0; FCF470 plays Wait, Active, Interval and Reload for 0 to 3")]
    public byte CoreExpansionState;

    /// <summary>Strength of the pulse armor on the core expansion gauge, 0 to 1; 0 when no use is left</summary>
    [FieldOffset(0x86C)]
    [Source("CFC1C0 divides the value at 84 of CSChrPaModule by the one at 60")]
    public float CoreExpansionRate;

    /// <summary>Uses left of the pulse armor</summary>
    [FieldOffset(0x870)]
    [Source("CFC1C0, 903B30 of weapon slot 13, the pulse armor; FCF470 shows the number")]
    public int CoreExpansionUsesLeft;

    /// <summary>Speed of the player's AC in km/h</summary>
    [FieldOffset(0x8A8)]
    [Source("CFC1C0 multiplies the speed in m/s by 3.6")]
    public int Speed;

    /// <summary>Height shown on the altimeter</summary>
    [FieldOffset(0x8D0)]
    [Source("CFC1C0 scales the height and adds AltimeterCarriedOffset and AltimeterOffset")]
    public int Altitude;

    /// <summary>True while the pulse armor is up</summary>
    [FieldOffset(0x908)]
    [Source("CFC1C0, 8A0CD0 of CSChrPaModule")]
    public bool IsPulseArmorShown;

    /// <summary>Strength left in the pulse armor, 0 to 1</summary>
    [FieldOffset(0x90C)]
    [Source("CFC1C0 divides the value at 84 of CSChrPaModule by the one at 60")]
    public float PulseArmorRate;

    /// <summary>Plays the ricochet mark for a hit of the player</summary>
    [FieldOffset(0xA79)]
    [Source("CFC1C0 copies it from the HUD manager")]
    public bool IsOwnHitRicocheted;

    /// <summary>Plays the guard mark for a hit of the player</summary>
    [FieldOffset(0xA7A)]
    [Source("CFC1C0 copies it from the HUD manager")]
    public bool IsOwnHitGuarded;

    /// <summary>Plays the second ricochet mark for a hit of the player</summary>
    [FieldOffset(0xA7B)]
    [Source("CFC1C0 copies it from the HUD manager")]
    public bool IsOwnHitFakeRicocheted;

    /// <summary>Plays the effective mark for a hit of the player</summary>
    [FieldOffset(0xA7C)]
    [Source("CFC1C0 copies it from the HUD manager")]
    public bool IsOwnHitEffective;

    /// <summary>Plays the ricochet mark for a hit on the player</summary>
    [FieldOffset(0xAC1)]
    [Source("CFC1C0 copies it from the HUD manager")]
    public bool IsHitOnPlayerRicocheted;

    /// <summary>Plays the guard mark for a hit on the player</summary>
    [FieldOffset(0xAC2)]
    [Source("CFC1C0 copies it from the HUD manager")]
    public bool IsHitOnPlayerGuarded;

    /// <summary>Plays the effective mark for a hit on the player</summary>
    [FieldOffset(0xAC4)]
    [Source("CFC1C0 copies it from the HUD manager")]
    public bool IsHitOnPlayerEffective;

    /// <summary>True when the ACS gauge is shown</summary>
    [FieldOffset(0xB08)]
    [Source("D0C1E0, called by CFC1C0; shown as PlayerHUD/Gauge/Stagger2")]
    public bool IsAcsGaugeShown;

    /// <summary>How far the ACS gauge is filled, 0 to 1; at 1 the AC is staggered; 0 while the AC can't take impact</summary>
    [FieldOffset(0xB0C)]
    [Source("D0C1E0, 73B1D0 divides the total impact by the limit of DamageLevelConvThresholdParam and returns 0 while impact is disabled")]
    public float AcsStrainRate;

    /// <summary>Part of the ACS gauge that is residual impact, which falls over time</summary>
    [FieldOffset(0xB10)]
    [Source("D0C1E0, 734440 divides the residual impact of the damage module by the limit")]
    public float AcsResidualRate;

    /// <summary>Look of the ACS gauge; 0 normal, 1 close to a stagger, 2 staggered</summary>
    [FieldOffset(0xB88)]
    [Source("D0C1E0; 1 from 0.75, 2 when full or staggered; FC3DF0 picks one of three pictures with it")]
    public int AcsGaugeStage;

    /// <summary>True while hits add no ACS strain</summary>
    [FieldOffset(0xB8C)]
    [Source("D0C1E0, 86E8C0 tests the timer of the damage module")]
    public bool IsImpactDisabled;

    /// <summary>True while the AC is staggered</summary>
    [FieldOffset(0xB8D)]
    [Source("D0C1E0, 86E540 of the damage module")]
    public bool IsStaggered;

    /// <summary>True when the defeat effect hides the HUD</summary>
    [FieldOffset(0xBC0)]
    [Source("event command 2003[1031] sets it, CF2030 hides the HUD with it")]
    public bool IsHiddenByDefeat;

    /// <summary>True to hide the HUD for one frame</summary>
    [FieldOffset(0xBC1)]
    [Source("CC3120 sets it, CF2030 hides the HUD with it")]
    public bool IsHiddenThisFrame;

    /// <summary>AP of the player's AC</summary>
    [FieldOffset(0xBC4)]
    [Source("CFC1C0 copies PlayerAp; FD01B0 shows the empty and low animations with it")]
    public int Ap;

    /// <summary>Maximum AP of the player's AC</summary>
    [FieldOffset(0xBC8)]
    [Source("CFC1C0 copies PlayerMaxAp")]
    public int MaxAp;

    /// <summary>Damage taken by the super armor, a value of its own beside the ACS strain; see AcsStrainRate for the ACS gauge</summary>
    [FieldOffset(0xBCC)]
    [Source("CFC1C0 takes what 8F2AD0 leaves from the maximum of 8F29D0, both of CSChrSuperArmorModule; FD01B0 shows it on the SA element")]
    public int SuperArmorDamage;

    /// <summary>Full super armor of the player's AC</summary>
    [FieldOffset(0xBD0)]
    [Source("CFC1C0, 8F29D0 of CSChrSuperArmorModule")]
    public int MaxSuperArmor;

    /// <summary>Energy (EN) of the player's AC</summary>
    [FieldOffset(0xBD4)]
    [Source("CFC1C0 copies PlayerEn")]
    public int En;

    /// <summary>Maximum energy (EN) of the player's AC</summary>
    [FieldOffset(0xBD8)]
    [Source("CFC1C0 copies PlayerMaxEn")]
    public int MaxEn;

    /// <summary>Percentage the Assault Armor gauge is full</summary>
    [FieldOffset(0xBDC)]
    [Source("CFC1C0 copies it when the gauge is shown")]
    public int AssaultArmorCharge;

    /// <summary>Full value of AssaultArmorCharge</summary>
    [FieldOffset(0xBE0)]
    [Source("CFC1C0 copies it when the gauge is shown")]
    public int AssaultArmorChargeMax;

    /// <summary>True while the AC dashes with its boosters</summary>
    [FieldOffset(0xBE4)]
    [Source("CFC1C0; E71E00 turns it into the flag that plays BoostON")]
    public bool IsDashBoosting;

    /// <summary>True when the weapons are too heavy for the arms</summary>
    [FieldOffset(0xBE5)]
    [Source("CFC1C0, 904110; shown as OverWeight_Arms")]
    public bool AreArmsOverweight;

    /// <summary>True when the AC is too heavy for its legs</summary>
    [FieldOffset(0xBE6)]
    [Source("CFC1C0; shown as OverWeight_Legs")]
    public bool AreLegsOverweight;

    /// <summary>True while the AC is above the height allowed in the mission area</summary>
    [FieldOffset(0xBE7)]
    [Source("B686D0; E71E00 turns it into the flag of the upper limit warning")]
    public bool IsAboveMissionArea;

    /// <summary>True while the AC is below the height allowed in the mission area</summary>
    [FieldOffset(0xBE8)]
    [Source("B686D0; E71E00 turns it into the flag of the lower limit warning")]
    public bool IsBelowMissionArea;

    /// <summary>True while the target assist is on</summary>
    [FieldOffset(0xBE9)]
    [Source("CFC1C0, C33690 of LockTgtMan")]
    public bool IsTargetAssistOn;

    /// <summary>First of the damage numbers that wait to be shown</summary>
    [FieldOffset(0xC00)]
    [Source("vector CF24F0 adds to, FCD9C0 plays them")]
    public nint DamageNumbers;

    /// <summary>End of the damage numbers</summary>
    [FieldOffset(0xC08)]
    [Source("same vector")]
    public nint DamageNumbersEnd;

    /// <summary>Map of the markers over mission targets</summary>
    [FieldOffset(0xCA0)]
    [Source("head of the map; CC3B60 and CC3CC0 change it, event command 2003[1000] asks for one")]
    public nint TargetMarkers;

    /// <summary>Character of the second lock display</summary>
    [FieldOffset(0xF08)]
    [Source("inferred: CFC1C0 stores the locked character beside the bool at F10")]
    public ulong LockAlertHandle;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt8).</summary>
    [FieldOffset(0xF18)]
    public ulong Unk_F18;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt8).</summary>
    [FieldOffset(0x10F0)]
    public ulong Unk_10F0;

    [FieldOffset(0x1110)]
    public DLReferenceCountObject DLReferenceCountObject_1110;

    /// <summary>Map of the free dialogs that are open</summary>
    [FieldOffset(0x11E0)]
    [Source("head of the map; event commands 2003[1006] and 2003[1007] add and remove, rows of FeFreeDialogParam")]
    public nint FreeDialogs;

    /// <summary>Map of the info panels at characters</summary>
    [FieldOffset(0x12B0)]
    [Source("head of the map; event commands 2003[1041] and 2003[1042] add and remove")]
    public nint CharacterInfos;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0x1380)]
    public ulong Unk_1380;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0x1450)]
    public ulong Unk_1450;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0x1520)]
    public ulong Unk_1520;

    /// <summary>AP in percent</summary>
    [FieldOffset(0x1790)]
    [Source("E71E00 works it out from Ap and MaxAp; 1 to 99 unless empty or full")]
    public byte ApPercent;

    /// <summary>AP, 0 to 1</summary>
    [FieldOffset(0x1794)]
    [Source("E71E00")]
    public float ApRate;

    /// <summary>True when the AP is low</summary>
    [FieldOffset(0x1798)]
    [Source("E71E00 compares ApPercent with a limit; FD01B0 plays the low AP sound with it")]
    public bool IsApLow;

    /// <summary>AP before the last hits, shown behind the AP gauge</summary>
    [FieldOffset(0x17A0)]
    [Source("E71E00 holds it for 0.6 seconds after a hit")]
    public int ApBeforeDamage;

    /// <summary>Damage number at the player's AP: 0, or below 0 by the AP lost since ApBeforeDamage</summary>
    [FieldOffset(0x17B4)]
    [Source("E71E00 writes AP minus ApBeforeDamage in a frame in which AP was lost, otherwise 0")]
    public int DamageNumber;

    /// <summary>Part of the AP gauge that drops with a delay after a hit, 0 to 1</summary>
    [FieldOffset(0x17BC)]
    [Source("E71E00")]
    public float DelayedApRate;

    /// <summary>True for one frame when the DANGER warning starts</summary>
    [FieldOffset(0x17C4)]
    [Source("E71E00 sets it for one frame when the AP falls below a limit; FD01B0 plays the DANGER warning with it")]
    public bool IsDangerAnnounced;

    /// <summary>Energy in percent</summary>
    [FieldOffset(0x17C6)]
    [Source("E71E00 works it out from En and MaxEn")]
    public byte EnPercent;

    /// <summary>Energy, 0 to 1</summary>
    [FieldOffset(0x17C8)]
    [Source("E71E00")]
    public float EnRate;

    /// <summary>True when the energy is low</summary>
    [FieldOffset(0x17CC)]
    [Source("E71E00 compares EnPercent with a limit")]
    public bool IsEnLow;

    /// <summary>True when the energy is used up</summary>
    [FieldOffset(0x17CD)]
    [Source("E71E00")]
    public bool IsEnEmpty;

    /// <summary>True for one frame when the energy runs out</summary>
    [FieldOffset(0x17CE)]
    [Source("E71E00 sets it for one frame; shown as EN_Emptied")]
    public bool IsEnJustEmpty;

    /// <summary>True for one frame when the energy is full again</summary>
    [FieldOffset(0x17CF)]
    [Source("E71E00 sets it for one frame; shown as EN_Fulled")]
    public bool IsEnJustFull;

    /// <summary>Charge of Assault Armor in percent</summary>
    [FieldOffset(0x17DF)]
    [Source("E71E00 works it out from AssaultArmorCharge")]
    public byte AssaultArmorPercent;

    /// <summary>Charge of Assault Armor, 0 to 1</summary>
    [FieldOffset(0x17E0)]
    [Source("E71E00")]
    public float AssaultArmorRate;

    /// <summary>True when the Assault Armor gauge is shown</summary>
    [FieldOffset(0x17E4)]
    [Source("E71E00 sets it when AssaultArmorChargeMax is above 0")]
    public bool IsAssaultArmorShown;

    /// <summary>True for one frame when Assault Armor is ready</summary>
    [FieldOffset(0x17E5)]
    [Source("E71E00 sets it for one frame; FD01B0 plays the charge finished sound with it")]
    public bool IsAssaultArmorJustFull;
}
