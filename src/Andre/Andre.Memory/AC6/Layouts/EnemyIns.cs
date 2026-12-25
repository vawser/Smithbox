using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::EnemyIns</summary>
[GameClass("CS::EnemyIns", Vtable = 0x3833BB8, Size = 0x51E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x51E0)]
public unsafe struct EnemyIns
{
    [FieldOffset(0x0)]
    public ChrIns Base;

    /// <summary>Control by the game itself.</summary>
    [FieldOffset(0x4700)]
    [Source("constructor 945B20 makes it")]
    public ComManipulator* ComManipulator;

    /// <summary>Control of an enemy that another player's game moves.</summary>
    [FieldOffset(0x4708)]
    [Source("constructor 945B20 makes it")]
    public NetAIManipulator* NetAiManipulator;

    /// <summary>Control while another character rides it.</summary>
    [FieldOffset(0x4710)]
    [Source("constructor 945B20 makes it")]
    public RideManipulator* RideManipulator;

    /// <summary>The NpcParam row of the character.</summary>
    [FieldOffset(0x4718)]
    [Source("946570 fills it with the row of NpcParamId")]
    public nint NpcParamHolder;

    /// <summary>NpcThinkParam row.</summary>
    [FieldOffset(0x4720)]
    [Source("947EE0 and 946570")]
    public int NpcThinkParamId;

    [FieldOffset(0x4728)]
    public NpcSpEffectEquipCtrl* NpcSpEffectEquipCtrl;

    /// <summary>Not named yet. Seen: returned by 947A20 virtual CS::EnemyIns[1C8]; set to argument rdx.</summary>
    [FieldOffset(0x4760)]
    public byte Unk_4760;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss argument xmm1); compared with CS::CSMissionFlagMan+1D8; addss argument xmm1.</summary>
    [FieldOffset(0x4764)]
    public float Unk_4764;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x4768)]
    public uint Unk_4768;

    /// <summary>Not named yet. Seen: set to the result of 10DA670; compared with 0; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x4770)]
    public EnemyIns_4770* Unk_4770;

    /// <summary>Models of the equipment attached to the body.</summary>
    [FieldOffset(0x4778)]
    [Source("946570 makes it (10EC6A0, debug text CSChrEquipModelIns) and gives it ModelIns")]
    public nint EquipModelIns;

    /// <summary>The enemy has weapons from a preset.</summary>
    [FieldOffset(0x4780)]
    [Source("949600 stores whether NpcParam.equipWeaponPresetId is given")]
    public bool HasEquippedWeapons;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x47A8)]
    public uint Unk_47A8;

    [FieldOffset(0x51A8)]
    public CSEzTask EzTask;

    /// <summary>Not named yet. Seen: passed as r9 to 10DAC00.</summary>
    [FieldOffset(0x51D8)]
    public byte Unk_51D8;
}
