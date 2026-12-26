using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What AppMenu::NewMenuSystem points to at 0x1E0. It has no vtable, so the game doesn't tell its name. All values the HUD shows. Filled each frame from the player, the menu manager and the item and status managers</summary>
[GameClass("AppMenu::NewMenuSystem+1E0", Size = 0x40E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40E0)]
public unsafe struct HudViewData
{
    /// <summary>True to show the group with the health bar</summary>
    [FieldOffset(0x0)]
    [Source("E34F40 sets it, E36510 clears it when the HUD is hidden")]
    public bool IsShown;

    /// <summary>Current health</summary>
    [FieldOffset(0x4)]
    [Source("E34F40 copies SprjChrDataModule.Hp; debug menu E30BF0, \"HP current value\"")]
    public int Hp;

    /// <summary>Maximum health</summary>
    [FieldOffset(0x8)]
    [Source("E34F40 copies SprjChrDataModule.MaxHp; debug menu E30BF0")]
    public int MaxHp;

    /// <summary>True to show the health bar</summary>
    [FieldOffset(0x1C)]
    [Source("debug menu E30BF0, HP, \"show or not\"")]
    public bool IsHpShown;

    /// <summary>Current focus points</summary>
    [FieldOffset(0x20)]
    [Source("debug menu E30BF0, \"MP current value\"; E34F40 copies SprjChrDataModule.Fp")]
    public int Mp;

    /// <summary>Maximum focus points</summary>
    [FieldOffset(0x24)]
    [Source("debug menu E30BF0, \"MP maximum value\"; E34F40 copies SprjChrDataModule.MaxFp")]
    public int MaxMp;

    /// <summary>True to show the bar of the focus points; never set in this game</summary>
    [FieldOffset(0x38)]
    [Source("debug menu E30BF0, MP; E34F40 always writes 0")]
    public bool IsMpShown;

    /// <summary>How far the posture bar is filled</summary>
    [FieldOffset(0x3C)]
    [Source("debug menu E30BF0, \"SP current value\"; E34F40 stores maximum stamina minus stamina")]
    public int Posture;

    /// <summary>Value at which posture breaks</summary>
    [FieldOffset(0x40)]
    [Source("debug menu E30BF0, \"SP maximum value\"; E34F40 copies MaxStamina")]
    public int MaxPosture;

    /// <summary>How far the posture bar stays filled when all posture that can be regained is regained</summary>
    [FieldOffset(0x44)]
    [Source("E34F40 stores MaxPosture minus RegainablePosture of SprjChrDataModule, or the maximum when posture is broken")]
    public int UnregainablePosture;

    /// <summary>Look of the posture bar, chosen by special effects</summary>
    [FieldOffset(0x48)]
    [Source("C699A0 reads SpEffectVfxParam.staminaFeExpressionType of the active special effects")]
    public int PostureBarStyle;

    /// <summary>State of the posture: 2 is broken</summary>
    [FieldOffset(0x4C)]
    [Source("debug menu E30BF0, \"posture state\"; copied from 1A40 of the character; 2 shows a full bar (E34F40)")]
    public int PostureState;

    /// <summary>Seconds the empty posture bar stays on the screen; -1 while there is posture damage</summary>
    [FieldOffset(0x50)]
    [Source("E34F40 sets -1 while there is posture damage and MenuParam.SpMinimumDispTime once there is none, then counts it down to 0")]
    public float PostureBarTime;

    /// <summary>True to show the posture bar</summary>
    [FieldOffset(0x54)]
    [Source("debug menu E30BF0, SP, \"show or not\"")]
    public bool IsPostureShown;

    /// <summary>Humanity.</summary>
    [FieldOffset(0x98)]
    [Source("debug menu E30BF0, \"value of humanity\"")]
    public int Humanity;

    /// <summary>True when the player is human, a rule of older games.</summary>
    [FieldOffset(0x9C)]
    [Source("debug menu E30BF0, \"alive or not\"")]
    public bool IsAlive;

    /// <summary>True to show the humanity counter</summary>
    [FieldOffset(0x9D)]
    [Source("debug menu E30BF0, humanity, \"show or not\"")]
    public bool IsHumanityShown;

    /// <summary>True to let the humanity icon blink</summary>
    [FieldOffset(0x9E)]
    [Source("debug menu E30BF0, \"blink the icon\"; E34F40 writes 0")]
    public bool IsHumanityBlinking;

    /// <summary>Points for combat arts</summary>
    [FieldOffset(0xE0)]
    [Source("debug menu E30BF0, \"arts points\"")]
    public int ArtsPoints;

    /// <summary>How the points for combat arts are shown</summary>
    [FieldOffset(0xE4)]
    [Source("debug menu E30BF0, SWORD_ARTS_POINT_FE_DISP_TYPE")]
    public int ArtsPointsState;

    /// <summary>True to show the points for combat arts</summary>
    [FieldOffset(0xE8)]
    [Source("set by E34F40, cleared by E36510")]
    public bool IsArtsPointsShown;

    /// <summary>Spirit emblems the player carries</summary>
    [FieldOffset(0xF4)]
    [Source("debug menu E30BF0, \"katashiro (white)\"")]
    public int SpiritEmblems;

    /// <summary>Meant for spirit emblems that are held for a time only</summary>
    [FieldOffset(0x108)]
    [Source("debug menu E30BF0, \"temporary katashiro (white)\"; no code was found that reads it")]
    public int TemporarySpiritEmblems;

    /// <summary>True to show the spirit emblems</summary>
    [FieldOffset(0x118)]
    [Source("set by E34F40, cleared by E36510")]
    public bool IsSpiritEmblemsShown;

    /// <summary>Sen the player carries</summary>
    [FieldOffset(0x11C)]
    [Source("E34F40 copies the sen of the player (66DA00)")]
    public int Sen;

    /// <summary>Sen lost by the last death that has yet to be shown</summary>
    [FieldOffset(0x120)]
    [Source("E34F40 copies MenuMan.LostSen")]
    public int LostSen;

    /// <summary>True to show the sen</summary>
    [FieldOffset(0x124)]
    [Source("set by E34F40, cleared by E36510")]
    public bool IsSenShown;

    /// <summary>True in a frame in which the player's sen went down</summary>
    [FieldOffset(0x127)]
    [Source("E34F40 sets it when the Sen of the last frame is greater than the new one")]
    public bool HasSenDecreased;

    /// <summary>True to show the skill experience</summary>
    [FieldOffset(0x128)]
    [Source("set by E34F40, cleared by E36510")]
    public bool IsSkillExperienceShown;

    /// <summary>Skill points earned by experience so far</summary>
    [FieldOffset(0x12C)]
    [Source("PlayerGameData+154; 7C0EF0 takes the experience for level + 1 (842CC0) and compares it with the most allowed")]
    public int SkillLevel;

    /// <summary>Most skill points that can be earned by experience</summary>
    [FieldOffset(0x130)]
    [Source("PlayerGameData+A00, 999 by default (7BFE80); 7C0EF0 stops there")]
    public int MaxSkillLevel;

    /// <summary>Experience gathered towards the next skill point</summary>
    [FieldOffset(0x134)]
    [Source("PlayerGameData+160; 7C0EF0 adds to it, 11D3430 takes a part at death")]
    public int SkillExperience;

    /// <summary>Experience needed for the next skill point</summary>
    [FieldOffset(0x138)]
    [Source("PlayerGameData+9E8, the result of 842CC0 for the next level")]
    public ulong NextSkillExperience;

    /// <summary>Skill points the player can spend</summary>
    [FieldOffset(0x140)]
    [Source("E34F40 counts goods 1200, \"Skill Point\" (A2F0C0, 79E0F0)")]
    public int SkillPoints;

    /// <summary>Skill points gained or spent since the last frame</summary>
    [FieldOffset(0x144)]
    [Source("E34F40 subtracts the SkillPoints of the last frame")]
    public int SkillPointChange;

    /// <summary>Skill experience gained since the last frame</summary>
    [FieldOffset(0x148)]
    [Source("E34F40 copies PlayerGameData.NewExperience and sets that to 0")]
    public int NewSkillExperience;

    /// <summary>Skill experience lost by the last death that has yet to be shown</summary>
    [FieldOffset(0x14C)]
    [Source("E34F40 copies MenuMan.LostSkillExperience")]
    public int LostSkillExperience;

    /// <summary>True to play the loss of skill experience now</summary>
    [FieldOffset(0x150)]
    [Source("E34F40 sets it when there is a loss and no menu, fade or cutscene is on")]
    public bool IsSkillLossShown;

    /// <summary>Quick item on the HUD</summary>
    [FieldOffset(0x158)]
    [Source("debug menu E30BF0, \"item panel\"; E34F40 fills it from the selected quick item")]
    public HudItemPanel ItemPanel;

    /// <summary>True to grey out the combat art</summary>
    [FieldOffset(0x210)]
    [Source("E34F40 stores the opposite of MenuMan.IsCombatArtUsable (8C36C0) and a state of the player")]
    public bool IsCombatArtGreyedOut;

    /// <summary>True to show the combat art</summary>
    [FieldOffset(0x211)]
    [Source("set by E34F40, cleared by E36510")]
    public bool IsCombatArtShown;

    /// <summary>True when there is a combat art to show</summary>
    [FieldOffset(0x212)]
    [Source("E34F40 tests the art equipped in the right hand and C69120(7)")]
    public bool HasCombatArtIcon;

    /// <summary>Prosthetic tool on the HUD</summary>
    [FieldOffset(0x218)]
    [Source("debug menu E30BF0, \"left weapon panel\"; E34F40 fills it from the left hand slot; greyed out by IsProstheticToolUsable")]
    public HudItemPanel ProstheticToolPanel;

    /// <summary>True to grey out the ninjutsu</summary>
    [FieldOffset(0x2D0)]
    [Source("E33460, which tests MenuMan.IsNinjutsuUsable and what the ninjutsu needs")]
    public bool IsNinjutsuGreyedOut;

    /// <summary>True to show the ninjutsu</summary>
    [FieldOffset(0x2D1)]
    [Source("set by E34F40, cleared by E36510")]
    public bool IsNinjutsuShown;

    /// <summary>True when there is a ninjutsu to show</summary>
    [FieldOffset(0x2D2)]
    [Source("E34F40 tests the equipped ninjutsu and C69120(6)")]
    public bool HasNinjutsuIcon;

    /// <summary>True to show the resurrection marks</summary>
    [FieldOffset(0x600)]
    [Source("E35C20 sets it, E36510 clears it")]
    public bool IsResurrectionShown;

    /// <summary>Resurrective power that is held for a time only</summary>
    [FieldOffset(0x608)]
    [Source("E35C20 counts goods 1110, \"Temporary Regenerative Power\" (A2A2F0)")]
    public int TemporaryResurrections;

    /// <summary>Most temporary resurrective power that can be held</summary>
    [FieldOffset(0x60C)]
    [Source("E35C20 asks for the most of goods 1110 that can be held (A2A230)")]
    public int MaxTemporaryResurrections;

    /// <summary>Resurrective power the player has</summary>
    [FieldOffset(0x610)]
    [Source("E35C20 counts goods 1100, \"Regenerative Power\" (A2A250)")]
    public int Resurrections;

    /// <summary>Most resurrective power that can be held</summary>
    [FieldOffset(0x614)]
    [Source("E35C20 asks for the most of goods 1100 that can be held (A2A1F0)")]
    public int MaxResurrections;

    /// <summary>Fragments gathered for the next resurrective power</summary>
    [FieldOffset(0x618)]
    [Source("E35C20 counts goods 1101, \"Regenerative Power Fragment\" (A2A2A0)")]
    public int ResurrectionFragments;

    /// <summary>Fragments that make up one resurrective power</summary>
    [FieldOffset(0x61C)]
    [Source("E35C20 asks for the most of goods 1101 that can be held (A2A210)")]
    public int MaxResurrectionFragments;

    /// <summary>First of 8 health and posture gauges above enemies, each 0x148 bytes</summary>
    [FieldOffset(0x750)]
    [Source("debug menu E30BF0, \"Enemy Gauge\"; E34100 fills 8 entries")]
    public HudGauge FirstEnemyGauge;

    /// <summary>First of 8 gauges for enemies with a breakable part, each 0x148 bytes</summary>
    [FieldOffset(0x1190)]
    [Source("E34860 fills 8 entries for enemies with a breakable part")]
    public HudGauge FirstPartGauge;

    /// <summary>First of 3 gauges for lesser bosses, each 0x148 bytes</summary>
    [FieldOffset(0x1BD0)]
    [Source("E339E0 fills 3 entries from the lesser boss gauges of MenuMan")]
    public HudGauge FirstSemiBossGauge;

    /// <summary>First of 3 gauges for bosses, each 0x148 bytes</summary>
    [FieldOffset(0x1FA8)]
    [Source("debug menu E30BF0, \"Boss Gauge\"; E339E0 fills 3 entries")]
    public HudGauge FirstBossGauge;

    /// <summary>First of 7 gauges for other players, each 0x148 bytes</summary>
    [FieldOffset(0x2380)]
    [Source("debug menu E30BF0, \"Remote PC Gauge\"; 7 entries of 148h")]
    public HudGauge FirstRemotePlayerGauge;

    /// <summary>Look of the lock-on marker: 0 hidden, 1 shown</summary>
    [FieldOffset(0x2D38)]
    [Source("debug menu E30BF0, \"cursor display mode\"; E34070 sets 0 hidden, 1 shown, 2 when bit 0 of 1A11 of the player is set")]
    public int LockOnMarkerMode;

    /// <summary>Screen X of the lock-on marker</summary>
    [FieldOffset(0x2D3C)]
    [Source("debug menu E30BF0, \"Cursor\", X; E34070 copies MenuMan.LockOnMarkerX")]
    public int LockOnMarkerX;

    /// <summary>Screen Y of the lock-on marker</summary>
    [FieldOffset(0x2D40)]
    [Source("debug menu E30BF0, \"Cursor\", Y; E34070 copies MenuMan.LockOnMarkerY")]
    public int LockOnMarkerY;

    /// <summary>True to let the game choose the look of the lock-on marker</summary>
    [FieldOffset(0x2D4C)]
    [Source("debug menu E30BF0, \"switch the mode automatically\"; E34070 does nothing without it")]
    public bool IsLockOnMarkerModeAutomatic;

    /// <summary>Screen X of the menu effect</summary>
    [FieldOffset(0x2D50)]
    [Source("debug menu E30BF0, \"MenuVFX\", X; E32330 copies MenuMan.VfxX")]
    public int VfxX;

    /// <summary>Screen Y of the menu effect</summary>
    [FieldOffset(0x2D54)]
    [Source("debug menu E30BF0, \"MenuVFX\", Y; E32330 copies MenuMan.VfxY")]
    public int VfxY;

    /// <summary>True to show the menu effect</summary>
    [FieldOffset(0x2D59)]
    [Source("debug menu E30BF0, \"MenuVFX\", show; E32330 copies MenuMan.IsVfxShown")]
    public bool IsVfxShown;

    /// <summary>First of 6 action button prompts, each 0x110 bytes</summary>
    [FieldOffset(0x30D0)]
    [Source("E32330 fills 6 entries from the action spots of MenuMan (E337A0)")]
    public HudActionPrompt FirstActionPrompt;

    /// <summary>True for each action guide text that is shown</summary>
    [FieldOffset(0x3730)]
    [Source("E33570 sets one per text of the action guide")]
    public fixed bool AreActionGuidesShown[3];

    /// <summary>Message IDs of the action guide texts, -1 for none</summary>
    [FieldOffset(0x3734)]
    [Source("E33570 copies the three IDs at 11F0 of MenuMan, \"Event Text\"")]
    public fixed int ActionGuideTextIds[3];

    /// <summary>Number of action guide texts shown</summary>
    [FieldOffset(0x37E8)]
    [Source("E33570 counts the shown texts")]
    public int ActionGuideCount;

    /// <summary>First of 4 gauges of status build-up, each 0xB8 bytes</summary>
    [FieldOffset(0x3828)]
    [Source("debug menu E30BF0, \"Resistance Gauge\"; E359D0 fills 4 entries")]
    public HudResistGauge FirstResistGauge;

    /// <summary>Message ID of the talk text on the screen</summary>
    [FieldOffset(0x3B08)]
    [Source("E363A0 copies the ID and looks it up in \"TalkMsg\"")]
    public int TalkMessageId;

    /// <summary>inferred: true while the icon for saving is wanted</summary>
    [FieldOffset(0x4050)]
    [Source("E32330 sets it when menu flag 139 of MenuMan is not 0")]
    public bool IsSaveIconAsked;

    /// <summary>What of the HUD is shown: 0 nothing, 1 the part for the main menu, 2 the part for dialogs, 3 everything</summary>
    [FieldOffset(0x4051)]
    [Source("debug menu E30BF0, \"FE display state [0: hide all, 1: part for the top menu, 2: part for in-game dialogs, 3: show all]\"")]
    public byte DisplayState;

    /// <summary>Big screen text to show next, by its ID, 1 to 22; -1 for none</summary>
    [FieldOffset(0x4054)]
    [Source("8C75F0 stores the ID of the text effect here (D882D0), D537A0 shows it, E32230 sets it back to -1")]
    public int TextEffect;
}
