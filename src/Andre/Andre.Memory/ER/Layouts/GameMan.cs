using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::GameMan. Game flow state: which map to load, where the player comes back, save requests, and the stored state of the player's own world while they are elsewhere.</summary>
[GameClass("CS::GameMan", Vtable = 0x2A84210, Size = 0xE80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE80)]
public unsafe struct GameMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The current map is ended and the target map is loaded when this is set.</summary>
    [FieldOffset(0x10)]
    [Source("set by the warp and return routine and on load; MoveMapStep ends the current map when set")]
    public bool IsMapMoveRequested;

    /// <summary>Packed ID of the map to load, -1 for none.</summary>
    [FieldOffset(0x14)]
    [Source("written by every warp and respawn; read by InGameStep STEP_MoveMap_Init and Update to pick the map")]
    public int TargetMapId;

    [FieldOffset(0x18)]
    public uint Unk_18;

    /// <summary>Copy of the in-game date and time that is restored after a map load.</summary>
    [FieldOffset(0x20)]
    [Source("filled from WorldAreaTime at warps and saves, put back when the world is set up again")]
    public fixed long SavedWorldTime[2];

    /// <summary>Copy of the weather that is restored after a map load: the map area number, then the weather ID. It is only used when the loaded map is in that area.</summary>
    [FieldOffset(0x30)]
    [Source("filled from WorldAreaWeather, put back when the world is set up; valid when the first is above 0 and the second is not -1")]
    public fixed short SavedWeather[2];

    /// <summary>Entity ID of the start point to spawn at in the map to load, 0 for none.</summary>
    [FieldOffset(0x3C)]
    [Source("point argument of EMEVD Warp Player; read in STEP_MoveMap_Init; reset to 0 on load")]
    public int TargetStartPointId;

    /// <summary>LockCamParam ID an event forces on the free camera, -1 for none.</summary>
    [FieldOffset(0x40)]
    [Source("EMEVD 2008[01] Change Camera, first argument; reset when the map moves")]
    public int EventFreeLockCamId;

    /// <summary>LockCamParam ID an event forces while a target is locked on, -1 for none.</summary>
    [FieldOffset(0x44)]
    [Source("EMEVD 2008[01] Change Camera, second argument; reset when the map moves")]
    public int EventLockedLockCamId;

    /// <summary>LockCamParam ID set by a talk script, -1 for none.</summary>
    [FieldOffset(0x48)]
    [Source("ESD command 138 ChangeCamera; reset when the map moves")]
    public int TalkLockCamId;

    /// <summary>LockCamParam ID the current animation asks for, -1 for none.</summary>
    [FieldOffset(0x4C)]
    [Source("written by a TimeAct event, reset to -1 every frame; read after the event and talk cameras")]
    public int AnimLockCamId;

    /// <summary>LockCamParam ID of the locked-on character, -1 for none.</summary>
    [FieldOffset(0x54)]
    [Source("NpcParam.lockCameraParamId of the locked-on target")]
    public int TargetLockCamId;

    [FieldOffset(0x58)]
    public float Unk_58;

    [FieldOffset(0x64)]
    public float Unk_64;

    [FieldOffset(0x68)]
    public float Unk_68;

    [FieldOffset(0x6C)]
    public byte Unk_6C;

    [FieldOffset(0x6D)]
    public byte Unk_6D;

    /// <summary>Up and down angle the current animation gives the camera, in radians; the largest float value for none.</summary>
    [FieldOffset(0x70)]
    [Source("first angle of a TimeAct camera event, degrees to radians; the camera update uses it as pitch; reset every frame")]
    public float AnimCameraPitch;

    /// <summary>Sideways angle the current animation gives the camera, relative to the player's facing, in radians; the largest float value for none.</summary>
    [FieldOffset(0x74)]
    [Source("second angle of a TimeAct camera event, degrees to radians; the camera update adds it to the player's facing; reset every frame")]
    public float AnimCameraYaw;

    [FieldOffset(0x78)]
    public uint Unk_78;

    /// <summary>How far the animation's camera event has run, 0 to 1.</summary>
    [FieldOffset(0x7C)]
    [Source("written by the TimeAct camera event as the played share of the event")]
    public float AnimCameraProgress;

    [FieldOffset(0x80)]
    public byte Unk_80;

    [FieldOffset(0x81)]
    public byte Unk_81;

    [FieldOffset(0x82)]
    public byte Unk_82;

    [FieldOffset(0x88)]
    public CSRand_forDLRandomGenerator_DLRandomGeneratorXorshift Rand_forDLRandomGenerator_DLRandomGeneratorXorshift;

    [FieldOffset(0xA0)]
    public CSRand_forDLRandomGenerator_DLRandomGeneratorSFMT Rand_forDLRandomGenerator_DLRandomGeneratorSFMT;

    /// <summary>Position the player is placed at after a map load.</summary>
    [FieldOffset(0xAA0)]
    [Source("chosen by the MoveMapStep spawn search; read when the player is created")]
    public Vector4 SpawnPosition;

    /// <summary>Rotation the player is placed with after a map load.</summary>
    [FieldOffset(0xAB0)]
    [Source("chosen by the MoveMapStep spawn search; read when the player is created")]
    public Vector4 SpawnRotation;

    [FieldOffset(0xAC0)]
    [Source("world reload trace")]
    public int SaveSlot;

    [FieldOffset(0xAC4)]
    public byte Unk_AC4;

    /// <summary>Packed ID of the map to enter in the other world.</summary>
    [FieldOffset(0xAC8)]
    [Source("written when a summon or invasion is accepted, from the sign data or the NPC world request")]
    public int JoinMapId;

    /// <summary>Position to arrive at in the other world, relative to the map.</summary>
    [FieldOffset(0xACC)]
    [Source("written with JoinMapId from the summon data; used when JoinPointEntityId is 0")]
    public Vector3 JoinPosition;

    /// <summary>Rotation to arrive with in the other world, in radians.</summary>
    [FieldOffset(0xAE0)]
    [Source("written with JoinPosition; only the Y angle is filled from the summon data")]
    public Vector4 JoinRotation;

    /// <summary>Entity ID of the point to arrive at in the other world, 0 to use the position.</summary>
    [FieldOffset(0xAF0)]
    [Source("written with JoinMapId; 0 for player worlds, a point for NPC worlds")]
    public int JoinPointEntityId;

    [FieldOffset(0xAF8)]
    public uint Unk_AF8;

    [FieldOffset(0xAFC)]
    public byte Unk_AFC;

    /// <summary>Map to go back to when the player returns to their own world, from real or pseudo multiplayer.</summary>
    [FieldOffset(0xB00)]
    [Source("world return state, slot 0; read for the respawn map when the state is stored; EMEVD 2003[77] writes this slot when WorldStateSlot is 0 or 1")]
    public int ReturnMapId;

    /// <summary>Position to go back to in the player's own world.</summary>
    [FieldOffset(0xB04)]
    [Source("world return state, slot 0; also written in the save file")]
    public Vector3 ReturnPosition;

    /// <summary>Rotation to go back to in the player's own world.</summary>
    [FieldOffset(0xB10)]
    [Source("world return state, slot 0; also written in the save file")]
    public Vector4 ReturnRotation;

    /// <summary>Ceremony that was running when the return state was stored.</summary>
    [FieldOffset(0xB20)]
    [Source("copy of the ceremony ID taken with the return state, slot 0")]
    public int ReturnCeremonyId;

    /// <summary>Entity ID of the point to go back to in the player's own world, 0 to use the position.</summary>
    [FieldOffset(0xB24)]
    [Source("world return state, slot 0; EMEVD 2003[77] writes this slot when WorldStateSlot is 0 or 1")]
    public int ReturnPointEntityId;

    /// <summary>True when a return place in the player's own world is stored.</summary>
    [FieldOffset(0xB28)]
    [Source("set when the return state of slot 0 is stored; the respawn code uses it first")]
    public bool HasReturnState;

    [FieldOffset(0xB29)]
    public byte Unk_B29;

    /// <summary>Map to go back to in the other world (WorldStateSlot 1) after a pseudo multiplayer world that was entered from it.</summary>
    [FieldOffset(0xB2C)]
    [Source("world return state, slot 1; EMEVD 2003[77] writes this slot only when WorldStateSlot is 2")]
    public int OtherWorldReturnMapId;

    /// <summary>Position to go back to in the other world after a pseudo multiplayer world that was entered from it.</summary>
    [FieldOffset(0xB30)]
    [Source("world return state, slot 1")]
    public Vector3 OtherWorldReturnPosition;

    /// <summary>Rotation to go back to in the other world after a pseudo multiplayer world that was entered from it.</summary>
    [FieldOffset(0xB40)]
    [Source("world return state, slot 1")]
    public Vector4 OtherWorldReturnRotation;

    /// <summary>Ceremony that was running in the other world when its return state was stored.</summary>
    [FieldOffset(0xB50)]
    [Source("copy of the ceremony ID taken with the return state, slot 1")]
    public int OtherWorldReturnCeremonyId;

    /// <summary>Entity ID of the point to go back to in the other world, 0 to use the position.</summary>
    [FieldOffset(0xB54)]
    [Source("world return state, slot 1; EMEVD 2003[77] writes this slot only when WorldStateSlot is 2")]
    public int OtherWorldReturnPointEntityId;

    /// <summary>True when a return place in the other world is stored.</summary>
    [FieldOffset(0xB58)]
    [Source("set when the return state of slot 1 is stored")]
    public bool HasOtherWorldReturnState;

    [FieldOffset(0xB59)]
    public byte Unk_B59;

    /// <summary>True after a death, until the next map start has refilled auto-replenished items from the storage box.</summary>
    [FieldOffset(0xB5A)]
    [Source("set by the death scripts; the next map start refills the inventory from the storage box for items set to replenish (autoReplenishType)")]
    public bool IsAutoReplenishRequested;

    /// <summary>True when used items are given back at the next map start.</summary>
    [FieldOffset(0xB5B)]
    [Source("set by death and return scripts; the next map start gives back the recorded count minus the current one for each entry of EquipGameData UsedItemRecord, then clears it")]
    public bool IsUsedItemRestoreRequested;

    [FieldOffset(0xB5C)]
    public byte Unk_B5C;

    [FieldOffset(0xB5D)]
    public byte Unk_B5D;

    /// <summary>True when the next spawn uses a point entity instead of a start point.</summary>
    [FieldOffset(0xB5E)]
    [Source("set by the warp and respawn routines when the target is a point entity; written in the save")]
    public bool IsWarpToPoint;

    /// <summary>True when RespawnPointEntityId names a point that exists.</summary>
    [FieldOffset(0xB5F)]
    [Source("set when the respawn point entity is found in its map; written in the save")]
    public bool HasRespawnPoint;

    /// <summary>Entity ID of the point the player respawns at.</summary>
    [FieldOffset(0xB60)]
    [Source("ESD 101 Update Player Respawn Point and the bonfire warp; written in the save")]
    public int RespawnPointEntityId;

    /// <summary>Entity ID of the point for the next spawn only, 0 for none.</summary>
    [FieldOffset(0xB64)]
    [Source("EMEVD Warp Player and cutscene warps; used once in place of the respawn point, then cleared; written in the save")]
    public int WarpPointEntityId;

    /// <summary>Entity ID of the start point to spawn at, 0 for none.</summary>
    [FieldOffset(0xB68)]
    [Source("set by respawn and warp routines, used by the spawn search when not 0; written in the save")]
    public int StartPointEntityId;

    /// <summary>Entity ID of the grace that was last rested at or warped to.</summary>
    [FieldOffset(0xB6C)]
    [Source("set by ESD 101 and by the bonfire warp; read by the world map menu")]
    public int LastGraceEntityId;

    [FieldOffset(0xB70)]
    public byte Unk_B70;

    /// <summary>Which arrangement of the map is used: 0 normal, 1 alternate, 255 none.</summary>
    [FieldOffset(0xB71)]
    [Source("Draw Groups analysis: 1 selects the alternate parts, never written by the retail game")]
    public byte AlternateWorldState;

    /// <summary>Saves the character slot when set.</summary>
    [FieldOffset(0xB72)]
    [Source("EMEVD 2000[05] Save Request and the autosave timer set it; cleared when the save starts")]
    public bool IsSaveRequested;

    /// <summary>Saves the data shared by all slots (profile and options) when set; the character is saved along with it.</summary>
    [FieldOffset(0xB73)]
    [Source("set by options, menu and penalty code with its own timer; the save it starts writes the shared data and the character")]
    public bool IsProfileSaveRequested;

    [FieldOffset(0xB75)]
    public byte Unk_B75;

    [FieldOffset(0xB78)]
    [Source("world reload trace: a slot here makes the game load it")]
    public int LoadRequestSlot;

    [FieldOffset(0xB7C)]
    public byte Unk_B7C;

    [FieldOffset(0xB7D)]
    public byte Unk_B7D;

    /// <summary>State of the running save or load job: 0 idle, 1 saving, 2 reading a save, 3 save read and waiting to be applied, 4 and 7 other load jobs.</summary>
    [FieldOffset(0xB80)]
    [Source("save and load step code compares and sets each value")]
    public int SaveLoadState;

    /// <summary>System time of the last character save.</summary>
    [FieldOffset(0xB88)]
    [Source("compared with the clock before an autosave is requested")]
    public fixed long LastSaveTime[2];

    /// <summary>System time of the last save of the shared data.</summary>
    [FieldOffset(0xB98)]
    [Source("compared with the clock before a profile save is requested")]
    public fixed long LastProfileSaveTime[2];

    [FieldOffset(0xBB8)]
    public byte Unk_BB8;

    [FieldOffset(0xBBC)]
    public uint Unk_BBC;

    /// <summary>Number of saves finished since the game started.</summary>
    [FieldOffset(0xBC0)]
    [Source("counted up when a save job ends; waited on by code that needs a finished save")]
    public uint SavesCompleted;

    /// <summary>Progress of the save made before leaving the game: 0 none, 1 requested, 2 saving, 3 ready to leave.</summary>
    [FieldOffset(0xBC4)]
    [Source("1 when leaving the game is requested, 2 when the save job starts, 3 when that job is over; the quit menu waits for 3")]
    public int QuitSaveState;

    /// <summary>True while the game is in online mode, false in offline mode.</summary>
    [FieldOffset(0xBC8)]
    [Source("compared by the EMEVD online mode condition (EcTestIsOnlineMode); CSNetworkFlowStep STEP_OfflineMode sets 1 when it goes on to log in, 0 when it stays offline")]
    public bool IsOnlineMode;

    /// <summary>Whose world is loaded: 0 the player's own, 1 another world (multiplayer or pseudo multiplayer), 2 a pseudo multiplayer world entered from within another world.</summary>
    [FieldOffset(0xBCA)]
    [Source("index of every world state pair; saves write the stored own world when it is not 0")]
    public byte WorldStateSlot;

    [FieldOffset(0xBCB)]
    public byte Unk_BCB;

    /// <summary>True when the capital is in its ashen state.</summary>
    [FieldOffset(0xBCD)]
    [Source("refreshed from event flag 301 when a map loads; read by weather and ash code")]
    public bool IsAshenCapital;

    [FieldOffset(0xBCE)]
    public byte Unk_BCE;

    [FieldOffset(0xBE8)]
    public ulong Unk_BE8;

    /// <summary>ID of the running ceremony (CeremonyParam), 0 for none.</summary>
    [FieldOffset(0xBF0)]
    [Source("EMEVD ceremony condition compares it; set in STEP_MoveMap_Init")]
    public int CeremonyId;

    /// <summary>Tells the event scripts that a warp or area reload started by an event has ended.</summary>
    [FieldOffset(0xBF4)]
    [Source("set by the cutscene warp and by EMEVD 2003[70] Trigger Area Reload; handed to the event scripts once, then cleared")]
    public bool IsEventWarpFinished;

    /// <summary>False hides the text on the loading screen.</summary>
    [FieldOffset(0xBF5)]
    [Source("EMEVD 2003[80]")]
    public bool ShowLoadingScreenText;

    /// <summary>True turns off the New Game Plus correction of enemies.</summary>
    [FieldOffset(0xBF6)]
    [Source("the ClearCountCorrectParam reads are skipped when set; refreshed from event flag 70 every frame")]
    public bool IsClearCountCorrectDisabled;

    /// <summary>Position the character is loaded at, relative to the map in SavedPositionMapId.</summary>
    [FieldOffset(0xC00)]
    [Source("written regularly while the player is alive and PlayRegionParam allows it; stored in the save file")]
    public Vector3 SavedPosition;

    /// <summary>Packed ID of the map SavedPosition is relative to.</summary>
    [FieldOffset(0xC0C)]
    [Source("written and saved with SavedPosition")]
    public int SavedPositionMapId;

    /// <summary>Rotation the character is loaded with.</summary>
    [FieldOffset(0xC10)]
    [Source("written and saved with SavedPosition")]
    public Vector4 SavedRotation;

    /// <summary>True when SavedPosition can be used.</summary>
    [FieldOffset(0xC20)]
    [Source("set when SavedPosition is written; stored in the save file")]
    public bool HasSavedPosition;

    /// <summary>Packed ID of the map the character was last saved in.</summary>
    [FieldOffset(0xC30)]
    [Source("written with SavedPosition; stored in the save header")]
    public int SavedMapId;

    [FieldOffset(0xC34)]
    public byte Unk_C34;

    /// <summary>True once an ending has started.</summary>
    [FieldOffset(0xC35)]
    [Source("set by MoveMapStep _CheckEndingRequest; stops the position being saved")]
    public bool IsEndingRunning;

    /// <summary>Position of the player when it was last recorded, in world (physics) coordinates, not relative to the map.</summary>
    [FieldOffset(0xC40)]
    [Source("written with SavedPosition while PlayRegionParam allows it; used by EMEVD 2003[70] Trigger Area Reload")]
    public Vector4 LastSafePosition;

    /// <summary>Rotation of the player when it was last recorded.</summary>
    [FieldOffset(0xC50)]
    [Source("written with LastSafePosition")]
    public Vector4 LastSafeRotation;

    /// <summary>Text ID of the place name to show after the load, 0 for none.</summary>
    [FieldOffset(0xC60)]
    [Source("EMEVD 2003[14] Warp Player, last argument; handed to the HUD when it is created")]
    public int AreaNameTextId;

    [FieldOffset(0xC68)]
    [Source("constructed with the update function of this class")]
    public CSEzUpdateTask_CSEzTask UpdateTask;

    /// <summary>Position of the stored return point, relative to the target map.</summary>
    [FieldOffset(0xC90)]
    [Source("written by EMEVD 2003[70] Trigger Area Reload and when leaving a host's world; read by the spawn search")]
    public Vector4 ReturnPointPosition;

    /// <summary>Rotation of the stored return point.</summary>
    [FieldOffset(0xCA0)]
    [Source("written with ReturnPointPosition")]
    public Vector4 ReturnPointRotation;

    /// <summary>True when a return point is stored.</summary>
    [FieldOffset(0xCB0)]
    [Source("set when the return point is written, cleared on load")]
    public bool HasReturnPoint;

    [FieldOffset(0xCB4)]
    public byte Unk_CB4;

    /// <summary>Size in bytes of OtherWorldCharacterState.</summary>
    [FieldOffset(0xCB8)]
    [Source("size of the WorldChrMan state stored for slot 1")]
    public int OtherWorldCharacterStateSize;

    /// <summary>Stored characters of the other world (WorldStateSlot 1), kept while a pseudo multiplayer world entered from it is loaded.</summary>
    [FieldOffset(0xCC0)]
    [Source("WorldChrMan state stored for slot 1")]
    public nint OtherWorldCharacterState;

    /// <summary>Size in bytes of CharacterState.</summary>
    [FieldOffset(0xCC8)]
    [Source("size of the WorldChrMan state stored for slot 0")]
    public int CharacterStateSize;

    /// <summary>Stored characters of the player's own world, kept while they are in another world.</summary>
    [FieldOffset(0xCD0)]
    [Source("WorldChrMan state stored for slot 0; written to the save")]
    public nint CharacterState;

    /// <summary>Size in bytes of OtherWorldAssetState.</summary>
    [FieldOffset(0xCD8)]
    [Source("size of the CSWorldGeomMan state stored for slot 1")]
    public int OtherWorldAssetStateSize;

    /// <summary>Stored assets of the other world, kept while a pseudo multiplayer world entered from it is loaded.</summary>
    [FieldOffset(0xCE0)]
    [Source("CSWorldGeomMan state stored for slot 1")]
    public nint OtherWorldAssetState;

    /// <summary>Size in bytes of AssetState.</summary>
    [FieldOffset(0xCE8)]
    [Source("size of the CSWorldGeomMan state stored for slot 0")]
    public int AssetStateSize;

    /// <summary>Stored assets of the player's own world.</summary>
    [FieldOffset(0xCF0)]
    [Source("CSWorldGeomMan state stored for slot 0; written to the save")]
    public nint AssetState;

    [FieldOffset(0xCF8)]
    public uint Unk_CF8;

    [FieldOffset(0xD00)]
    public ulong Unk_D00;

    [FieldOffset(0xD08)]
    public uint Unk_D08;

    [FieldOffset(0xD10)]
    public ulong Unk_D10;

    [FieldOffset(0xD18)]
    public uint Unk_D18;

    [FieldOffset(0xD20)]
    public ulong Unk_D20;

    /// <summary>Size in bytes of OtherWorldGraceState.</summary>
    [FieldOffset(0xD28)]
    [Source("size of the CSNetBonfireDb state stored for slot 1")]
    public int OtherWorldGraceStateSize;

    /// <summary>Stored graces of the other world, kept while a pseudo multiplayer world entered from it is loaded.</summary>
    [FieldOffset(0xD30)]
    [Source("CSNetBonfireDb state stored for slot 1")]
    public nint OtherWorldGraceState;

    /// <summary>Size in bytes of GraceState.</summary>
    [FieldOffset(0xD38)]
    [Source("size of the CSNetBonfireDb state stored for slot 0")]
    public int GraceStateSize;

    /// <summary>Stored graces of the player's own world.</summary>
    [FieldOffset(0xD40)]
    [Source("CSNetBonfireDb state stored for slot 0")]
    public nint GraceState;

    /// <summary>Size in bytes of OtherWorldFieldState.</summary>
    [FieldOffset(0xD48)]
    [Source("size of the field area state stored for slot 1")]
    public int OtherWorldFieldStateSize;

    /// <summary>Stored field area state of the other world, kept while a pseudo multiplayer world entered from it is loaded.</summary>
    [FieldOffset(0xD50)]
    [Source("field area state stored for slot 1")]
    public nint OtherWorldFieldState;

    /// <summary>Size in bytes of FieldState.</summary>
    [FieldOffset(0xD58)]
    [Source("size of the field area state stored for slot 0")]
    public int FieldStateSize;

    /// <summary>Stored field area state of the player's own world.</summary>
    [FieldOffset(0xD60)]
    [Source("field area state stored for slot 0; written to the save")]
    public nint FieldState;

    [FieldOffset(0xD70)]
    public ulong Unk_D70;

    /// <summary>One byte per checked part of the loaded player data (level, stats, runes, equipment...): 1 when it matches the save.</summary>
    [FieldOffset(0xD78)]
    [Source("each is the comparison of one check value in the save with the loaded player data")]
    public fixed byte SaveCheckResults[10];

    /// <summary>Role to enter another world with, a negative number, 0 for none.</summary>
    [FieldOffset(0xD84)]
    [Source("negative role number of the accepted sign or invasion; mapped to the join type and the character type")]
    public int JoinRoleId;

    /// <summary>Kind of join (summon, invader...) used for the next world.</summary>
    [FieldOffset(0xD88)]
    [Source("result of mapping JoinRoleId; copied to the player's data when the map starts")]
    public byte JoinType;

    [FieldOffset(0xD89)]
    public byte Unk_D89;

    /// <summary>Points to a CS::PartyMemberInfo</summary>
    [FieldOffset(0xD90)]
    [Source("class name of the object created here")]
    public nint PartyMemberInfo;

    /// <summary>Points gathered towards a refill of both flasks, 10000 is certain.</summary>
    [FieldOffset(0xD98)]
    [Source("679270 adds the NpcParam lottery value of each kill and rolls against 10000; success clears all three counters")]
    public ushort BothFlaskRecoveryPoints;

    /// <summary>Points gathered towards a refill of the Crimson flask, 10000 is certain.</summary>
    [FieldOffset(0xD9A)]
    [Source("679270 does the same after the roll for both failed; success clears this and the counter for both")]
    public ushort HpFlaskRecoveryPoints;

    /// <summary>Points gathered towards a refill of the Cerulean flask, 10000 is certain.</summary>
    [FieldOffset(0xD9C)]
    [Source("679270 does the same after the roll for HP failed; success clears this and the counter for both")]
    public ushort FpFlaskRecoveryPoints;

    [FieldOffset(0xDAC)]
    public byte Unk_DAC;

    [FieldOffset(0xDAD)]
    public byte Unk_DAD;

    [FieldOffset(0xDAE)]
    public byte Unk_DAE;

    [FieldOffset(0xDB1)]
    public byte Unk_DB1;

    [FieldOffset(0xDB4)]
    public byte Unk_DB4;

    [FieldOffset(0xDB5)]
    public byte Unk_DB5;

    [FieldOffset(0xDB6)]
    public byte Unk_DB6;

    [FieldOffset(0xDB7)]
    public byte Unk_DB7;

    [FieldOffset(0xDB8)]
    public byte Unk_DB8;

    [FieldOffset(0xDB9)]
    public byte Unk_DB9;

    [FieldOffset(0xDBB)]
    public byte Unk_DBB;

    [FieldOffset(0xDC0)]
    public GameMan_DC0* Unk_DC0;

    [FieldOffset(0xDD0)]
    public FD4FilePathBase_tag_FD4_FILEPATH_BASE_DLSTRING FD4FilePathBase_tag_FD4_FILEPATH_BASE_DLSTRING;

    [FieldOffset(0xE08)]
    public byte Unk_E08;

    [FieldOffset(0xE30)]
    public ulong Unk_E30;

    [FieldOffset(0xE38)]
    public ulong Unk_E38;

    [FieldOffset(0xE50)]
    public ulong Unk_E50;

    /// <summary>Map to respawn in when nothing else is stored, -1 for the current map.</summary>
    [FieldOffset(0xE58)]
    [Source("written by MoveMapListStep; the respawn code uses it in place of the current map when there is no return state or respawn point and it is not -1")]
    public int RespawnMapId;

    [FieldOffset(0xE5C)]
    public byte Unk_E5C;

    /// <summary>vtable of an embedded CS::TWorldShiftMessageListenerProxy&lt;CS::GameMan&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xE60)]
    public nint TWorldShiftMessageListenerProxy_GameMan;

    [FieldOffset(0xE68)]
    public GameMan* Unk_E68;

    [FieldOffset(0xE70)]
    public byte Unk_E70;
}
