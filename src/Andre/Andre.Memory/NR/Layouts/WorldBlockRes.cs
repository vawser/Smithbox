using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WorldBlockRes. Its size isn't known: the struct ends at the last field found. The files of one map block</summary>
[GameClass("CS::WorldBlockRes", Vtable = 0x2C30FC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x500)]
public unsafe struct WorldBlockRes
{
    [FieldOffset(0x0)]
    public WorldBlockResBase Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +90 (UInt64); points to an object: reads its +88 (UInt8); tested for 0.</summary>
    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    /// <summary>Not named yet. Seen: points to an object: reads its +90 (UInt64); tested for 0.</summary>
    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    /// <summary>Not named yet. Seen: points to an object: reads its +90 (UInt64); tested for 0.</summary>
    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    /// <summary>Not named yet. Seen: points to an object: reads its +90 (UInt64); tested for 0.</summary>
    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    /// <summary>Not named yet. Seen: points to an object: reads its +90 (UInt64); tested for 0.</summary>
    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    /// <summary>Not named yet. Seen: points to an object: reads its +90 (UInt64); tested for 0.</summary>
    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    /// <summary>Not named yet. Seen: points to an object: reads its +90 (UInt64); tested for 0.</summary>
    [FieldOffset(0x100)]
    public ulong Unk_100;

    /// <summary>Not named yet. Seen: points to an object: reads its +90 (UInt64); tested for 0.</summary>
    [FieldOffset(0x108)]
    public ulong Unk_108;

    /// <summary>Not named yet. Seen: points to an object: reads its +90 (UInt64); tested for 0.</summary>
    [FieldOffset(0x110)]
    public ulong Unk_110;

    /// <summary>Not named yet. Seen: points to an object: reads its +90 (UInt64); tested for 0.</summary>
    [FieldOffset(0x118)]
    public ulong Unk_118;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x120)]
    public ulong Unk_120;

    /// <summary>Start of the list of weather gparam files.</summary>
    [FieldOffset(0x130)]
    [Source("67D850 adds one gparam file for each weather of the block (EA6660)")]
    public nint WeatherGparamFiles;

    /// <summary>End of the list of weather gparam files.</summary>
    [FieldOffset(0x138)]
    [Source("67D850 adds at it")]
    public nint WeatherGparamFilesEnd;

    /// <summary>End of the memory of that list.</summary>
    [FieldOffset(0x140)]
    [Source("67D850 grows the list when the end reaches it")]
    public nint WeatherGparamFilesCapacityEnd;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); add 8.</summary>
    [FieldOffset(0x150)]
    public ulong Unk_150;

    /// <summary>Not named yet. Seen: compared with CS::WorldBlockRes+150; compared with a calculation with CS::WorldBlockRes+150.</summary>
    [FieldOffset(0x158)]
    public ulong Unk_158;

    /// <summary>Not named yet. Seen: points to an object: reads its +88 (UInt8); tested for 0.</summary>
    [FieldOffset(0x168)]
    public ulong Unk_168;

    /// <summary>Not named yet. Seen: points to an object: reads its +88 (UInt8); tested for 0.</summary>
    [FieldOffset(0x2C8)]
    public ulong Unk_2C8;

    /// <summary>Not named yet. Seen: points to an object: reads its +88 (UInt8); tested for 0.</summary>
    [FieldOffset(0x2F0)]
    public ulong Unk_2F0;

    /// <summary>The block's light file (.btl).</summary>
    [FieldOffset(0x2F8)]
    [Source("67D850 loads it with 194B30 (BtlFileCap)")]
    public nint LightFile;

    /// <summary>The block's .fvb file; it names textures that belong to it.</summary>
    [FieldOffset(0x300)]
    [Source("67D850 loads it with 195CC0 after the light file; 67A070 takes the texture list from it (C7A570)")]
    public nint FvbFile;

    /// <summary>The block's navigation meshes.</summary>
    [FieldOffset(0x308)]
    [Source("67D850 makes it with D6D460, 67A5A0 hands it to the navmesh manager")]
    public nint Navmesh;

    /// <summary>The block's .breakgeom file for breakable assets.</summary>
    [FieldOffset(0x310)]
    [Source("67D850 loads %s:/lod0/%s_lod0.breakgeom, 67A5A0 hands it to the asset manager")]
    public nint BreakGeomFile;

    /// <summary>The block's talk scripts.</summary>
    [FieldOffset(0x318)]
    [Source("67D850 loads talkscript:/%s.talkesdbnd")]
    public nint TalkScriptFile;

    /// <summary>Talk scripts that the DLC adds to the block.</summary>
    [FieldOffset(0x320)]
    [Source("67D850 loads talkscript:/%s_DLC01.talkesdbnd")]
    public nint DlcTalkScriptFile;

    /// <summary>The block's .mpw file.</summary>
    [FieldOffset(0x328)]
    [Source("67D850 (at 67E7BF) keeps what it loads with the path of 764510 (%s.mpw)")]
    public nint MpwFile;

    /// <summary>Effect files from a development patch; not loaded with the block.</summary>
    [FieldOffset(0x330)]
    [Source("only the effect reload (678FE0, at 679201) fills it, from SfxBnd_%s.ffxbnd.devpatch")]
    public nint PatchSfxFile;

    /// <summary>The block's effect files.</summary>
    [FieldOffset(0x338)]
    [Source("67D850 (at 67EA04) and the effect reload (at 6792E5) load sfxbnd:/SfxBnd_%s.ffxbnd")]
    public nint SfxFile;

    /// <summary>The block's placed decals (.pmdcl).</summary>
    [FieldOffset(0x340)]
    [Source("67D850 (at 67EF69) keeps what it loads with the path of 764F90 (%s.pmdcl)")]
    public nint DecalFile;

    /// <summary>The block's .onav file.</summary>
    [FieldOffset(0x348)]
    [Source("67D850 (at 67EAFE) keeps what it loads with the path of 764C40 (%s.onav)")]
    public nint OnavFile;

    /// <summary>Which map parts belong together, such as distant view models and the real parts.</summary>
    [FieldOffset(0x350)]
    [Source("67D850 (at 67EB9B) loads it with 197EE0 (PartsRelationinfobndFileCap)")]
    public nint PartsRelationFile;

    /// <summary>Not named yet. Seen: set to 0; set to 1.</summary>
    [FieldOffset(0x358)]
    public byte Unk_358;

    /// <summary>Collision files of the block whose names begin with h, the high collision.</summary>
    [FieldOffset(0x360)]
    [Source("67D850 (at 67ECB5) loads the path of 7640B0 (h%s.hkxbhd); collision reload at 67FAD3 too")]
    public nint HighCollisionFile;

    /// <summary>Collision files of the block whose names begin with l, the low collision.</summary>
    [FieldOffset(0x368)]
    [Source("67D850 (at 67EDA2) loads the path of 7642E0 (l%s.hkxbhd); collision reload at 67FBD1 too")]
    public nint LowCollisionFile;

    /// <summary>The block's third collision set, with names beginning with f.</summary>
    [FieldOffset(0x370)]
    [Source("67D850 (at 67EF08) loads the path of 763E80 (f%s.hkxbhd); collision reload at 67FD53 too")]
    public nint FCollisionFile;

    /// <summary>Not named yet. Seen: compared with 0; set to 1.</summary>
    [FieldOffset(0x378)]
    public byte Unk_378;

    /// <summary>Not named yet. Seen: address passed as r9 to 6C511C4; address passed as r9 to 74D6BA0; address passed as rdx to 6C511C4.</summary>
    [FieldOffset(0x380)]
    public ulong Unk_380;

    /// <summary>Not named yet. Seen: passed as rdx to virtual 30 of CS::CSFileImp; tested for 0; set to 0.</summary>
    [FieldOffset(0x420)]
    public ulong Unk_420;

    /// <summary>The extra sound bank of the map was asked for.</summary>
    [FieldOffset(0x4D0)]
    [Source("680190 releases SoundBankId when it is set (EEF260) and clears it")]
    public bool IsSoundBankLoaded;

    /// <summary>Extra sound bank of the map; 0 for none.</summary>
    [FieldOffset(0x4D4)]
    [Source("67A070 and 680190 give it to the sound system (\"cs_m%02d_%03d\")")]
    public int SoundBankId;

    /// <summary>Number of textures that the .fvb file names.</summary>
    [FieldOffset(0x4D8)]
    [Source("67A070 gets it from C7A570 together with the list")]
    public int FvbTextureCount;

    /// <summary>List of the textures that the .fvb file names.</summary>
    [FieldOffset(0x4E0)]
    [Source("67A070 gets it from C7A570 and waits for every entry")]
    public nint FvbTextures;

    /// <summary>1 waiting for FvbFile, 2 waiting for its textures, 3 done.</summary>
    [FieldOffset(0x4E8)]
    [Source("67D850 sets 1, 67A070 goes on to 2 and 3")]
    public byte FvbTextureLoadStep;

    /// <summary>Debug names of the talk scripts; loaded from the TestData folder.</summary>
    [FieldOffset(0x4F0)]
    [Source("67D850 loads TestData:/edd/%s.eddbnd")]
    public nint TalkDebugFile;

    /// <summary>Debug names of the DLC's talk scripts.</summary>
    [FieldOffset(0x4F8)]
    [Source("67D850 loads TestData:/edd/%s_DLC01.eddbnd")]
    public nint DlcTalkDebugFile;
}
