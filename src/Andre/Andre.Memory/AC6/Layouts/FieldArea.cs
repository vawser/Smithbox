using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::FieldArea. State of the map the player is in</summary>
[GameClass("CS::FieldArea", Vtable = 0x38A0140, Size = 0x5C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5C0)]
public unsafe struct FieldArea
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The map resources being loaded and unloaded.</summary>
    [FieldOffset(0x10)]
    [Source("constructor B29050 stores its argument, B31FE0 and B36570 load and read maps through it")]
    public WorldRes* WorldRes;

    /// <summary>Areas and blocks of the maps the game knows about.</summary>
    [FieldOffset(0x18)]
    [Source("constructor B29050 stores its argument, readers in many places look map blocks up through it (B7EBB0)")]
    public WorldInfo* WorldInfo;

    /// <summary>Camera set the map is drawn with.</summary>
    [FieldOffset(0x20)]
    [Source("constructor B29050 stores its argument, which InGameStep makes with B99230 and MoveMapStep passes on; B36570 stores the player's place in it at 30")]
    public GameRend* GameRend;

    /// <summary>Map the player is on.</summary>
    [FieldOffset(0x28)]
    [Source("B35CB0 takes it from the ground collision (+9C) or from the block of a connected map")]
    public int MapId;

    /// <summary>Map the mission takes place on; -1 for none.</summary>
    [FieldOffset(0x2C)]
    [Source("CSMissionMan stores the mission's map (10D5D10) and sets -1 when the mission is taken down (10D5B10)")]
    public int MissionMapId;

    /// <summary>How much of the connected map is loaded: 0 no connected map, 5 and 10 only little of it, 20 the map itself, 30 also what lies around the player.</summary>
    [FieldOffset(0x30)]
    [Source("B3B950 stores 30, or the value of the connected map part (+8) with 20 for 0; B825F0 loads nothing around it below 20, by the player's position at 30; C57AF0 and BC64D0 also test 5, 10 and 20")]
    public byte ConnectedLoadType;

    /// <summary>Map the ground collision leads to; -1 for none.</summary>
    [FieldOffset(0x34)]
    [Source("B3B950 puts it together from the four map numbers of a connect collision, -1 for any other ground")]
    public int ConnectedMapId;

    /// <summary>Map layers of the collision the last warp led to, one bit each. Map pieces that share none of them are marked.</summary>
    [FieldOffset(0x38)]
    [Source("B34D60 copies it from the map part of WarpHit (B317E0); C44350 hides or shows a map piece by whether it shares a bit with its own layers (15497D0)")]
    public int MapLayers;

    /// <summary>The camera of the player.</summary>
    [FieldOffset(0x40)]
    [Source("constructor B29050 stores its argument, MoveMapStep passes its ChrCam (126F9F0); B34190 and B37DB0 ask it to jump to its place at once")]
    public ChrCam* ChrCam;

    /// <summary>Indoor or outdoor sound of the map.</summary>
    [FieldOffset(0x48)]
    [Source("B3B820 stores MapDefaultInfoParam.SoundIndoorType of the player's map")]
    public byte SoundIndoorType;

    /// <summary>Echo used in the map where no sound region sets one.</summary>
    [FieldOffset(0x49)]
    [Source("B3B820 stores MapDefaultInfoParam.ReverbDefaultType of the player's map, FF without a row")]
    public byte ReverbDefaultType;

    /// <summary>The maps are being taken down, so assets and map pieces vanish without a fade.</summary>
    [FieldOffset(0x4A)]
    [Source("destructor B2A1F0 sets it around B833F0, which frees the maps; BE9B90 and C45CE0 refuse to fade while it is set")]
    public bool IsUnloadingMaps;

    /// <summary>Handle of the map point the player is to be moved to once its map is there; the first two numbers are 0 for none.</summary>
    [FieldOffset(0x4C)]
    [Source("B380D0 stores the handle here when the point is not loaded yet (AFA0B0) and clears it otherwise; B345B0 does not check the ground while it is set")]
    public fixed int PendingWarpPoint[3];

    /// <summary>Collision the player stands on; null for none.</summary>
    [FieldOffset(0x98)]
    [Source("B35CB0 stores it; B3B820 and B36570 read the settings of the place from it")]
    public nint GroundCollision;

    /// <summary>Collision that decides what is shown for the next frame; null for none.</summary>
    [FieldOffset(0xA0)]
    [Source("the cutscene manager stores it through B35E20, B36570 uses it once in place of the ground and clears it")]
    public nint DisplayHitOverride;

    /// <summary>Loads map blocks in the background.</summary>
    [FieldOffset(0xA8)]
    [Source("constructor B29050 makes it with B5EE30; B2CC50 works out with it which blocks to load, B34190 calls it when the player is moved")]
    public WorldBackRead* WorldBackRead;

    /// <summary>Collision that decides what is loaded after a warp; null for none.</summary>
    [FieldOffset(0xB0)]
    [Source("B3B950 uses it before the ground, B34D60 stores it for a warp, B34190 and B37DB0 clear it at the next one and B34250 when the collision goes away")]
    public nint WarpHit;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    /// <summary>Pointers to the collisions whose surroundings stay loaded during a cutscene.</summary>
    [FieldOffset(0xC0)]
    [Source("B2C970 adds the collisions a cutscene names")]
    public fixed ulong CutsceneHits[8];

    /// <summary>Places in the block list of the maps that a cutscene needs.</summary>
    [FieldOffset(0x100)]
    [Source("B2C9C0 adds an index here, B2CC50 loads the block with that index; -1 is a free place")]
    public fixed int CutsceneBlocks[2];

    /// <summary>vtable of an embedded CS::CSEzRabbitNoUpdateTask, whose own fields aren't traced</summary>
    [FieldOffset(0x108)]
    public nint EzRabbitNoUpdateTask;

    /// <summary>vtable of an embedded CS::CSEzRabbitTask, whose own fields aren't traced</summary>
    [FieldOffset(0x218)]
    public nint EzRabbitTask;

    /// <summary>Not named yet. Seen: set to a pointer to CS::FieldArea+0.</summary>
    [FieldOffset(0x238)]
    public FieldArea* Unk_238;

    /// <summary>The AI script file all enemies share.</summary>
    [FieldOffset(0x258)]
    [Source("B2CA90 loads aiscript:/aiCommon.luabnd")]
    public nint CommonAiScript;

    /// <summary>Stops the world from being moved back to the origin when the player is far away from it.</summary>
    [FieldOffset(0x280)]
    [Source("B38690 does not start a shift by itself while it is set, B35D70 writes it")]
    public bool IsWorldShiftBlocked;

    /// <summary>A shift of the world waits to be applied.</summary>
    [FieldOffset(0x281)]
    [Source("B38690 sets it with PendingWorldShift, B310C0 applies the shift and clears it")]
    public bool IsWorldShiftPending;

    /// <summary>How far everything in the world is to be moved.</summary>
    [FieldOffset(0x290)]
    [Source("B38690 works it out from the player's position, B310C0 hands it to all managers")]
    public Vector4 PendingWorldShift;

    /// <summary>Distance from the origin at which the world is shifted.</summary>
    [FieldOffset(0x2A0)]
    [Source("B38690 compares the player's position on each axis with it, both ways")]
    public Vector4 WorldShiftLimit;

    /// <summary>Smallest shift on each axis.</summary>
    [FieldOffset(0x2B0)]
    [Source("B38690 makes the shift a whole multiple of it")]
    public Vector4 WorldShiftStep;

    /// <summary>Pointers to the objects that are told about a shift of the world, first group.</summary>
    [FieldOffset(0x2C0)]
    [Source("B34570 adds an object here when its last argument is set, B362C0 removes it")]
    public fixed ulong FirstShiftListeners[32];

    /// <summary>Number of entries in FirstShiftListeners.</summary>
    [FieldOffset(0x3C8)]
    [Source("B3BF90 counts it up, 32 at most")]
    public long FirstShiftListenerCount;

    /// <summary>Pointers to the objects that are told about a shift of the world, second group.</summary>
    [FieldOffset(0x3D0)]
    [Source("B34570 adds an object here when its last argument is not set, B362C0 removes it")]
    public fixed ulong SecondShiftListeners[32];

    /// <summary>Number of entries in SecondShiftListeners.</summary>
    [FieldOffset(0x4D8)]
    [Source("B3BF90 counts it up, 32 at most")]
    public long SecondShiftListenerCount;

    /// <summary>Not named yet. Seen: set to a new object of 8h bytes; passed as rcx to 175C210; passed as rcx to 2921E60.</summary>
    [FieldOffset(0x4E0)]
    public ulong Unk_4E0;

    /// <summary>Display groups of the ground the last warp led to. They are on in one map block in addition to its own.</summary>
    [FieldOffset(0x4E8)]
    [Source("B34D60, in its part 59D8EDC, copies the 32 bytes of groups of the collision the last warp led to; B34EB0 adds them to the groups of the block at ExtraDisplayBlock")]
    public fixed uint ExtraDisplayGroups[8];

    /// <summary>Place in the block list of the block ExtraDisplayGroups belong to; -1 for none.</summary>
    [FieldOffset(0x508)]
    [Source("B34D60, in its part 59D8EDC, copies the block number of the collision the last warp led to; B34EB0 takes the block from it, -1 for none")]
    public int ExtraDisplayBlock;

    /// <summary>Allocator of EventDisplayGroups.</summary>
    [FieldOffset(0x510)]
    [Source("B2C9F0 takes new entries of the list from it")]
    public nint EventDisplayGroupAllocator;

    /// <summary>Linked list of display groups that an event script turned on. Each entry has 256 bits and the block they are for.</summary>
    [FieldOffset(0x518)]
    [Source("an event instruction adds entries (B01650, B01930, B2C9F0), B34EB0 adds the bits to the entry's block, B34D60 removes the entries of the block a warp leads to")]
    public nint EventDisplayGroups;

    /// <summary>Number of entries in the list.</summary>
    [FieldOffset(0x520)]
    [Source("B2C9F0 adds 1 for each new entry")]
    public long EventDisplayGroupCount;

    /// <summary>Moves the background around a base character, set up by event scripts.</summary>
    [FieldOffset(0x528)]
    [Source("constructor B29050 makes it with B23DE0, the instructions of EMEVD 2016 work on it")]
    public BackgroundShift* BackgroundShift;

    /// <summary>The three members after it hold a place that has not been noted yet.</summary>
    [FieldOffset(0x530)]
    [Source("B37DB0 sets it when it moves the player, MoveMapStep (1276920) hands the place on to the save data and clears it")]
    public bool HasPlayerWarped;

    /// <summary>Where the player was moved to.</summary>
    [FieldOffset(0x540)]
    [Source("B37DB0 stores the position it moves the player to")]
    public Vector4 WarpPosition;

    /// <summary>Rotation the player was given there.</summary>
    [FieldOffset(0x550)]
    [Source("B37DB0 stores the rotation it gives the player")]
    public Vector4 WarpRotation;

    /// <summary>Map the player was moved to; -1 for none.</summary>
    [FieldOffset(0x560)]
    [Source("B37DB0 stores the map, 1276920 sets -1 after use")]
    public int WarpMapId;

    /// <summary>Height below which characters die from falling in this mission.</summary>
    [FieldOffset(0x564)]
    [Source("constructor stores MissionParam.fallDeadHeight (15AA820), B317A0 hands it to the characters' physics")]
    public float FallDeadHeight;

    /// <summary>Loading is over and the map is being played.</summary>
    [FieldOffset(0x568)]
    [Source("B34430 sets it at the end of MoveMapStep::STEP_TexStabilizeWait, B34440 clears it when the map is left (1271A30); 747B70 checks the player for a deadly fall only while it is set")]
    public bool IsMapPlaying;

    /// <summary>Place of the player's map block in the list of all blocks.</summary>
    [FieldOffset(0x5A0)]
    [Source("B35CB0 stores the index of the block the ground belongs to (WorldBlockInfo +38 for a connected map)")]
    public int BlockIndex;
}
