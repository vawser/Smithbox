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

    [FieldOffset(0x5B0)]
    public ulong Unk_5B0;

    /// <summary>Records movement for bloodstains and ghosts.</summary>
    [FieldOffset(0x5C8)]
    [Source("constructor")]
    public ReplayRecorder* ReplayRecorder;

    [FieldOffset(0x5D0)]
    public byte Unk_5D0;

    /// <summary>Time until the equip load is checked again (seconds).</summary>
    [FieldOffset(0x5D4)]
    [Source("661420 counts it down from 1 s")]
    public float EquipLoadCheckTime;

    /// <summary>Opacity factor that hides the player while aiming precisely.</summary>
    [FieldOffset(0x5D8)]
    [Source("65B280 lowers it while aiming, over PlayerCommonParam.snipeModeDrawAlpha_FadeTime")]
    public float PrecisionAimOpacity;

    [FieldOffset(0x5E0)]
    public ulong Unk_5E0;

    [FieldOffset(0x5E8)]
    [Source("constructor")]
    public FgModel* FaceModel;

    [FieldOffset(0x5F0)]
    public nint Unk_5F0;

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

    [FieldOffset(0x628)]
    public uint Unk_628;

    [FieldOffset(0x62C)]
    public byte Unk_62C;

    [FieldOffset(0x62D)]
    public byte Unk_62D;

    [FieldOffset(0x630)]
    public ulong Unk_630;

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

    [FieldOffset(0x670)]
    [Source("constructor")]
    public CSFD4LocationBodyScaleModifier* BodyScaleModifier;

    /// <summary>Time without damage left (seconds).</summary>
    [FieldOffset(0x678)]
    [Source("661420 counts it down; GameSystemCommonParam.invincibleTimer_forNetPC sets it")]
    public float InvincibleTimer;

    [FieldOffset(0x690)]
    public uint Unk_690;

    /// <summary>0 the left weapon is in use, 1 the right weapon.</summary>
    [FieldOffset(0x694)]
    [Source("virtual 240 (6572C0) picks slot -1 (right, by 3BE440) when it is 1, else -2 (left)")]
    public int ActiveWeaponHand;

    [FieldOffset(0x698)]
    public uint Unk_698;

    /// <summary>Bit 1: IsSignPlacementRequested. A summon sign is being placed; no second one is asked for meanwhile (65BC30 sets it when it asks for a sign (5EDD00); 5EDC80 clears it once 6599A0 placed it)</summary>
    [FieldOffset(0x69C)]
    public byte Flags_69C;
    public readonly bool IsSignPlacementRequested => (Flags_69C >> 1 & 1) != 0;

    [FieldOffset(0x6A0)]
    public ulong Unk_6A0;

    [FieldOffset(0x6A8)]
    public uint Unk_6A8;

    [FieldOffset(0x6B0)]
    public ulong Unk_6B0;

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

    [FieldOffset(0x6F0)]
    public PlayerIns* Unk_6F0;

    [FieldOffset(0x6F8)]
    public byte Unk_6F8;

    [FieldOffset(0x708)]
    public FD4Time FD4Time;

    [FieldOffset(0x718)]
    public byte Unk_718;

    [FieldOffset(0x720)]
    public uint Unk_720;

    [FieldOffset(0x736)]
    public byte Unk_736;

    /// <summary>Overrides CharaInitParam.npcPlayerDrawType; 0 none.</summary>
    [FieldOffset(0x738)]
    [Source("65A010 and 65FAD0 use it before CharaInitParam.npcPlayerDrawType when above 0")]
    public int NpcPlayerDrawType;
}
