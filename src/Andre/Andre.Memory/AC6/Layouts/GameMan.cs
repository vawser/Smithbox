using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::GameMan. Game flow state: which map and mission to load, where the player comes back, the checkpoint, save requests, and the stored state of the player's own world while they are elsewhere.</summary>
[GameClass("CS::GameMan", Vtable = 0x38B23E0, Size = 0xFE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xFE0)]
public unsafe struct GameMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The current map is ended and the target map is loaded when this is set.</summary>
    [FieldOffset(0x10)]
    [Source("constructor B8ADF0 and reset B8FD40 clear it; B91200 sets it when a save is loaded, B90CD0 for the EMEVD and flow code")]
    public bool IsMapMoveRequested;

    /// <summary>Packed ID of the map to load, -1 for none.</summary>
    [FieldOffset(0x14)]
    [Source("constructor B8ADF0 sets -1; B91200 copies SavedMapId to it when a save is loaded; B8ED90 hands it to STEP_MoveMap_Init")]
    public int TargetMapId;

    /// <summary>ID of the mission that is loaded (MissionParam mstID), -1 for none.</summary>
    [FieldOffset(0x18)]
    [Source("B90A10 sets it, B8EDA0 reads it for the InGameStep code")]
    public int MissionId;

    /// <summary>ID of the mission that was started last.</summary>
    [FieldOffset(0x1C)]
    [Source("B90AC0 stores the mission number at every sortie (5068D0, D56CC0, F17180, 12674F4); AFE9B0 looks up the cutscene of the return to the garage with it (GarageCutsceneParam)")]
    public int LastSortieMissionId;

    /// <summary>Not named yet. Seen: returned by B8F950; passed as xmm0 to 159CC80; passed as xmm0 to AFA300.</summary>
    [FieldOffset(0x20)]
    public byte Unk_20;

    /// <summary>ID of the mission that is played instead of the current story mission, -1 when the story mission is played.</summary>
    [FieldOffset(0x24)]
    [Source("B90A10 sets it next to MissionId, B8F6A0 tests it, B8ECF0 returns it and falls back to GameDataMan StoryMissionId")]
    public int ReplacementMissionId;

    /// <summary>Copy of the in-game date and time that is restored after a map load.</summary>
    [FieldOffset(0x98)]
    [Source("B90990 fills it from WorldAreaTime, B8ED30 hands it out")]
    public fixed long SavedWorldTime[2];

    /// <summary>Copy of the weather to restore after a map load: the map area number, then the weather ID. The game never fills it.</summary>
    [FieldOffset(0xA8)]
    [Source("B8ED50 hands it to B2FA40, which returns it as the weather; the constructor B8ADF0 clears it and nothing else writes it")]
    public fixed short SavedWeather[2];

    /// <summary>Not named yet. Seen: returned by B8ED6F; copied to another object; set to 0.</summary>
    [FieldOffset(0xB4)]
    public ulong Unk_B4;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0xBC)]
    public uint Unk_BC;

    /// <summary>LockCamParam ID an event forces on the free camera, -1 for none.</summary>
    [FieldOffset(0xC0)]
    [Source("A6C250 (EMEVD 2008[01] Change Camera) sets it from the first argument through B907E0; the camera code 6C4A30, 6D8C4D and 6E6CE4 reads it through B8EC40")]
    public int EventFreeLockCamId;

    /// <summary>LockCamParam ID an event forces while a target is locked on, -1 for none.</summary>
    [FieldOffset(0xC4)]
    [Source("A6C250 (EMEVD 2008[01] Change Camera) sets it from the second argument through B907F0; 6D8CDA reads it through B8EC50 only while locked on")]
    public int EventLockedLockCamId;

    /// <summary>LockCamParam ID a character action asks for, already moved by the offset of the leg type. -1 for none.</summary>
    [FieldOffset(0xC8)]
    [Source("the character action 777470 sets it through B90810 to its own ID plus EquipParamProtector legTypeLockCamIdOffset, if LockCamParam priority allows it; B925B0 resets it to -1")]
    public int ActionLockCamId;

    /// <summary>LockCamParam ID set by a talk script, -1 for none.</summary>
    [FieldOffset(0xCC)]
    [Source("C33CC0 sets it through B90800, B92590 clears it")]
    public int TalkLockCamId;

    /// <summary>LockCamParam ID the current animation asks for, -1 for none.</summary>
    [FieldOffset(0xD0)]
    [Source("753A60 sets it through B907D0 from the animation flags; B925B0 resets it; 7771D0 reads it through B8EC30")]
    public int AnimLockCamId;

    /// <summary>Not named yet. Seen: returned by B8EC8F; set to argument rcx; set to -1.</summary>
    [FieldOffset(0xD4)]
    public uint Unk_D4;

    /// <summary>Not named yet. Seen: returned by B8EC9F; set to BF800000h.</summary>
    [FieldOffset(0xD8)]
    public float Unk_D8;

    /// <summary>Not named yet. Seen: returned by 6C2110; returned by B8F920; returned by C339E0.</summary>
    [FieldOffset(0xDC)]
    public byte Unk_DC;

    /// <summary>Not named yet. Seen: returned by B8EC10; set to argument rcx; set to FFh.</summary>
    [FieldOffset(0xDD)]
    public byte Unk_DD;

    /// <summary>Not named yet. Seen: returned by B8F900; asked for through B8F900 by 6DF570; copied to another object.</summary>
    [FieldOffset(0xDE)]
    public byte Unk_DE;

    /// <summary>Not named yet. Seen: returned by B8EC20; set to BF800000h.</summary>
    [FieldOffset(0xE0)]
    public float Unk_E0;

    /// <summary>Not named yet. Seen: returned by B8F910; tested for 0; set to 0.</summary>
    [FieldOffset(0xE8)]
    public byte Unk_E8;

    /// <summary>Not named yet. Seen: returned by B8F8E0; passed as xmm0 to 2CEE14; asked for through B8F8E0 by 6D4400.</summary>
    [FieldOffset(0xE9)]
    public byte Unk_E9;

    /// <summary>Not named yet. Seen: returned by B8F8F0; passed as xmm0 to 6F0350; passed as xmm0 to B8F8E0.</summary>
    [FieldOffset(0xEA)]
    public byte Unk_EA;

    /// <summary>Not named yet. Seen: returned by B8E480; passed as xmm0 to 735000; asked for through B8E480 by 6F48C0.</summary>
    [FieldOffset(0x198)]
    public uint Unk_198;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x1A0)]
    public float Unk_1A0;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x1AE)]
    public byte Unk_1AE;

    /// <summary>Not named yet. Seen: returned by B8E78F.</summary>
    [FieldOffset(0x1C0)]
    public uint Unk_1C0;

    /// <summary>Not named yet. Seen: returned by B8F5D0; passed as xmm0 to 1703BA0; passed as xmm0 to 73C080.</summary>
    [FieldOffset(0x1C4)]
    public ushort Unk_1C4;

    /// <summary>Not named yet. Seen: returned by B8F5A0; passed as xmm0 to 5A05A54; passed as xmm0 to 66643DE.</summary>
    [FieldOffset(0x1C6)]
    public byte Unk_1C6;

    /// <summary>Not named yet. Seen: returned by B8F1A0; set to argument rcx.</summary>
    [FieldOffset(0x1C8)]
    public uint Unk_1C8;

    /// <summary>Random number generator for general use.</summary>
    [FieldOffset(0x1D0)]
    [Source("vtable of an embedded CS::CSRandXorshift, whose own fields aren't traced")]
    public nint Random;

    /// <summary>Second random number generator, of another kind.</summary>
    [FieldOffset(0x1F0)]
    [Source("vtable of an embedded CS::CSRandSfmt, whose own fields aren't traced")]
    public nint SecondRandom;

    /// <summary>Position the player is placed at after a map load.</summary>
    [FieldOffset(0xBF0)]
    [Source("1273620 sets it through B90630 after the spawn search; STEP_WorldResWait 12713A0 and 12734E0 read it")]
    public Vector4 SpawnPosition;

    /// <summary>Rotation the player is placed with after a map load.</summary>
    [FieldOffset(0xC00)]
    [Source("1273620 sets it through B90610 after the spawn search; B8E83F hands it out")]
    public Vector4 SpawnRotation;

    /// <summary>Not named yet. Seen: copied to CS::PlayerIns+4708; set to a calculation with argument rcx; returned by B8E880.</summary>
    [FieldOffset(0xC10)]
    public uint Unk_C10;

    /// <summary>Character slot in use: 0, or -1 when no character is loaded.</summary>
    [FieldOffset(0xC14)]
    [Source("B8FD40 and the save code; the game only uses slot 0")]
    public int SaveSlot;

    /// <summary>Not named yet. Seen: returned by B8F8C0; returned by B8FB40; passed as xmm0 to B8FB10.</summary>
    [FieldOffset(0xC18)]
    public byte Unk_C18;

    /// <summary>Packed ID of the map to spawn in when the player joins another world, -1 for none.</summary>
    [FieldOffset(0xC1C)]
    [Source("C11250 (data for joining a session or arena) and 1151AA0 (ReqInvadeNPCWorld) set it through B90B10; the spawn search 1273620 uses it only while IsOwnWorld is false")]
    public int JoinMapId;

    /// <summary>Position to spawn at in another world, relative to the map in JoinMapId.</summary>
    [FieldOffset(0xC20)]
    [Source("C11250 sets it from the join data; B8F0F0 hands it to the spawn search 1273620, which uses it only while IsOwnWorld is false")]
    public Vector3 JoinPosition;

    /// <summary>Rotation to spawn with in another world, in radians.</summary>
    [FieldOffset(0xC30)]
    [Source("C11250 fills the Y angle from the join data; B8F090 hands it to 1273620 with JoinPosition")]
    public Vector4 JoinRotation;

    /// <summary>ID of the point to spawn at in another world, all zero and -1 to use the position.</summary>
    [FieldOffset(0xC40)]
    [Source("1151AA0 sets it through B90B20; B8F0D0 hands it to the spawn search 1273620, which uses it before JoinPosition while IsOwnWorld is false")]
    public fixed byte JoinPoint[12];

    /// <summary>Not named yet. Seen: copied to another object; set to -1.</summary>
    [FieldOffset(0xC4C)]
    public uint Unk_C4C;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0xC58)]
    public uint Unk_C58;

    /// <summary>Not named yet. Seen: returned by B8FB60; set to 0; set to 1.</summary>
    [FieldOffset(0xC70)]
    public byte Unk_C70;

    /// <summary>ID of the point the arena puts the player at, all zero and -1 for none.</summary>
    [FieldOffset(0xC74)]
    [Source("the arena steps set it (114BDF3, 114CBB2 through B90360); B8E440 hands it to the spawn search 1273620, which uses it first in another world")]
    public fixed byte SpawnPoint[12];

    /// <summary>Not named yet. Seen: returned by B8FAC0; passed as xmm0 to B90040; asked for through B8FAC0 by B6B530.</summary>
    [FieldOffset(0xC80)]
    public ushort Unk_C80;

    /// <summary>ID of the point the map was last started at. Also written into the save.</summary>
    [FieldOffset(0xC84)]
    [Source("B90A90 sets it with StartMapId from the map start steps (12673EF, 126798C, 1281BFE) and from B02B60; 47B680 saves it through B8EEF0")]
    public fixed byte StartPoint[12];

    /// <summary>Packed ID of the map StartPoint is in.</summary>
    [FieldOffset(0xC90)]
    [Source("B90A90 sets it with StartPoint; 47B680 saves both")]
    public int StartMapId;

    /// <summary>ID of the point the player starts at in the map, all zero and -1 for none.</summary>
    [FieldOffset(0xCA4)]
    [Source("B90390 sets it and falls back to a row found by 15914D0 (BonfireWarpParam) when it gets an empty point")]
    public fixed byte RespawnPoint[12];

    /// <summary>An event script asked for the effects that depend on the number of players.</summary>
    [FieldOffset(0xCB0)]
    [Source("A79900 (EMEVD 2009[04] Activate Multiplayer-dependant Buffs) sets it through B90940, 1271A30 clears it")]
    public bool IsMultiplayerBuffActive;

    /// <summary>Which arrangement of the map is used: 0 normal, 1 alternate, 255 none. The game never changes it.</summary>
    [FieldOffset(0xCB1)]
    [Source("compared with 0, 1 and FF by the draw group code 6533F43, 655720B and 5BF19E3; no code writes it")]
    public byte AlternateWorldState;

    /// <summary>Not named yet. Seen: compared with 1; returned by B8FAF0; passed as xmm0 to CD74F0.</summary>
    [FieldOffset(0xCB2)]
    public byte Unk_CB2;

    /// <summary>One bit for each save file that should be written: bit 0 character, 1 custom colors, 2 to 6 the five tabs with AC data, 7 user images, 8 battle logs, 9 options, 10 regulation, 11 start data of a new game, 12 data to convert.</summary>
    [FieldOffset(0xCB4)]
    [Source("B90140, B90180, B901C0 and B91440 set bits by save file type; the names are at 3B6DE90, the order of writing at 4F305F0")]
    public uint SaveRequestBits;

    /// <summary>Not named yet. Seen: compared with 0; returned by B8EB30; passed as r8 to B91870.</summary>
    [FieldOffset(0xCB8)]
    public byte Unk_CB8;

    [FieldOffset(0xCBC)]
    [Source("world reload trace: a slot here makes the game load it")]
    public int LoadRequestSlot;

    /// <summary>The ending was reached and the credits are to run.</summary>
    [FieldOffset(0xCC0)]
    [Source("B167D4 sets it through B90250, B8EDF0 returns it, B8DC20 clears it for the title step (1283FD0, 1284880)")]
    public bool IsEndFlowRequested;

    /// <summary>Not named yet. Seen: returned by B8EE00; passed as xmm0 to B8DC30; asked for through B8EE00 by 1284880 step "TitleStep::STEP_GameStepWait".</summary>
    [FieldOffset(0xCC1)]
    public byte Unk_CC1;

    /// <summary>State of the running save or load job: 0 idle, 1 saving, 2 reading a save, 3 save read and waiting to be applied, 4 reading the options. 5 and 6 belong to jobs that never start.</summary>
    [FieldOffset(0xCC4)]
    [Source("B91AD0 and the load code set it, B8EF40 puts it back to 0 when a job ends; B90F60 sets 4 for the options file (DDCC80)")]
    public int SaveLoadState;

    /// <summary>Which file the running save or load job handles: 0 character, 1 custom colors, 2 to 6 AC data, 7 user images, 8 battle logs, 9 options, 10 regulation, 255 none.</summary>
    [FieldOffset(0xCC8)]
    [Source("B8EF40 sets FF when the job ends; same numbers as the bits of SaveRequestBits")]
    public byte RunningSaveFileType;

    /// <summary>A running save still has to be counted in SavesCompleted.</summary>
    [FieldOffset(0xCC9)]
    [Source("B91AD0 sets it when a save starts; B8EF40 then adds one to SavesCompleted and clears it")]
    public bool IsSaveCountPending;

    /// <summary>Number given to the next save.</summary>
    [FieldOffset(0xCCC)]
    [Source("B91AD0 raises it when a save starts; B8ED60 hands it out")]
    public int NextSaveNumber;

    /// <summary>Number of saves finished since the game started.</summary>
    [FieldOffset(0xCD0)]
    [Source("B8EF40 adds one when a save job ends")]
    public uint SavesCompleted;

    /// <summary>Progress of the save made before leaving the game: 0 none, 1 requested, 2 saving, 3 ready to leave.</summary>
    [FieldOffset(0xCD4)]
    [Source("B900B0 starts it, the save code raises it")]
    public int QuitSaveState;

    /// <summary>System time at which the save was last read.</summary>
    [FieldOffset(0xCD8)]
    [Source("B97FB0 stores the system time (2940F80) after reading a save")]
    public fixed long LoadedSaveTime[2];

    /// <summary>True while the game is in online mode, false in offline mode.</summary>
    [FieldOffset(0xCE8)]
    [Source("the CSNetworkFlowStep steps write it through B909D0 (STEP_Init 14EA2E0, STEP_OfflineModeWait 14EA3E0 writes false); 38 places ask for it through B8F9E0")]
    public bool IsOnlineMode;

    /// <summary>Not named yet. Seen: compared with 0; returned by B8FAD0; passed as xmm0 to 13458A4.</summary>
    [FieldOffset(0xCE9)]
    public byte Unk_CE9;

    /// <summary>Not named yet. Seen: compared with 0; returned by B8FAE0; passed as xmm0 to 65CF0BE.</summary>
    [FieldOffset(0xCEA)]
    public byte Unk_CEA;

    /// <summary>True while the player is in their own world, false in the world of another player. The own world is then kept in the stored states.</summary>
    [FieldOffset(0xCEB)]
    [Source("B8F970 returns it; B8FBD0, B96BC0 and B98430 store the running world only when it is set")]
    public bool IsOwnWorld;

    /// <summary>Not named yet. Seen: returned by B8FA10; passed as xmm0 to B8EED0; asked for through B8FA10 by 1269760 sets up or destroys CS::MoveMapStep.</summary>
    [FieldOffset(0xCED)]
    public byte Unk_CED;

    /// <summary>Not named yet. Seen: returned by B8EED0; passed as xmm0 to 498CA0; passed as xmm0 to 12715B0.</summary>
    [FieldOffset(0xCF0)]
    public uint Unk_CF0;

    /// <summary>Not named yet. Seen: returned by B8FA00; passed as xmm0 to B8EDB0; passed as xmm0 to B8EDD0.</summary>
    [FieldOffset(0xCF4)]
    public byte Unk_CF4;

    /// <summary>Not named yet. Seen: returned by B8EDD0; set to argument rcx; asked for through B8EDD0 by 47B900.</summary>
    [FieldOffset(0xCF8)]
    public uint Unk_CF8;

    /// <summary>Position the character is loaded at, relative to the map in SavedPositionMapId.</summary>
    [FieldOffset(0xD00)]
    [Source("B97EB0 takes it from the save")]
    public Vector3 SavedPosition;

    /// <summary>Packed ID of the map SavedPosition is relative to.</summary>
    [FieldOffset(0xD0C)]
    [Source("B97EB0 takes it from the save with SavedPosition")]
    public int SavedPositionMapId;

    /// <summary>Rotation the character is loaded with.</summary>
    [FieldOffset(0xD10)]
    [Source("B97EB0 takes it from the save with SavedPosition")]
    public Vector4 SavedRotation;

    /// <summary>True when SavedPosition can be used.</summary>
    [FieldOffset(0xD28)]
    [Source("B97EB0 takes it from the save with SavedPosition")]
    public bool HasSavedPosition;

    /// <summary>Packed ID of the map the character was last saved in.</summary>
    [FieldOffset(0xD30)]
    [Source("B97FB0 takes it from the save header, B98430 writes it there, B91200 copies it to TargetMapId")]
    public int SavedMapId;

    /// <summary>Not named yet. Seen: set to a calculation with argument rcx; returned by B8F080; set to argument rcx.</summary>
    [FieldOffset(0xD34)]
    public uint Unk_D34;

    /// <summary>Last safe place of the player, relative to the map in FallReturnMapId. The player is put back here after falling out of the map when FallReturnPoint is not set.</summary>
    [FieldOffset(0xD40)]
    [Source("126E570 (map start) and 1276920 (while the player stands on safe ground) store it through B90DD0, EMEVD 2000[13] through B902A0; CSFallDeadStep 17C5D10 reads it through B8E760")]
    public Vector3 FallReturnPosition;

    /// <summary>Packed ID of the map FallReturnPosition is relative to.</summary>
    [FieldOffset(0xD4C)]
    [Source("written with FallReturnPosition by B97DD0 and B96860")]
    public int FallReturnMapId;

    /// <summary>Rotation that belongs to FallReturnPosition.</summary>
    [FieldOffset(0xD50)]
    [Source("written with FallReturnPosition")]
    public Vector4 FallReturnRotation;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0xD60)]
    public ulong Unk_D60;

    /// <summary>True when FallReturnPosition can be used.</summary>
    [FieldOffset(0xD68)]
    [Source("written with FallReturnPosition; B952B0 tests it")]
    public bool HasFallReturnPosition;

    /// <summary>Not named yet. Seen: set to a calculation with argument rcx; returned by B8E780; passed as xmm0 to B8E740.</summary>
    [FieldOffset(0xD70)]
    public uint Unk_D70;

    /// <summary>ID of the point the player is put back at after falling out of the map, all zero and -1 for none.</summary>
    [FieldOffset(0xD74)]
    [Source("EMEVD 2000[12] (A7ADC1) sets it through B90D90, 126E6E2 clears it at the map start; CSFallDeadStep STEP_WarpPlayer 17C5D10 prefers it to the position")]
    public fixed byte FallReturnPoint[12];

    /// <summary>ID of the point that gives the camera direction after falling out of the map, all zero and -1 for none.</summary>
    [FieldOffset(0xD80)]
    [Source("EMEVD 2000[12] sets it as the second point through B90D90; 17C5D10 turns the camera like this point after the warp")]
    public fixed byte FallReturnCameraPoint[12];

    /// <summary>Not named yet. Seen: returned by B8FB50; passed as xmm0 to B8FAC0; asked for through B8FB50 by B6B530.</summary>
    [FieldOffset(0xD8C)]
    public byte Unk_D8C;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xD8D)]
    public byte Unk_D8D;

    /// <summary>Position of the player when it was last recorded, in world (physics) coordinates, not relative to the map. Nothing reads it.</summary>
    [FieldOffset(0xD90)]
    [Source("1276920 sets it through B90F30 while the player stands on safe ground; its getter B8EF20 has no callers")]
    public Vector4 LastSafePosition;

    /// <summary>Rotation of the player when it was last recorded.</summary>
    [FieldOffset(0xDA0)]
    [Source("B90F30 sets it with LastSafePosition")]
    public Vector4 LastSafeRotation;

    /// <summary>True when LastSafePosition was recorded.</summary>
    [FieldOffset(0xDB0)]
    [Source("B90F30 sets it with LastSafePosition, B8FD40 clears it")]
    public bool HasLastSafePosition;

    [FieldOffset(0xDB8)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask;

    /// <summary>Not named yet. Seen: returned by B8FB20; set to 0; set to 1.</summary>
    [FieldOffset(0xE00)]
    public byte Unk_E00;

    /// <summary>Size in bytes of OtherWorldCharacterState.</summary>
    [FieldOffset(0xE04)]
    [Source("B970C0 stores it with OtherWorldCharacterState, B8E520 hands both out")]
    public int OtherWorldCharacterStateSize;

    /// <summary>Stored characters of the other world.</summary>
    [FieldOffset(0xE08)]
    [Source("B970C0 allocates it, B8CC60 frees it")]
    public nint OtherWorldCharacterState;

    /// <summary>Size in bytes of CharacterState.</summary>
    [FieldOffset(0xE10)]
    [Source("B970C0 stores it; B96BC0 writes it to the save")]
    public int CharacterStateSize;

    /// <summary>Stored characters of the player's own world, kept while they are in another world.</summary>
    [FieldOffset(0xE18)]
    [Source("B96BC0 writes it to the save in place of the data of WorldChrMan when the player is in another world")]
    public nint CharacterState;

    /// <summary>Size in bytes of OtherWorldAssetState.</summary>
    [FieldOffset(0xE20)]
    [Source("B97340 stores it with OtherWorldAssetState")]
    public int OtherWorldAssetStateSize;

    /// <summary>Stored assets of the other world.</summary>
    [FieldOffset(0xE28)]
    [Source("B97340 allocates it, B923D0 frees it")]
    public nint OtherWorldAssetState;

    /// <summary>Size in bytes of AssetState.</summary>
    [FieldOffset(0xE30)]
    [Source("B97340 stores it; B96BC0 writes it to the save")]
    public int AssetStateSize;

    /// <summary>Stored assets of the player's own world.</summary>
    [FieldOffset(0xE38)]
    [Source("B96BC0 writes it to the save in place of the data of CSWorldGeomMan when the player is in another world")]
    public nint AssetState;

    /// <summary>Size in bytes of OtherWorldStageDrawState.</summary>
    [FieldOffset(0xE40)]
    [Source("B97200 stores it with OtherWorldStageDrawState")]
    public int OtherWorldStageDrawStateSize;

    /// <summary>Stored drawing state of the other world's map.</summary>
    [FieldOffset(0xE48)]
    [Source("B97200 allocates it, B92320 frees it")]
    public nint OtherWorldStageDrawState;

    /// <summary>Size in bytes of StageDrawState.</summary>
    [FieldOffset(0xE50)]
    [Source("B97200 stores it; B96BC0 writes it to the save")]
    public int StageDrawStateSize;

    /// <summary>Stored drawing state of the map in the player's own world.</summary>
    [FieldOffset(0xE58)]
    [Source("B96BC0 writes it to the save in place of the data of CS::StageRend (151EF50) when the player is in another world")]
    public nint StageDrawState;

    /// <summary>Size in bytes of InitialSaveData.</summary>
    [FieldOffset(0xE60)]
    [Source("B969D0 stores it with InitialSaveData")]
    public int InitialSaveDataSize;

    /// <summary>Copy of the state a new game starts with.</summary>
    [FieldOffset(0xE68)]
    [Source("B969D0 writes a whole save into it when it is empty and reads it back later; the title step 1284350 and two menu jobs call it")]
    public nint InitialSaveData;

    /// <summary>Size in bytes of TalkState.</summary>
    [FieldOffset(0xE70)]
    [Source("B97430 stores it, B8F160 hands it to CSWorldTalkMan 17B9440")]
    public int TalkStateSize;

    /// <summary>Stored state of the talk scripts.</summary>
    [FieldOffset(0xE78)]
    [Source("CSWorldTalkMan 17B9440 reads it back, B8DC50 frees it")]
    public nint TalkState;

    /// <summary>Not named yet. Seen: compared with 1; returned by B8E88F; set to argument rcx.</summary>
    [FieldOffset(0xE80)]
    public byte Unk_E80;

    /// <summary>Not named yet. Seen: set to a new object of 1B0h bytes; points to an object: reads its +0 (UInt64); returned by B9003F.</summary>
    [FieldOffset(0xE88)]
    public GameMan_E88* Unk_E88;

    /// <summary>The stored checkpoint of the mission, 0 when there is none.</summary>
    [FieldOffset(0xE90)]
    [Source("B8FBD0 points it at CheckpointBuffer when a checkpoint is saved, B8F930 compares it with 0, B8E100 clears it")]
    public nint Checkpoint;

    /// <summary>Memory for one checkpoint, 768 KB.</summary>
    [FieldOffset(0xE98)]
    [Source("B8F220 allocates C0000 bytes for it, B8FBD0 clears and fills it")]
    public nint CheckpointBuffer;

    /// <summary>MissionParam ID of the mission the checkpoint belongs to, -1 when there is none.</summary>
    [FieldOffset(0xEA0)]
    [Source("B8FBD0 stores its first argument; the restart job B003E0 passes it to B90A10 as the mission to load")]
    public int CheckpointMissionId;

    /// <summary>ID of the point the player restarts at.</summary>
    [FieldOffset(0xEA4)]
    [Source("B8FBD0 copies it from its second argument")]
    public fixed byte CheckpointPoint[12];

    /// <summary>Packed ID of the map of the checkpoint.</summary>
    [FieldOffset(0xEB0)]
    [Source("B8FBD0 copies it from its third argument; MoveMapStep STEP_MsbLoadWait reads it")]
    public int CheckpointMapId;

    /// <summary>The map is loaded again to go on from the checkpoint.</summary>
    [FieldOffset(0xEB4)]
    [Source("the menu job B003E0 sets it after raising the retry count of CSEventState; STEP_MsbLoadWait and STEP_InitAnim test it, 126C4D9 and 1270946 clear it")]
    public bool IsRestartFromCheckpoint;

    /// <summary>Not named yet. Seen: returned by B8F8D0; set through B90700 to 1, by 14E3F40; set to argument rcx.</summary>
    [FieldOffset(0xEBC)]
    public byte Unk_EBC;

    /// <summary>Not named yet. Seen: returned by B8F510; set to argument rcx.</summary>
    [FieldOffset(0xEBD)]
    public byte Unk_EBD;

    /// <summary>The mission is played in hard mode: stronger enemies, its own ranks and no checkpoints.</summary>
    [FieldOffset(0xEBE)]
    [Source("D56CC0 sets it at a sortie from the replay menu whose mode is 1; 10D3C20 then takes the mission result list the game calls \"Hard\" (4CAA298); B8FBD0 saves no checkpoint while it is set, 9613D0 gives NPCs one more SpEffect")]
    public bool IsHardMode;

    /// <summary>The mission is played again from the replay menu.</summary>
    [FieldOffset(0xEBF)]
    [Source("D56CED sets it through B904B0 for a sortie from the replay menu, 5068D0 and F17180 clear it; 1718340 writes it to the play log as \"mission_is_replay\"")]
    public bool IsMissionReplay;

    /// <summary>Not named yet. Seen: returned by 2478291.</summary>
    [FieldOffset(0xECD)]
    public byte Unk_ECD;

    /// <summary>Not named yet. Seen: returned by 600BED5.</summary>
    [FieldOffset(0xECE)]
    public byte Unk_ECE;

    /// <summary>Not named yet. Seen: returned by 1A77351.</summary>
    [FieldOffset(0xECF)]
    public byte Unk_ECF;

    /// <summary>Not named yet. Seen: compared with 0; set to argument rcx.</summary>
    [FieldOffset(0xED0)]
    public byte Unk_ED0;

    /// <summary>Test switch: map event scripts don't run.</summary>
    [FieldOffset(0xED1)]
    [Source("B8E910 ors it with the other switches and CSEmkSystem asks for it")]
    public bool IsEventScriptDisabled;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xED2)]
    public byte Unk_ED2;

    /// <summary>Not named yet. Seen: returned by 193D991.</summary>
    [FieldOffset(0xED3)]
    public byte Unk_ED3;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xED4)]
    public ulong Unk_ED4;

    /// <summary>Not named yet. Seen: points to a table of 1-byte steps (UInt16); is an index into a table; compared with 0.</summary>
    [FieldOffset(0xEDC)]
    public byte Unk_EDC;

    /// <summary>Not named yet. Seen: compared with 0; returned by B8EB00; asked for through B8EB00 by B52E10.</summary>
    [FieldOffset(0xEDD)]
    public byte Unk_EDD;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xEDE)]
    public byte Unk_EDE;

    /// <summary>Not named yet. Seen: returned by B8E8A0.</summary>
    [FieldOffset(0xEDF)]
    public byte Unk_EDF;

    /// <summary>Not named yet. Seen: returned by B8E8B0; set to 0.</summary>
    [FieldOffset(0xEE0)]
    public ushort Unk_EE0;

    /// <summary>Not named yet. Seen: set to the result of 14A0280; returned by B8EB40.</summary>
    [FieldOffset(0xEE2)]
    public byte Unk_EE2;

    /// <summary>Test switch for the route search of horses.</summary>
    [FieldOffset(0xEE3)]
    [Source("constructor B8ADF0 reads the setting Havok.AI.IsEnableHorseRouteTest, 5DBE70 and 8FD1C0 ask for it")]
    public bool UseHorseRouteTest;

    /// <summary>Not named yet. Seen: set to 0; set to 1.</summary>
    [FieldOffset(0xEE4)]
    public byte Unk_EE4;

    /// <summary>Not named yet. Seen: returned by B8F5E0; passed as xmm0 to 6D8920; set to argument rcx.</summary>
    [FieldOffset(0xEE5)]
    public byte Unk_EE5;

    /// <summary>Path of a test save. Empty in the retail game.</summary>
    [FieldOffset(0xEE8)]
    [Source("constructor B8ADF0; B91170, B8EB60 and B90FB0 skip reading the save while its text isn't empty")]
    public FD4FilePathBase_tag_FD4_FILEPATH_BASE_DLSTRING TestSavePath;

    /// <summary>Not named yet. Seen: returned by B8FB00; passed as xmm0 to 292A3B0; asked for through B8FB00 by 12637E0 step "InGameStep::STEP_RequestWait".</summary>
    [FieldOffset(0xF20)]
    public ushort Unk_F20;

    /// <summary>Not named yet. Seen: passed as xmm0 to 66755DC.</summary>
    [FieldOffset(0xFB0)]
    public Vector4 Unk_FB0;
}
