using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::WorldAreaResBase. Its size isn't known: the struct ends at the last field found. The files that all blocks of a map area share</summary>
[GameClass("CS::WorldAreaResBase", Vtable = 0x389B1C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1C8)]
public unsafe struct WorldAreaResBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>
    /// World information of the map area.<br/>
    /// Points to a CS::WorldAreaInfoBase<br/>
    /// </summary>
    [FieldOffset(0x8)]
    [Source("constructor B1E190 stores its argument; 665BA0 reads the area through it")]
    public nint AreaInfo;

    /// <summary>Pointers to texture files of the area from a development patch.</summary>
    [FieldOffset(0x28)]
    [Source("B1FE50 loads patch_maptpf:/%s/Common/GI_Env_%s.tpfbhd.devpatch and the numbered ones after it")]
    public fixed ulong PatchTextureFiles[5];

    /// <summary>Pointers to texture files of the area.</summary>
    [FieldOffset(0x50)]
    [Source("B1FE50 loads maptpf:/%s/Common/GI_Env_%s.tpfbhd and the numbered maptpf:/%s/Common/%s_%04d.tpfbhd after it")]
    public fixed ulong TextureFiles[5];

    /// <summary>Textures shared by the area.</summary>
    [FieldOffset(0x78)]
    [Source("B1FE50 loads maptpf:/%s/Common/%s_9999.tpf")]
    public nint CommonTextureFile;

    /// <summary>Colour grading textures of the area.</summary>
    [FieldOffset(0x88)]
    [Source("B1FE50 loads maptpf:/%s/Common/%s_CGrading.tpf")]
    public nint ColorGradingTextureFile;

    /// <summary>Cloud shadow texture of the area.</summary>
    [FieldOffset(0x90)]
    [Source("B1FE50 loads maptpf:/%s/Common/%s_cloudshadow.tpf")]
    public nint CloudShadowTextureFile;

    /// <summary>Effect files of the area.</summary>
    [FieldOffset(0x98)]
    [Source("B1FE50 loads sfxbnd:/SfxBnd_%s.ffxbnd, or patch_sfxbnd")]
    public nint SfxFile;

    /// <summary>Not named yet. Seen: set to a new object of 40h bytes; passed as rcx to 12C3FC0; passed as rcx to 12C3D70.</summary>
    [FieldOffset(0xB8)]
    public ModelDrawHolder* Unk_B8;

    /// <summary>Mini map pictures of the area.</summary>
    [FieldOffset(0xC0)]
    [Source("B1FE50 loads map:/MiniMap/%s_MiniMap.tpf")]
    public nint MiniMapTextureFile;

    /// <summary>The sound bank of the area was asked for.</summary>
    [FieldOffset(0xC8)]
    [Source("B1FF04 loads the area's bank with the sound system (1639320) and then sets it")]
    public bool IsSoundBankLoaded;

    /// <summary>Drawing settings (.gparam) of the area.</summary>
    [FieldOffset(0xD0)]
    [Source("B1FE50 loads the first gparam:/%s.gparam into it")]
    public nint DrawParamFile;

    /// <summary>Another set of drawing settings of the area.</summary>
    [FieldOffset(0x128)]
    [Source("B1FE50 loads another gparam:/%s.gparam into it")]
    public nint DrawParamFile2;

    /// <summary>Another set of drawing settings of the area.</summary>
    [FieldOffset(0x130)]
    [Source("B1FE50 loads gparam:/%s.gparam of kind 6 into it")]
    public nint DrawParamFile3;

    /// <summary>Another set of drawing settings of the area.</summary>
    [FieldOffset(0x138)]
    [Source("B1FE50 loads gparam:/%s.gparam of kind 7 into it")]
    public nint DrawParamFile4;

    /// <summary>Map file (MSB) of the area as a whole.</summary>
    [FieldOffset(0x188)]
    [Source("B1FE50 loads mapstudio:/%s.msb into it")]
    public nint MsbFile;

    /// <summary>Not named yet. Seen: points to an object: reads its +90 (UInt64); tested for 0; set to 0.</summary>
    [FieldOffset(0x190)]
    public ulong Unk_190;

    /// <summary>Environment light picture for test maps.</summary>
    [FieldOffset(0x198)]
    [Source("B1FE50 loads testdata:/TestMap/%s_iem.dds")]
    public nint TestIrradianceFile;

    /// <summary>Reflection picture for test maps.</summary>
    [FieldOffset(0x1A0)]
    [Source("B1FE50 loads testdata:/TestMap/%s_rem.dds")]
    public nint TestReflectionFile;

    /// <summary>Background picture for test maps.</summary>
    [FieldOffset(0x1A8)]
    [Source("B1FE50 loads testdata:/TestMap/%s_bg.dds")]
    public nint TestBackgroundFile;

    [FieldOffset(0x1B8)]
    public TCSDebugSfxReloadListenerProxy_WorldAreaResBase TCSDebugSfxReloadListenerProxy_WorldAreaResBase;
}
