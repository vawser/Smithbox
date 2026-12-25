using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::PlayerIns</summary>
[GameClass("CS::PlayerIns", Vtable = 0x2C307F8, Size = 0x7A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x7A0)]
public unsafe struct PlayerIns
{
    [FieldOffset(0x0)]
    public ChrIns Base;

    /// <summary>Data of the player this character belongs to.</summary>
    [FieldOffset(0x5A0)]
    [Source("670070")]
    public PlayerGameData* PlayerGameData;

    /// <summary>What controls the player.</summary>
    [FieldOffset(0x5A8)]
    [Source("672410 creates it: one of eight kinds such as pad, AI, network, replay or follow")]
    public ChrManipulator* Manipulator;

    /// <summary>Control by data from another player, for players run by the AI.</summary>
    [FieldOffset(0x5B0)]
    [Source("672410 creates it (3ACCE0) next to the AI manipulator")]
    public NetAIManipulator* NetAIManipulator;

    [FieldOffset(0x5B8)]
    [Source("constructor")]
    public PlayerSessionHolder SessionHolder;

    /// <summary>BudgetParam row of the map block the player is in; -1 none.</summary>
    [FieldOffset(0x5E0)]
    [Source("66F130 stores the row and applies it (E87160); 66B880 reads it")]
    public int BudgetParamId;

    /// <summary>Records movement for bloodstains and ghosts.</summary>
    [FieldOffset(0x5F0)]
    [Source("constructor")]
    public ReplayRecorder* ReplayRecorder;

    /// <summary>The equipment is checked again in the next update.</summary>
    [FieldOffset(0x5F8)]
    [Source("inferred: 675D20 reads and clears it together with the check of the current weapons")]
    public bool IsEquipChangeRequested;

    /// <summary>Time until the equip load is checked again (seconds).</summary>
    [FieldOffset(0x5FC)]
    [Source("675D20 counts it down from 1 s")]
    public float EquipLoadCheckTime;

    /// <summary>Opacity factor that hides the player while aiming precisely.</summary>
    [FieldOffset(0x600)]
    [Source("670580 lowers it while aiming, over PlayerCommonParam.snipeModeDrawAlpha_FadeTime")]
    public float PrecisionAimOpacity;

    /// <summary>Receives the hits that other players landed on this player.</summary>
    [FieldOffset(0x608)]
    [Source("675D20 reads hits from it (DDAFC0) and gives them to the damage module (441060)")]
    public nint DamagePacketReader;

    [FieldOffset(0x610)]
    [Source("constructor")]
    public FgModel* FaceModel;

    /// <summary>The NpcParam row of the player.</summary>
    [FieldOffset(0x618)]
    [Source("constructor 6667F0 creates it (E954F0)")]
    public nint NpcParamHolder;

    /// <summary>NpcThinkParam row, for players run by the AI.</summary>
    [FieldOffset(0x620)]
    [Source("672410 looks NpcThinkParam up with it; getter is virtual 180")]
    public int NpcThinkParamId;

    /// <summary>SpEffects of the talismans.</summary>
    [FieldOffset(0x628)]
    [Source("constructor")]
    public RngSpEffectEquipCtrl* RngSpEffectEquipCtrl;

    /// <summary>SpEffects of the weapons.</summary>
    [FieldOffset(0x630)]
    [Source("constructor")]
    public WepSpEffectEquipCtrl* WepSpEffectEquipCtrl;

    /// <summary>SpEffects of the armour.</summary>
    [FieldOffset(0x638)]
    [Source("constructor")]
    public ProSpEffectEquipCtrl* ProSpEffectEquipCtrl;

    /// <summary>SpEffects of the NpcParam row.</summary>
    [FieldOffset(0x640)]
    [Source("constructor")]
    public NpcSpEffectEquipCtrl* PlayerNpcSpEffectEquipCtrl;

    /// <summary>SpEffects given by the map part.</summary>
    [FieldOffset(0x648)]
    [Source("constructor 6667F0")]
    public MapStudioSpEffectEquipCtrl* MapStudioSpEffectEquipCtrl;

    [FieldOffset(0x650)]
    [Source("constructor 6667F0; the class name is all that is known of its source")]
    public AtqSpEffectEquipCtrl* AtqSpEffectEquipCtrl;

    /// <summary>Time until the next stack of a status gauge effect (seconds); -1 off.</summary>
    [FieldOffset(0x658)]
    [Source("670840 counts with it; PlayerCommonParam.statusGaugeStackTriggerInterval is its length")]
    public float StatusGaugeStackTimer;

    /// <summary>The player is drawn from its equipment parts and not from one whole model.</summary>
    [FieldOffset(0x660)]
    [Source("674AE0 shows the model of the equipment parts when set; constructor sets 1")]
    public bool IsAsmModelUsed;

    /// <summary>The files of the equipment parts are loaded.</summary>
    [FieldOffset(0x661)]
    [Source("670C40 stores the result of ADA590, which is true when nothing is left to load; 6672A0 clears it when it deletes AsmModelRes")]
    public bool IsAsmModelResLoaded;

    /// <summary>Weapon types and arm style seen at the last update.</summary>
    [FieldOffset(0x668)]
    [Source("675D20 lets 4DC4B0 compare it with the weapons in hand")]
    public WeaponStance* WeaponStance;

    /// <summary>Equipment worn, as used to build the model.</summary>
    [FieldOffset(0x670)]
    [Source("380FC0 builds it; 382E30 copies the equipment to it")]
    public ChrAsm* ChrAsm;

    /// <summary>Files of the armour and weapon models.</summary>
    [FieldOffset(0x678)]
    [Source("constructor; 670C40 waits for it")]
    public ChrAsmModelRes* AsmModelRes;

    /// <summary>Model put together from armour, weapons and body.</summary>
    [FieldOffset(0x680)]
    [Source("constructor")]
    public CSChrAsmModelIns* AsmModelIns;

    /// <summary>Scales of the body parts from the character's face settings.</summary>
    [FieldOffset(0x688)]
    [Source("675D20 copies them from PlayerGameData+6B8 each update")]
    public fixed float BodyScales[7];

    /// <summary>Scale of the body in this frame.</summary>
    [FieldOffset(0x6A4)]
    [Source("6768E0: 1 plus (CharacterScale minus 1) times a factor of the animation")]
    public float AppliedCharacterScale;

    [FieldOffset(0x6B0)]
    [Source("constructor")]
    public CSFD4LocationBodyScaleModifier* BodyScaleModifier;

    /// <summary>Scale of the body for this Nightfarer.</summary>
    [FieldOffset(0x6B8)]
    [Source("66CE80 and 670280 read CharaInitParam.CharacterScale")]
    public float CharacterScale;

    /// <summary>Lowest corner of the box around the drawn parts.</summary>
    [FieldOffset(0x6C0)]
    [Source("6768E0 has ADD0C0 join the boxes of all equipment parts here")]
    public Vector4 ModelBoundsMin;

    /// <summary>Highest corner of the box around the drawn parts.</summary>
    [FieldOffset(0x6D0)]
    [Source("6768E0 has ADD0C0 join the boxes of all equipment parts here")]
    public Vector4 ModelBoundsMax;

    /// <summary>ModelBoundsMin and ModelBoundsMax are filled in.</summary>
    [FieldOffset(0x6E0)]
    [Source("6768E0 stores whether ADD0C0 found any part")]
    public bool HasModelBounds;

    /// <summary>A part of the model was drawn within the last 10 frames.</summary>
    [FieldOffset(0x6E1)]
    [Source("6768E0 stores the result of ADDA20: a part was drawn in the last 10 frames (C6C600)")]
    public bool WasModelDrawnRecently;

    /// <summary>Time without damage left (seconds).</summary>
    [FieldOffset(0x6E4)]
    [Source("675D20 counts it down; GameSystemCommonParam.invincibleTimer_forNetPC and invincibleTimer_forNetPC_initSync set it")]
    public float InvincibleTimer;

    /// <summary>Time until the next flask charge comes back by itself (seconds).</summary>
    [FieldOffset(0x6E8)]
    [Source("674C60 (_UpdateEstusCountHeal) sets GameSystemCommonParam.FlaskRechargeTimer and counts down to 0")]
    public float FlaskRechargeTimer;

    /// <summary>Which equipment parts follow the weapon animation.</summary>
    [FieldOffset(0x704)]
    [Source("676E60 picks how the parts are animated with it (ADEFC0 for 1, ADEEF0 for other values, another way for 0); 1 when created")]
    public int AsmAnimMode;

    /// <summary>Offset for the animation of the weapon parts; 1000000 none.</summary>
    [FieldOffset(0x70C)]
    [Source("676E60 passes it to the weapon parts unless it is 1000000; 66F880 stores it for an animation event")]
    public int AsmAnimIdOffset;

    /// <summary>0 none, 1 down and waiting for help, 2 being revived.</summary>
    [FieldOffset(0x710)]
    [Source("674EB0 and 66F3B0 write it; 66D6F0 tests 2")]
    public byte NearDeathState;

    /// <summary>Rescue still needed to revive the player; it grows back when nobody helps.</summary>
    [FieldOffset(0x714)]
    [Source("GameSystemCommonParam.RequiredReviveProgress_Level1 to 3 start it; 66DEC0 lowers it with each hit of a helper; state machine 372 救助ポイント取得")]
    public float RescuePoints;

    /// <summary>Time left until the downed player dies (seconds).</summary>
    [FieldOffset(0x718)]
    [Source("674EB0 counts it down; GameSystemCommonParam.BossArenaNearDeathDuration or 30 s; state machine 373 救助タイマー取得")]
    public float RescueTimer;

    /// <summary>After a hit of a helper, RescueTimer stands still and RescuePoints don't grow back for this time (seconds).</summary>
    [FieldOffset(0x71C)]
    [Source("66DEC0 sets it to GameSystemCommonParam.nearDeathGracePeriodTimerDefault")]
    public float ReviveGraceTime;

    /// <summary>Time until DownCount goes down (seconds).</summary>
    [FieldOffset(0x720)]
    [Source("GameSystemCommonParam.downCountDecayTime; at 0 DownCount goes down by one")]
    public float DownCountDecayTime;

    /// <summary>Handle of the player who revived this one.</summary>
    [FieldOffset(0x728)]
    [Source("66DEC0 stores the helper when RescuePoints reach 0; 66F3B0 looks it up")]
    public ulong LastRescuerHandle;

    /// <summary>How often the player went down lately. More makes the next rescue longer.</summary>
    [FieldOffset(0x730)]
    [Source("0 to 3; picks the level of GameSystemCommonParam.RequiredReviveProgress; copied to PlayerGameData+187")]
    public byte DownCount;

    /// <summary>Set every frame by an animation event while the player is down. Without it the near death state ends.</summary>
    [FieldOffset(0x731)]
    [Source("40D390 (animation event) sets it, 674EB0 tests and clears it every frame")]
    public bool IsNearDeathRequested;

    /// <summary>Set every frame by an animation event while the player is being revived.</summary>
    [FieldOffset(0x732)]
    [Source("40D390 (animation event) sets it; 674EB0 goes from down to being revived with it and leaves that state without it")]
    public bool IsReviveRequested;

    /// <summary>Time limit for the respawn of another player (seconds).</summary>
    [FieldOffset(0x734)]
    [Source("66E4A0 sets 60 s for other real players (66D670), 675480 counts it down")]
    public float RespawnTimeLeft;

    /// <summary>0 none, 1 dead and waiting for the respawn, 2 respawned.</summary>
    [FieldOffset(0x738)]
    [Source("66E4A0 sets 1, 66E8E0 sets 2, 66E3D0 clears it")]
    public byte RespawnState;

    /// <summary>Memory the entries of RecentCraftBulletList come from.</summary>
    [FieldOffset(0x740)]
    [Source("memory of the std::list at 748; 675D20 gives entries back through it")]
    public nint RecentCraftBulletAllocator;

    /// <summary>Bullets of crafted items thrown in the last 10 seconds, which count once for the skill with crafted items.</summary>
    [FieldOffset(0x748)]
    [Source("66F040 adds the handle of a bullet from a crafted item with 10 s; 34DD20 looks the bullet up when it hits and removes it")]
    public nint RecentCraftBulletList;

    /// <summary>Number of bullets in RecentCraftBulletList.</summary>
    [FieldOffset(0x750)]
    [Source("std::list count; 66F040 adds 1, 675D20 and 669A20 take 1 off")]
    public ulong RecentCraftBulletCount;

    /// <summary>
    /// Bit 0: IsReplayRecordingPaused. ReplayRecorder doesn't record (6757A0 doesn't run the recorder 4F0360 while it is set, and clears it on the ground)<br/>
    /// Bit 3: IsDeathResetRunning. The player died and the respawn isn't finished (66E4A0 sets it for the main player, 66E3D0 clears it)<br/>
    /// </summary>
    [FieldOffset(0x758)]
    public byte Flags_758;
    public readonly bool IsReplayRecordingPaused => (Flags_758 >> 0 & 1) != 0;
    public readonly bool IsDeathResetRunning => (Flags_758 >> 3 & 1) != 0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 78; points to an object: calls its virtual 110.</summary>
    [FieldOffset(0x760)]
    public ulong Unk_760;

    /// <summary>Handle of the character the camera follows.</summary>
    [FieldOffset(0x768)]
    [Source("the camera code F22FE0 uses this character instead of the main player when it is found; -1 none")]
    public ulong CameraTargetHandle;

    /// <summary>Not named yet. Seen: set to a new object of D0h bytes; points to an object: reads its +10 (UInt64); returned by 66E620.</summary>
    [FieldOffset(0x770)]
    public ulong Unk_770;

    /// <summary>One bit per type of effect that isn't shown in this frame.</summary>
    [FieldOffset(0x778)]
    [Source("66D210 answers with it whether an effect of a type may be shown (called by the SFX module, 489130 and 489D60); the frame update 6758A0 puts NextHiddenSfxTypes into it")]
    public int HiddenSfxTypes;

    /// <summary>One bit per type of effect to hide in the next frame.</summary>
    [FieldOffset(0x77C)]
    [Source("66F110 sets the bit of a type; the frame update 6758A0 moves it to HiddenSfxTypes and clears it")]
    public int NextHiddenSfxTypes;

    /// <summary>SpEffect for being outside the play area circle; -1 none.</summary>
    [FieldOffset(0x780)]
    [Source("66DCF0 takes it from WorldPlayAreaManagerImp (698C90); 66CE40 tests 0 or more")]
    public int OutsideAreaSpEffectId;

    /// <summary>SpEffect given last for being outside the circle; -1 none.</summary>
    [FieldOffset(0x784)]
    [Source("66DCF0 removes this one when OutsideAreaSpEffectId changed")]
    public int PreviousOutsideAreaSpEffectId;

    /// <summary>Flask charges come back over time.</summary>
    [FieldOffset(0x794)]
    [Source("debug property Game.Debug.IsEnableEstusCountHeal; 674C60 tests it")]
    public bool IsFlaskRechargeEnabled;
}
