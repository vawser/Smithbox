using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::WorldBlockRes. The files of one map block</summary>
[GameClass("NS_SPRJ::WorldBlockRes", Vtable = 0x29DC390, Size = 0x458)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x458)]
public unsafe struct WorldBlockRes
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Map block the files belong to.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 821E00 stores it")]
    public WorldBlockInfo* Info;

    /// <summary>Owner of all blocks.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 821E00 stores it")]
    public WorldRes* WorldRes;

    /// <summary>Files of the map area the block is in.</summary>
    [FieldOffset(0x18)]
    [Source("constructor 821E00 stores it")]
    public WorldAreaRes* AreaRes;

    /// <summary>Display groups that are on in the block, one bit each.</summary>
    [FieldOffset(0x20)]
    [Source("debug text 823130 prints it as DispGroup; 825BF0 wants the block while one is on")]
    public fixed uint DisplayGroups[8];

    /// <summary>Groups that are kept loaded, one bit each.</summary>
    [FieldOffset(0x40)]
    [Source("debug text 823130 prints it as BRDispGroup; 825BF0 wants the block while one is on")]
    public fixed uint BackreadGroups[8];

    /// <summary>Groups whose collision is kept loaded, one bit each.</summary>
    [FieldOffset(0x60)]
    [Source("debug text 823130 prints it as BRDispGroupHIT; 825BF0 wants the block while one is on")]
    public fixed uint HitBackreadGroups[8];

    /// <summary>The block must not be loaded.</summary>
    [FieldOffset(0x80)]
    [Source("8254F0 never asks for the block while it is set; debug text 825E40, first of the flags (restricted)")]
    public bool IsLoadBlocked;

    /// <summary>The block is kept loaded whatever its groups say.</summary>
    [FieldOffset(0x82)]
    [Source("825BF0 wants the block while it is set; 82E460 sets it for the maps the player stands on, came from or is moved to, 82EAC0 clears it; debug text 825E40, flag for forced")]
    public bool IsForced;

    /// <summary>The block is needed.</summary>
    [FieldOffset(0x83)]
    [Source("825BF0 sets it when one of the three group sets has a bit on, or IsForced or IsDebugActivated is set; debug text 825E40, flag for calculated")]
    public bool IsWanted;

    /// <summary>The block is asked for.</summary>
    [FieldOffset(0x84)]
    [Source("8254F0 copies IsWanted, or false while loading is blocked; debug text 825E40, flag for requested")]
    public bool IsRequested;

    /// <summary>The block is to be loaded.</summary>
    [FieldOffset(0x85)]
    [Source("8254F0 copies IsRequested while the LoadState of AreaRes is 6, and clears it to load files anew; 826520 starts loading only while it is set; debug text 825E40, flag for the target")]
    public bool IsLoadWanted;

    /// <summary>0 not loaded, 1 asks for the files, 2 waits for the map file, 3 waits for the other files, 4 files loaded, 5 unloading, 6 being added to the world, 7 in use, 8 being removed from the world, 9 removed.</summary>
    [FieldOffset(0x88)]
    [Source("826520 switches on it")]
    public int LoadState;

    /// <summary>Updates to wait before the block is taken out of the world.</summary>
    [FieldOffset(0x8C)]
    [Source("826520 and 8265F0 set 2 while the block is wanted, 8265F0 counts it down when it no longer is")]
    public int RemoveDelay;

    /// <summary>The .gparam files of the block.</summary>
    [FieldOffset(0x90)]
    [Source("826640 loads gparam:/m%02u_%02u_%04u.gparam")]
    public fixed ulong GparamFiles[10];

    /// <summary>.gparam file laid over the others.</summary>
    [FieldOffset(0xE0)]
    [Source("826640 loads gparam:/MapOverride_%04u.gparam")]
    public nint OverrideGparamFile;

    /// <summary>Not named yet. Seen: passed as rdx to virtual 30 of NS_SPRJ::SprjFileImp; set to 0.</summary>
    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    /// <summary>The map file (.msb).</summary>
    [FieldOffset(0xF0)]
    [Source("826640 loads it with 727250; assertion m_msbFileCap")]
    public nint MsbFile;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    /// <summary>The block's light file (.btl).</summary>
    [FieldOffset(0x100)]
    [Source("826640 loads it with 7245D0 (BtlFileCap)")]
    public nint LightFile;

    /// <summary>The light files of the block's other states.</summary>
    [FieldOffset(0x108)]
    [Source("826640 loads the .btl files 1 to 6, 821250 gives them to WorldBlockInfo")]
    public fixed ulong CeremonyLightFiles[6];

    /// <summary>The block's navigation meshes.</summary>
    [FieldOffset(0x138)]
    [Source("826640 loads it with 101BFA0 (CSNaviMeshFileData)")]
    public nint Navmesh;

    /// <summary>The block's .breakobj file for breakable objects.</summary>
    [FieldOffset(0x140)]
    [Source("826640 loads breakobj:/%s_%d.breakobj")]
    public nint BreakObjFile;

    /// <summary>The block's talk scripts.</summary>
    [FieldOffset(0x148)]
    [Source("826640 loads talkscript:/%s.talkesdbnd")]
    public nint TalkScriptFile;

    /// <summary>The block's AI scripts.</summary>
    [FieldOffset(0x150)]
    [Source("826640 loads it from aiscript:")]
    public nint AiScriptFile;

    /// <summary>The block's effect files.</summary>
    [FieldOffset(0x158)]
    [Source("826640 loads sfxbnd:/SfxBnd_m%02d_%02d.ffxbnd with 725CB0")]
    public nint SfxFile;

    /// <summary>Not named yet. Seen: passed as rdx to virtual 30 of NS_SPRJ::SprjFileImp; set to 0.</summary>
    [FieldOffset(0x160)]
    public ulong Unk_160;

    /// <summary>The block's placed decals (.pmdcl).</summary>
    [FieldOffset(0x168)]
    [Source("826640 loads it with 728330 (CSPreMapDecalFileCap)")]
    public nint DecalFile;

    /// <summary>The block's .onav file.</summary>
    [FieldOffset(0x188)]
    [Source("826640 loads onav:/%s.onav with 727B60")]
    public nint OnavFile;

    /// <summary>Prepares the characters of the block.</summary>
    [FieldOffset(0x190)]
    [Source("826640 makes it, the destructor 822390 deletes it")]
    public WorldBlockChrPrepare* ChrPrepare;

    /// <summary>Prepares the navigation of the block.</summary>
    [FieldOffset(0x198)]
    [Source("826640 makes it, the destructor 822390 deletes it")]
    public SprjWorldBlockNvmPrepare* NavmeshPrepare;

    /// <summary>Request to load the collision and wall files anew.</summary>
    [FieldOffset(0x1A0)]
    [Source("8254F0 keeps it until the four collision and wall files are loaded again; debug text 823130 says REMOUNT")]
    public bool IsCollisionReloadRequested;

    /// <summary>High collision files of the block.</summary>
    [FieldOffset(0x1A8)]
    [Source("826640 loads the .hkxbhd whose name begins with h")]
    public nint HighCollisionFile;

    /// <summary>Low collision files of the block.</summary>
    [FieldOffset(0x1B0)]
    [Source("826640 loads the .hkxbhd whose name begins with l")]
    public nint LowCollisionFile;

    /// <summary>The block's third collision set, with names beginning with f.</summary>
    [FieldOffset(0x1B8)]
    [Source("826640 loads the .hkxbhd whose name begins with f")]
    public nint FCollisionFile;

    /// <summary>The block's wall files.</summary>
    [FieldOffset(0x1C0)]
    [Source("826640 loads mapwall:/%s/%s.wallbhd")]
    public nint WallFile;

    /// <summary>The block's action edges: places to grab, hang on and hug.</summary>
    [FieldOffset(0x1C8)]
    [Source("826640 loads actionedge:/%s/%s.edgebhd")]
    public nint ActionEdgeFile;

    /// <summary>Param of the block's distant view models.</summary>
    [FieldOffset(0x1D0)]
    [Source("826640 loads map:/%s/%s_farmodel.param")]
    public nint FarModelParamFile;

    /// <summary>Which map parts belong together.</summary>
    [FieldOffset(0x1D8)]
    [Source("826640 loads the .partsgroup file")]
    public nint PartsGroupFile;

    /// <summary>Request to load the map textures anew.</summary>
    [FieldOffset(0x1E0)]
    [Source("8254F0 loads the patch_maptpf files while it is set and keeps it until they are ready")]
    public bool IsTextureReloadRequested;

    /// <summary>Not named yet. Seen: passed as rdx to virtual 30 of NS_SPRJ::SprjFileImp; set to 0.</summary>
    [FieldOffset(0x1E8)]
    public ulong Unk_1E8;

    /// <summary>Not named yet. Seen: passed as rdx to virtual 30 of NS_SPRJ::SprjFileImp; nop; set to 0.</summary>
    [FieldOffset(0x288)]
    public ulong Unk_288;

    /// <summary>Not named yet. Seen: passed as rdx to virtual 30 of NS_SPRJ::SprjFileImp; set to 0.</summary>
    [FieldOffset(0x328)]
    public ulong Unk_328;

    /// <summary>Request to load the action edges anew.</summary>
    [FieldOffset(0x3D8)]
    [Source("8254F0 keeps it until the file at ActionEdgeFile is loaded again (8261C0); debug text 823130")]
    public bool IsActionEdgeReloadRequested;

    /// <summary>Number of character files.</summary>
    [FieldOffset(0x3DC)]
    [Source("829700 counts the character files, 828DF0 frees that many")]
    public int ChrFileCount;

    /// <summary>Array of the files of the block's characters.</summary>
    [FieldOffset(0x3E0)]
    [Source("829700 fills it, 828DF0 frees it")]
    public nint ChrFiles;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 5521F0.</summary>
    [FieldOffset(0x3E8)]
    public ulong Unk_3E8;

    /// <summary>Not named yet. Seen: set to the result of 5521F0; is an index into a table; points to a table of 1-byte steps (UInt32).</summary>
    [FieldOffset(0x3F0)]
    public ulong Unk_3F0;

    /// <summary>Environment maps of the block.</summary>
    [FieldOffset(0x400)]
    [Source("826640 loads %s_Envmap_%02d.tpf")]
    public nint EnvmapFile;

    /// <summary>Second set of environment maps.</summary>
    [FieldOffset(0x408)]
    [Source("826640 loads the envmap file with the ending _second.tpf")]
    public nint SecondEnvmapFile;

    /// <summary>The block's lights in the world.</summary>
    [FieldOffset(0x410)]
    [Source("F188E0 makes it from the light file, 827990 deletes it")]
    public nint Lights;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 115B7F0.</summary>
    [FieldOffset(0x418)]
    public ulong Unk_418;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 115B7F0.</summary>
    [FieldOffset(0x420)]
    public ulong Unk_420;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 115B7F0.</summary>
    [FieldOffset(0x428)]
    public ulong Unk_428;

    /// <summary>Number of the .gparam file in use.</summary>
    [FieldOffset(0x430)]
    [Source("826640 stores the number of the loaded .gparam")]
    public int GparamId;

    /// <summary>Number of the .gparam file laid over it.</summary>
    [FieldOffset(0x434)]
    [Source("826640 stores the number of the MapOverride file")]
    public int OverrideGparamId;

    /// <summary>Number of the light file in use.</summary>
    [FieldOffset(0x438)]
    [Source("826640 stores the number of the .btl")]
    public int LightFileId;

    /// <summary>Not named yet. Seen: compared with 0; passed as rcx to C4B1D0; passed as rcx to 115B7F0.</summary>
    [FieldOffset(0x440)]
    public WorldBlockRes_440* Unk_440;

    /// <summary>Debug switch that keeps the block loaded.</summary>
    [FieldOffset(0x448)]
    [Source("debug menu 8236F0 says debug activation request; 825BF0 wants the block while it is set")]
    public bool IsDebugActivated;

    /// <summary>Debug names of the talk scripts; loaded from the TestData folder.</summary>
    [FieldOffset(0x450)]
    [Source("826640 loads TestData:/edd/%s.eddbnd")]
    public nint TalkDebugFile;
}
