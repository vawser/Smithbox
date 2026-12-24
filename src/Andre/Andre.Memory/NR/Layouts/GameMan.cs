using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::GameMan. Game flow state: which map to load, where the player comes back, save requests, the map pattern of the expedition, and the stored state of the player's own world while they are elsewhere.</summary>
[GameClass("CS::GameMan", Vtable = 0x2C325D8, Size = 0xED0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xED0)]
public unsafe struct GameMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The current map is ended and the target map is loaded when this is set.</summary>
    [FieldOffset(0x10)]
    [Source("6B1640 sets it, 6AE1C0 reads it, 6B06E0")]
    public bool IsMapMoveRequested;

    /// <summary>Packed ID of the map to load, -1 for none.</summary>
    [FieldOffset(0x14)]
    [Source("6B1640 writes it")]
    public int TargetMapId;

    /// <summary>Copy of the in-game date and time that is restored after a map load.</summary>
    [FieldOffset(0x18)]
    [Source("6B04E0 stores it")]
    public fixed long SavedWorldTime[2];

    /// <summary>Copy of the weather that is restored after a map load: the map area number, then the weather ID. It is only used when the loaded map is in that area.</summary>
    [FieldOffset(0x28)]
    [Source("6B0500 stores it")]
    public fixed short SavedWeather[2];

    /// <summary>Entity ID of the start point to spawn at in the map to load, 0 for none.</summary>
    [FieldOffset(0x34)]
    [Source("6B1640 writes it, 6ADBB0 reads it")]
    public int TargetStartPointId;

    /// <summary>Random numbers of the game flow code.</summary>
    [FieldOffset(0x38)]
    [Source("vtable of an embedded CS::CSRandXorshift, whose own fields aren't traced")]
    public nint Random;

    /// <summary>Random numbers of the flask refill rolls.</summary>
    [FieldOffset(0x50)]
    [Source("vtable of an embedded CS::CSRandSfmt, whose own fields aren't traced")]
    public nint FlaskRandom;

    /// <summary>Position the player is placed at after a map load.</summary>
    [FieldOffset(0xA50)]
    [Source("6B03E0 set by the spawn search C38C30, 6AD8C0 read by C371F0 and C38B30")]
    public Vector4 SpawnPosition;

    /// <summary>Rotation the player is placed with after a map load.</summary>
    [FieldOffset(0xA60)]
    [Source("6B03C0")]
    public Vector4 SpawnRotation;

    [FieldOffset(0xA70)]
    [Source("world reload trace")]
    public int SaveSlot;

    /// <summary>Packed ID of the map to enter in the other world.</summary>
    [FieldOffset(0xA74)]
    [Source("6AE0C0 reads it; 6AE440 resets it to -1")]
    public int JoinMapId;

    /// <summary>Position to arrive at in the other world, relative to the map.</summary>
    [FieldOffset(0xA78)]
    [Source("6AE100")]
    public Vector3 JoinPosition;

    /// <summary>Rotation to arrive with in the other world, in radians.</summary>
    [FieldOffset(0xA90)]
    [Source("6B05BF writes it, 6AE440 clears it")]
    public Vector4 JoinRotation;

    /// <summary>Entity ID of the point to arrive at in the other world, 0 to use the position.</summary>
    [FieldOffset(0xAA0)]
    [Source("6AE0E0 reads it, 6B0620 writes it")]
    public int JoinPointEntityId;

    /// <summary>Ceremony that runs in the world to enter.</summary>
    [FieldOffset(0xAA4)]
    [Source("inferred: 6AE090, read by C284B0 next to ReturnCeremonyId (6AE140)")]
    public int JoinCeremonyId;

    [FieldOffset(0xAAC)]
    public byte Unk_AAC;

    /// <summary>Map to go back to when the player returns to their own world.</summary>
    [FieldOffset(0xAB0)]
    [Source("6AE160 reads it, 6B067F writes it")]
    public int ReturnMapId;

    /// <summary>Position to go back to in the player's own world.</summary>
    [FieldOffset(0xAB4)]
    [Source("6AE1A0")]
    public Vector3 ReturnPosition;

    /// <summary>Rotation to go back to in the player's own world.</summary>
    [FieldOffset(0xAC0)]
    [Source("6AE120 reads it, 6B0650 writes it")]
    public Vector4 ReturnRotation;

    /// <summary>Ceremony that was running when the return state was stored.</summary>
    [FieldOffset(0xAD0)]
    [Source("6AE140 reads it, 6B0670 writes it")]
    public int ReturnCeremonyId;

    /// <summary>Entity ID of the point to go back to in the player's own world, 0 to use the position.</summary>
    [FieldOffset(0xAD4)]
    [Source("6AE180 reads it, 6B0690 writes it")]
    public int ReturnPointEntityId;

    /// <summary>True when a return place in the player's own world is stored.</summary>
    [FieldOffset(0xAD8)]
    [Source("6B2490 sets it; 6AEC10 read by the spawn code C38C30")]
    public bool HasReturnState;

    /// <summary>True when the next spawn is at a point given by its entity ID.</summary>
    [FieldOffset(0xAD9)]
    [Source("6AEBE0, read by C38C30 and C28190")]
    public bool IsWarpToPoint;

    /// <summary>Entity ID of the point the player comes back at after a death.</summary>
    [FieldOffset(0xADC)]
    [Source("6ADDA0, read by C28190, C38C30, 5B6A00 and 5BCA40")]
    public int RespawnPointEntityId;

    /// <summary>Entity ID of the point to warp to, used once in place of the respawn point. 0 for none.</summary>
    [FieldOffset(0xAE0)]
    [Source("6B05A0 writes it; 6ADDC0; C38C30 uses it instead of the respawn point when set")]
    public int WarpPointEntityId;

    [FieldOffset(0xAE4)]
    public byte Unk_AE4;

    /// <summary>Saves the character slot when set.</summary>
    [FieldOffset(0xAE5)]
    [Source("6AF640 sets it, 6ADD00 reads it, 6ABA90 clears it")]
    public bool IsSaveRequested;

    /// <summary>Saves the data shared by all slots (profile and options) when set; the character is saved along with it.</summary>
    [FieldOffset(0xAE6)]
    [Source("6AF740 sets it, 6ADC50 reads it, 6ABA50 clears it")]
    public bool IsProfileSaveRequested;

    [FieldOffset(0xAE7)]
    public byte Unk_AE7;

    [FieldOffset(0xAE8)]
    public byte Unk_AE8;

    [FieldOffset(0xAEA)]
    public byte Unk_AEA;

    [FieldOffset(0xAEC)]
    [Source("world reload trace: a slot here makes the game load it")]
    public int LoadRequestSlot;

    /// <summary>The tutorial expedition is loaded when set.</summary>
    [FieldOffset(0xAF0)]
    [Source("6AF910 sets it, 6ADD90 read by C27870; the tutorial uses map pattern 800000")]
    public bool IsTutorialRequested;

    [FieldOffset(0xAF1)]
    public byte Unk_AF1;

    [FieldOffset(0xAF2)]
    public byte Unk_AF2;

    [FieldOffset(0xAF3)]
    public byte Unk_AF3;

    [FieldOffset(0xAF4)]
    public uint Unk_AF4;

    /// <summary>State of the running save or load job: 0 idle, 1 saving, 2 reading a save, 3 save read and waiting to be applied, 4 and 7 other jobs.</summary>
    [FieldOffset(0xAF8)]
    [Source("6AEAC0 compares it with 1, 6AEAA0 with 2, 6AEA80 with 7; 6ADA70 sets 3, 6B0FC0 sets 4")]
    public int SaveLoadState;

    /// <summary>System time of the last character save.</summary>
    [FieldOffset(0xB00)]
    [Source("6AF640 compares it with the clock before it requests a save")]
    public fixed long LastSaveTime[2];

    /// <summary>System time of the last save of the shared data.</summary>
    [FieldOffset(0xB10)]
    [Source("6AF740 compares it with the clock before it requests a profile save")]
    public fixed long LastProfileSaveTime[2];

    [FieldOffset(0xB30)]
    public byte Unk_B30;

    [FieldOffset(0xB34)]
    public uint Unk_B34;

    /// <summary>Number of saves finished since the game started.</summary>
    [FieldOffset(0xB38)]
    [Source("6ADE00, 6ADE60, 6ADEB0 and 6ADF10 count it up; 6AEB60 reads it")]
    public uint SavesCompleted;

    /// <summary>Progress of the save made before leaving the game: 0 none, 1 requested, 2 saving, 3 ready to leave.</summary>
    [FieldOffset(0xB3C)]
    [Source("6AEA30 waits for 3; 6ADC50 and 6ADD00 check it")]
    public int QuitSaveState;

    /// <summary>True while the game is in online mode, false in offline mode.</summary>
    [FieldOffset(0xB40)]
    [Source("6AEAE0 reads it, 6B052F sets it")]
    public bool IsOnlineMode;

    [FieldOffset(0xB41)]
    public byte Unk_B41;

    /// <summary>True while the player is in their own world, false in the world of another player. The own world is then kept in the stored states.</summary>
    [FieldOffset(0xB42)]
    [Source("the constructor sets 1; when it is not 0, 6B9D50 saves the live world and 6AD500, 6AD79E, 6AD670 and 6AD4A0 give the state of the own world")]
    public bool IsOwnWorld;

    [FieldOffset(0xB43)]
    public byte Unk_B43;

    /// <summary>True when the map pattern of the expedition was chosen.</summary>
    [FieldOffset(0xB44)]
    [Source("6B06F0 (SetupMapPatternInfo) sets 0 at its start and 1 at its end")]
    public bool IsMapPatternReady;

    /// <summary>True when the fourth map change of ShiftingEarth is active.</summary>
    [FieldOffset(0xB45)]
    [Source("6B06F0 sets it when ShiftingEarth is 4 and then stores weather group 998; 6AF200 read by 26 map functions")]
    public bool IsShiftingEarth4;

    /// <summary>Map change of the expedition, which the code calls a disaster: 0 for none.</summary>
    [FieldOffset(0xB46)]
    [Source("6B06F0 stores it: number in the event flag table 2C32510 of the flag that is on; CalcGetReplaceMapIdByDisaster (6AB7A0) replaces maps by it")]
    public byte ShiftingEarth;

    /// <summary>Map pattern asked for.</summary>
    [FieldOffset(0xB48)]
    [Source("6AF3EF writes it, 6B06F0 uses it")]
    public int RequestedMapPatternId;

    /// <summary>Map pattern of the current expedition. 800000 is the tutorial.</summary>
    [FieldOffset(0xB4C)]
    [Source("6B06F0 stores the pattern it chose; 6AD3E0 looks it up")]
    public int MapPatternId;

    /// <summary>Random seed asked for.</summary>
    [FieldOffset(0xB54)]
    [Source("6AF3E0 writes it, 6B06F0 uses it")]
    public int RequestedMapPatternSeed;

    /// <summary>Random seed of the current expedition.</summary>
    [FieldOffset(0xB58)]
    [Source("6B06F0 stores it; 6AD870 also seeds the random enemies and the shop stock")]
    public int MapPatternSeed;

    /// <summary>Start pattern asked for.</summary>
    [FieldOffset(0xB5C)]
    [Source("6AF400 writes it, 6B5EE6 clears it")]
    public int RequestedStartPatternId;

    /// <summary>Start pattern of the current expedition.</summary>
    [FieldOffset(0xB60)]
    [Source("6B06F0 stores it; 6AD890 read by C27870 and C38C30, which pass it to E80AD0")]
    public int StartPatternId;

    /// <summary>Kind of expedition the map pattern was chosen for.</summary>
    [FieldOffset(0xB64)]
    [Source("6B06F0 copies it from GameDataMan PlayMode")]
    public byte MapPatternPlayMode;

    /// <summary>Map lot condition asked for.</summary>
    [FieldOffset(0xB65)]
    [Source("6B06F0 reads it, 6B5EE6 clears it")]
    public byte RequestedMapLotCondition;

    /// <summary>Condition that picks among the map lots of the pattern.</summary>
    [FieldOffset(0xB66)]
    [Source("6B06F0 stores it; 6B8D00 compares it with the MapPatternMapLot condition")]
    public byte MapLotCondition;

    [FieldOffset(0xB67)]
    public byte Unk_B67;

    /// <summary>Group of WeatherParam rows the map pattern asks for, the millions of the row ID.</summary>
    [FieldOffset(0xB6C)]
    [Source("6B06F0 stores it; 6628F0 adds it x 1,000,000 to the WeatherParam row ID")]
    public ushort WeatherRowGroup;

    [FieldOffset(0xB6E)]
    public uint Unk_B6E;

    [FieldOffset(0xB72)]
    public ushort Unk_B72;

    [FieldOffset(0xB88)]
    public ulong Unk_B88;

    [FieldOffset(0xB90)]
    public ulong Unk_B90;

    [FieldOffset(0xB98)]
    public ulong Unk_B98;

    [FieldOffset(0xBA0)]
    public ulong Unk_BA0;

    [FieldOffset(0xBA8)]
    public ulong Unk_BA8;

    [FieldOffset(0xBB0)]
    public byte Unk_BB0;

    /// <summary>Map pattern an event script forces for the next setup.</summary>
    [FieldOffset(0xBB4)]
    [Source("6AF330 called by EMEVD code 58CBA0; 6B06F0 uses it once and clears it")]
    public int DebugMapPatternId;

    [FieldOffset(0xBD0)]
    public ulong Unk_BD0;

    /// <summary>Lookup of map pattern data by pattern ID.</summary>
    [FieldOffset(0xBE0)]
    [Source("6AD3E0 walks it by MapPatternId")]
    public nint MapPatterns;

    [FieldOffset(0xBE8)]
    public ulong Unk_BE8;

    [FieldOffset(0xBF8)]
    public ulong Unk_BF8;

    /// <summary>Map pattern data being set up.</summary>
    [FieldOffset(0xC08)]
    [Source("6A7C20 allocates 54h bytes; 6B06F0 fills it")]
    public nint RequestedPatternInfo;

    /// <summary>Map pattern data in use.</summary>
    [FieldOffset(0xC10)]
    [Source("6B06F0 copies RequestedPatternInfo here; 6AD330 reads it for the world map")]
    public nint PatternInfo;

    /// <summary>Copy of the map pattern data.</summary>
    [FieldOffset(0xC18)]
    [Source("inferred: 6B06F0 and 6B5BF0 fill it with a converted copy (206FE0)")]
    public nint SentPatternInfo;

    [FieldOffset(0xC28)]
    public ulong Unk_C28;

    /// <summary>First of the pairs of depth and highest matching rating of that Deep of Night depth.</summary>
    [FieldOffset(0xC40)]
    [Source("6AB0A0 returns the first depth whose rating is at least the given one")]
    public nint DepthRatingsBegin;

    /// <summary>End of the depth and rating pairs.</summary>
    [FieldOffset(0xC48)]
    [Source("6AB0A0 stops here")]
    public nint DepthRatingsEnd;

    [FieldOffset(0xC58)]
    public uint Unk_C58;

    /// <summary>True when the player just arrived by a warp of an event script.</summary>
    [FieldOffset(0xC5C)]
    [Source("6B01F0 sets it from 6061F0 and C38C30; 6AE780 handed to the event script by 5C0560")]
    public bool IsEventWarpFinished;

    [FieldOffset(0xC5E)]
    public byte Unk_C5E;

    /// <summary>Position the character is loaded at, relative to the map in SavedPositionMapId.</summary>
    [FieldOffset(0xC60)]
    [Source("the save load 6B24A0 fills it, 6B97D0 saves it, 6AFA60 clears it; 6ADF80 reads it")]
    public Vector3 SavedPosition;

    /// <summary>Packed ID of the map SavedPosition is relative to.</summary>
    [FieldOffset(0xC6C)]
    [Source("6B24A0 fills it; 6ADF80 converts SavedPosition with it")]
    public int SavedPositionMapId;

    /// <summary>Rotation the character is loaded with.</summary>
    [FieldOffset(0xC70)]
    [Source("6B24A0 fills it, 6AFA60 clears it; 6ADF80 reads it")]
    public Vector4 SavedRotation;

    /// <summary>True when SavedPosition can be used.</summary>
    [FieldOffset(0xC80)]
    [Source("6B24A0 sets it with SavedPosition, 6AFA60 clears it")]
    public bool HasSavedPosition;

    /// <summary>Packed ID of the map the character was last saved in.</summary>
    [FieldOffset(0xC90)]
    [Source("6B24A0 fills it, 6B0462 sets it, 6AFA60 clears it; 6ADF60 reads it")]
    public int SavedMapId;

    [FieldOffset(0xC94)]
    public byte Unk_C94;

    /// <summary>True once an ending has started.</summary>
    [FieldOffset(0xC95)]
    [Source("6B0220 called by MoveMapStep _CheckEndingRequest C37420; 6AE7E0 stops the position save C3C810")]
    public bool IsEndingRunning;

    [FieldOffset(0xC96)]
    public byte Unk_C96;

    /// <summary>Position of the player when it was last recorded, in world (physics) coordinates, not relative to the map.</summary>
    [FieldOffset(0xCA0)]
    [Source("6B0F10 writes it, 6ADDE0 reads it")]
    public Vector4 LastSafePosition;

    /// <summary>Rotation of the player when it was last recorded.</summary>
    [FieldOffset(0xCB0)]
    [Source("6B0F10 writes it, 6ADDE0 reads it")]
    public Vector4 LastSafeRotation;

    /// <summary>Text ID of the place name to show after the load, 0 for none.</summary>
    [FieldOffset(0xCC0)]
    [Source("6B0400 writes it, 6AD8E0 reads it")]
    public int AreaNameTextId;

    /// <summary>Task that runs the update of this class.</summary>
    [FieldOffset(0xCC8)]
    [Source("6A7C20 constructs it")]
    public CSEzUpdateTask_CSEzTask UpdateTask;

    /// <summary>Position of the stored return point, relative to the target map.</summary>
    [FieldOffset(0xCF0)]
    [Source("6B04AC writes it, 6ADAFF reads it")]
    public Vector4 ReturnPointPosition;

    /// <summary>Rotation of the stored return point.</summary>
    [FieldOffset(0xD00)]
    [Source("6B04AC writes it with ReturnPointPosition")]
    public Vector4 ReturnPointRotation;

    /// <summary>True when a return point is stored.</summary>
    [FieldOffset(0xD10)]
    [Source("6B04AC sets it, 6AEBF0 reads it")]
    public bool HasReturnPoint;

    [FieldOffset(0xD13)]
    public byte Unk_D13;

    /// <summary>Size in bytes of OtherWorldCharacterState.</summary>
    [FieldOffset(0xD14)]
    [Source("6AD500 gives it to WorldChrMan 51CFF0 when IsOwnWorld is clear; 6AFFF0 writes it")]
    public int OtherWorldCharacterStateSize;

    /// <summary>Stored characters of the other world.</summary>
    [FieldOffset(0xD18)]
    [Source("6AD500; WorldChrMan state with the mark CHR, stored by 6AFFF0")]
    public nint OtherWorldCharacterState;

    /// <summary>Size in bytes of CharacterState.</summary>
    [FieldOffset(0xD20)]
    [Source("6AD500 when IsOwnWorld is set")]
    public int CharacterStateSize;

    /// <summary>Stored characters of the player's own world.</summary>
    [FieldOffset(0xD28)]
    [Source("6AD500; WorldChrMan state with the mark CHR")]
    public nint CharacterState;

    /// <summary>Size in bytes of OtherWorldAssetState.</summary>
    [FieldOffset(0xD30)]
    [Source("6AD79E; 6B02E0 writes it")]
    public int OtherWorldAssetStateSize;

    /// <summary>Stored assets of the other world.</summary>
    [FieldOffset(0xD38)]
    [Source("6AD79E gives it to CSWorldGeomMan 7118C0")]
    public nint OtherWorldAssetState;

    /// <summary>Size in bytes of AssetState.</summary>
    [FieldOffset(0xD40)]
    [Source("6AD79E when IsOwnWorld is set")]
    public int AssetStateSize;

    /// <summary>Stored assets of the player's own world.</summary>
    [FieldOffset(0xD48)]
    [Source("6AD79E gives it to CSWorldGeomMan 7118C0")]
    public nint AssetState;

    /// <summary>Size in bytes of FieldAssetState.</summary>
    [FieldOffset(0xD50)]
    [Source("711AC0 reads the state with it")]
    public int FieldAssetStateSize;

    /// <summary>Second stored block of asset state, kept apart from AssetState.</summary>
    [FieldOffset(0xD58)]
    [Source("711AC0 (CSWorldGeomMan) reads it, 6AB9C0 frees it")]
    public nint FieldAssetState;

    /// <summary>Size in bytes of OtherWorldGraceState.</summary>
    [FieldOffset(0xD60)]
    [Source("6AD670 read by C67EE0")]
    public int OtherWorldGraceStateSize;

    /// <summary>Stored graces of the other world.</summary>
    [FieldOffset(0xD68)]
    [Source("6AD670 read by CSNetBonfireDb C67EE0")]
    public nint OtherWorldGraceState;

    /// <summary>Size in bytes of GraceState.</summary>
    [FieldOffset(0xD70)]
    [Source("6AD670 when IsOwnWorld is set")]
    public int GraceStateSize;

    /// <summary>Stored graces of the player's own world.</summary>
    [FieldOffset(0xD78)]
    [Source("6AD670 read by CSNetBonfireDb C67EE0")]
    public nint GraceState;

    /// <summary>Size in bytes of OtherWorldFieldState.</summary>
    [FieldOffset(0xD80)]
    [Source("6AD4A0 read by 1850B0")]
    public int OtherWorldFieldStateSize;

    /// <summary>Stored field area state of the other world.</summary>
    [FieldOffset(0xD88)]
    [Source("6AD4A0 read by 1850B0")]
    public nint OtherWorldFieldState;

    /// <summary>Size in bytes of FieldState.</summary>
    [FieldOffset(0xD90)]
    [Source("6AD4A0 when IsOwnWorld is set")]
    public int FieldStateSize;

    /// <summary>Stored field area state of the player's own world.</summary>
    [FieldOffset(0xD98)]
    [Source("6AD4A0 read by 1850B0")]
    public nint FieldState;

    [FieldOffset(0xDA0)]
    public uint Unk_DA0;

    [FieldOffset(0xDA8)]
    public ulong Unk_DA8;

    /// <summary>One byte per checked part of the loaded player data: 1 when it matches the save.</summary>
    [FieldOffset(0xDB0)]
    [Source("6B24A0 writes the ten results, 6AE74C reads them; 6A7C20 sets 1")]
    public fixed byte SaveCheckResults[10];

    /// <summary>Role to enter another world with, a negative number, 0 for none.</summary>
    [FieldOffset(0xDBC)]
    [Source("6B0520 writes it, 6ADB7D reads it")]
    public int JoinRoleId;

    /// <summary>Kind of join to another world.</summary>
    [FieldOffset(0xDC0)]
    [Source("6AD8F0; 6AE7B0 compares it with 13")]
    public byte JoinType;

    /// <summary>
    /// Members of the party.<br/>
    /// Points to a CS::PartyMemberInfo<br/>
    /// </summary>
    [FieldOffset(0xDC8)]
    [Source("6A7C20 creates it")]
    public nint PartyMemberInfo;

    [FieldOffset(0xDD0)]
    public ulong Unk_DD0;

    [FieldOffset(0xDD8)]
    public ulong Unk_DD8;

    [FieldOffset(0xDE0)]
    public ulong Unk_DE0;

    [FieldOffset(0xDE8)]
    public ulong Unk_DE8;

    [FieldOffset(0xDF2)]
    public uint Unk_DF2;

    [FieldOffset(0xDF6)]
    public byte Unk_DF6;

    /// <summary>Points gathered towards a refill of both flasks, 10000 is certain.</summary>
    [FieldOffset(0xDF8)]
    [Source("6AB130 adds NpcParam.estusFlaskLotPoint or failedLotPointAdd and rolls against 10000; success refills both and clears all three")]
    public ushort BothFlaskRecoveryPoints;

    /// <summary>Points gathered towards a refill of the Crimson flask, 10000 is certain.</summary>
    [FieldOffset(0xDFA)]
    [Source("6AB130 adds the HP flask points of NpcParam (236 or 23C) and rolls against 10000; the result goes to 66BD60")]
    public ushort HpFlaskRecoveryPoints;

    /// <summary>Points gathered towards a refill of the Cerulean flask, 10000 is certain.</summary>
    [FieldOffset(0xDFC)]
    [Source("6AB130 adds the FP flask points of NpcParam (238 or 23E) and rolls against 10000; the result goes to 66BDA0")]
    public ushort FpFlaskRecoveryPoints;

    [FieldOffset(0xE08)]
    public ulong Unk_E08;

    [FieldOffset(0xE10)]
    public byte Unk_E10;

    [FieldOffset(0xE11)]
    public byte Unk_E11;

    [FieldOffset(0xE14)]
    public byte Unk_E14;

    [FieldOffset(0xE15)]
    public byte Unk_E15;

    [FieldOffset(0xE16)]
    public byte Unk_E16;

    [FieldOffset(0xE17)]
    public byte Unk_E17;

    [FieldOffset(0xE18)]
    public byte Unk_E18;

    [FieldOffset(0xE1A)]
    public byte Unk_E1A;

    [FieldOffset(0xE1B)]
    public byte Unk_E1B;

    [FieldOffset(0xE20)]
    public nint Unk_E20;

    [FieldOffset(0xE70)]
    public FD4FilePathBase_tag_FD4_FILEPATH_BASE_DLSTRING FD4FilePathBase_tag_FD4_FILEPATH_BASE_DLSTRING;

    /// <summary>Map to respawn in when nothing else is stored, -1 for the current map.</summary>
    [FieldOffset(0xEB4)]
    [Source("6B0430 writes it; 6A7C20 sets -1")]
    public int RespawnMapId;

    [FieldOffset(0xEB8)]
    public byte Unk_EB8;

    [FieldOffset(0xEC0)]
    public TWorldShiftMessageListenerProxy_GameMan TWorldShiftMessageListenerProxy_GameMan;
}
