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

    /// <summary>Not named yet. Seen: copied to another object.</summary>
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

    /// <summary>Camera distance an animation asks for, less than 0 for none.</summary>
    [FieldOffset(0x58)]
    [Source("written by a TimeAct camera event (427890); the follow camera 3B7570 uses it as the target of its distance value, less than 0 for none")]
    public float AnimCameraDistance;

    /// <summary>How fast the camera distance changes.</summary>
    [FieldOffset(0x5C)]
    [Source("same event with mode 0; 3B7570 uses it as the blend factor")]
    public float AnimCameraDistanceSpeed;

    /// <summary>Share of the camera distance change that is done.</summary>
    [FieldOffset(0x60)]
    [Source("same event with mode 1 stores the played share of the event, 0 to 1")]
    public float AnimCameraDistanceProgress;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x64)]
    public float Unk_64;

    /// <summary>Blend factor for the camera distance given by an animation.</summary>
    [FieldOffset(0x68)]
    [Source("same event, last number; 3B7570 uses it instead of its own blend factor when above 0")]
    public float AnimCameraBlendSpeed;

    /// <summary>Not named yet. Seen: set to argument r8; set to 100h.</summary>
    [FieldOffset(0x6C)]
    public byte Unk_6C;

    /// <summary>Not named yet. Seen: returned by 67AE3E; set to argument r8; set to argument r9.</summary>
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

    /// <summary>Way the camera turns to the angle of an animation: 0 off, the others choose the direction.</summary>
    [FieldOffset(0x78)]
    [Source("written by the TimeAct camera event 4277C0, 1 to 3; 679E90 returns false for 0, 3B6B80 picks the turn direction by it")]
    public int AnimCameraTurnMode;

    /// <summary>How far the animation's camera event has run, 0 to 1.</summary>
    [FieldOffset(0x7C)]
    [Source("written by the TimeAct camera event as the played share of the event")]
    public float AnimCameraProgress;

    /// <summary>Not named yet. Seen: copied to another object; set to 0.</summary>
    [FieldOffset(0x80)]
    public byte Unk_80;

    /// <summary>The pitch angle of the animation's camera event is used.</summary>
    [FieldOffset(0x81)]
    [Source("written by 4277C0 next to AnimCameraPitch")]
    public bool UseAnimCameraPitch;

    /// <summary>The yaw angle of the animation's camera event is used.</summary>
    [FieldOffset(0x82)]
    [Source("written by 4277C0 next to AnimCameraYaw; 3B6B80 turns the camera when set")]
    public bool UseAnimCameraYaw;

    /// <summary>Random number generator for general use.</summary>
    [FieldOffset(0x88)]
    [Source("vtable of an embedded CS::CSRandXorshift, whose own fields aren't traced")]
    public nint Random;

    /// <summary>Random number generator for the flask charges after a fight.</summary>
    [FieldOffset(0xA0)]
    [Source("vtable of an embedded CS::CSRandSfmt, whose own fields aren't traced")]
    public nint FlaskRandom;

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

    /// <summary>Not named yet. Seen: returned by 67B25E; set to 0; set to 1.</summary>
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

    /// <summary>Ceremony of the world the player joins, -1 for none.</summary>
    [FieldOffset(0xAF4)]
    [Source("9FC780 stores it when an NPC world is invaded, signs store -1 (6FC820)")]
    public int JoinCeremonyId;

    /// <summary>Number of the file list to load for the world the player joins, -1 for none.</summary>
    [FieldOffset(0xAF8)]
    [Source("6FC820 stores it from the sign data; STEP_MsbLoad AFA6E0 builds the file list name e%06d/i%010d with it")]
    public int JoinFileListNumber;

    /// <summary>Not named yet. Seen: returned by 67B450; set to argument rcx; asked for through 67B450 by AFA6E0 step "MoveMapStep::STEP_MsbLoad".</summary>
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

    /// <summary>What was stored for the first kind of world trip is given back at the next spawn.</summary>
    [FieldOffset(0xB29)]
    [Source("AFD940 gives the state kept for the world trip back while it is set and clears it (67B460, 67C150)")]
    public bool IsReturnRestoreRequested;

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

    /// <summary>Same for the second kind of world trip.</summary>
    [FieldOffset(0xB59)]
    [Source("same with slot 1; the event script sets it (5957E4)")]
    public bool IsOtherWorldRestoreRequested;

    /// <summary>True after a death, until the next map start has refilled auto-replenished items from the storage box.</summary>
    [FieldOffset(0xB5A)]
    [Source("set by the death scripts; the next map start refills the inventory from the storage box for items set to replenish (autoReplenishType)")]
    public bool IsAutoReplenishRequested;

    /// <summary>True when used items are given back at the next map start.</summary>
    [FieldOffset(0xB5B)]
    [Source("set by death and return scripts; the next map start gives back the recorded count minus the current one for each entry of EquipGameData UsedItemRecord, then clears it")]
    public bool IsUsedItemRestoreRequested;

    /// <summary>Not named yet. Seen: returned by 67B440; passed as xmm0 to 67B260; tested for 0.</summary>
    [FieldOffset(0xB5C)]
    public byte Unk_B5C;

    /// <summary>Not named yet. Seen: returned by A5FA10; returned by 67B2C0; passed as xmm0 to 593090.</summary>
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

    /// <summary>An NPC helper took part in the fight.</summary>
    [FieldOffset(0xB70)]
    [Source("5746F0 sets it when at least one NPC helper is in the world; 653C80 then uses the group rate for the soul reward; 595A50 clears it")]
    public bool HasNpcHelperJoined;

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

    /// <summary>Set once a map has loaded, cleared when the game is left through the menu. Saved in the profile, so that the title screen can tell that the game was not left properly.</summary>
    [FieldOffset(0xB75)]
    [Source("STEP_HorseWait sets it at the end of the map load (67B610), the quit request 67B6A0 clears it; the profile save writes it (67CC40, 2583E0) and the title job 82BBF0 takes another branch when the loaded value is set")]
    public bool IsPlayInProgress;

    [FieldOffset(0xB78)]
    [Source("world reload trace: a slot here makes the game load it")]
    public int LoadRequestSlot;

    /// <summary>The ending was reached and the credits are to run.</summary>
    [FieldOffset(0xB7C)]
    [Source("_CheckEndingRequest AFB7E0 sets it when one of the ending flags 20 to 24 is on; the title step B0E9B0 reads and clears it")]
    public bool IsEndFlowRequested;

    /// <summary>The next journey is to start.</summary>
    [FieldOffset(0xB7D)]
    [Source("_CheckEndingRequest AFB7E0 sets it from its last event flag; the title step B0E9B0 reads and clears it")]
    public bool IsNextJourneyRequested;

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

    /// <summary>System time of the last load request of the third kind.</summary>
    [FieldOffset(0xBA8)]
    [Source("inferred: 67C330 stores the clock next to the other two save times, 67F450 clears it")]
    public fixed long LastLoadCheckTime[2];

    /// <summary>A running save still has to be counted in SavesCompleted.</summary>
    [FieldOffset(0xBB8)]
    [Source("67CA50 sets it when a save starts; 67A7B0 and 67A810 then add one to SavesCompleted and clear it")]
    public bool IsSaveCountPending;

    /// <summary>Number of the next save that has not started yet. When SavesCompleted reaches it, everything done up to now is saved.</summary>
    [FieldOffset(0xBBC)]
    [Source("starts at 1; 67CA50 and 67CC40 raise it when a save starts whose number (SavesCompleted plus 1) is the same; 67A5F0 gives it to a dropped item, which 67B3A0 lets appear once SavesCompleted has reached it")]
    public int NextSaveNumber;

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

    /// <summary>Not named yet. Seen: returned by 67B070; returned by CFEAF0; returned by CF11F0.</summary>
    [FieldOffset(0xBCB)]
    public byte Unk_BCB;

    /// <summary>The two world state flags have been read.</summary>
    [FieldOffset(0xBCC)]
    [Source("67C1C0 sets it after reading event flags 301 and 302")]
    public bool AreDisasterFlagsReady;

    /// <summary>True when the capital is in its ashen state.</summary>
    [FieldOffset(0xBCD)]
    [Source("refreshed from event flag 301 when a map loads; read by weather and ash code")]
    public bool IsAshenCapital;

    /// <summary>Value of event flag 302 when the map was loaded.</summary>
    [FieldOffset(0xBCE)]
    [Source("67C1C0 stores event flag 302; the map part replacement D2F470 uses it when its row asks for flag 302")]
    public bool IsEventFlag302On;

    /// <summary>Not named yet. Seen: is an index into a table; points to a table of 1-byte steps (UInt16); inc.</summary>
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

    /// <summary>The next spawn continues a loaded save.</summary>
    [FieldOffset(0xC34)]
    [Source("inferred: random slots, respawn and full heal (257DE0, 65A7C0, AFD940) skip their work while it is set, STEP_HorseWait clears it")]
    public bool IsSpawnFromSave;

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

    /// <summary>The player has entered another area and the list of last positions is to start over.</summary>
    [FieldOffset(0xCB4)]
    [Source("627100, run when the player enters another area, sets it; the position record B03060 then empties its list (AF5D80) and clears it")]
    public bool HasEnteredArea;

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

    /// <summary>Size in bytes of FieldAssetState.</summary>
    [FieldOffset(0xCF8)]
    [Source("67A1A0 gives it out with FieldAssetState")]
    public int FieldAssetStateSize;

    /// <summary>Second stored block of asset state, kept for the running world.</summary>
    [FieldOffset(0xD00)]
    [Source("67A1A0; 679980 frees it")]
    public nint FieldAssetState;

    /// <summary>Not named yet. Seen: compared with 0; copied to another object; set to 0.</summary>
    [FieldOffset(0xD08)]
    public uint Unk_D08;

    /// <summary>Not named yet. Seen: returned by 67A094; set to 0.</summary>
    [FieldOffset(0xD10)]
    public ulong Unk_D10;

    /// <summary>Not named yet. Seen: compared with 0; copied to another object; set to 0.</summary>
    [FieldOffset(0xD18)]
    public uint Unk_D18;

    /// <summary>Not named yet. Seen: returned by 67A094; tested for 0; set to 0.</summary>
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

    /// <summary>Size in bytes of InitialSaveData.</summary>
    [FieldOffset(0xD68)]
    [Source("67F450 stores it with InitialSaveData")]
    public int InitialSaveDataSize;

    /// <summary>Copy of the state a new game starts with.</summary>
    [FieldOffset(0xD70)]
    [Source("67F450 writes the fresh state in the save format once and loads it again at every return to the title")]
    public nint InitialSaveData;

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

    /// <summary>The player joins in a way that adjusts the levels of players who are too far apart.</summary>
    [FieldOffset(0xD89)]
    [Source("6FC820 stores it from the sign data (67BD90); 4ABB30 then applies the level adjustment, CA6890 sends it")]
    public bool IsLevelSyncJoin;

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

    /// <summary>Test switch: maps load without characters.</summary>
    [FieldOffset(0xDAC)]
    [Source("67A290; 517B40 doesn't put the characters of a map in place while it is set; no code sets it")]
    public bool DisableNpcLoad;

    /// <summary>Test switch: maps load without event scripts.</summary>
    [FieldOffset(0xDAD)]
    [Source("67A2E0; the event script loader CSEmkSystem 587D60 to 589300 returns while it is set; no code sets it")]
    public bool DisableEvents;

    /// <summary>Test switch: maps load without their parts.</summary>
    [FieldOffset(0xDAE)]
    [Source("67A380; the map block load 72C9B0 skips its work while it is set; no code sets it")]
    public bool DisableMapParts;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xDB1)]
    public byte Unk_DB1;

    /// <summary>Test switch: the maps load in a reduced form, without characters, events and assets.</summary>
    [FieldOffset(0xDB4)]
    [Source("all five test functions 67A290 to 67A3A0 also test it, and assets skip their extras (6BAB80, 6C2B40)")]
    public bool UseReducedMapLoad;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xDB5)]
    public byte Unk_DB5;

    /// <summary>Not named yet. Seen: compared with 0; returned by 67A3C8; set to 0.</summary>
    [FieldOffset(0xDB6)]
    public byte Unk_DB6;

    /// <summary>Not named yet. Seen: set to the result of 594C0DB; returned by 67A3C8.</summary>
    [FieldOffset(0xDB7)]
    public byte Unk_DB7;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xDB8)]
    public byte Unk_DB8;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xDB9)]
    public byte Unk_DB9;

    /// <summary>Not named yet. Seen: returned by 67A3C8.</summary>
    [FieldOffset(0xDBB)]
    public byte Unk_DBB;

    /// <summary>Not named yet. Seen: set to the result of 555E40; compared with 0; passed as rcx to E1D770.</summary>
    [FieldOffset(0xDC0)]
    public GameMan_DC0* Unk_DC0;

    /// <summary>Path of a test save. Empty in the retail game.</summary>
    [FieldOffset(0xDD0)]
    [Source("constructor 6771A0; 67C500, 67A480 and 67C400 skip reading the save while its text isn't empty")]
    public FD4FilePathBase_tag_FD4_FILEPATH_BASE_DLSTRING TestSavePath;

    /// <summary>Not named yet. Seen: and F8h; set to 0.</summary>
    [FieldOffset(0xE08)]
    public byte Unk_E08;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0xE30)]
    public ulong Unk_E30;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0xE38)]
    public ulong Unk_E38;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xE50)]
    public ulong Unk_E50;

    /// <summary>Map to respawn in when nothing else is stored, -1 for the current map.</summary>
    [FieldOffset(0xE58)]
    [Source("written by MoveMapListStep; the respawn code uses it in place of the current map when there is no return state or respawn point and it is not -1")]
    public int RespawnMapId;

    /// <summary>How the spawn place of a map from the list is chosen.</summary>
    [FieldOffset(0xE5C)]
    [Source("MoveMapListStep AF1EE0 stores the number of the chosen map entry, 6 for none; the spawn AFE740 passes it on")]
    public byte MapStartType;

    /// <summary>vtable of an embedded CS::TWorldShiftMessageListenerProxy&lt;CS::GameMan&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xE60)]
    public nint TWorldShiftMessageListenerProxy_GameMan;

    /// <summary>Not named yet. Seen: set to a pointer to CS::GameMan+0.</summary>
    [FieldOffset(0xE68)]
    public GameMan* Unk_E68;

    /// <summary>An empty character name was replaced and the player is still to be told.</summary>
    [FieldOffset(0xE70)]
    [Source("679D50 gives the player a default name and sets it, STEP_BeginInit AF6910 then shows a message and clears it")]
    public bool WasNameReplaced;
}
