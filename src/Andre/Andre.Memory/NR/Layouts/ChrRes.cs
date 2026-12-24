using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ChrRes. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::ChrRes", Vtable = 0x2C15918)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x17E)]
public unsafe struct ChrRes
{
    [FieldOffset(0x0)]
    public FD4StepBase_ChrRes Base;

    [FieldOffset(0x108)]
    public ulong Unk_108;

    [FieldOffset(0x11A)]
    public byte Unk_11A;

    /// <summary>The talk sounds are loaded.</summary>
    [FieldOffset(0x11B)]
    [Source("4A7F10 loads the sound of TalkId and sets it")]
    public bool IsTalkSoundLoaded;

    /// <summary>The additional sound bank is loaded.</summary>
    [FieldOffset(0x11C)]
    [Source("4A7F10 loads the bank of SoundAddBankId and sets it; 4A8850 unloads it")]
    public bool IsSoundAddBankLoaded;

    [FieldOffset(0x11D)]
    public byte Unk_11D;

    /// <summary>The character is near enough to have its sounds loaded.</summary>
    [FieldOffset(0x11E)]
    [Source("3D8AC0 copies ChrIns 1F8.4 here")]
    public bool IsWithinSoundLoadDistance;

    [FieldOffset(0x11F)]
    public byte Unk_11F;

    /// <summary>Logic script of the character.</summary>
    [FieldOffset(0x120)]
    [Source("4D947F and 672511 store NpcThinkParam.logicId; 4A7F10 loads aiscript %06d_logic with it")]
    public int LogicId;

    /// <summary>Battle goal script of the character.</summary>
    [FieldOffset(0x124)]
    [Source("4D9310 and 672410 store NpcThinkParam.battleGoalID; 4A7F10 loads its battle script")]
    public int BattleGoalId;

    /// <summary>Asset loaded together with the character.</summary>
    [FieldOffset(0x128)]
    [Source("constructor 4D9310 stores NpcParam.loadAssetId")]
    public int LoadAssetId;

    /// <summary>Talk whose sound is loaded.</summary>
    [FieldOffset(0x12C)]
    [Source("setter 3D5FD0")]
    public int TalkId;

    [FieldOffset(0x130)]
    public byte Unk_130;

    [FieldOffset(0x138)]
    public ulong Unk_138;

    [FieldOffset(0x140)]
    public ulong Unk_140;

    [FieldOffset(0x148)]
    public ulong Unk_148;

    [FieldOffset(0x150)]
    public ulong Unk_150;

    /// <summary>Character whose textures are used instead.</summary>
    [FieldOffset(0x158)]
    [Source("NpcParam.normalChangeTexChrId")]
    public int TextureChrId;

    /// <summary>Character whose model is used instead.</summary>
    [FieldOffset(0x15C)]
    [Source("NpcParam.normalChangeModelId, or the ghost model")]
    public int ModelChrId;

    /// <summary>Character whose resources are used instead.</summary>
    [FieldOffset(0x160)]
    [Source("NpcParam.normalChangeResouceId")]
    public int ResourceChrId;

    /// <summary>Character whose animations are used instead.</summary>
    [FieldOffset(0x164)]
    [Source("NpcParam.normalChangeAnimChrId")]
    public int AnimChrId;

    /// <summary>Character whose skeleton the animations were made for.</summary>
    [FieldOffset(0x168)]
    [Source("NpcParam.RetargetReferenceChrId")]
    public int RetargetReferenceChrId;

    /// <summary>Scale of the movement when animations are retargeted.</summary>
    [FieldOffset(0x16C)]
    [Source("copied together with RetargetReferenceChrId")]
    public float RetargetMoveRate;

    /// <summary>Sound bank of the character.</summary>
    [FieldOffset(0x170)]
    [Source("setter next to that of SoundAddBankId, called by 4D9310")]
    public int SoundBankId;

    /// <summary>Additional sound bank.</summary>
    [FieldOffset(0x174)]
    [Source("same use as in ER, function 4A8850")]
    public int SoundAddBankId;

    /// <summary>Effect resources of the character.</summary>
    [FieldOffset(0x178)]
    [Source("setter 3D5F90 stores NpcParam.SfxResBankId")]
    public int SfxResBankId;

    /// <summary>The sounds are loaded only while the character is near.</summary>
    [FieldOffset(0x17D)]
    [Source("4A76F0 sets it when NpcParam.enableSoundObjDist is above 0")]
    public bool IsSoundLoadedByDistance;
}
