using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::EnemyIns</summary>
[GameClass("CS::EnemyIns", Vtable = 0x2C18120, Size = 0x620)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x620)]
public unsafe struct EnemyIns
{
    [FieldOffset(0x0)]
    public ChrIns Base;

    /// <summary>What controls the character.</summary>
    [FieldOffset(0x5A0)]
    [Source("4DB680 creates it: ComManipulator, or another kind for replays, afterimages and following")]
    public ChrManipulator* Manipulator;

    /// <summary>Control by data from another player.</summary>
    [FieldOffset(0x5A8)]
    [Source("4DB680 creates it (3ACCE0)")]
    public NetAIManipulator* NetAIManipulator;

    /// <summary>Control by the rider.</summary>
    [FieldOffset(0x5B0)]
    [Source("4DB680 creates it (3BE940) when the character can be ridden (481310)")]
    public RideManipulator* RideManipulator;

    /// <summary>The NpcParam row of the character.</summary>
    [FieldOffset(0x5B8)]
    [Source("constructor 4D9310 creates it (E954F0)")]
    public nint NpcParamHolder;

    /// <summary>NpcThinkParam row.</summary>
    [FieldOffset(0x5C0)]
    [Source("constructor 4D9310 copies it from the init data (init+4C)")]
    public int NpcThinkParamId;

    /// <summary>SpEffects of the NpcParam row.</summary>
    [FieldOffset(0x5C8)]
    [Source("4DB930 creates it")]
    public NpcSpEffectEquipCtrl* EnemyNpcSpEffectEquipCtrl;

    /// <summary>SpEffects given by the map part.</summary>
    [FieldOffset(0x5D0)]
    [Source("4DB930 creates it")]
    public MapStudioSpEffectEquipCtrl* MapStudioSpEffectEquipCtrl;

    /// <summary>SpEffects of a stronger Deep of Night enemy.</summary>
    [FieldOffset(0x5D8)]
    [Source("4DB930 creates it")]
    public NpcMutateSpEffectEquipCtrl* NpcMutateSpEffectEquipCtrl;

    /// <summary>Not named yet. Seen: set to the result of 6CF7A0; returned by 4DAF70 virtual CS::EnemyIns[140]; set to 0.</summary>
    [FieldOffset(0x5E0)]
    public byte Unk_5E0;

    /// <summary>Not named yet. Seen: returned by 4DAA50 virtual CS::EnemyIns[580].</summary>
    [FieldOffset(0x5E1)]
    public byte Unk_5E1;

    /// <summary>Character this one takes its actions from; itself by default.</summary>
    [FieldOffset(0x5E8)]
    [Source("inferred: constructor 4D9310 stores the character itself; 4DC2E0 reads the requested action from it")]
    public ChrIns* CopySource;

    /// <summary>Last action copied from CopySource; -1 none.</summary>
    [FieldOffset(0x5F0)]
    [Source("4DC2E0 takes it from the event module of CopySource and gives it to the behaviour of this character while CopySource acts")]
    public int CopiedActionAnimId;

    /// <summary>Which parts of the model an event switched on.</summary>
    [FieldOffset(0x5F8)]
    [Source("virtual 448 (4DB4B0) switches it on; 4DAC20 reads it for the model")]
    public fixed uint DisplayMaskOverride[4];

    /// <summary>Visible parts of the model as last sent to the other players.</summary>
    [FieldOffset(0x608)]
    [Source("4DC120 compares the mask of the model (AE4910) with it and tells the other players when it changed")]
    public fixed uint SentDisplayMask[4];
}
