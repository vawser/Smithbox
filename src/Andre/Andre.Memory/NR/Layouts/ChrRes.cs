using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ChrRes. Its size isn't known: the struct ends at the last field found. Files of one character: models, animations, sounds, effects and AI scripts</summary>
[GameClass("CS::ChrRes", Vtable = 0x2C15918)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x17E)]
public unsafe struct ChrRes
{
    [FieldOffset(0x0)]
    public FD4StepBase_ChrRes Base;

    /// <summary>Not named yet. Seen: compared with 8.</summary>
    [FieldOffset(0x108)]
    public ulong Unk_108;

    /// <summary>The files of the character are wanted; clear: they are unloaded.</summary>
    [FieldOffset(0x118)]
    [Source("3D8AC0 sets it with the state the ChrSetEntry asks for; the load step 4A7EA0 goes to the unload step 6 without it")]
    public bool IsLoadRequested;

    /// <summary>The high-resolution textures are wanted.</summary>
    [FieldOffset(0x119)]
    [Source("inferred: 3D8AC0 copies ChrIns+553.2; 4A7EA0 then loads one more part of ChrFiles")]
    public bool IsHighTextureRequested;

    /// <summary>The high-resolution textures are loaded or being loaded.</summary>
    [FieldOffset(0x11A)]
    [Source("inferred: 4A7EA0 sets it after 4D67F0 on ChrFiles, 4A7DF0 clears it")]
    public bool IsHighTextureHeld;

    /// <summary>The talk sounds are loaded.</summary>
    [FieldOffset(0x11B)]
    [Source("4A7F10 loads the sound of TalkId and sets it")]
    public bool IsTalkSoundLoaded;

    /// <summary>The additional sound bank is loaded.</summary>
    [FieldOffset(0x11C)]
    [Source("4A7F10 loads the bank of SoundAddBankId and sets it; 4A8850 unloads it")]
    public bool IsSoundAddBankLoaded;

    /// <summary>The sounds of the Nightfarer are loaded.</summary>
    [FieldOffset(0x11D)]
    [Source("4A7F10 sets it with the bank of HeroId, 4A88D0 unloads the bank and clears it")]
    public bool IsHeroSoundLoaded;

    /// <summary>The character is near enough to have its sounds loaded.</summary>
    [FieldOffset(0x11E)]
    [Source("3D8AC0 copies ChrIns 1F8.4 here")]
    public bool IsWithinSoundLoadDistance;

    /// <summary>The sounds in the files of the character are loaded or being loaded.</summary>
    [FieldOffset(0x11F)]
    [Source("4A8940 sets it after 4D6800 on ChrFiles while 118 and 11E are set, otherwise clears it after 4D6820")]
    public bool IsSoundHeld;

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

    /// <summary>Nightfarer whose sounds are loaded, 0 for none.</summary>
    [FieldOffset(0x130)]
    [Source("6667F0 copies PlayerGameData HeroId through 3D5FC0; 4A7F10 loads the sound bank of that hero")]
    public byte HeroId;

    /// <summary>Model, animation and texture files of the character, shared by all characters of the same ID.</summary>
    [FieldOffset(0x138)]
    [Source("4A7F10 stores what EneDatMan gives; 4A68A0 gives it back (4D8990)")]
    public nint ChrFiles;

    /// <summary>Loaded AI logic script.</summary>
    [FieldOffset(0x140)]
    [Source("4A7F10 loads aiscript %06d_logic with LogicId; 4A68A0 gives it back to LuaDatMan")]
    public nint LogicScript;

    /// <summary>Loaded AI battle script.</summary>
    [FieldOffset(0x148)]
    [Source("4A68A0 gives it back to LuaDatMan like LogicScript")]
    public nint BattleScript;

    /// <summary>Keeps the asset of LoadAssetId loaded.</summary>
    [FieldOffset(0x150)]
    [Source("4A7F10 creates it, 4A68A0 destroys it")]
    public CSChrWorldGeomResProxy* LoadAssetFiles;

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

    /// <summary>The character has low-resolution textures for the distance.</summary>
    [FieldOffset(0x17C)]
    [Source("3D27B0 stores whether PartsDrawParam.tex_lv01_BorderDist is not 0 (E97080)")]
    public bool HasTextureLevels;

    /// <summary>The sounds are loaded only while the character is near.</summary>
    [FieldOffset(0x17D)]
    [Source("4A76F0 sets it when NpcParam.enableSoundObjDist is above 0")]
    public bool IsSoundLoadedByDistance;
}
