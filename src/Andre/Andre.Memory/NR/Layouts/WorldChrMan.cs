using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WorldChrManImp. Every character of the loaded world: the character sets per map, the player, ghosts, spirit ashes and network copies</summary>
[GameClass("CS::WorldChrManImp", Vtable = 0x2C1B930, Size = 0x17E50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x17E50)]
public unsafe struct WorldChrMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x1B8)]
    public ulong Unk_1B8;

    [FieldOffset(0x1F6)]
    public byte Unk_1F6;

    /// <summary>List of the maps that make up the world</summary>
    [FieldOffset(0x9910)]
    [Source("constructor argument from C2ADC0; its block count at +120 numbers the special character sets")]
    public WorldInfo* WorldInfo;

    /// <summary>Number of ordinary map areas that hold characters</summary>
    [FieldOffset(0x9918)]
    [Source("constructor 514E70 builds this many entries of Areas")]
    public int AreaCount;

    /// <summary>Array with the characters of each ordinary map area</summary>
    [FieldOffset(0x9920)]
    [Source("constructor 514E70 builds each entry as CS::WorldAreaChr")]
    public WorldAreaChr* Areas;

    /// <summary>Number of ordinary map blocks that hold characters</summary>
    [FieldOffset(0x9928)]
    [Source("constructor 514E70 builds this many entries of Blocks")]
    public int BlockCount;

    /// <summary>Array with the characters of each ordinary map block</summary>
    [FieldOffset(0x9930)]
    [Source("constructor 514E70 builds each entry as CS::WorldBlockChr")]
    public WorldBlockChr* Blocks;

    /// <summary>Number of map areas made of tiles, such as the open world</summary>
    [FieldOffset(0x9938)]
    [Source("constructor 514E70 builds this many entries of GridAreas")]
    public int GridAreaCount;

    /// <summary>Array with the characters of each tiled map area</summary>
    [FieldOffset(0x9940)]
    [Source("constructor 514E70 builds each entry as CS::WorldGridAreaChr")]
    public WorldGridAreaChr* GridAreas;

    /// <summary>First of up to 34 pointers to every area, ordinary ones first, then the tiled ones</summary>
    [FieldOffset(0x9948)]
    [Source("function 5199B0 searches it for an area number")]
    public nint AllAreas;

    /// <summary>Number of areas in AllAreas</summary>
    [FieldOffset(0x9A38)]
    [Source("function 5199B0 loops over AllAreas this many times")]
    public int AllAreaCount;

    /// <summary>The local player and the other players of a session, three slots</summary>
    [FieldOffset(0x9A40)]
    [Source("51BBC0 sets it up with 4AE430, which makes 3 slots; 518230 creates the main player in it")]
    public ChrSet PlayerChrSet;

    /// <summary>Ghosts of other players and bloodstain replays, 45 slots</summary>
    [FieldOffset(0x9A98)]
    [Source("51BBC0 sets it up with 4AE510, which makes 45 slots")]
    public ChrSet GhostChrSet;

    /// <summary>Summoned characters, 60 slots</summary>
    [FieldOffset(0x9AF0)]
    [Source("51BBC0 sets it up with 4AE340, which makes 60 slots; 5181C0 creates its characters")]
    public ChrSet SummonBuddyChrSet;

    /// <summary>Characters made by the debug character creator, 76 slots</summary>
    [FieldOffset(0x9B48)]
    [Source("51BBC0 sets it up with 4AE250, which makes 76 slots; only 5180B0, called from the code of CS::CSDebugChrCreator, creates characters in it")]
    public ChrSet DebugChrSet;

    /// <summary>Characters of the open world, found by handle and not by map block</summary>
    [FieldOffset(0x9BA0)]
    [Source("constructor 514E70 builds CS::OpenFieldChrSet here")]
    public OpenFieldChrSet OpenFieldChrSet;

    /// <summary>Number of character sets in use</summary>
    [FieldOffset(0x16438)]
    [Source("function 51DE60 adds one when it registers a set")]
    public int ChrSetCount;

    [FieldOffset(0x16440)]
    public ulong Unk_16440;

    [FieldOffset(0x16448)]
    public uint Unk_16448;

    [FieldOffset(0x16450)]
    public uint Unk_16450;

    /// <summary>First of 133 character set pointers by set index: one per block, then players, ghosts, summoned characters, debug characters and the open world</summary>
    [FieldOffset(0x170B8)]
    [Source("51DE60 stores the set at its index and refuses an index above 132")]
    public nint ChrSetsByIndex;

    /// <summary>The loaded open world area; 0 when none is loaded</summary>
    [FieldOffset(0x174E0)]
    [Source("function 51C080 stores the area here when 527C90 finds its map number between 50 and 88")]
    public nint OpenWorldArea;

    [FieldOffset(0x174E8)]
    [Source("SpEffect give and character reload traces")]
    public PlayerIns* MainPlayer;

    /// <summary>The replay ghost built last; 0 when there is none</summary>
    [FieldOffset(0x174F0)]
    [Source("the constructor of CS::ReplayGhostIns stores itself here, its destructor clears it")]
    public ReplayGhostIns* ReplayGhost;

    [FieldOffset(0x17500)]
    public uint Unk_17500;

    [FieldOffset(0x1750C)]
    public ushort Unk_1750C;

    [FieldOffset(0x17510)]
    public WorldChrMan_17510* Unk_17510;

    /// <summary>Two numbers: the most characters that may be made active, and a counter that starts at 0 each frame</summary>
    [FieldOffset(0x17518)]
    [Source("51CAD0 stores MaxValidateCount in its first number and clears the second each frame, then hands it to every character")]
    public nint ValidateCounter;

    /// <summary>Character draw mask of the block the player stands in, everything visible in an open world block</summary>
    [FieldOffset(0x17520)]
    [Source("function 51C8C0 copies the mask of the block the player stands in")]
    public nint PlayerChrMask;

    [FieldOffset(0x17528)]
    public byte Unk_17528;

    /// <summary>Keeps the enemies alike between the players of a session</summary>
    [FieldOffset(0x17530)]
    [Source("function 4EAA70 makes a CS::NetChrSetSync here for each character set")]
    public NetChrSync* NetChrSync;

    /// <summary>SpEffects waiting to be sent to the other players</summary>
    [FieldOffset(0x17538)]
    [Source("same use as in ER, function 514E70")]
    public SpEffectSyncQueue* SpEffectSyncQueue;

    [FieldOffset(0x17540)]
    public ulong Unk_17540;

    [FieldOffset(0x17548)]
    public ulong Unk_17548;

    [FieldOffset(0x17550)]
    public ulong Unk_17550;

    /// <summary>Number of players the enemies were last scaled for</summary>
    [FieldOffset(0x17558)]
    [Source("521FF0 compares it with the current number, at least 1, and then runs _UpdateMultiDoping on the characters")]
    public int MultiplayCount;

    /// <summary>Spells that only work in multiplayer can be cast alone</summary>
    [FieldOffset(0x1755C)]
    [Source("6D12A0 skips the Magic.enable_multi_only check when it is set")]
    public bool AllowMultiOnlyMagic;

    [FieldOffset(0x17560)]
    public SpEffectSyncQueue* Unk_17560;

    /// <summary>Most characters that may be made active, from the game property WorldChrMan.MaxValidateNum</summary>
    [FieldOffset(0x17570)]
    [Source("constructor reads the game property WorldChrMan.MaxValidateNum into it, 51CAD0 copies it")]
    public int MaxValidateCount;

    [FieldOffset(0x17578)]
    public ulong Unk_17578;

    /// <summary>First entry of the list of characters made by the debug creator</summary>
    [FieldOffset(0x17580)]
    [Source("519E60 walks it to DebugChrsEnd; 5180B0 adds a character it created in DebugChrSet")]
    public nint DebugChrsBegin;

    /// <summary>End of the entries in use</summary>
    [FieldOffset(0x17588)]
    [Source("5180B0 stores the new character here and moves it on, 51B2B0 takes one out")]
    public nint DebugChrsEnd;

    /// <summary>End of the memory reserved for the list</summary>
    [FieldOffset(0x17590)]
    [Source("5180B0 grows the list when DebugChrsEnd reaches it")]
    public nint DebugChrsCapacityEnd;

    /// <summary>Creates characters for testing</summary>
    [FieldOffset(0x17598)]
    [Source("constructor 514E70 makes it with 540130, beside the functions of CS::CSDebugChrCreator")]
    public CSDebugChrCreator* DebugChrCreator;

    [FieldOffset(0x175A8)]
    public SpEffectSyncQueue* Unk_175A8;

    [FieldOffset(0x175B0)]
    public byte Unk_175B0;

    /// <summary>Linked list of the characters to reload.</summary>
    [FieldOffset(0x175C0)]
    [Source("51A440 and 51A530 walk it; 514E70 creates it")]
    public nint ReloadList;

    /// <summary>Number of entries in ReloadList.</summary>
    [FieldOffset(0x175C8)]
    [Source("51A440 takes 1 off for each entry it removes")]
    public long ReloadCount;

    /// <summary>Time left for the running character reload, in seconds.</summary>
    [FieldOffset(0x175D0)]
    [Source("51A530 counts it down while ReloadList has entries; 51A670 sets 10")]
    public float ReloadTimer;

    [FieldOffset(0x175D4)]
    public byte Unk_175D4;

    [FieldOffset(0x175D8)]
    public float Unk_175D8;

    [FieldOffset(0x175DC)]
    public byte Unk_175DC;

    /// <summary>The camera that follows the player</summary>
    [FieldOffset(0x17610)]
    [Source("the camera code 3ABEF0 reads CS::ChrCam from it")]
    public ChrCam* ChrCam;

    /// <summary>Six planes, four numbers each, that decide whether a character is in view</summary>
    [FieldOffset(0x17620)]
    [Source("inferred: 3DC730 tests each character's box against six planes here with 21A27F0; the code that fills them was not found")]
    public fixed float ViewPlanes[24];

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x17680)]
    public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan;

    [FieldOffset(0x176A0)]
    public WorldChrMan* Unk_176A0;

    [FieldOffset(0x176B0)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x176D8)]
    public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_176D8;

    [FieldOffset(0x176F8)]
    public WorldChrMan* Unk_176F8;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x17708)]
    public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_17708;

    [FieldOffset(0x17728)]
    public WorldChrMan* Unk_17728;

    [FieldOffset(0x17738)]
    public ulong Unk_17738;

    [FieldOffset(0x17740)]
    public SpEffectSyncQueue* Unk_17740;

    [FieldOffset(0x17748)]
    public SpEffectSyncQueue* Unk_17748;

    [FieldOffset(0x17750)]
    public SpEffectSyncQueue* Unk_17750;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x17758)]
    public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_17758;

    [FieldOffset(0x17778)]
    public WorldChrMan* Unk_17778;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x17788)]
    public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_17788;

    [FieldOffset(0x177A8)]
    public WorldChrMan* Unk_177A8;

    [FieldOffset(0x177B8)]
    public ulong Unk_177B8;

    [FieldOffset(0x177C0)]
    public SpEffectSyncQueue* Unk_177C0;

    [FieldOffset(0x177C8)]
    public SpEffectSyncQueue* Unk_177C8;

    [FieldOffset(0x177D0)]
    public SpEffectSyncQueue* Unk_177D0;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x177D8)]
    public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_177D8;

    [FieldOffset(0x177F8)]
    public WorldChrMan* Unk_177F8;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x17808)]
    public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_17808;

    [FieldOffset(0x17828)]
    public WorldChrMan* Unk_17828;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x17838)]
    public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_17838;

    [FieldOffset(0x17858)]
    public WorldChrMan* Unk_17858;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x17868)]
    public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_17868;

    [FieldOffset(0x17888)]
    public WorldChrMan* Unk_17888;

    [FieldOffset(0x17898)]
    public ulong Unk_17898;

    [FieldOffset(0x178A0)]
    public SpEffectSyncQueue* Unk_178A0;

    [FieldOffset(0x178A8)]
    public SpEffectSyncQueue* Unk_178A8;

    [FieldOffset(0x178B0)]
    public SpEffectSyncQueue* Unk_178B0;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x178B8)]
    public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_178B8;

    [FieldOffset(0x178D8)]
    public WorldChrMan* Unk_178D8;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x178E8)]
    public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_178E8;

    [FieldOffset(0x17908)]
    public WorldChrMan* Unk_17908;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x17918)]
    public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_17918;

    [FieldOffset(0x17938)]
    public WorldChrMan* Unk_17938;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x17948)]
    public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_17948;

    [FieldOffset(0x17968)]
    public WorldChrMan* Unk_17968;

    [FieldOffset(0x17978)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_17978;

    [FieldOffset(0x179A0)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_179A0;

    [FieldOffset(0x179C8)]
    public ulong Unk_179C8;

    [FieldOffset(0x179D0)]
    public SpEffectSyncQueue* Unk_179D0;

    [FieldOffset(0x179D8)]
    public SpEffectSyncQueue* Unk_179D8;

    [FieldOffset(0x179E0)]
    public SpEffectSyncQueue* Unk_179E0;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x179E8)]
    public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_179E8;

    [FieldOffset(0x17A08)]
    public WorldChrMan* Unk_17A08;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x17A18)]
    public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_17A18;

    [FieldOffset(0x17A38)]
    public WorldChrMan* Unk_17A38;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x17A48)]
    public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_17A48;

    [FieldOffset(0x17A68)]
    public WorldChrMan* Unk_17A68;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x17A78)]
    public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_17A78;

    [FieldOffset(0x17A98)]
    public WorldChrMan* Unk_17A98;

    [FieldOffset(0x17AA8)]
    public ulong Unk_17AA8;

    [FieldOffset(0x17AB0)]
    public SpEffectSyncQueue* Unk_17AB0;

    [FieldOffset(0x17AB8)]
    public SpEffectSyncQueue* Unk_17AB8;

    [FieldOffset(0x17AC0)]
    public SpEffectSyncQueue* Unk_17AC0;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x17AC8)]
    public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_17AC8;

    [FieldOffset(0x17AE8)]
    public WorldChrMan* Unk_17AE8;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x17AF8)]
    public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_17AF8;

    [FieldOffset(0x17B18)]
    public WorldChrMan* Unk_17B18;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x17B28)]
    public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_17B28;

    [FieldOffset(0x17B48)]
    public WorldChrMan* Unk_17B48;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x17B58)]
    public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_17B58;

    [FieldOffset(0x17B78)]
    public WorldChrMan* Unk_17B78;

    [FieldOffset(0x17B90)]
    public ulong Unk_17B90;

    [FieldOffset(0x17B98)]
    public SpEffectSyncQueue* Unk_17B98;

    [FieldOffset(0x17BA0)]
    public SpEffectSyncQueue* Unk_17BA0;

    [FieldOffset(0x17BA8)]
    public SpEffectSyncQueue* Unk_17BA8;

    [FieldOffset(0x17BB0)]
    public ulong Unk_17BB0;

    [FieldOffset(0x17BB8)]
    public SpEffectSyncQueue* Unk_17BB8;

    [FieldOffset(0x17BC0)]
    public SpEffectSyncQueue* Unk_17BC0;

    [FieldOffset(0x17BC8)]
    public SpEffectSyncQueue* Unk_17BC8;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x17BD0)]
    public nint DLNonCopyable;

    [FieldOffset(0x17BE0)]
    public ulong Unk_17BE0;

    [FieldOffset(0x17BE8)]
    public SpEffectSyncQueue* Unk_17BE8;

    [FieldOffset(0x17BF0)]
    public SpEffectSyncQueue* Unk_17BF0;

    [FieldOffset(0x17BF8)]
    public SpEffectSyncQueue* Unk_17BF8;

    [FieldOffset(0x17C08)]
    public ulong Unk_17C08;

    [FieldOffset(0x17C10)]
    public SpEffectSyncQueue* Unk_17C10;

    [FieldOffset(0x17C18)]
    public uint Unk_17C18;

    [FieldOffset(0x17C30)]
    public ulong Unk_17C30;

    [FieldOffset(0x17C38)]
    public SpEffectSyncQueue* Unk_17C38;

    [FieldOffset(0x17C40)]
    public uint Unk_17C40;

    [FieldOffset(0x17C58)]
    public SpEffectSyncQueue* Unk_17C58;

    [FieldOffset(0x17C68)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_17C68;

    [FieldOffset(0x17C90)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_17C90;

    [FieldOffset(0x17CC0)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_17CC0;

    [FieldOffset(0x17CE8)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_17CE8;

    [FieldOffset(0x17D10)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_17D10;

    [FieldOffset(0x17D38)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_17D38;

    [FieldOffset(0x17D60)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_17D60;

    [FieldOffset(0x17D88)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_17D88;

    [FieldOffset(0x17DB0)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_17DB0;

    [FieldOffset(0x17DD8)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_17DD8;

    [FieldOffset(0x17E00)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_17E00;

    [FieldOffset(0x17E28)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_17E28;
}
