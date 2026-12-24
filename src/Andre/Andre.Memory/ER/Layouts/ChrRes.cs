using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ChrRes</summary>
[GameClass("CS::ChrRes", Vtable = 0x2A420C8, Size = 0x178)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x178)]
public unsafe struct ChrRes
{
    [FieldOffset(0x0)]
    public FD4StepBase_ChrRes Base;

    [FieldOffset(0x119)]
    public byte Unk_119;

    [FieldOffset(0x11A)]
    public byte Unk_11A;

    [FieldOffset(0x11B)]
    [Source("48CBD0 unloads the sound of TalkId when set")]
    public bool IsTalkSoundLoaded;

    [FieldOffset(0x11C)]
    [Source("48E9B0 unloads the bank of SoundAddBankId when set")]
    public bool IsSoundAddBankLoaded;

    [FieldOffset(0x11E)]
    public byte Unk_11E;

    /// <summary>Logic script of the character.</summary>
    [FieldOffset(0x120)]
    [Source("4CF0A7 stores NpcThinkParam.logicId; 48E250 loads aiscript %06d_logic with it")]
    public int LogicId;

    /// <summary>Battle goal script of the character.</summary>
    [FieldOffset(0x124)]
    [Source("4CF0AD stores NpcThinkParam.battleGoalID; 48E250 loads aiscript %06d_battle with it")]
    public int BattleGoalId;

    /// <summary>Asset loaded together with the character.</summary>
    [FieldOffset(0x128)]
    [Source("NpcParam.loadAssetId")]
    public int LoadAssetId;

    /// <summary>Talk whose sound is loaded.</summary>
    [FieldOffset(0x12C)]
    [Source("setter 3F62E0")]
    public int TalkId;

    [FieldOffset(0x130)]
    public ulong Unk_130;

    [FieldOffset(0x138)]
    public ulong Unk_138;

    [FieldOffset(0x140)]
    public ulong Unk_140;

    [FieldOffset(0x148)]
    public ulong Unk_148;

    /// <summary>Character whose textures are used instead.</summary>
    [FieldOffset(0x150)]
    [Source("NpcParam.normalChangeTexChrId")]
    public int TextureChrId;

    /// <summary>Character whose model is used instead.</summary>
    [FieldOffset(0x154)]
    [Source("NpcParam.normalChangeModelId")]
    public int ModelChrId;

    /// <summary>Character whose resources are used instead.</summary>
    [FieldOffset(0x158)]
    [Source("NpcParam.normalChangeResouceId")]
    public int ResourceChrId;

    /// <summary>Character whose animations are used instead.</summary>
    [FieldOffset(0x15C)]
    [Source("NpcParam.normalChangeAnimChrId")]
    public int AnimChrId;

    /// <summary>Character whose skeleton the animations were made for.</summary>
    [FieldOffset(0x160)]
    [Source("NpcParam.RetargetReferenceChrId")]
    public int RetargetReferenceChrId;

    /// <summary>Scale of the movement when animations are retargeted.</summary>
    [FieldOffset(0x164)]
    [Source("copied together with RetargetReferenceChrId")]
    public float RetargetMoveRate;

    [FieldOffset(0x168)]
    [Source("setter 3F62C0")]
    public int SoundBankId;

    /// <summary>Additional sound bank.</summary>
    [FieldOffset(0x16C)]
    [Source("setter 3F62C0; 48E9B0 unloads it")]
    public int SoundAddBankId;

    [FieldOffset(0x170)]
    [Source("setter 3F62B0")]
    public int SfxResBankId;
}
