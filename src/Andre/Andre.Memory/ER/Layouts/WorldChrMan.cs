using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WorldChrManImp. Every character of the loaded world: the character sets per map, the player, ghosts, spirit ashes and network copies</summary>
[GameClass("CS::WorldChrManImp", Vtable = 0x2A509D0, Size = 0x1F3F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1F3F0)]
public unsafe struct WorldChrMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x3C)]
    public uint Unk_3C;

    [FieldOffset(0x190)]
    public ulong Unk_190;

    [FieldOffset(0x1C8)]
    public byte Unk_1C8;

    [FieldOffset(0x2C0)]
    public ulong Unk_2C0;

    [FieldOffset(0x5B0)]
    public ulong Unk_5B0;

    [FieldOffset(0x10D90)]
    public ulong Unk_10D90;

    /// <summary>Number of ordinary map areas that hold characters</summary>
    [FieldOffset(0x10D98)]
    [Source("constructor 504D20 builds this many entries of Areas")]
    public int AreaCount;

    /// <summary>Array with the characters of each ordinary map area</summary>
    [FieldOffset(0x10DA0)]
    [Source("constructor 504D20 builds each entry as CS::WorldAreaChr")]
    public WorldAreaChr* Areas;

    /// <summary>Number of ordinary map blocks that hold characters</summary>
    [FieldOffset(0x10DA8)]
    [Source("constructor 504D20 builds this many entries of Blocks")]
    public int BlockCount;

    /// <summary>Array with the characters of each ordinary map block</summary>
    [FieldOffset(0x10DB0)]
    [Source("constructor 504D20 builds each entry as CS::WorldBlockChr")]
    public WorldBlockChr* Blocks;

    /// <summary>Number of map areas made of tiles, such as the open world</summary>
    [FieldOffset(0x10DB8)]
    [Source("constructor 504D20 builds this many entries of GridAreas")]
    public int GridAreaCount;

    /// <summary>Array with the characters of each tiled map area</summary>
    [FieldOffset(0x10DC0)]
    [Source("constructor 504D20 builds each entry as CS::WorldGridAreaChr")]
    public WorldGridAreaChr* GridAreas;

    /// <summary>First of up to 34 pointers to every area, ordinary ones first, then the tiled ones</summary>
    [FieldOffset(0x10DC8)]
    [Source("function 509650 searches it for an area number")]
    public nint AllAreas;

    /// <summary>Number of areas in AllAreas</summary>
    [FieldOffset(0x10ED8)]
    [Source("function 509650 loops over AllAreas this many times")]
    public int AllAreaCount;

    /// <summary>The local player and the other players of a session, six slots</summary>
    [FieldOffset(0x10EE0)]
    [Source("functions 507FD0 and 508070 create the player and the network players in it")]
    public ChrSet PlayerChrSet;

    /// <summary>Ghosts of other players and bloodstain replays, 15 slots</summary>
    [FieldOffset(0x10F38)]
    [Source("functions 507F60 and 5080E0 create CS::ReplayGhostIns in it, WanderGhostDrawSwitcher reads it")]
    public ChrSet GhostChrSet;

    /// <summary>Summoned spirit ashes, 80 slots</summary>
    [FieldOffset(0x10F90)]
    [Source("handed to the SummonBuddyManager constructor 4B6250; 507F80 creates its characters")]
    public ChrSet SummonBuddyChrSet;

    [FieldOffset(0x10FE8)]
    public ChrSet ChrSet;

    /// <summary>Characters of the open world, found by handle and not by map block</summary>
    [FieldOffset(0x11040)]
    [Source("constructor 504D20 builds CS::OpenFieldChrSet here")]
    public OpenFieldChrSet OpenFieldChrSet;

    /// <summary>Number of character sets in use</summary>
    [FieldOffset(0x1CC58)]
    [Source("function 50E5F0 adds one when it registers a set")]
    public int ChrSetCount;

    [FieldOffset(0x1CC60)]
    public ulong Unk_1CC60;

    [FieldOffset(0x1CC68)]
    public uint Unk_1CC68;

    [FieldOffset(0x1CC70)]
    public ulong Unk_1CC70;

    /// <summary>First of 197 character set pointers by set index: one per block, then players, ghosts, spirit ashes, one more set and the open world</summary>
    [FieldOffset(0x1DED8)]
    [Source("constructor clears 197 pointers, 50E5F0 fills them by set index")]
    public nint ChrSetsByIndex;

    /// <summary>The loaded open world area; 0 when none is loaded</summary>
    [FieldOffset(0x1E500)]
    [Source("function 50C3C0 stores the area here when 516B40 finds its map number between 50 and 88")]
    public nint OpenWorldArea;

    [FieldOffset(0x1E508)]
    [Source("SpEffect give and character reload traces")]
    public PlayerIns* MainPlayer;

    /// <summary>The replay ghost built last; 0 when there is none</summary>
    [FieldOffset(0x1E510)]
    [Source("the constructor of CS::ReplayGhostIns stores itself here, its destructor clears it")]
    public ReplayGhostIns* ReplayGhost;

    [FieldOffset(0x1E518)]
    public byte Unk_1E518;

    [FieldOffset(0x1E524)]
    public uint Unk_1E524;

    [FieldOffset(0x1E530)]
    public ushort Unk_1E530;

    [FieldOffset(0x1E538)]
    [Source("FromSoftware class name from the behaviour traces")]
    public SummonBuddyManager* SummonBuddyManager;

    [FieldOffset(0x1E540)]
    public WorldChrMan_1E540* Unk_1E540;

    [FieldOffset(0x1E548)]
    public nint Unk_1E548;

    /// <summary>Character draw mask of the block the player stands in, everything visible in an open world block</summary>
    [FieldOffset(0x1E550)]
    [Source("function 50CB60 copies the mask of the block the player stands in")]
    public nint PlayerChrMask;

    [FieldOffset(0x1E558)]
    public byte Unk_1E558;

    /// <summary>Seconds the notice of a remote player nearby lasts, one timer for each RoleParam threat level; -1 when unused</summary>
    [FieldOffset(0x1E55C)]
    [Source("function 5075C0 sets the one of RoleParam.threatLv to GameSystemCommonParam.remotePlayerThreatLvNotify_NotifyTime")]
    public fixed float ThreatNotifyTimers[32];

    /// <summary>Keeps the enemies alike between the players of a session</summary>
    [FieldOffset(0x1E5E0)]
    [Source("function 4DF090 makes a CS::NetChrSetSync here for each character set")]
    public NetChrSync* NetChrSync;

    [FieldOffset(0x1E5E8)]
    public SpEffectSyncQueue* Unk_1E5E8;

    /// <summary>SpEffects waiting to be sent to the other players</summary>
    [FieldOffset(0x1E5F0)]
    [Source("function 507450 queues here, called by the SpEffect sync sender 3F6000")]
    public SpEffectSyncQueue* SpEffectSyncQueue;

    [FieldOffset(0x1E5F8)]
    public ulong Unk_1E5F8;

    [FieldOffset(0x1E600)]
    public ulong Unk_1E600;

    [FieldOffset(0x1E608)]
    public ulong Unk_1E608;

    [FieldOffset(0x1E610)]
    public WorldChrMan_1E610* Unk_1E610;

    [FieldOffset(0x1E61C)]
    public byte Unk_1E61C;

    [FieldOffset(0x1E620)]
    public SpEffectSyncQueue* Unk_1E620;

    /// <summary>Most characters that may be made active, from the game property WorldChrMan.MaxValidateNum</summary>
    [FieldOffset(0x1E630)]
    [Source("constructor reads the game property WorldChrMan.MaxValidateNum into it, 50CD60 copies it")]
    public int MaxValidateCount;

    [FieldOffset(0x1E638)]
    public ulong Unk_1E638;

    [FieldOffset(0x1E640)]
    public SpEffectSyncQueue* Unk_1E640;

    [FieldOffset(0x1E648)]
    public SpEffectSyncQueue* Unk_1E648;

    [FieldOffset(0x1E650)]
    public SpEffectSyncQueue* Unk_1E650;

    [FieldOffset(0x1E658)]
    public WorldChrMan_1E658* Unk_1E658;

    [FieldOffset(0x1E668)]
    public WorldChrMan_1E668* Unk_1E668;

    [FieldOffset(0x1E670)]
    public ulong Unk_1E670;

    [FieldOffset(0x1E678)]
    [Source("character reload trace")]
    public nint ReloadList;

    [FieldOffset(0x1E680)]
    [Source("character reload trace")]
    public long ReloadCount;

    [FieldOffset(0x1E688)]
    [Source("character reload trace")]
    public float ReloadTimer;

    [FieldOffset(0x1E68C)]
    public byte Unk_1E68C;

    [FieldOffset(0x1E690)]
    public float Unk_1E690;

    [FieldOffset(0x1E694)]
    public byte Unk_1E694;

    /// <summary>The camera that follows the player</summary>
    [FieldOffset(0x1ECF0)]
    [Source("the camera code 3D24F0 reads CS::ChrCam from it")]
    public ChrCam* ChrCam;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x1ECF8)]
    public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan;

    [FieldOffset(0x1ED18)]
    public WorldChrMan* Unk_1ED18;

    [FieldOffset(0x1ED28)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x1ED50)]
    public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_1ED50;

    [FieldOffset(0x1ED70)]
    public WorldChrMan* Unk_1ED70;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x1ED80)]
    public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_1ED80;

    [FieldOffset(0x1EDA0)]
    public WorldChrMan* Unk_1EDA0;

    [FieldOffset(0x1EDB0)]
    public ulong Unk_1EDB0;

    [FieldOffset(0x1EDB8)]
    public SpEffectSyncQueue* Unk_1EDB8;

    [FieldOffset(0x1EDC0)]
    public SpEffectSyncQueue* Unk_1EDC0;

    [FieldOffset(0x1EDC8)]
    public SpEffectSyncQueue* Unk_1EDC8;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x1EDD0)]
    public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_1EDD0;

    [FieldOffset(0x1EDF0)]
    public WorldChrMan* Unk_1EDF0;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x1EE00)]
    public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_1EE00;

    [FieldOffset(0x1EE20)]
    public WorldChrMan* Unk_1EE20;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x1EE30)]
    public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_1EE30;

    [FieldOffset(0x1EE50)]
    public WorldChrMan* Unk_1EE50;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x1EE60)]
    public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_1EE60;

    [FieldOffset(0x1EE80)]
    public WorldChrMan* Unk_1EE80;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x1EE90)]
    public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_1EE90;

    [FieldOffset(0x1EEB0)]
    public WorldChrMan* Unk_1EEB0;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x1EEC0)]
    public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_1EEC0;

    [FieldOffset(0x1EEE0)]
    public WorldChrMan* Unk_1EEE0;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x1EEF0)]
    public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_1EEF0;

    [FieldOffset(0x1EF10)]
    public WorldChrMan* Unk_1EF10;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x1EF20)]
    public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_1EF20;

    [FieldOffset(0x1EF40)]
    public WorldChrMan* Unk_1EF40;

    [FieldOffset(0x1EF50)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_1EF50;

    [FieldOffset(0x1EF78)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_1EF78;

    [FieldOffset(0x1EFA0)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_1EFA0;

    [FieldOffset(0x1EFC8)]
    public ulong Unk_1EFC8;

    [FieldOffset(0x1EFD0)]
    public SpEffectSyncQueue* Unk_1EFD0;

    [FieldOffset(0x1EFD8)]
    public SpEffectSyncQueue* Unk_1EFD8;

    [FieldOffset(0x1EFE0)]
    public SpEffectSyncQueue* Unk_1EFE0;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x1EFE8)]
    public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_1EFE8;

    [FieldOffset(0x1F008)]
    public WorldChrMan* Unk_1F008;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x1F018)]
    public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_1F018;

    [FieldOffset(0x1F038)]
    public WorldChrMan* Unk_1F038;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x1F048)]
    public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_1F048;

    [FieldOffset(0x1F068)]
    public WorldChrMan* Unk_1F068;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x1F078)]
    public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_1F078;

    [FieldOffset(0x1F098)]
    public WorldChrMan* Unk_1F098;

    [FieldOffset(0x1F0A8)]
    public ulong Unk_1F0A8;

    [FieldOffset(0x1F0B0)]
    public SpEffectSyncQueue* Unk_1F0B0;

    [FieldOffset(0x1F0B8)]
    public SpEffectSyncQueue* Unk_1F0B8;

    [FieldOffset(0x1F0C0)]
    public SpEffectSyncQueue* Unk_1F0C0;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x1F0C8)]
    public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_1F0C8;

    [FieldOffset(0x1F0E8)]
    public WorldChrMan* Unk_1F0E8;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x1F0F8)]
    public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_1F0F8;

    [FieldOffset(0x1F118)]
    public WorldChrMan* Unk_1F118;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x1F128)]
    public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_1F128;

    [FieldOffset(0x1F148)]
    public WorldChrMan* Unk_1F148;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x1F158)]
    public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_1F158;

    [FieldOffset(0x1F178)]
    public WorldChrMan* Unk_1F178;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x1F188)]
    public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_1F188;

    [FieldOffset(0x1F1A8)]
    public WorldChrMan* Unk_1F1A8;

    [FieldOffset(0x1F1C0)]
    public ulong Unk_1F1C0;

    [FieldOffset(0x1F1C8)]
    public SpEffectSyncQueue* Unk_1F1C8;

    [FieldOffset(0x1F1D0)]
    public SpEffectSyncQueue* Unk_1F1D0;

    [FieldOffset(0x1F1D8)]
    public SpEffectSyncQueue* Unk_1F1D8;

    [FieldOffset(0x1F1E0)]
    public ulong Unk_1F1E0;

    [FieldOffset(0x1F1E8)]
    public SpEffectSyncQueue* Unk_1F1E8;

    [FieldOffset(0x1F1F0)]
    public SpEffectSyncQueue* Unk_1F1F0;

    [FieldOffset(0x1F1F8)]
    public SpEffectSyncQueue* Unk_1F1F8;

    [FieldOffset(0x1F210)]
    public ulong Unk_1F210;

    [FieldOffset(0x1F218)]
    public SpEffectSyncQueue* Unk_1F218;

    [FieldOffset(0x1F220)]
    public SpEffectSyncQueue* Unk_1F220;

    [FieldOffset(0x1F228)]
    public SpEffectSyncQueue* Unk_1F228;

    [FieldOffset(0x1F238)]
    public ulong Unk_1F238;

    [FieldOffset(0x1F240)]
    public SpEffectSyncQueue* Unk_1F240;

    [FieldOffset(0x1F248)]
    public ulong Unk_1F248;

    [FieldOffset(0x1F260)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_1F260;

    [FieldOffset(0x1F288)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_1F288;

    [FieldOffset(0x1F2B0)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_1F2B0;

    [FieldOffset(0x1F2D8)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_1F2D8;

    [FieldOffset(0x1F300)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_1F300;

    [FieldOffset(0x1F328)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_1F328;

    [FieldOffset(0x1F350)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_1F350;

    [FieldOffset(0x1F378)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_1F378;

    [FieldOffset(0x1F3A0)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_1F3A0;

    [FieldOffset(0x1F3C8)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_1F3C8;
}
