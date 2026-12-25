using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::WorldBlockRes. Its size isn't known: the struct ends at the last field found. The files of one map block</summary>
[GameClass("CS::WorldBlockRes")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x728)]
public unsafe struct WorldBlockRes
{
    /// <summary>World information of the block.</summary>
    [FieldOffset(0x8)]
    [Source("constructor B21380 stores it; B7AEB0 reads the map ID through it")]
    public WorldBlockInfo* BlockInfo;

    /// <summary>Files of the map area the block belongs to.</summary>
    [FieldOffset(0x18)]
    [Source("constructor B21380 stores it")]
    public WorldAreaResBase* AreaRes;

    /// <summary>Not named yet. Seen: compared with 1; set to 0.</summary>
    [FieldOffset(0x31)]
    public byte Unk_31;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +90 (UInt64); passed as rdx to 144CF30.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Drawing settings (.gparam) of the block.</summary>
    [FieldOffset(0x100)]
    [Source("B7AEB0 loads the first gparam:/%s.gparam into it")]
    public nint DrawParamFile;

    /// <summary>Another set of drawing settings of the block.</summary>
    [FieldOffset(0x158)]
    [Source("B7AEB0 loads gparam:/%s.gparam of kind 9 into it")]
    public nint DrawParamFile2;

    /// <summary>Another set of drawing settings of the block.</summary>
    [FieldOffset(0x160)]
    [Source("B7AEB0 loads gparam:/%s.gparam of kind 6 into it")]
    public nint DrawParamFile3;

    /// <summary>Another set of drawing settings of the block.</summary>
    [FieldOffset(0x168)]
    [Source("B7AEB0 loads gparam:/%s.gparam of kind 8 into it")]
    public nint DrawParamFile4;

    /// <summary>The block's light file (.btl).</summary>
    [FieldOffset(0x1B8)]
    [Source("B7AEB0 loads it with 3CF110")]
    public nint LightFile;

    /// <summary>The block's .fvb file.</summary>
    [FieldOffset(0x1C0)]
    [Source("B7AEB0 loads map:/%s/%s/%s_%04d.fvb")]
    public nint FvbFile;

    /// <summary>The block's navigation meshes.</summary>
    [FieldOffset(0x1C8)]
    [Source("B7AEB0 loads it with 1435C00, 1436640 frees it")]
    public nint Navmesh;

    /// <summary>The block's navigation volumes for flying.</summary>
    [FieldOffset(0x1D0)]
    [Source("B7AEB0 loads it with 144CAA0 for CSWorldNvvManager, 144D4D0 frees it")]
    public nint NavVolumes;

    /// <summary>The block's .breakgeom file for breakable assets.</summary>
    [FieldOffset(0x1D8)]
    [Source("B7AEB0 loads breakgeom:/%s.breakgeom")]
    public nint BreakGeomFile;

    /// <summary>The block's talk scripts.</summary>
    [FieldOffset(0x1E0)]
    [Source("B7AEB0 loads talkscript:/%s.talkesdbnd")]
    public nint TalkScriptFile;

    /// <summary>The block's AI scripts.</summary>
    [FieldOffset(0x1E8)]
    [Source("B7AEB0 loads aiscript:/%s.luabnd or luascriptpatch:/%s.luabnd")]
    public nint AiScriptFile;

    /// <summary>The block's effects.</summary>
    [FieldOffset(0x1F0)]
    [Source("B7AEB0 loads sfxbnd:/SfxBnd_%s.ffxbnd")]
    public nint SfxFile;

    /// <summary>Not named yet. Seen: passed as rdx to virtual 30 of CS::CSFileImp; set to 0.</summary>
    [FieldOffset(0x1F8)]
    public ulong Unk_1F8;

    /// <summary>The block's placed decals (.pmdcl).</summary>
    [FieldOffset(0x230)]
    [Source("B7AEB0 loads map:/%s/%s/%s.pmdcl")]
    public nint DecalFile;

    /// <summary>The block's file of automatic routes.</summary>
    [FieldOffset(0x250)]
    [Source("B7AEB0 loads mapstudio:/AutoRoute/%s_autoroute.msb")]
    public nint AutoRouteFile;

    /// <summary>The block's .onav file.</summary>
    [FieldOffset(0x258)]
    [Source("B7AEB0 loads onav:/%s.onav")]
    public nint OnavFile;

    /// <summary>Collision files of the block whose names begin with h, the high collision.</summary>
    [FieldOffset(0x268)]
    [Source("B7AEB0 loads maphkx:/%s/%s/h%s.hkxbhd")]
    public nint HighCollisionFile;

    /// <summary>Collision files of the block whose names begin with l, the low collision.</summary>
    [FieldOffset(0x270)]
    [Source("B7AEB0 loads maphkx:/%s/%s/l%s.hkxbhd")]
    public nint LowCollisionFile;

    /// <summary>The block's third collision set, with names beginning with f.</summary>
    [FieldOffset(0x278)]
    [Source("B7AEB0 loads maphkx:/%s/%s/f%s.hkxbhd")]
    public nint FCollisionFile;

    /// <summary>The block's .msld file.</summary>
    [FieldOffset(0x280)]
    [Source("B7AEB0 loads map:/msld/%s.msld")]
    public nint MsldFile;

    /// <summary>Pointers to texture files of the map from a development patch.</summary>
    [FieldOffset(0x290)]
    [Source("B7A470 loads patch_maptpf:/%s/Common/GI_Env_%s.tpfbhd.devpatch and the numbered ones after it")]
    public fixed ulong PatchTextureFiles[20];

    /// <summary>Pointers to texture files of the map.</summary>
    [FieldOffset(0x330)]
    [Source("B7A470 loads maptpf:/%s/Common/GI_Env_%s.tpfbhd and the numbered maptpf:/%s/Common/%s_%04d.tpfbhd after it")]
    public fixed ulong TextureFiles[20];

    /// <summary>Number of enemy animation files.</summary>
    [FieldOffset(0x3E0)]
    [Source("B7A470 stores the number of files in the array after it")]
    public int EnemyAnimFileCount;

    /// <summary>Animation files for enemies that use the skeleton of c0000.</summary>
    [FieldOffset(0x3E8)]
    [Source("B7A470 loads chranibnd:/c0000_c%04d.anibnd for the enemies of the map")]
    public nint EnemyAnimFiles;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 2921E60.</summary>
    [FieldOffset(0x3F0)]
    public ulong Unk_3F0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 2921E60.</summary>
    [FieldOffset(0x3F8)]
    public ulong Unk_3F8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 2921E60.</summary>
    [FieldOffset(0x408)]
    public ulong Unk_408;

    [FieldOffset(0x418)]
    public uint Unk_418;

    /// <summary>Not named yet. Seen: passed as r8 to C4CD00.</summary>
    [FieldOffset(0x420)]
    public uint Unk_420;

    /// <summary>Not named yet. Seen: passed as r8 to C4D040.</summary>
    [FieldOffset(0x424)]
    public uint Unk_424;

    /// <summary>Debug names of the talk scripts; loaded from the TestData folder.</summary>
    [FieldOffset(0x720)]
    [Source("B7AEB0 loads TestData:/edd/%s.eddbnd")]
    public nint TalkDebugFile;
}
