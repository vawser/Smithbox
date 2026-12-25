using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WorldBlockRes. The files of one map block</summary>
[GameClass("CS::WorldBlockRes", Vtable = 0x2A82808, Size = 0xB98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB98)]
public unsafe struct WorldBlockRes
{
    [FieldOffset(0x0)]
    public WorldBlockResBase Base;

    /// <summary>Not named yet. Seen: set to the result of 1F2420; compared with 0; points to an object: reads its +90 (UInt64).</summary>
    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    /// <summary>Not named yet. Seen: points to an object: reads its +90 (UInt64); tested for 0; set to 0.</summary>
    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    /// <summary>Not named yet. Seen: points to an object: reads its +90 (UInt64); tested for 0; set to 0.</summary>
    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    /// <summary>Not named yet. Seen: points to an object: reads its +90 (UInt64); tested for 0; set to 0.</summary>
    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    /// <summary>Not named yet. Seen: points to an object: reads its +90 (UInt64); tested for 0; set to 0.</summary>
    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    /// <summary>Not named yet. Seen: points to an object: reads its +90 (UInt64); tested for 0; set to 0.</summary>
    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    /// <summary>Not named yet. Seen: points to an object: reads its +90 (UInt64); tested for 0; set to 0.</summary>
    [FieldOffset(0x100)]
    public ulong Unk_100;

    /// <summary>Not named yet. Seen: points to an object: reads its +90 (UInt64); tested for 0; set to 0.</summary>
    [FieldOffset(0x108)]
    public ulong Unk_108;

    /// <summary>Not named yet. Seen: points to an object: reads its +90 (UInt64); tested for 0; set to 0.</summary>
    [FieldOffset(0x110)]
    public ulong Unk_110;

    /// <summary>Not named yet. Seen: points to an object: reads its +90 (UInt64); tested for 0; set to 0.</summary>
    [FieldOffset(0x118)]
    public ulong Unk_118;

    /// <summary>Not named yet. Seen: set to the result of 1F2420; compared with 0; points to an object: reads its +88 (UInt8).</summary>
    [FieldOffset(0x120)]
    public ulong Unk_120;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 612C50.</summary>
    [FieldOffset(0x128)]
    public ulong Unk_128;

    /// <summary>Start of the list of weather gparam files.</summary>
    [FieldOffset(0x130)]
    [Source("666B40 adds one gparam file for each WeatherParam.GparamId of the block")]
    public nint WeatherGparamFiles;

    /// <summary>End of the list of weather gparam files.</summary>
    [FieldOffset(0x138)]
    [Source("666B40 adds at it")]
    public nint WeatherGparamFilesEnd;

    /// <summary>End of the memory of that list.</summary>
    [FieldOffset(0x140)]
    [Source("666B40 grows the list when the end reaches it")]
    public nint WeatherGparamFilesCapacityEnd;

    /// <summary>Not named yet. Seen: set to the result of 1F2420; compared with 0; points to an object: reads its +88 (UInt8).</summary>
    [FieldOffset(0x148)]
    public ulong Unk_148;

    /// <summary>The block's light file (.btl).</summary>
    [FieldOffset(0x170)]
    [Source("666B40 loads it with 1F0AC0 (BtlFileCap, \"map:/%s/%s/%s_%04d.btl\")")]
    public nint LightFile;

    /// <summary>The block's .fvb file; the textures named in it are loaded after it.</summary>
    [FieldOffset(0x178)]
    [Source("666B40 loads it with 1F1F70 (FvbFileCap)")]
    public nint FvbFile;

    /// <summary>The block's navigation meshes.</summary>
    [FieldOffset(0x180)]
    [Source("666B40 makes it with C35AB0, 6645F0 hands it to the navmesh manager")]
    public nint Navmesh;

    /// <summary>The block's .breakgeom file for breakable assets.</summary>
    [FieldOffset(0x188)]
    [Source("666B40 loads it with 1F09A0 (BreakgeomFileCap), 6645F0 hands it to the asset manager")]
    public nint BreakGeomFile;

    /// <summary>The block's talk scripts.</summary>
    [FieldOffset(0x190)]
    [Source("666B40 loads talkscript:/%s.talkesdbnd")]
    public nint TalkScriptFile;

    /// <summary>The block's AI scripts.</summary>
    [FieldOffset(0x198)]
    [Source("666B40 loads aiscript:/%s.luabnd, 6645F0 hands it to the AI manager")]
    public nint AiScriptFile;

    /// <summary>The block's .mpw file.</summary>
    [FieldOffset(0x1A0)]
    [Source("666B40 loads it with 1F3440 (MpwFileCap)")]
    public nint MpwFile;

    /// <summary>The block's .mfr file with the regions where multiplayer is not allowed.</summary>
    [FieldOffset(0x1A8)]
    [Source("666B40 loads it with 1F30E0 (MfrFileCap), 665E60 hands it to CSMultiForbiddenRegion")]
    public nint MultiForbiddenRegionFile;

    /// <summary>Not named yet. Seen: points to an object: reads its +88 (UInt8); passed as rdx to D92780; tested for 0.</summary>
    [FieldOffset(0x1B0)]
    public ulong Unk_1B0;

    /// <summary>The block's effect files.</summary>
    [FieldOffset(0x1B8)]
    [Source("666B40 loads sfxbnd:/SfxBnd_%s.ffxbnd")]
    public nint SfxFile;

    /// <summary>The block's placed decals (.pmdcl).</summary>
    [FieldOffset(0x1C0)]
    [Source("666B40 loads it with 1F4210 (CSPreMapDecalFileCap)")]
    public nint DecalFile;

    /// <summary>The block's .onav file.</summary>
    [FieldOffset(0x1C8)]
    [Source("666B40 loads onav:/%s.onav")]
    public nint OnavFile;

    /// <summary>Which map parts belong together, such as distant view models and the real parts.</summary>
    [FieldOffset(0x1D0)]
    [Source("666B40 loads it with 1F4580 (PartsRelationinfobndFileCap)")]
    public nint PartsRelationFile;

    /// <summary>Not named yet. Seen: set to 1; set to 0.</summary>
    [FieldOffset(0x1D8)]
    public byte Unk_1D8;

    /// <summary>Collision files of the block whose names begin with h, the high collision.</summary>
    [FieldOffset(0x1E0)]
    [Source("666B40 loads the hkxbhd whose name begins with h (721C50)")]
    public nint HighCollisionFile;

    /// <summary>Collision files of the block whose names begin with l, the low collision.</summary>
    [FieldOffset(0x1E8)]
    [Source("666B40 loads the hkxbhd whose name begins with l (721CF0)")]
    public nint LowCollisionFile;

    /// <summary>The block's third collision set, with names beginning with f.</summary>
    [FieldOffset(0x1F0)]
    [Source("666B40 loads the hkxbhd whose name begins with f (721BB0)")]
    public nint FCollisionFile;

    /// <summary>Not named yet. Seen: compared with 0; set to 1; set to 0.</summary>
    [FieldOffset(0x1F8)]
    public byte Unk_1F8;

    /// <summary>Not named yet. Seen: set to the result of 1F51C0; compared with 0; points to an object: reads its +88 (UInt8).</summary>
    [FieldOffset(0x200)]
    public ulong Unk_200;

    /// <summary>Not named yet. Seen: set to the result of 1F51C0; compared with 0; points to an object: reads its +88 (UInt8).</summary>
    [FieldOffset(0x2A0)]
    public ulong Unk_2A0;

    /// <summary>Not named yet. Seen: tested for 0; set to -1.</summary>
    [FieldOffset(0x340)]
    public uint Unk_340;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x350)]
    public uint Unk_350;

    /// <summary>Not named yet. Seen: is an index into a table; points to a table of 8-byte steps (UInt64); passed as rcx to E1D770.</summary>
    [FieldOffset(0x358)]
    public ulong Unk_358;

    /// <summary>The extra sound bank of the map was asked for.</summary>
    [FieldOffset(0x360)]
    [Source("666B40 sets it when it asks for SoundBankId (DA7FF0), 663E30 then waits for the bank")]
    public bool IsSoundBankLoaded;

    /// <summary>Extra sound bank of the map; 0 for none.</summary>
    [FieldOffset(0x364)]
    [Source("666B40 takes it from MapDefaultInfoParam.MapAdditionalSoundBankId")]
    public int SoundBankId;

    /// <summary>Pointers to the textures that the .fvb file names.</summary>
    [FieldOffset(0x368)]
    [Source("663E30 adds a texture file for each name in FvbFile")]
    public fixed ulong FvbTextureFiles[256];

    /// <summary>Number of those texture files.</summary>
    [FieldOffset(0xB70)]
    [Source("663E30 adds 1 for each texture file, at most 256")]
    public long FvbTextureCount;

    /// <summary>1 waiting for FvbFile, 2 waiting for its textures, 3 textures loaded, 4 done.</summary>
    [FieldOffset(0xB78)]
    [Source("663E30 goes through it: 1 to 4")]
    public byte FvbTextureLoadStep;

    /// <summary>Debug names of the talk scripts; loaded from the TestData folder.</summary>
    [FieldOffset(0xB80)]
    [Source("666B40 loads TestData:/edd/%s.eddbnd")]
    public nint TalkDebugFile;

    [FieldOffset(0xB88)]
    public TCSDebugSfxReloadListenerProxy_WorldBlockRes TCSDebugSfxReloadListenerProxy_WorldBlockRes;
}
