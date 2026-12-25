using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::EnemyIns</summary>
[GameClass("CS::EnemyIns", Vtable = 0x2A49090, Size = 0x5E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5E0)]
public unsafe struct EnemyIns
{
    [FieldOffset(0x0)]
    public ChrIns Base;

    /// <summary>What controls the character.</summary>
    [FieldOffset(0x580)]
    [Source("4D1140 creates it: ComManipulator, or another kind for replays, afterimages and following")]
    public ChrManipulator* Manipulator;

    /// <summary>Control by data from another player.</summary>
    [FieldOffset(0x588)]
    [Source("4D1140 creates it (3D2F00)")]
    public NetAIManipulator* NetAIManipulator;

    /// <summary>Control by the rider.</summary>
    [FieldOffset(0x590)]
    [Source("4D1140 creates it (3E0070) when the character can be ridden (475000)")]
    public RideManipulator* RideManipulator;

    /// <summary>The NpcParam row of the character.</summary>
    [FieldOffset(0x598)]
    [Source("constructor 4CEF50 creates it (D44440)")]
    public nint NpcParamHolder;

    /// <summary>NpcThinkParam row.</summary>
    [FieldOffset(0x5A0)]
    [Source("constructor copies it from the init data (init+50)")]
    public int NpcThinkParamId;

    /// <summary>SpEffects of the NpcParam row.</summary>
    [FieldOffset(0x5A8)]
    [Source("4D1320 creates it")]
    public NpcSpEffectEquipCtrl* EnemyNpcSpEffectEquipCtrl;

    /// <summary>SpEffects given by the map part.</summary>
    [FieldOffset(0x5B0)]
    [Source("4D1320 creates it")]
    public MapStudioSpEffectEquipCtrl* MapStudioSpEffectEquipCtrl;

    /// <summary>Not named yet. Seen: set to the result of 68DA10; returned by 4D0B20 virtual CS::EnemyIns[140]; set to 0.</summary>
    [FieldOffset(0x5B8)]
    public byte Unk_5B8;

    /// <summary>Character this one takes its actions from; itself by default.</summary>
    [FieldOffset(0x5C0)]
    [Source("inferred: constructor 4CEF50 stores the character itself; 4D1C00 reads the requested action from it")]
    public ChrIns* CopySource;

    /// <summary>Last action copied from CopySource; -1 none.</summary>
    [FieldOffset(0x5C8)]
    [Source("4D1020 takes it from the event module of CopySource and gives it to the behaviour of this character while CopySource acts; -1 when created")]
    public int CopiedActionAnimId;

    /// <summary>Which parts of the model an event switched on.</summary>
    [FieldOffset(0x5D0)]
    [Source("virtual 438 (4D0EF0) stores it together with IsDisplayMaskOverridden; 4D07C0 gives it to the model instead of the mask of NpcParam")]
    public fixed uint DisplayMaskOverride[4];
}
