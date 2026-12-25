using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::PlayerIns</summary>
[GameClass("CS::PlayerIns", Vtable = 0x2A81CB0, Size = 0x740)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x740)]
public unsafe struct PlayerIns
{
    [FieldOffset(0x0)]
    public ChrIns Base;

    [FieldOffset(0x580)]
    [Source("item and SpEffect traces")]
    public PlayerGameData* PlayerGameData;

    /// <summary>Control by the game itself.</summary>
    [FieldOffset(0x588)]
    [Source("constructor")]
    public ComManipulator* ComManipulator;

    /// <summary>Control by data from another player.</summary>
    [FieldOffset(0x590)]
    [Source("constructor")]
    public NetAIManipulator* NetAIManipulator;

    [FieldOffset(0x598)]
    [Source("constructor")]
    public PlayerSessionHolder SessionHolder;

    /// <summary>BudgetParam row of the map block the player is in; -1 none.</summary>
    [FieldOffset(0x5C0)]
    [Source("659C40 stores the row and gives it to the budget monitor (D36800) when the map block changes")]
    public int BudgetParamId;

    /// <summary>Records movement for bloodstains and ghosts.</summary>
    [FieldOffset(0x5C8)]
    [Source("constructor")]
    public ReplayRecorder* ReplayRecorder;

    /// <summary>The equipment is checked again in the next update.</summary>
    [FieldOffset(0x5D0)]
    [Source("inferred: 661420 reads and clears it together with the check of the current weapons")]
    public bool IsEquipChangeRequested;

    /// <summary>Time until the equip load is checked again (seconds).</summary>
    [FieldOffset(0x5D4)]
    [Source("661420 counts it down from 1 s")]
    public float EquipLoadCheckTime;

    /// <summary>Opacity factor that hides the player while aiming precisely.</summary>
    [FieldOffset(0x5D8)]
    [Source("65B280 lowers it while aiming, over PlayerCommonParam.snipeModeDrawAlpha_FadeTime")]
    public float PrecisionAimOpacity;

    /// <summary>Receives the hits that other players landed on this player.</summary>
    [FieldOffset(0x5E0)]
    [Source("661420 reads hits from it (C9C0E0) and gives them to the damage module (44D1E0)")]
    public nint DamagePacketReader;

    [FieldOffset(0x5E8)]
    [Source("constructor")]
    public FgModel* FaceModel;

    /// <summary>The NpcParam row of the player.</summary>
    [FieldOffset(0x5F0)]
    [Source("constructor 651140 creates it (D44440)")]
    public nint NpcParamHolder;

    /// <summary>NpcThinkParam row, for players run by the AI.</summary>
    [FieldOffset(0x5F8)]
    [Source("65DFF0 looks NpcThinkParam up with it; getter is virtual 180")]
    public int NpcThinkParamId;

    /// <summary>SpEffects of the talismans.</summary>
    [FieldOffset(0x600)]
    [Source("constructor")]
    public RngSpEffectEquipCtrl* RngSpEffectEquipCtrl;

    /// <summary>SpEffects of the weapons.</summary>
    [FieldOffset(0x608)]
    [Source("constructor")]
    public WepSpEffectEquipCtrl* WepSpEffectEquipCtrl;

    /// <summary>SpEffects of the armour.</summary>
    [FieldOffset(0x610)]
    [Source("constructor")]
    public ProSpEffectEquipCtrl* ProSpEffectEquipCtrl;

    /// <summary>SpEffects of the NpcParam row.</summary>
    [FieldOffset(0x618)]
    [Source("constructor")]
    public NpcSpEffectEquipCtrl* PlayerNpcSpEffectEquipCtrl;

    [FieldOffset(0x620)]
    public MapStudioSpEffectEquipCtrl* MapStudioSpEffectEquipCtrl;

    /// <summary>Not named yet. Seen: returned by 656F40 virtual CS::PlayerIns[528]; inc; set to 0.</summary>
    [FieldOffset(0x628)]
    public uint Unk_628;

    /// <summary>The player is drawn from its equipment parts and not from one whole model.</summary>
    [FieldOffset(0x62C)]
    [Source("virtual F0 (660AE0) shows AsmModelIns and hides ModelIns when set")]
    public bool IsAsmModelUsed;

    /// <summary>The files of the equipment parts are loaded.</summary>
    [FieldOffset(0x62D)]
    [Source("65B8B0 stores the result of loading the parts (9E86F0); tear-down clears it; virtual 4F8 needs it")]
    public bool IsAsmModelResLoaded;

    /// <summary>Weapon types and arm style seen at the last update.</summary>
    [FieldOffset(0x630)]
    [Source("constructor creates Ch bytes (4D1D20); 661420 lets 4D1D60 compare it with the weapons in hand")]
    public WeaponStance* WeaponStance;

    /// <summary>Equipment worn, as used to build the model.</summary>
    [FieldOffset(0x638)]
    [Source("3BE1C0 builds it; 3BF6A0 copies the equipment to it")]
    public ChrAsm* ChrAsm;

    /// <summary>Files of the armour and weapon models.</summary>
    [FieldOffset(0x640)]
    [Source("constructor; 65B8B0 waits for it")]
    public ChrAsmModelRes* AsmModelRes;

    /// <summary>Model put together from armour, weapons and body.</summary>
    [FieldOffset(0x648)]
    [Source("constructor")]
    public CSChrAsmModelIns* AsmModelIns;

    /// <summary>Scales of the body parts from the character's face settings.</summary>
    [FieldOffset(0x650)]
    [Source("661420 copies them from the face data of PlayerGameData each update; the body scale modifier reads them")]
    public fixed float BodyScales[7];

    [FieldOffset(0x670)]
    [Source("constructor")]
    public CSFD4LocationBodyScaleModifier* BodyScaleModifier;

    /// <summary>Time without damage left (seconds).</summary>
    [FieldOffset(0x678)]
    [Source("661420 counts it down; GameSystemCommonParam.invincibleTimer_forNetPC sets it")]
    public float InvincibleTimer;

    /// <summary>Which equipment parts follow the weapon animation.</summary>
    [FieldOffset(0x690)]
    [Source("661E30 picks how the parts are animated with it (9ED370 for 0, 9ED240 for 1, 9ED1B0 otherwise); 1 when created")]
    public int AsmAnimMode;

    /// <summary>0 the left weapon is in use, 1 the right weapon.</summary>
    [FieldOffset(0x694)]
    [Source("virtual 240 (6572C0) picks slot -1 (right, by 3BE440) when it is 1, else -2 (left)")]
    public int ActiveWeaponHand;

    /// <summary>Offset for the animation of the weapon parts; 1000000 none.</summary>
    [FieldOffset(0x698)]
    [Source("661E30 passes it on; 9ED240 adds it to the animation ID unless it is 1000000")]
    public int AsmAnimIdOffset;

    /// <summary>Bit 1: IsSignPlacementRequested. A summon sign is being placed; no second one is asked for meanwhile (65BC30 sets it when it asks for a sign (5EDD00); 5EDC80 clears it once 6599A0 placed it)</summary>
    [FieldOffset(0x69C)]
    public byte Flags_69C;
    public readonly bool IsSignPlacementRequested => (Flags_69C >> 1 & 1) != 0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 78; points to an object: calls its virtual 8.</summary>
    [FieldOffset(0x6A0)]
    public ulong Unk_6A0;

    /// <summary>Equipment slot of the item being used; 39 (27h) none.</summary>
    [FieldOffset(0x6A8)]
    [Source("virtual 2B0 (657830) takes slots 20h to 25h as pouch slots; 661420 sets 27h after each update")]
    public int UsedEquipSlot;

    /// <summary>Handle of the character the camera follows.</summary>
    [FieldOffset(0x6B0)]
    [Source("the camera code DDD7E0 uses this character instead of the main player when it is found; -1 none")]
    public ulong CameraTargetHandle;

    /// <summary>Not named yet. Seen: set to a new object of D0h bytes; passed as rcx to 23F5BA0; passed as rcx to 23F5B10.</summary>
    [FieldOffset(0x6B8)]
    public PlayerIns_6B8* Unk_6B8;

    /// <summary>Position of the last safe ground.</summary>
    [FieldOffset(0x6C0)]
    [Source("65B1B0 stores it on good ground; 659490 (messages) and 61F570 read it")]
    public Vector3 LastValidPosition;

    /// <summary>Yaw of the last safe ground (radians).</summary>
    [FieldOffset(0x6CC)]
    [Source("65B1B0")]
    public float LastValidRotationY;

    /// <summary>Map block of the last safe ground.</summary>
    [FieldOffset(0x6D0)]
    [Source("65B1B0")]
    public int LastValidBlock;

    /// <summary>Last position that may be saved, relative to SavedMapId.</summary>
    [FieldOffset(0x6D4)]
    [Source("65B630 stores the position for the save file when the play region allows it; 659AB0 uses it to place the player's sign")]
    public Vector3 SavedPosition;

    /// <summary>Direction the player faced at SavedPosition (radians).</summary>
    [FieldOffset(0x6E0)]
    [Source("65B630 stores it with SavedPosition")]
    public float SavedYaw;

    /// <summary>Map of SavedPosition; -1 none.</summary>
    [FieldOffset(0x6E4)]
    [Source("65B630 stores it with SavedPosition; 659AB0 converts the position with it")]
    public int SavedMapId;

    /// <summary>Play region of SavedPosition.</summary>
    [FieldOffset(0x6E8)]
    [Source("65B630 stores it with SavedPosition; 658200, 658290 and 658330 ask PlayRegionParam whether signs and invasions are allowed there")]
    public int SavedPlayRegionId;

    /// <summary>Not named yet. Seen: points to an object: reads its +190 (UInt64); points to an object: reads its +0 (UInt64); points to an object: calls its virtual 5A0.</summary>
    [FieldOffset(0x6F0)]
    public PlayerIns* Unk_6F0;

    /// <summary>The player is being set up again in the arena.</summary>
    [FieldOffset(0x6F8)]
    [Source("658FE0 sets it with 6F9 when a new place in the arena was picked; 651EF0 resets the character and clears it")]
    public bool IsQuickMatchRestarted;

    /// <summary>The arrival animation still has to be played in the arena.</summary>
    [FieldOffset(0x6F9)]
    [Source("658FE0 and 651EF0 set it; 65AFA0 plays RoleParam.summonStartAnimId and clears it")]
    public bool IsSummonAnimPending;

    [FieldOffset(0x708)]
    public FD4Time FD4Time;

    /// <summary>Another player has been shown after joining.</summary>
    [FieldOffset(0x718)]
    [Source("65B280 keeps another player invisible until the timer at 708 has run out and then sets it")]
    public bool IsJoinFadeDone;

    /// <summary>One bit per type of effect that isn't shown in this frame.</summary>
    [FieldOffset(0x71C)]
    [Source("658010 answers with it whether an effect of a type may be shown (called by the SFX module)")]
    public int HiddenSfxTypes;

    /// <summary>One bit per type of effect to hide in the next frame.</summary>
    [FieldOffset(0x720)]
    [Source("661030 moves it to HiddenSfxTypes and clears it once a frame")]
    public int NextHiddenSfxTypes;

    /// <summary>Debug: handle of the character to copy the equipment from.</summary>
    [FieldOffset(0x728)]
    [Source("debug menu entry コピー元選択; 65E800 fills in the main player")]
    public ulong DebugCopySourceHandle;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x736)]
    public byte Unk_736;

    /// <summary>Overrides CharaInitParam.npcPlayerDrawType; 0 none.</summary>
    [FieldOffset(0x738)]
    [Source("65A010 and 65FAD0 use it before CharaInitParam.npcPlayerDrawType when above 0")]
    public int NpcPlayerDrawType;
}
