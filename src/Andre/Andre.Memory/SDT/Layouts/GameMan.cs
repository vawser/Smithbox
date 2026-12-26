using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::GameMan. Game flow state: which map to load, where the player comes back, save requests, camera wishes of animations, and debug switches.</summary>
[GameClass("NS_SPRJ::GameMan", Vtable = 0x29DDA78, Size = 0xEA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xEA0)]
public unsafe struct GameMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The current map is ended and the target map is loaded when this is set.</summary>
    [FieldOffset(0x10)]
    [Source("set by the warp and return routine 6D7070 and on load 8333B0; the map move step A71190 ends the current map when set")]
    public bool IsMapMoveRequested;

    /// <summary>Packed ID of the map to load, -1 for none.</summary>
    [FieldOffset(0x14)]
    [Source("written by the warp routines 68E7F0, 68E870 and 68D740; read by A656B0 to pick the map")]
    public int TargetMapId;

    /// <summary>Map block given with a warp to an idol, -1 for none. Seems unused.</summary>
    [FieldOffset(0x18)]
    [Source("68E870 stores the map found for the second argument of WarpNextStage_Bonfire (832BD0), A65BE0 resets it to -1; nothing was found that reads it")]
    public int TargetBlockMapId;

    /// <summary>Entity ID of the start point to appear at in the map to load, -1 for none.</summary>
    [FieldOffset(0x1C)]
    [Source("third argument of Lua WarpNextStage 68E7F0; A656B0 hands it to the map move step with the map and resets it")]
    public int TargetStartPointId;

    /// <summary>Entity ID of the point to appear at after a cutscene warp or a warp to a Reflection of Strength, -1 for none.</summary>
    [FieldOffset(0x20)]
    [Source("EBA2C0 stores the point of a cutscene warp and 68E870 RematchWarpParam.WarpPointId; A656B0 uses it before TargetStartPointId")]
    public int TargetPointId;

    /// <summary>Shows the loading screen of the newer event warp instruction at the next map change. The warp itself doesn't depend on it.</summary>
    [FieldOffset(0x24)]
    [Source("904EF0 sets it after the warp of EMEVD 2003[93], Warp Player (New); A71190 then picks loading screen 0 (8C6D50) and clears it")]
    public bool UseEventWarpLoadingScreen;

    /// <summary>LockCamParam ID an event forces on the camera, -1 for none.</summary>
    [FieldOffset(0x28)]
    [Source("Lua SetCamModeParamTargetId 832B00; read by the camera update 73C260")]
    public int EventCamParamId;

    /// <summary>LockCamParam ID an event forces while a target is locked on, -1 for none.</summary>
    [FieldOffset(0x2C)]
    [Source("Lua SetCamModeParamTargetIdForBossLock 832B10; 73C260 reads it only while a target is locked on")]
    public int EventBossCamParamId;

    /// <summary>LockCamParam ID the current animation asks for, -1 for none.</summary>
    [FieldOffset(0x30)]
    [Source("animation event B513F0; -1 again each frame in 838B50; 73C260 reads it after the event cameras")]
    public int AnimCamParamId;

    /// <summary>LockCamParam ID of the locked-on character, -1 for none.</summary>
    [FieldOffset(0x34)]
    [Source("9C5FE0 writes it for the locked target; 73C260 reads it last")]
    public int TargetCamParamId;

    /// <summary>Not used in this game.</summary>
    [FieldOffset(0x38)]
    [Source("73C260 copies it into the camera when it is not negative; 838B50 sets -1 each frame, no other writer")]
    public int AnimCamParamResetId;

    /// <summary>Dummy poly the current animation makes the camera look at, -1 for none.</summary>
    [FieldOffset(0x3C)]
    [Source("animation event B517A0; 73C260 finds this dummy point on the character and turns the camera to it")]
    public int AnimCameraLookDummyPolyId;

    /// <summary>How fast the camera turns to the dummy poly, 0 to 1.</summary>
    [FieldOffset(0x40)]
    [Source("second value of animation event B517A0; 73C260 uses it as turn share, at most 1")]
    public float AnimCameraLookRate;

    /// <summary>Seconds the release speed stays in use after the camera has looked at a dummy poly.</summary>
    [FieldOffset(0x44)]
    [Source("third value of animation event B517A0; 838B50 counts it down")]
    public float AnimCameraLookReleaseTime;

    /// <summary>How fast the camera turns back afterwards, 0 to 1.</summary>
    [FieldOffset(0x48)]
    [Source("fourth value of animation event B517A0; 73C260 uses it when no dummy poly is set")]
    public float AnimCameraLookReleaseRate;

    /// <summary>Lowest up and down angle the current animation allows the camera, in radians.</summary>
    [FieldOffset(0x4C)]
    [Source("animation event B517A0 converts it to radians; 742230 uses it in place of LockCamParam rotRangeMinX")]
    public float AnimCameraMinPitch;

    /// <summary>Highest up and down angle the current animation allows the camera, in radians.</summary>
    [FieldOffset(0x50)]
    [Source("written with AnimCameraMinPitch; 742230 uses it as the other end")]
    public float AnimCameraMaxPitch;

    /// <summary>Lower end of the sideways angle the current animation allows the camera, in radians.</summary>
    [FieldOffset(0x54)]
    [Source("written with AnimCameraMinPitch by B517A0; 742230 adds it to the direction of the character or of the look dummy poly; -pi to pi there means no sideways limit")]
    public float AnimCameraMinYaw;

    /// <summary>Upper end of the sideways angle the current animation allows the camera, in radians.</summary>
    [FieldOffset(0x58)]
    [Source("written with AnimCameraMinPitch by B517A0; 742230 adds it to the same direction as AnimCameraMinYaw")]
    public float AnimCameraMaxYaw;

    /// <summary>The angle limits of the current animation are used.</summary>
    [FieldOffset(0x5C)]
    [Source("8328A0 sets it with the four angles; cleared every frame by 833E40")]
    public bool HasAnimCameraAngleLimits;

    /// <summary>Dummy poly the camera follows during the current animation, -1 for none.</summary>
    [FieldOffset(0x60)]
    [Source("animation event B51750; 73C260 takes the camera target from it, -1 each frame")]
    public int AnimCameraFollowDummyPolyId;

    /// <summary>How fast the camera follows that dummy poly, 0 to 1.</summary>
    [FieldOffset(0x64)]
    [Source("second value of animation event B51750; 73C260 uses it as follow share when above 0")]
    public float AnimCameraFollowRate;

    /// <summary>Seconds the follow release speed stays in use afterwards.</summary>
    [FieldOffset(0x68)]
    [Source("third value of animation event B51750; 838B50 counts it down")]
    public float AnimCameraFollowReleaseTime;

    /// <summary>How fast the camera goes back to following the character, 0 to 1.</summary>
    [FieldOffset(0x6C)]
    [Source("fourth value of animation event B51750; 73C260 uses it in place of its own follow speeds when above 0")]
    public float AnimCameraFollowReleaseRate;

    /// <summary>Camera distance the current animation asks for, less than 0 for none.</summary>
    [FieldOffset(0x70)]
    [Source("animation event B51680; 73C260 uses it as camera distance when not negative")]
    public float AnimCameraDistance;

    /// <summary>How fast the camera distance changes, 0 to 1.</summary>
    [FieldOffset(0x74)]
    [Source("second value of animation event B51680; 73C260 uses it as share per step in place of LockCamParam")]
    public float AnimCameraDistanceRate;

    /// <summary>Share of the camera distance change that is done, less than 0 for none.</summary>
    [FieldOffset(0x78)]
    [Source("B51680 stores the played share of the event, 73C260 eases the distance with it")]
    public float AnimCameraDistanceProgress;

    /// <summary>Seconds the distance release speed stays in use afterwards.</summary>
    [FieldOffset(0x7C)]
    [Source("third value of animation event B51680; 838B50 counts it down")]
    public float AnimCameraDistanceReleaseTime;

    /// <summary>How fast the camera distance goes back to normal, 0 to 1.</summary>
    [FieldOffset(0x80)]
    [Source("fourth value of animation event B51680; 73C260 uses it as share per step when above 0")]
    public float AnimCameraDistanceReleaseRate;

    /// <summary>True in the first frame of a camera distance change.</summary>
    [FieldOffset(0x84)]
    [Source("first frame mark of animation event B51680; 73C260 then keeps the current distance as start of the change")]
    public bool IsAnimCameraDistanceStart;

    /// <summary>The camera is pushed away by lock-on points that push it. The camera distance event of an animation can turn that off.</summary>
    [FieldOffset(0x85)]
    [Source("event B51680 stores byte 11 hex of its data from version 102 on, or 1 for older ones; 833E40 sets it to 1 every frame; 73C260 moves the camera away from lock-on points with PushesCamera only when it is set")]
    public bool AllowPointPush;

    /// <summary>Up and down angle the current animation gives the camera, in radians; the largest float value for none.</summary>
    [FieldOffset(0x88)]
    [Source("first angle of animation event B51490 in radians; 73C260 uses it as pitch; reset every frame by 833E40")]
    public float AnimCameraPitch;

    /// <summary>Sideways angle the current animation gives the camera, relative to the player's facing, in radians; the largest float value for none.</summary>
    [FieldOffset(0x8C)]
    [Source("second angle of animation event B51490 in radians; 73C260 adds it to the facing; reset every frame by 833E40")]
    public float AnimCameraYaw;

    /// <summary>Way the camera turns to the angle of an animation: 0 off, 1 the shorter way, 2 with rising yaw, 3 with falling yaw.</summary>
    [FieldOffset(0x90)]
    [Source("B51490 stores 1, 2 or 3 for the event values 0, 1 and 2; 8310D0 returns it for 73C260, which picks the way around with it; reset every frame")]
    public int AnimCameraTurnMode;

    /// <summary>How far the animation's camera event has run, 0 to 1.</summary>
    [FieldOffset(0x94)]
    [Source("B51490 stores the played share of the event, at most 1")]
    public float AnimCameraProgress;

    /// <summary>True in the first frame of the animation's camera event.</summary>
    [FieldOffset(0x98)]
    [Source("first frame mark of animation event B51490, stored by 8327A0")]
    public bool IsAnimCameraStart;

    /// <summary>The pitch angle of the animation's camera event is used.</summary>
    [FieldOffset(0x99)]
    [Source("written by B51490 next to AnimCameraPitch")]
    public bool UseAnimCameraPitch;

    /// <summary>The yaw angle of the animation's camera event is used.</summary>
    [FieldOffset(0x9A)]
    [Source("written by B51490 next to AnimCameraYaw")]
    public bool UseAnimCameraYaw;

    /// <summary>An animation has set a camera value in this frame.</summary>
    [FieldOffset(0x9B)]
    [Source("every animation camera setter such as 8327A0 sets it; 833E40 clears it each frame; read by 734790")]
    public bool HasAnimCamera;

    /// <summary>Map part an event has set for the player, -1 for none. Seems unused.</summary>
    [FieldOffset(0x9C)]
    [Source("Lua SetMiniBlockIndex 68DD40 (832ED0); nothing was found that reads it")]
    public int MiniBlockIndex;

    /// <summary>Random number generator for general use.</summary>
    [FieldOffset(0xA0)]
    [Source("vtable of an embedded NS_SPRJ::SprjRandXorshift, whose own fields aren't traced")]
    public nint Random;

    /// <summary>Random number generator for the healing item refills after a kill.</summary>
    [FieldOffset(0xC0)]
    [Source("vtable of an embedded NS_SPRJ::SprjRandSfmt, whose own fields aren't traced")]
    public nint FlaskRandom;

    /// <summary>The HDR option still has to be handed to the renderer.</summary>
    [FieldOffset(0xAB0)]
    [Source("set when options are loaded or changed, 8322C0; 838B50 then applies GameOptions UseHdr and clears it")]
    public bool IsHdrSettingChanged;

    /// <summary>Position the player is placed at after a map load.</summary>
    [FieldOffset(0xAC0)]
    [Source("written by the spawn search A73CD0; read when the player is placed A2CAF0")]
    public Vector4 SpawnPosition;

    /// <summary>Rotation the player is placed with after a map load.</summary>
    [FieldOffset(0xAD0)]
    [Source("written by the spawn search A73CD0; read when the player is placed A2CAF0")]
    public Vector4 SpawnRotation;

    /// <summary>State the player starts in after a map load, -1 for normal. See SavedFootState.</summary>
    [FieldOffset(0xAE0)]
    [Source("A73CD0 stores SavedFootState of the saved position or -1; A73B90 hands it to PlayerIns 2008")]
    public int SpawnFootState;

    /// <summary>Number of the save slot in play, -1 while no character is loaded.</summary>
    [FieldOffset(0xAE4)]
    [Source("every save request 832320 needs it to be 0 or more; 833950 saves to it")]
    public int SaveSlot;

    /// <summary>The next map start leaves the carried items as they are and doesn't reset the world. HP, FP and posture are still filled.</summary>
    [FieldOffset(0xAE8)]
    [Source("8AEE00 sets it for the join roles -1, -2, -4, -13, -14, -15 and -18; A2EE70 still fills HP, FP and posture but leaves out the item refill (A35370, A35F60, A36070, A344A0), except for game clients; A71190 leaves out the world state reset (832CA0) unless IsWarpToPoint is set")]
    public bool SkipItemRefill;

    /// <summary>Not used in this game.</summary>
    [FieldOffset(0xAEC)]
    [Source("A65BE0 loads it in place of the target map when joining a session; no writer left")]
    public int JoinMapId;

    /// <summary>Not used in this game.</summary>
    [FieldOffset(0xAF0)]
    [Source("A73CD0 places the player there when not in the own world; no writer left")]
    public Vector4 JoinPosition;

    /// <summary>Not used in this game.</summary>
    [FieldOffset(0xB00)]
    [Source("A73CD0 uses it with JoinPosition; no writer left")]
    public Vector4 JoinRotation;

    /// <summary>Not named yet. Seen: returned by 831AC0; passed as r8 to AF01C0; passed as r8 to AF04C0.</summary>
    [FieldOffset(0xB14)]
    public uint Unk_B14;

    /// <summary>Map to go back to when the player returns to their own world, -1 for none.</summary>
    [FieldOffset(0xB18)]
    [Source("A741D0 stores the map of the player before leaving the own world; read by SetDefaultMapUid 68D740")]
    public int ReturnMapId;

    /// <summary>Position to go back to in the player's own world.</summary>
    [FieldOffset(0xB20)]
    [Source("written by A741D0 with ReturnMapId; saved by 838480; A73CD0 places the player there")]
    public Vector4 ReturnPosition;

    /// <summary>Rotation to go back to in the player's own world.</summary>
    [FieldOffset(0xB30)]
    [Source("written by A741D0 with ReturnPosition; saved by 838480")]
    public Vector4 ReturnRotation;

    /// <summary>True when the next spawn is the way back to the own world.</summary>
    [FieldOffset(0xB44)]
    [Source("833B60 sets it for the way back, called by the online leave scripts; A73CD0 then uses ReturnPosition")]
    public bool IsReturnToOwnWorld;

    /// <summary>HP and item counts from before the other world are given back at the next map start.</summary>
    [FieldOffset(0xB45)]
    [Source("leave scripts such as 69C160 set it; A73430 then puts back the stored HP")]
    public bool RestoreHpAfterWarp;

    /// <summary>Carried items are refilled from the storage at the next map start.</summary>
    [FieldOffset(0xB46)]
    [Source("Lua Lua_Warp_1 698490 sets it; A73430 then refills the carried items from the storage (7A95B0), as for GameDataMan IsAutoReplenishRequested")]
    public bool ReplenishAfterWarp;

    /// <summary>HP is filled at the next map start.</summary>
    [FieldOffset(0xB47)]
    [Source("Lua Lua_Warp_1 698490 and the death code A71190 set it; A73430 then gives 100 percent of HP and clears it")]
    public bool FillHpAfterWarp;

    /// <summary>True after joining another world, until the next map start.</summary>
    [FieldOffset(0xB48)]
    [Source("set by OnJoinMutiplay 679860; tested when a map ends A71190")]
    public bool HasJoinedMultiplay;

    /// <summary>Meant for a return to the title after a time without input. Not used in this game.</summary>
    [FieldOffset(0xB49)]
    [Source("debug menu 835C80: did a return after a time without input happen; 8386A0 clears it, nothing was found that sets or tests it")]
    public bool HasReturnedFromIdle;

    /// <summary>True when the next spawn uses a point entity instead of a stored position.</summary>
    [FieldOffset(0xB4A)]
    [Source("set by the warp and respawn routines 68D740 and 6795F0; A73CD0 then uses the point; written in the save")]
    public bool IsWarpToPoint;

    /// <summary>Entity ID of the point the player comes back at after a death, usually an idol's point.</summary>
    [FieldOffset(0xB4C)]
    [Source("Lua SetReturnPointEntityId 832CB0; saved by 7B3880; A73CD0 spawns there")]
    public int RespawnPointEntityId;

    /// <summary>Entity ID of the point to warp to, -1 for none.</summary>
    [FieldOffset(0xB50)]
    [Source("WarpNextStage_Bonfire 68E870 stores it; 831940 returns it before RespawnPointEntityId; A70020 then makes it the respawn point")]
    public int WarpPointEntityId;

    /// <summary>Entity ID of the point for the next spawn only, -1 for none.</summary>
    [FieldOffset(0xB54)]
    [Source("67CBF0 sets it; A73CD0 uses it before the others and clears it; saved by 7B3880")]
    public int OnceSpawnPointEntityId;

    /// <summary>Entity ID of the point of the last idol outside the Dilapidated Temple, -1 for none.</summary>
    [FieldOffset(0xB58)]
    [Source("832CB0 stores the respawn point here when its BonfireWarpParam row is not a home; read by the warp menu E16030")]
    public int LastIdolPointEntityId;

    /// <summary>True when a boss was fought with helpers.</summary>
    [FieldOffset(0xB5C)]
    [Source("debug menu 835C80 name; 90C070 sets it, SetClearBonus 68D470 clears it, A25650 changes the reward with it")]
    public bool IsMultiModeBoss;

    /// <summary>True when the loaded character was saved in map area 8, until the game starts. Leaving through the menu doesn't save the character while it is set.</summary>
    [FieldOffset(0xB5D)]
    [Source("8333B0 compares the map area of the loaded profile with 8; 8321D0 returns it to the menu code 8C2E90 and 8C7300; the start steps A84D20 and A876E0 clear it")]
    public bool IsLoadedInMapArea8;

    /// <summary>Not used in this game.</summary>
    [FieldOffset(0xB5F)]
    [Source("A6E370 stores the return place when it is set, then clears it; no writer sets it")]
    public bool SaveReturnPlaceOnStart;

    /// <summary>Saves the character slot when set.</summary>
    [FieldOffset(0xB60)]
    [Source("832320 sets it for Lua SaveRequest and timed saves; 833950 clears it when the save starts")]
    public bool IsSaveRequested;

    /// <summary>Saves the data shared by all slots, such as the profile list and options, when set.</summary>
    [FieldOffset(0xB61)]
    [Source("set by 8323F0 for options and menus; 833780 clears it when the save starts")]
    public bool IsProfileSaveRequested;

    /// <summary>Which parts of the shared data the requested save writes.</summary>
    [FieldOffset(0xB62)]
    [Source("argument of 8323F0, handed to the save writer 833780; menus pass 3")]
    public byte ProfileSaveParts;

    /// <summary>Set while playing. Still set in the save when the game was not ended through its menu.</summary>
    [FieldOffset(0xB63)]
    [Source("A6D0F0 sets it at the map start and SaveDataOption A99FC0 saves it; the quit code 8322E0 clears it and saves again")]
    public bool IsQuitMarkMissing;

    /// <summary>Saves the recorded replays when set.</summary>
    [FieldOffset(0xB64)]
    [Source("832370 sets it; 833640 then writes the block with SaveDataGhost to slot 11")]
    public bool IsReplayGhostSaveRequested;

    /// <summary>Save slot to load, -1 for none.</summary>
    [FieldOffset(0xB68)]
    [Source("A72450 loads the slot when it is not -1 and clears it; debug menu 8342F0 sets it")]
    public int LoadRequestSlot;

    /// <summary>Goes to the ending when set.</summary>
    [FieldOffset(0xB6C)]
    [Source("debug menu 835C80 name bRequestToEnding; the title and game steps A8B7B0 go to the ending when set")]
    public bool IsEndingRequested;

    /// <summary>Set by a true death that sends the player to a fixed place instead of the last idol. It only decides which loading screen is shown.</summary>
    [FieldOffset(0xB6D)]
    [Source("debug menu 835C80 name bRequestToSuperReset; 11D3430 sets it on a true death while event flag 9512 is on; A71190 picks loading screen 0 for it and clears it")]
    public bool IsSuperResetRequested;

    /// <summary>Starts New Game Plus when set.</summary>
    [FieldOffset(0xB6E)]
    [Source("debug menu 835C80 name bRequestToNextLap; A8B7B0 starts the next playthrough when set")]
    public bool IsNextLapRequested;

    /// <summary>State of the running save or load job: 0 idle, 1 saving, 2 reading a save, 3 save read and waiting to be applied, 4 another storage job.</summary>
    [FieldOffset(0xB70)]
    [Source("the save and load routines 833780, 833320, 831590 and 833180 set each value")]
    public int SaveLoadState;

    /// <summary>System time of the last character save.</summary>
    [FieldOffset(0xB78)]
    [Source("833950 stores the clock when the character save starts; 838B50 asks for a save again 5 minutes after it")]
    public fixed long LastSaveTime[2];

    /// <summary>System time of the last save of the shared data.</summary>
    [FieldOffset(0xB88)]
    [Source("833780 stores the clock when a save of the shared data starts")]
    public fixed long LastProfileSaveTime[2];

    /// <summary>False stops all saving.</summary>
    [FieldOffset(0xB98)]
    [Source("every save request 832320 stops when it is 0; 1 at the start")]
    public bool IsSaveEnabled;

    /// <summary>A running save still has to be counted in SavesCompleted.</summary>
    [FieldOffset(0xB99)]
    [Source("833950 sets it when a save starts; 8319B0 and 831A10 then add one to SavesCompleted and clear it")]
    public bool IsSaveCountPending;

    /// <summary>Number of the next save that has not started yet. When SavesCompleted reaches it, everything done up to now is saved.</summary>
    [FieldOffset(0xB9C)]
    [Source("833950 counts it up; 916A20 keeps it for item popups that wait for a save")]
    public int NextSaveNumber;

    /// <summary>Number of saves finished since the game started.</summary>
    [FieldOffset(0xBA0)]
    [Source("8319B0 and 831A10 count it up when a save job ends; 91A440 waits for it")]
    public uint SavesCompleted;

    /// <summary>True while the game is in online mode, false in offline mode.</summary>
    [FieldOffset(0xBA4)]
    [Source("debug menu 835C80 shows it under this name; the network flow steps 1060520 to 1060640 set 1 when going on to log in")]
    public bool IsOnlineMode;

    /// <summary>True once the game was started through the title screen.</summary>
    [FieldOffset(0xBA5)]
    [Source("debug menu 835C80 name; the title step A89DA0 sets it, 832EA0")]
    public bool IsTitleStart;

    /// <summary>True while the player is in their own world.</summary>
    [FieldOffset(0xBA6)]
    [Source("EcTestIsMyWorld 74B300 returns it; A6F060 sets it when no session is joined")]
    public bool IsInOwnWorld;

    /// <summary>A notice about playing online is shown at the next game start.</summary>
    [FieldOffset(0xBA7)]
    [Source("6A31E0 sets it; the InGameStart event 67A4B0 then shows an event text through 67A3F0 and clears it")]
    public bool IsStartNoticePending;

    /// <summary>HostClearCount holds a value.</summary>
    [FieldOffset(0xBA8)]
    [Source("set by 832500 with the count received from the host in 8DD030; 8318B0 clears it")]
    public bool HasHostClearCount;

    /// <summary>Playthrough number of the host of the world that is joined.</summary>
    [FieldOffset(0xBAC)]
    [Source("832500 stores the number received in 8DD030; A6F060 makes it the player's ClearCount for the stay")]
    public int HostClearCount;

    /// <summary>OwnClearCount holds a value.</summary>
    [FieldOffset(0xBB0)]
    [Source("8322A0 sets it when the host's count is taken over, 831730 clears it when it is put back")]
    public bool HasOwnClearCount;

    /// <summary>The player's own playthrough number while in another world.</summary>
    [FieldOffset(0xBB4)]
    [Source("A6F060 stores ClearCount here while the host's is used; 7B21D0 returns it in place of ClearCount")]
    public int OwnClearCount;

    /// <summary>True after a lost connection sent the player back to the title.</summary>
    [FieldOffset(0xBB8)]
    [Source("832A80 sets it when the game server or the LAN is lost, 679290 and 6798E0; no reader")]
    public bool IsReturnToTitleByNetwork;

    /// <summary>Position the character is loaded at. It stays where it was during combat music.</summary>
    [FieldOffset(0xBC0)]
    [Source("A75F00 writes it while the player stands on safe ground, but not while WorldSoundMan MapBgmState is 3 (combat); saved by 838480")]
    public Vector4 SavedPosition;

    /// <summary>Rotation the character is loaded with.</summary>
    [FieldOffset(0xBD0)]
    [Source("written with SavedPosition by 833070")]
    public Vector4 SavedRotation;

    /// <summary>Camera angles at the saved position, in radians. They are not written in the save.</summary>
    [FieldOffset(0xBE0)]
    [Source("A75F00 stores the two angles of the camera with SavedPosition (833070); 833C90 copies them to LastSafeCameraAngles when a save is loaded")]
    public fixed float SavedCameraAngles[2];

    /// <summary>True when SavedPosition can be used.</summary>
    [FieldOffset(0xBE8)]
    [Source("833070 sets it with the position, 830E10 clears it; saved by 838480")]
    public bool HasSavedPosition;

    /// <summary>Packed ID of the map the character was last saved in.</summary>
    [FieldOffset(0xBF0)]
    [Source("A75F00 writes it with SavedPosition; 7B3880 writes it in the save, 838330 tests it for -1")]
    public int SavedMapId;

    /// <summary>How the player stood at the saved position: 0 for normal ground, 1 with SpEffect state 281 active, 2 touching water one can swim in, 3 under water.</summary>
    [FieldOffset(0xBF4)]
    [Source("A75F00 stores it with SavedPosition: 3 for MovementMode 2, 1 for SpEffect state 281, 2 when 9F2AE0 (isContactSwimHit in the debug menu B7E720) is true; saved by 838480; becomes SpawnFootState")]
    public int SavedFootState;

    /// <summary>Position the player is put back at after a fall that does not kill.</summary>
    [FieldOffset(0xC00)]
    [Source("A75F00 writes it with every recorded place and 833C90 copies SavedPosition to it when a save is loaded; CSFallDeadStep STEP_WarpPlayer 11D70E0 puts the player back there")]
    public Vector4 LastSafePosition;

    /// <summary>Rotation the player is put back with after a fall.</summary>
    [FieldOffset(0xC10)]
    [Source("written with LastSafePosition by 833120")]
    public Vector4 LastSafeRotation;

    /// <summary>Camera angles to go back to after a fall, in radians.</summary>
    [FieldOffset(0xC20)]
    [Source("written by 8330B0 next to LastSafePosition; 11D70E0 gives them to the camera")]
    public fixed float LastSafeCameraAngles[2];

    /// <summary>True when LastSafePosition was written.</summary>
    [FieldOffset(0xC28)]
    [Source("833120 sets it with the position, and 833C90 copies HasSavedPosition into it when a save is loaded; nothing was found that reads it")]
    public bool HasLastSafePosition;

    /// <summary>Packed ID of the map of LastSafePosition.</summary>
    [FieldOffset(0xC30)]
    [Source("written by 8330E0; 11D70E0 finds the map with it")]
    public int LastSafeMapId;

    /// <summary>How the player stood at LastSafePosition.</summary>
    [FieldOffset(0xC34)]
    [Source("written by 833150, read by 11D70E0; same numbers as SavedFootState")]
    public int LastSafeFootState;

    /// <summary>Entity ID of the point to go back to after a fall, -1 to use the position.</summary>
    [FieldOffset(0xC38)]
    [Source("A75F00 stores PlayRegionParam returnPointEntityId while in another world, -1 otherwise; 11D70E0 uses the point before the position")]
    public int LastSafePointEntityId;

    /// <summary>RematchWarpParam ID of the running Reflection of Strength.</summary>
    [FieldOffset(0xC3C)]
    [Source("A916D0 sets it when a Reflection of Strength starts; A91300 finds the RematchWarpParam row with it; saved by 838480")]
    public int RematchWarpId;

    /// <summary>True when the next spawn is the place the save was made at.</summary>
    [FieldOffset(0xC40)]
    [Source("833C90 sets it from HasSavedPosition when a save is loaded; A73CD0 then uses SavedPosition and clears it")]
    public bool IsLoadedAtSavedPosition;

    /// <summary>Stops SavedPosition being written.</summary>
    [FieldOffset(0xC41)]
    [Source("832960 sets it; A75F00 stops recording while it is set, 831C30 clears it at the next spawn")]
    public bool IsSavedPositionLocked;

    /// <summary>Last standing place of the player, meant for blood messages.</summary>
    [FieldOffset(0xC50)]
    [Source("A75F00 writes the position of the player; read only by the blood message code A2D080")]
    public Vector4 BloodMessagePosition;

    /// <summary>True when BloodMessagePosition was written.</summary>
    [FieldOffset(0xC60)]
    [Source("833160 sets it with the position, 830EB0 clears it")]
    public bool HasBloodMessagePosition;

    /// <summary>Task that runs the update of this object.</summary>
    [FieldOffset(0xC68)]
    [Source("vtable set in 82FD50, with update function 838B50")]
    public SprjEzUpdateTask_SprjEzTask UpdateTask;

    /// <summary>The stored characters and objects of the own world are thrown away at the next load.</summary>
    [FieldOffset(0xC92)]
    [Source("6A31E0 sets it next to ClearMyWorldState, A71190 sets it at most map ends (HasJoinedMultiplay, SkipItemRefill and IsReturnToOwnWorld prevent that unless IsWarpToPoint is set), A6F060 clears it; SaveDataChrInitState A955F0 drops CharacterState and ObjectState with it; saved by 7B3880")]
    public bool IsWorldStateResetRequested;

    /// <summary>The list of recorded safe places is emptied when set.</summary>
    [FieldOffset(0xC93)]
    [Source("the player warp 811E80 sets it, A75F00 then empties its list of recorded places and clears it")]
    public bool IsSafePositionResetRequested;

    /// <summary>Size in bytes of HostCharacterState.</summary>
    [FieldOffset(0xC94)]
    [Source("set with the buffer in 8388B0; 831220 returns it")]
    public int HostCharacterStateSize;

    /// <summary>Stored characters of the host's world.</summary>
    [FieldOffset(0xC98)]
    [Source("831220 returns it for a world that is not the own one; the text for the decals in 838950 names the pair")]
    public nint HostCharacterState;

    /// <summary>Size in bytes of CharacterState.</summary>
    [FieldOffset(0xCA0)]
    [Source("set with the buffer in 8388B0; 831220 returns it")]
    public int CharacterStateSize;

    /// <summary>Stored characters of the player's own world.</summary>
    [FieldOffset(0xCA8)]
    [Source("WorldChrMan reads it back in A4CF60; written to the save by SaveDataChrInitState")]
    public nint CharacterState;

    /// <summary>Size in bytes of HostObjectState.</summary>
    [FieldOffset(0xCB0)]
    [Source("set with the buffer in 838AB0; 831680 returns it")]
    public int HostObjectStateSize;

    /// <summary>Stored objects of the host's world.</summary>
    [FieldOffset(0xCB8)]
    [Source("831680 returns it for a world that is not the own one")]
    public nint HostObjectState;

    /// <summary>Size in bytes of ObjectState.</summary>
    [FieldOffset(0xCC0)]
    [Source("set with the buffer in 838AB0; 831680 returns it")]
    public int ObjectStateSize;

    /// <summary>Stored objects of the player's own world, such as broken things and opened doors.</summary>
    [FieldOffset(0xCC8)]
    [Source("WorldObjMan reads it back in 89A670; written to the save by SaveDataObjInitState")]
    public nint ObjectState;

    /// <summary>Size in bytes of HostDecalState.</summary>
    [FieldOffset(0xCD0)]
    [Source("set with the buffer in 838950; 831350 returns it")]
    public int HostDecalStateSize;

    /// <summary>Stored decals, such as blood marks, of the host's world.</summary>
    [FieldOffset(0xCD8)]
    [Source("838950 names it in its own text m_pHostDecalInitStateData")]
    public nint HostDecalState;

    /// <summary>Size in bytes of DecalState.</summary>
    [FieldOffset(0xCE0)]
    [Source("set with the buffer in 838950; 831350 returns it")]
    public int DecalStateSize;

    /// <summary>Stored decals, such as blood marks, of the player's own world.</summary>
    [FieldOffset(0xCE8)]
    [Source("838950 names it in its own text m_pMyWorldDecalInitStateData; read back in F0E6A0")]
    public nint DecalState;

    /// <summary>Size in bytes of HostIdolState.</summary>
    [FieldOffset(0xCF0)]
    [Source("set with the buffer in 838810; 831070 returns it")]
    public int HostIdolStateSize;

    /// <summary>Stored Sculptor's Idols of the host's world.</summary>
    [FieldOffset(0xCF8)]
    [Source("831070 returns it for a world that is not the own one")]
    public nint HostIdolState;

    /// <summary>Size in bytes of IdolState.</summary>
    [FieldOffset(0xD00)]
    [Source("set with the buffer in 838810; 831070 returns it")]
    public int IdolStateSize;

    /// <summary>Stored Sculptor's Idols of the player's own world.</summary>
    [FieldOffset(0xD08)]
    [Source("FrpgNetBonfireDb reads it back in 76F100")]
    public nint IdolState;

    /// <summary>Copy of the state a new game starts with.</summary>
    [FieldOffset(0xD18)]
    [Source("8386A0 makes it once at the title from the untouched state, 1 MB, and loads it back later")]
    public nint InitialSaveData;

    /// <summary>Role to enter another world with, a negative number, 0 for none.</summary>
    [FieldOffset(0xD24)]
    [Source("8AEE00 maps the negative numbers to a character type; written by the sign and session code 6DEDC0, 8E5B70")]
    public int JoinRoleId;

    /// <summary>Kind of session the player is in. Always 0 in this game.</summary>
    [FieldOffset(0xD28)]
    [Source("A6F060 sets 0 at the map start in the own world, no other value is stored; 11 and 12 are battle types in 8E77E0 and 832180")]
    public byte JoinType;

    /// <summary>Old matching of weapon levels between players. Never on in this game.</summary>
    [FieldOffset(0xD29)]
    [Source("A6F060 only clears it (832B40); 11E3E70 would compare the MaxWeaponLevel of two players with it")]
    public bool IsLevelSync;

    /// <summary>
    /// List of the players and characters in the party.<br/>
    /// Points to a NS_SPRJ::PartyMemberInfo<br/>
    /// </summary>
    [FieldOffset(0xD30)]
    [Source("class name of the object created in 82FD50")]
    public nint PartyMemberInfo;

    /// <summary>Time between the arrival of another player's data and the end of the map start, in steps of 16 ms. Until then it holds the clock at the arrival.</summary>
    [FieldOffset(0xD38)]
    [Source("8D88D0 stores the own clock in steps of 16 ms when the data of another player arrives; A70020 turns it into the time gone by since then at the end of the map start; A37560 moves the special effects of the other players on by it (C00560)")]
    public uint TimeSincePlayerData;

    /// <summary>Another player's data has arrived and the map start hasn't ended yet, so TimeSincePlayerData still holds a clock reading.</summary>
    [FieldOffset(0xD3C)]
    [Source("8D88D0 sets it with TimeSincePlayerData, A70020 clears it; A37560 waits until it is off")]
    public bool IsPlayerDataTimePending;

    /// <summary>Points failed rolls have gathered towards a refill of both flasks, 10000 is certain. Left from Dark Souls.</summary>
    [FieldOffset(0xD7E)]
    [Source("debug menu 835C80: chance to refill both flasks; 830BE0 rolls a random part of 10000 plus these points plus NpcParam estusFlaskLotPoint against 10000, adds estusFlaskRecovery_failedLotPointAdd when it fails and sets the points to 0 when it succeeds")]
    public ushort BothFlaskRecoveryPoints;

    /// <summary>Points failed rolls have gathered towards a refill of the healing flask, 10000 is certain. Left from Dark Souls.</summary>
    [FieldOffset(0xD80)]
    [Source("debug menu 835C80; rolled by 830BE0 after the roll for both failed, with NpcParam hpEstusFlaskLotPoint as the chance of the kill; hpEstusFlaskRecovery_failedLotPointAdd is added when it fails")]
    public ushort HpFlaskRecoveryPoints;

    /// <summary>Points failed rolls have gathered towards a refill of the FP flask, 10000 is certain. Left from Dark Souls.</summary>
    [FieldOffset(0xD82)]
    [Source("debug menu 835C80; rolled by 830BE0 after the roll for HP failed, with NpcParam mpEstusFlaskLotPoint as the chance of the kill; mpEstusFlaskRecovery_failedLotPointAdd is added when it fails")]
    public ushort FpFlaskRecoveryPoints;

    /// <summary>Debug menu: seconds until the blink goes on to the next layer, 0 for no blink.</summary>
    [FieldOffset(0xD84)]
    [Source("debug menu 835C80, blink interval in seconds; 838B50 restarts DebugBlinkTimer from it and turns the blink off at 0, the default")]
    public float DebugBlinkInterval;

    /// <summary>Debug: seconds until the blink shows the next layer.</summary>
    [FieldOffset(0xD88)]
    [Source("838B50 counts it down with the frame time, restarts it from DebugBlinkInterval and sets it to 0 while the blink is off")]
    public float DebugBlinkTimer;

    /// <summary>Debug: layer the blink shows now: -1 for no blink, 0 map models, 1 low collision, 2 high collision.</summary>
    [FieldOffset(0xD8C)]
    [Source("838B50 goes on to the next layer whose switch is on; the map drawing 860B80 and WorldHitMan 9C21A0 read it through 8313D0")]
    public sbyte DebugBlinkLayer;

    /// <summary>Debug menu: the map models take part in the blink of DebugBlinkInterval. No effect without the blink.</summary>
    [FieldOffset(0xD8D)]
    [Source("debug menu 835C80; only 838B50 reads it; on at the start")]
    public bool ShowMapModels;

    /// <summary>Debug menu: the low collision takes part in the blink of DebugBlinkInterval. No effect without the blink.</summary>
    [FieldOffset(0xD8E)]
    [Source("debug menu 835C80; only 838B50 reads it; on at the start")]
    public bool ShowLowCollision;

    /// <summary>Debug menu: the high collision takes part in the blink of DebugBlinkInterval. No effect without the blink.</summary>
    [FieldOffset(0xD8F)]
    [Source("debug menu 835C80; only 838B50 reads it; off at the start")]
    public bool ShowHighCollision;

    /// <summary>Debug menu: no enemies are created.</summary>
    [FieldOffset(0xD90)]
    [Source("debug menu 835C80 name IsDisableAllAreaEne; A42C70 creates none when set")]
    public bool DisableAllEnemies;

    /// <summary>Debug menu: no event scripts and no AI scripts are loaded and no enemies are created.</summary>
    [FieldOffset(0xD91)]
    [Source("debug menu 835C80 name IsDisableAllAreaEvent; tested by SprjEmkSystemImp 660FD0, by the enemy switch 831440 and, through 831470, by the AI script loader 80E8C0")]
    public bool DisableAllEvents;

    /// <summary>Debug menu: no map pieces are created.</summary>
    [FieldOffset(0xD92)]
    [Source("debug menu 835C80 name IsDisableAllAreaMap; 860510 creates none when set")]
    public bool DisableAllMapParts;

    /// <summary>Debug menu: no objects are created.</summary>
    [FieldOffset(0xD93)]
    [Source("debug menu 835C80 name IsDisableAllAreaObj; tested in 891AF0")]
    public bool DisableAllObjects;

    /// <summary>Debug menu: objects are on in every area.</summary>
    [FieldOffset(0xD94)]
    [Source("debug menu 835C80 name IsEnableAllAreaObj; tested in 88DEB0")]
    public bool ForceAllObjects;

    /// <summary>Debug menu: breaks the objects of every area.</summary>
    [FieldOffset(0xD95)]
    [Source("debug menu 835C80 name IsEnableAllAreaObjBreak; 893660 breaks the objects with it")]
    public bool ForceAllObjectBreak;

    /// <summary>Debug menu: no high collision is loaded.</summary>
    [FieldOffset(0xD96)]
    [Source("debug menu 835C80 name IsDisableAllAreaHiHit; tested in 9BDF00")]
    public bool DisableAllHighCollision;

    /// <summary>Debug menu: low collision is on in every area.</summary>
    [FieldOffset(0xD97)]
    [Source("debug menu 835C80 name IsEnableAllAreaLoHit; tested in 9BDF00")]
    public bool ForceAllLowCollision;

    /// <summary>Debug menu: no effects are placed in the areas. Has no effect in the finished game.</summary>
    [FieldOffset(0xD98)]
    [Source("debug menu 835C80 name IsDisableAllAreaSfx; only the menu touches it")]
    public bool DisableAllSfx;

    /// <summary>Debug menu: no sounds are placed in the areas. Has no effect in the finished game.</summary>
    [FieldOffset(0xD99)]
    [Source("debug menu 835C80 name IsDisableAllAreaSound; only the menu touches it")]
    public bool DisableAllSound;

    /// <summary>Debug menu: mode for recording how objects break. It turns off enemies, map pieces, high collision and the breaking of all objects, and turns on low collision and all objects.</summary>
    [FieldOffset(0xD9A)]
    [Source("debug menu 835C80 name IsObjBreakRecordMode; the getters 831440, 8314A0, 831480, 8314D0, 8314F0 and 831510 of the switches around it test it too")]
    public bool IsObjectBreakRecordMode;

    /// <summary>Debug menu: mode that warps through the maps on its own. Has no effect in the finished game.</summary>
    [FieldOffset(0xD9B)]
    [Source("debug menu 835C80 name IsAutoMapWarpMode; only the menu touches it")]
    public bool IsAutoMapWarpMode;

    /// <summary>Debug menu: test of wandering NPCs. Has no effect in the finished game.</summary>
    [FieldOffset(0xD9C)]
    [Source("debug menu 835C80 name IsChrNpcWanderTest; only the menu touches it")]
    public bool IsChrNpcWanderTest;

    /// <summary>Debug menu: all characters are dead. Has no effect in the finished game.</summary>
    [FieldOffset(0xD9D)]
    [Source("debug menu 835C80 name IsDbgChrAllDead; only the menu touches it")]
    public bool IsDebugAllDead;

    /// <summary>inferred: Time the last map start took, in seconds.</summary>
    [FieldOffset(0xDA0)]
    [Source("vtable of an embedded FD4::FD4Time, whose own fields aren't traced")]
    public nint LoadTime;

    /// <summary>True for the version shown at presentations; some controls are then off.</summary>
    [FieldOffset(0xDB0)]
    [Source("debug menu 835C80 name IsProtoPresenMode; set from the setting Game.IsProtoPresenMode in 82FD50")]
    public bool IsPresentationMode;

    /// <summary>Debug menu: ends the current game when set.</summary>
    [FieldOffset(0xDB1)]
    [Source("debug menu entry 834410 sets it; A71190 passes it to the end of the map and clears it")]
    public bool IsResetRequested;

    /// <summary>Debug menu that draws items from a lottery.</summary>
    [FieldOffset(0xDB8)]
    [Source("910CC0 builds it with the debug texts for item lotteries")]
    public ItemLotteryDebug* ItemLotteryDebug;

    /// <summary>Debug simulation of the refill lotteries.</summary>
    [FieldOffset(0xDC0)]
    [Source("class name of the object created in 835C80")]
    public CSResourceItemLotterySim* ResourceItemLotterySim;

    /// <summary>Debug menu: loads debug saves of another version too.</summary>
    [FieldOffset(0xDC8)]
    [Source("debug menu 8340A0: try to load a file even if the version differs; read by 834FE0")]
    public bool IgnoreSaveVersion;

    /// <summary>Debug menu: path of the debug save to load.</summary>
    [FieldOffset(0xDD0)]
    [Source("class name of the object built in 82FD50; 835220 stores capture:/debugsave names here")]
    public FD4FilePathBase_tag_FD4_FILEPATH_BASE_DLSTRING DebugSavePath;

    /// <summary>Debug menu: loads debug saves without unloading the map.</summary>
    [FieldOffset(0xE08)]
    [Source("debug menu 8340A0: use fast re-entry for debug save and load; read by A65F00")]
    public bool UseRapidReentryForDebugSave;

    /// <summary>Debug menu: marks the saved position in the world.</summary>
    [FieldOffset(0xE09)]
    [Source("debug menu 837E80: show the place that was saved; 838B50 draws a sphere at SavedPosition")]
    public bool DrawSavedPosition;

    /// <summary>Debug menu: marks the last safe position in the world.</summary>
    [FieldOffset(0xE0A)]
    [Source("debug menu 837E80: show the place to go back to after a fall; 838B50 draws a sphere at LastSafePosition")]
    public bool DrawLastSafePosition;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0xE30)]
    public ulong Unk_E30;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0xE38)]
    public ulong Unk_E38;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0xE70)]
    public ulong Unk_E70;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0xE78)]
    public ulong Unk_E78;

    /// <summary>Debug menu: result to pretend when a save slot is loaded, 0 for the real one.</summary>
    [FieldOffset(0xE90)]
    [Source("menu text in 834610, 834240 changes it; read by the load steps DFC980")]
    public int DebugProfileLoadResult;

    /// <summary>Debug menu: result to pretend when the options are loaded, 0 for the real one.</summary>
    [FieldOffset(0xE94)]
    [Source("menu text in 834610, 834240 changes it; read by the load step DFA9A0")]
    public int DebugOptionLoadResult;
}
