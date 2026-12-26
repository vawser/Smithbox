using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::EnemyIns. A character that isn't built like a player: enemies, animals and most NPCs</summary>
[GameClass("NS_SPRJ::EnemyIns", Vtable = 0x2A27F28, Size = 0x2090)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2090)]
public unsafe struct EnemyIns
{
    [FieldOffset(0x0)]
    public ChrIns Base;

    /// <summary>Control by the AI of this PC.</summary>
    [FieldOffset(0x2000)]
    [Source("constructor A11F60 makes it (9EAEA0); A14B50 puts it into Manipulator when this PC controls the character")]
    public ChrManipulator* LocalManipulator;

    /// <summary>Control by data from another player. Null for characters that aren't shared.</summary>
    [FieldOffset(0x2008)]
    [Source("constructor A11F60 makes it; A14B50 puts it into Manipulator when another PC controls the character")]
    public NetAIManipulator* NetAIManipulator;

    /// <summary>The NpcParam row of the character.</summary>
    [FieldOffset(0x2010)]
    [Source("constructor A11F60 looks up the NpcParam row with it (10C6750); virtual 178 returns it")]
    public NpcParamHolder* NpcParamHolder;

    /// <summary>NpcThinkParam row.</summary>
    [FieldOffset(0x2018)]
    [Source("constructor A11F60 takes it from the start data and passes it on to ComManipulator.NpcThinkParamId; virtual 180 returns it")]
    public int NpcThinkParamId;

    /// <summary>SpEffects of the NpcParam row.</summary>
    [FieldOffset(0x2020)]
    [Source("A124E0 frees it")]
    public NpcSpEffectEquipCtrl* NpcSpEffectEquipCtrl;

    /// <summary>SpEffect that makes the character stronger in NG+.</summary>
    [FieldOffset(0x2028)]
    [Source("A124E0 frees it")]
    public GameClearBonusSpEffectEquipCtrl* GameClearBonusSpEffectEquipCtrl;

    /// <summary>SpEffect that makes the character stronger as the story goes on.</summary>
    [FieldOffset(0x2030)]
    [Source("A124E0 frees it")]
    public GrowthDopingSpEffectEquipCtrl* GrowthDopingSpEffectEquipCtrl;

    /// <summary>SpEffect for the higher difficulty, which event flag 6911 turns on.</summary>
    [FieldOffset(0x2038)]
    [Source("A14F90 creates it (A3D740); its virtual 28 (A3E4A0) returns NpcParam.HardModeSpEffectID while event flag 6911 is on (A8E120)")]
    public HardModeSpEffectEquipCtrl* HardModeSpEffectEquipCtrl;

    /// <summary>The character isn't kept the same between players.</summary>
    [FieldOffset(0x2040)]
    [Source("debug menu A15B20, asynchronous character; virtual 570 sets it")]
    public bool IsAsyncChr;

    /// <summary>Character this one takes its actions from. Always itself.</summary>
    [FieldOffset(0x2048)]
    [Source("constructor A11F60 stores the character itself and no other code was found to store it; A14C70 reads the requested action from it")]
    public ChrIns* CopySource;

    /// <summary>Last action asked for by CopySource; -1 none.</summary>
    [FieldOffset(0x2050)]
    [Source("A14C70 takes the requested animation from the action request module of CopySource and gives it to the action control; -1 when created")]
    public int CopiedActionAnimId;

    /// <summary>What event scripts use to reach this character; null when it has no entity ID.</summary>
    [FieldOffset(0x2058)]
    [Source("A16310 creates it (751180) and registers it with the event groups; virtual 7B8 returns it")]
    public EventChrEntity* EventEntity;

    /// <summary>vtable of an embedded NS_SPRJ::FDPChrPrimDispMask, whose own fields aren't traced</summary>
    [FieldOffset(0x2060)]
    public nint FDPChrPrimDispMask;

    /// <summary>Which parts of the model are shown, one bit for each.</summary>
    [FieldOffset(0x2068)]
    [Source("virtual 4F0 (A14A80) stores it; virtual 4E8 returns it while there is no model")]
    public fixed uint DisplayMaskOverride[4];

    /// <summary>Not named yet. Seen: set to a new object of 78h bytes; passed as rcx to C2E920; passed as rcx to C2EA10.</summary>
    [FieldOffset(0x2080)]
    public EnemyIns_2080* Unk_2080;
}
