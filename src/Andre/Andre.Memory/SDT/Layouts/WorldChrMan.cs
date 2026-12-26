using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::WorldChrManImp. Every character of the loaded world: the character sets per map, the player, ghosts and network copies</summary>
[GameClass("NS_SPRJ::WorldChrManImp", Vtable = 0x2A30058, Size = 0x36F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x36F0)]
public unsafe struct WorldChrMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>List of the maps that make up the world</summary>
    [FieldOffset(0x10)]
    [Source("constructor A46B80 stores its argument and takes AreaCount and BlockCount from it")]
    public WorldInfo* WorldInfo;

    /// <summary>Number of map areas that hold characters</summary>
    [FieldOffset(0x18)]
    [Source("constructor A46B80 builds this many entries of Areas")]
    public int AreaCount;

    /// <summary>Array with the characters of each map area; the memory is AreaStorage</summary>
    [FieldOffset(0x20)]
    [Source("constructor A46B80 builds each entry with A3ED00")]
    public WorldAreaChr* Areas;

    /// <summary>Number of map blocks that hold characters</summary>
    [FieldOffset(0x28)]
    [Source("constructor A46B80 builds this many entries of Blocks")]
    public int BlockCount;

    /// <summary>Array with the characters of each map block; the memory is BlockStorage</summary>
    [FieldOffset(0x30)]
    [Source("constructor A46B80 builds each entry with A3F8A0")]
    public WorldBlockChr* Blocks;

    /// <summary>Map the update limits were last chosen for</summary>
    [FieldOffset(0x38)]
    [Source("inferred: A4E8E0 compares it with the map ID of the field area and starts the distance limits of WorldChrManDbg again when it differs")]
    public int CurrentMapId;

    /// <summary>Number of slots in PlayerSlots</summary>
    [FieldOffset(0x40)]
    [Source("A4C460 makes 6 slots with A088F0; A4A340 walks them, MainPlayer among them")]
    public int PlayerSlotCount;

    /// <summary>The local player and the other players of a session</summary>
    [FieldOffset(0x48)]
    [Source("A07B50 takes an entry from here, 38h bytes apart, and reads the character at its start")]
    public ChrSetEntry* PlayerSlots;

    /// <summary>Number of slots in GhostSlots</summary>
    [FieldOffset(0x58)]
    [Source("A4C460 makes 15 slots with A08990; A4A530 walks them")]
    public int GhostSlotCount;

    /// <summary>Ghosts of other players and replays</summary>
    [FieldOffset(0x60)]
    [Source("A07B50 takes an entry from here, 38h bytes apart")]
    public ChrSetEntry* GhostSlots;

    /// <summary>Number of slots in DebugSlots</summary>
    [FieldOffset(0x70)]
    [Source("A4C460 makes 16 slots with A08790; A4BF90 takes characters out of them")]
    public int DebugSlotCount;

    /// <summary>Characters made for testing</summary>
    [FieldOffset(0x78)]
    [Source("A07B50 takes an entry from here, 38h bytes apart")]
    public ChrSetEntry* DebugSlots;

    [FieldOffset(0x88)]
    [Source("SpEffect give trace")]
    public PlayerIns* MainPlayer;

    /// <summary>The player is falling to death: the camera and the map loading stay behind</summary>
    [FieldOffset(0x98)]
    [Source("inferred: 9EDF20 sets it when the player touches collision of the kind 13; while it is set 734790 changes the camera and A75920 no longer moves the map loading along with the player")]
    public bool IsInFallDeath;

    /// <summary>At least one other player is in the world</summary>
    [FieldOffset(0x99)]
    [Source("A4CCA0 sets it when a session runs, another player is in PlayerSlots and the game is online")]
    public bool IsInMultiplay;

    /// <summary>One of the players is a cooperator</summary>
    [FieldOffset(0x9A)]
    [Source("A4CCA0 sets it when a player of PlayerSlots has the character type 1; only while IsInMultiplay is set")]
    public bool HasCooperator;

    /// <summary>Speed in metres per second at which moving ground carries the local player</summary>
    [FieldOffset(0xA0)]
    [Source("A02120 adds the ground's movement under the player, which BBC480 works out as new place less old place divided by the frame time; 734790 hands it to the camera, which multiplies it with the frame time, and clears it")]
    public Vector4 CarryVelocity;

    /// <summary>Turn speed in radians per second at which moving ground turns the local player</summary>
    [FieldOffset(0xB0)]
    [Source("A02120 adds the ground's turn under the player, which BBC480 works out as new angles less old angles divided by the frame time; 734790 hands it to the camera and clears it")]
    public Vector4 CarryTurnSpeed;

    /// <summary>Number of blocks in LoadedBlocks</summary>
    [FieldOffset(0xC0)]
    [Source("A4B280 adds one when a block gets its characters and takes one off when it is unloaded")]
    public int LoadedBlockCount;

    /// <summary>First map block whose characters are loaded; more pointers follow, up to LoadedBlockCount</summary>
    [FieldOffset(0xC8)]
    [Source("first of 32 pointers; A4B280 keeps them sorted by the index of the map block, A49D20 and its likes walk them")]
    public WorldBlockChr* LoadedBlocks;

    /// <summary>Number of character sets in use</summary>
    [FieldOffset(0x1C8)]
    [Source("A4B280 adds and takes off entries; A49950 loops over ChrSetTable this many times")]
    public int ChrSetCount;

    /// <summary>First of 35 entries: the character set, its index and its map block</summary>
    [FieldOffset(0x1D0)]
    [Source("A4B280 keeps it sorted by set index; every update task walks it, 18h bytes apart")]
    public nint ChrSetTable;

    /// <summary>Set index of the first entry of ChrSetTable: the map block, or the block count plus 0 for players and more for ghosts and test characters</summary>
    [FieldOffset(0x1D8)]
    [Source("A4B280 stores it beside the set; A49950 compares it with BlockCount of WorldInfo")]
    public int ChrSetTableIndex;

    /// <summary>Map block of the first entry of ChrSetTable</summary>
    [FieldOffset(0x1E0)]
    [Source("A4B280 stores the block, 0 for the sets of players, ghosts and test characters; A488B0 asks it for the block's masks")]
    public WorldBlockChr* ChrSetTableBlock;

    [FieldOffset(0x4A0)]
    public ulong Unk_4A0;

    [FieldOffset(0x4A8)]
    public ulong Unk_4A8;

    /// <summary>First of 35 character set pointers by set index: one per map block, then players, ghosts and test characters</summary>
    [FieldOffset(0x518)]
    [Source("A4B280 stores the set at its index")]
    public nint ChrSetsByIndex;

    /// <summary>Keeps the enemies alike between the players of a session</summary>
    [FieldOffset(0x630)]
    [Source("constructor A46B80 makes it with 69E0h bytes; A1BB50 adds each character set to it")]
    public NetChrSync* NetChrSync;

    /// <summary>Object that takes in changes of SpEffects from the other players; it holds no data</summary>
    [FieldOffset(0x638)]
    [Source("A4FDD0 reads the messages 24h with it (8D7CE0), which put a SpEffect on a character (9EE760) or take effects off (9EE880, A34610, A34640)")]
    public nint SpEffectReceiver;

    /// <summary>Object that takes in hits from the other players; it holds no data</summary>
    [FieldOffset(0x640)]
    [Source("A4F940 reads the messages 15h with it (8D77B0), hands the hit to the damage module of the character hit (B68FF0) and takes the damage in the message off its HP and posture")]
    public nint DamageReceiver;

    [FieldOffset(0x648)]
    public DLPlainLightMutex DLPlainLightMutex;

    /// <summary>Frames counted, used to decide whose turn it is when characters are updated less often</summary>
    [FieldOffset(0x678)]
    [Source("A509F0 adds 1 each frame; A4DB20 divides it by a character's update interval")]
    public uint FrameCount;

    /// <summary>Step of putting all characters back after resting: 0 none, 1 asked for, 3 waiting for the event script to begin, 4 waiting for it to end, 5 done</summary>
    [FieldOffset(0x67C)]
    [Source("assert texts m_allChrRespawnState; A4C0F0 sets 1, A4E320 moves it on, A4BC40 sets 4, A4BCD0 sets 5")]
    public int RespawnState;

    /// <summary>Debug: character that is made anew</summary>
    [FieldOffset(0x680)]
    [Source("inferred: A50120 deletes it, waits for its files and makes a new character in its place, then clears it")]
    public ChrIns* ChrToReplace;

    /// <summary>First bytes of the memory that Areas points to</summary>
    [FieldOffset(0x690)]
    [Source("constructor A46B80 clears 280h bytes here and points Areas at them")]
    public nint AreaStorage;

    /// <summary>First bytes of the memory that Blocks points to</summary>
    [FieldOffset(0x910)]
    [Source("constructor A46B80 clears 2800h bytes here and points Blocks at them")]
    public nint BlockStorage;

    /// <summary>Node of this manager in the debug menu; 0 when there is none</summary>
    [FieldOffset(0x3110)]
    [Source("A49670 makes it with texts WorldChrMan and Create Debug Chr, A495D0 removes it")]
    public nint DebugMenu;

    /// <summary>Number of characters that are loaded and ready</summary>
    [FieldOffset(0x3118)]
    [Source("debug text ReadyNum in A52310; A488B0 sets it to 0 and adds 1 for each character it gets ready")]
    public int ReadyChrCount;

    /// <summary>Number of ready characters whose display group is on</summary>
    [FieldOffset(0x311C)]
    [Source("debug text VisibleNum in A52310; A488B0 adds 1 for each of the ready ones that is to be seen")]
    public int VisibleChrCount;

    /// <summary>Most characters that may be made active in one update, below 0 for no limit</summary>
    [FieldOffset(0x3120)]
    [Source("constructor A46B80 reads the game property WorldChrMan.MaxValidateNum into it; A4CBE0 hands it to every character with a count that starts at 0 each time, 9F4AA0 adds to that count and stops at the limit")]
    public int MaxValidateCount;

    /// <summary>Memory source of DebugChrs</summary>
    [FieldOffset(0x3128)]
    [Source("constructor A46B80 sets it up as the first member of the list that A4BF90 takes characters out of")]
    public nint DebugChrsAllocator;

    /// <summary>First entry of the list of characters made for testing</summary>
    [FieldOffset(0x3130)]
    [Source("A4A600 walks it to DebugChrsEnd")]
    public nint DebugChrsBegin;

    /// <summary>End of the entries in use</summary>
    [FieldOffset(0x3138)]
    [Source("A4BF90 moves it back one when it takes a character out")]
    public nint DebugChrsEnd;

    /// <summary>End of the memory reserved for the list</summary>
    [FieldOffset(0x3140)]
    [Source("cleared beside the other two by constructor A46B80; A492E0 grows the list there")]
    public nint DebugChrsCapacityEnd;

    /// <summary>Creates characters for testing</summary>
    [FieldOffset(0x3148)]
    [Source("constructor A46B80 makes it with 1C0h bytes; A509F0 runs its virtual 10 each frame")]
    public CSDebugChrCreator* DebugChrCreator;

    /// <summary>Measures how long test characters take</summary>
    [FieldOffset(0x3150)]
    [Source("constructor A46B80 makes it with 1A0h bytes; A509F0 runs its virtual 10 each frame")]
    public CSDebugChrPerfChecker* DebugChrPerfChecker;

    /// <summary>Memory source of ReloadList</summary>
    [FieldOffset(0x3158)]
    [Source("constructor A46B80; A4AC60 makes the entries of the list with it")]
    public nint ReloadListAllocator;

    /// <summary>Head node of the list of character models to load again</summary>
    [FieldOffset(0x3160)]
    [Source("A4AC60 adds the model names asked for; A4AB20 hands each to the character files and A4A9F0 takes it out when done")]
    public nint ReloadList;

    /// <summary>Models in ReloadList</summary>
    [FieldOffset(0x3168)]
    [Source("A4AC60 adds one for each entry, A4A9F0 takes one off")]
    public long ReloadListCount;

    /// <summary>Seconds left for that reload</summary>
    [FieldOffset(0x3170)]
    [Source("A4AC60 sets it to 10, A4AB20 counts it down")]
    public float ReloadTimer;

    /// <summary>The equipment models of the players are being loaded again</summary>
    [FieldOffset(0x3174)]
    [Source("A4D720 sets it for the remote request RequestReloadParts; A4B030 clears it when the equipment is loaded again")]
    public bool IsPlayerPartsReloading;

    /// <summary>Seconds left for that reload</summary>
    [FieldOffset(0x3178)]
    [Source("A4D720 sets it to 10, A4B0B0 counts it down and refreshes the players of every set")]
    public float PlayerPartsReloadTimer;

    /// <summary>Characters updated every frame look for the ground under them again</summary>
    [FieldOffset(0x317D)]
    [Source("6D66D0, behind the script function SetColiEnable, sets it; A4DB20 then sets ChrIns.IsGroundResetRequested on the characters it updates every frame")]
    public bool IsGroundResetRequested;

    /// <summary>The ground is looked for with collision filter 8 instead of the character's own</summary>
    [FieldOffset(0x317E)]
    [Source("6D66D0 sets it beside IsGroundResetRequested; A4DB20 copies it into the byte after ChrIns.IsGroundResetRequested, with which BC3FC0 casts its ray with collision filter 8")]
    public bool UsesGroundFilter8;

    /// <summary>Memory source of RemovedChrs</summary>
    [FieldOffset(0x3180)]
    [Source("constructor A46B80, first member of the list A4E8E0 fills")]
    public nint RemovedChrsAllocator;

    /// <summary>First of the characters to be removed at the end of this frame</summary>
    [FieldOffset(0x3188)]
    [Source("A509F0 empties the list each frame, A4E8E0 fills it and A50880 removes every character in it with A4BF90")]
    public nint RemovedChrsBegin;

    /// <summary>End of the entries in use</summary>
    [FieldOffset(0x3190)]
    [Source("A50880 walks the list up to it")]
    public nint RemovedChrsEnd;

    /// <summary>End of the memory reserved for the list</summary>
    [FieldOffset(0x3198)]
    [Source("cleared beside the other two by constructor A46B80")]
    public nint RemovedChrsCapacityEnd;

    /// <summary>First node of a chain: the character, its time step, then the next node</summary>
    [FieldOffset(0x31A0)]
    [Source("A4DB20 adds a node for each character updated in this frame; the update tasks walk it, the next node at +10")]
    public nint UpdatedChrsFirst;

    /// <summary>First node of the characters skipped in this frame</summary>
    [FieldOffset(0x31A8)]
    [Source("A4DB20 adds characters here whose update interval says it is not their turn; A50720 walks it")]
    public nint SkippedChrsFirst;

    /// <summary>First node of the characters that are not updated at all</summary>
    [FieldOffset(0x31B0)]
    [Source("A4DB20 adds characters here that aren't loaded or whose UpdateFrequency is -1; A50720 walks it")]
    public nint NotUpdatedChrsFirst;

    /// <summary>First of 35 pointers to the nodes of the three chains, one per character set</summary>
    [FieldOffset(0x31B8)]
    [Source("A4D230 allocates one array per character set and A50880 frees them all at the end of the frame")]
    public nint ChrListNodes;

    /// <summary>The camera that follows the player</summary>
    [FieldOffset(0x32D0)]
    [Source("A6F060 of the map step stores its camera here, A6F8A0 clears it; A50880 hands it to the lock-on")]
    public ChrCam* ChrCam;

    /// <summary>Counts the frame, respawns characters and sorts them into updated, skipped and not updated</summary>
    [FieldOffset(0x32D8)]
    [Source("runs A509F0 in the task group WorldChrMan_PrePhysics (11h)")]
    public SprjEzUpdateTask_SprjEzRabbitTask_WorldChrMan PrePhysicsTask;

    /// <summary>Updates the animation behaviour of the characters</summary>
    [FieldOffset(0x3308)]
    [Source("runs A507E0 in the task group HavokBehavior (17h)")]
    public SprjEzUpdateTask_SprjEzRabbitTask_WorldChrMan HavokBehaviorTask;

    /// <summary>Frees the nodes of the update chains, removes characters and updates throws and lock-on</summary>
    [FieldOffset(0x3338)]
    [Source("runs A50880 in the task group WorldChrMan_PostPhysics (46h)")]
    public SprjEzUpdateTask_SprjEzRabbitTask_WorldChrMan PostPhysicsTask;

    /// <summary>Used in place of PrePhysicsTask in frames without a full character update</summary>
    [FieldOffset(0x3368)]
    [Source("runs A51010 in the task group WorldChrMan_PrePhysics (11h); A4C110 starts it in place of PrePhysicsTask")]
    public SprjEzUpdateTask_SprjEzRabbitTask_WorldChrMan ReducedPrePhysicsTask;

    /// <summary>Used in place of PostPhysicsTask in frames without a full character update</summary>
    [FieldOffset(0x3398)]
    [Source("runs A50EB0 in the task group WorldChrMan_PostPhysics (46h); A4C110 starts it in place of PostPhysicsTask")]
    public SprjEzUpdateTask_SprjEzRabbitTask_WorldChrMan ReducedPostPhysicsTask;

    /// <summary>Not used in this game</summary>
    [FieldOffset(0x33C8)]
    [Source("inferred: runs A50E20, which only calls 9F75F0 for each character; nothing starts it")]
    public SprjEzUpdateTask_SprjEzRabbitTask_WorldChrMan ModelOnlyTask;

    /// <summary>Decides for each character whether it is loaded and active, by its map masks and the distance to the player</summary>
    [FieldOffset(0x33F8)]
    [Source("runs A488B0 in the task group BackreadRequestUpdate (51h), started by A4C220")]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask BackreadTask;

    /// <summary>First step of the character update</summary>
    [FieldOffset(0x3428)]
    [Source("runs A50720 in the task group ChrIns_Prepare (13h)")]
    public SprjEzUpdateTask_SprjEzRabbitTask_WorldChrMan ChrPrepareTask;

    /// <summary>Step of the character update before the animation behaviour</summary>
    [FieldOffset(0x3458)]
    [Source("runs A50660 in the task group ChrIns_PreBehaviorSafe (16h)")]
    public SprjEzUpdateTask_SprjEzRabbitTask_WorldChrMan ChrPreBehaviorSafeTask;

    /// <summary>Step of the character update after the animation behaviour</summary>
    [FieldOffset(0x3488)]
    [Source("runs A505B0 in the task group ChrIns_BehaviorSafe (19h)")]
    public SprjEzUpdateTask_SprjEzRabbitTask_WorldChrMan ChrBehaviorSafeTask;

    /// <summary>Step of the character update before the physics</summary>
    [FieldOffset(0x34B8)]
    [Source("runs A506C0 in the task group ChrIns_PrePhysicsSafe (1Bh)")]
    public SprjEzUpdateTask_SprjEzRabbitTask_WorldChrMan ChrPrePhysicsSafeTask;

    /// <summary>Step of the character update before the cloth</summary>
    [FieldOffset(0x34E8)]
    [Source("runs A50690 in the task group ChrIns_PreClothSafe (36h)")]
    public SprjEzUpdateTask_SprjEzRabbitTask_WorldChrMan ChrPreClothSafeTask;

    /// <summary>Step of the character update after the physics</summary>
    [FieldOffset(0x3518)]
    [Source("runs A505E0 in the task group ChrIns_PostPhysicsSafe (45h)")]
    public SprjEzUpdateTask_SprjEzRabbitTask_WorldChrMan ChrPostPhysicsSafeTask;

    /// <summary>Cooperators and invaders together when the enemies were last scaled</summary>
    [FieldOffset(0x3548)]
    [Source("A50030 compares it with the white and black ghosts counted in PartyMemberInfo and then changes the enemies for multiplayer")]
    public int MultiplayCount;

    /// <summary>Every character that should be active is ready in the world</summary>
    [FieldOffset(0x354C)]
    [Source("A488B0 clears it when a character that should be active isn't set up; getter A4A720 is waited on by the map loading A70020")]
    public bool AreActiveChrsReady;

    /// <summary>Dummy polygon of the player the camera follows, normally 48</summary>
    [FieldOffset(0x3550)]
    [Source("time act event B51570 sets 116, 115 or 48; the follow camera 73C260 asks the player's model for it")]
    public int CameraDummyPolyId;

    /// <summary>Starts the time measurement of this step</summary>
    [FieldOffset(0x3558)]
    [Source("runs A50CC0 in the task group ChrIns_PreBehavior (15h)")]
    public SprjEzVoidTask_SprjEzTask PreBehaviorPerfBeginTask;

    /// <summary>Ends the time measurement of this step</summary>
    [FieldOffset(0x3580)]
    [Source("runs A50CF0 in the task group ChrIns_PreBehaviorSafe (16h)")]
    public SprjEzVoidTask_SprjEzTask PreBehaviorPerfEndTask;

    /// <summary>Starts the time measurement of this step</summary>
    [FieldOffset(0x35A8)]
    [Source("runs A50D80 in the task group ChrIns_PrePhysics (1Ah)")]
    public SprjEzVoidTask_SprjEzTask PrePhysicsPerfBeginTask;

    /// <summary>Ends the time measurement of this step</summary>
    [FieldOffset(0x35D0)]
    [Source("runs A50DB0 in the task group ChrIns_PrePhysicsSafe (1Bh)")]
    public SprjEzVoidTask_SprjEzTask PrePhysicsPerfEndTask;

    /// <summary>Starts the time measurement of this step</summary>
    [FieldOffset(0x35F8)]
    [Source("runs A50D20 in the task group ChrIns_PreCloth (35h)")]
    public SprjEzVoidTask_SprjEzTask PreClothPerfBeginTask;

    /// <summary>Ends the time measurement of this step</summary>
    [FieldOffset(0x3620)]
    [Source("runs A50D50 in the task group ChrIns_PreClothSafe (36h)")]
    public SprjEzVoidTask_SprjEzTask PreClothPerfEndTask;

    /// <summary>Starts the time measurement of this step</summary>
    [FieldOffset(0x3648)]
    [Source("runs A50C60 in the task group ChrIns_PostPhysics (44h)")]
    public SprjEzVoidTask_SprjEzTask PostPhysicsPerfBeginTask;

    /// <summary>Ends the time measurement of this step</summary>
    [FieldOffset(0x3670)]
    [Source("runs A50C90 in the task group ChrIns_PostPhysicsSafe (45h)")]
    public SprjEzVoidTask_SprjEzTask PostPhysicsPerfEndTask;

    /// <summary>Starts the time measurement of this step</summary>
    [FieldOffset(0x3698)]
    [Source("runs A50DE0 in the task group ChrIns_UpdateDraw_Begin (48h)")]
    public SprjEzVoidTask_SprjEzTask UpdateDrawPerfBeginTask;

    /// <summary>Ends the time measurement of this step</summary>
    [FieldOffset(0x36C0)]
    [Source("runs A50E00 in the task group ChrIns_UpdateDraw_End (4Ah)")]
    public SprjEzVoidTask_SprjEzTask UpdateDrawPerfEndTask;
}
