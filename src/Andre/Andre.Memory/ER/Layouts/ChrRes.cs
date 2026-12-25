using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ChrRes. Files of one character: models, animations, sounds, effects and AI scripts</summary>
[GameClass("CS::ChrRes", Vtable = 0x2A420C8, Size = 0x178)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x178)]
public unsafe struct ChrRes
{
    [FieldOffset(0x0)]
    public FD4StepBase_ChrRes Base;

    /// <summary>The files of the character are wanted; clear: they are unloaded.</summary>
    [FieldOffset(0x118)]
    [Source("3F8800 sets it with the state the ChrSetEntry asks for; the load steps 48E0A0, 48E130 and 48E1E0 go on or go to the unload step 6 by it")]
    public bool IsLoadRequested;

    /// <summary>The high-resolution textures are wanted.</summary>
    [FieldOffset(0x119)]
    [Source("inferred: 3F8800 copies ChrIns+53B.3; 48E1E0 then loads one more part of ChrFiles, 48E0A0 gives it back")]
    public bool IsHighTextureRequested;

    /// <summary>The high-resolution textures are loaded or being loaded.</summary>
    [FieldOffset(0x11A)]
    [Source("inferred: 48E1E0 sets it after 4CC2B0 on ChrFiles, 48E0A0 and 48E130 clear it after 4CC2D0")]
    public bool IsHighTextureHeld;

    [FieldOffset(0x11B)]
    [Source("48CBD0 unloads the sound of TalkId when set")]
    public bool IsTalkSoundLoaded;

    [FieldOffset(0x11C)]
    [Source("48E9B0 unloads the bank of SoundAddBankId when set")]
    public bool IsSoundAddBankLoaded;

    /// <summary>The character is near enough to have its sounds loaded.</summary>
    [FieldOffset(0x11D)]
    [Source("3F8800 copies ChrIns+1CA.1 here")]
    public bool IsWithinSoundLoadDistance;

    /// <summary>The sounds in the files of the character are loaded or being loaded.</summary>
    [FieldOffset(0x11E)]
    [Source("48EA30 sets it after 4CC2C0 on ChrFiles while 118 and 11D are set, otherwise clears it after 4CC2E0")]
    public bool IsSoundHeld;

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

    /// <summary>Model, animation and texture files of the character, shared by all characters of the same ID.</summary>
    [FieldOffset(0x130)]
    [Source("48E250 asks EneDatMan for the files of the chrbnd set with it; 48CBD0 gives them back")]
    public nint ChrFiles;

    /// <summary>Loaded AI logic script.</summary>
    [FieldOffset(0x138)]
    [Source("48E250 loads aiscript %06d_logic with LogicId; 48CBD0 gives it back to LuaDatMan")]
    public nint LogicScript;

    /// <summary>Loaded AI battle script.</summary>
    [FieldOffset(0x140)]
    [Source("48E250 loads aiscript %06d_battle with BattleGoalId; 48CBD0 gives it back to LuaDatMan")]
    public nint BattleScript;

    /// <summary>Keeps the asset of LoadAssetId loaded.</summary>
    [FieldOffset(0x148)]
    [Source("48E250 creates it with the row of LoadAssetId")]
    public CSChrWorldGeomResProxy* LoadAssetFiles;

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

    /// <summary>The character has low-resolution textures for the distance.</summary>
    [FieldOffset(0x174)]
    [Source("3F26A0 stores whether PartsDrawParam.tex_lv01_BorderDist is not 0 (D46170)")]
    public bool HasTextureLevels;

    /// <summary>The sound banks are loaded only while the character is near.</summary>
    [FieldOffset(0x175)]
    [Source("48EA30 loads and unloads the sound banks by 11D only when set; otherwise 48E250 loads them with the files")]
    public bool IsSoundLoadedByDistance;
}
