using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWorldGeomIns. One asset (map object) of a map block; the static and the dynamic assets are built on it.</summary>
[GameClass("CS::CSWorldGeomIns", Vtable = 0x2A89E20, Size = 0x430)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x430)]
public unsafe struct CSWorldGeomIns
{
    [FieldOffset(0x0)]
    public FieldInsBase Base;

    /// <summary>The map block's asset list that owns the asset.</summary>
    [FieldOffset(0x10)]
    [Source("6A7930 and 6A78D0 put the asset into the update lists of this block")]
    public WorldBlockGeom* Block;

    /// <summary>The same block again, kept by the asset's info.</summary>
    [FieldOffset(0x18)]
    [Source("same block pointer kept by the info part, 6C6010 reads the block's flag through it")]
    public WorldBlockGeom* InfoBlock;

    /// <summary>AssetEnvironmentGeometryParam row of the asset.</summary>
    [FieldOffset(0x20)]
    [Source("6C6120 looks the model ID up in AssetEnvironmentGeometryParam (D256F0)")]
    public nint AssetParamRow;

    /// <summary>AssetEnvironmentGeometryParam row ID, made from the model name: AEG099_990 gives 99990.</summary>
    [FieldOffset(0x28)]
    [Source("6C6120 makes it from the model name with CD2FA0 and looks the param row up with it")]
    public int AssetParamId;

    /// <summary>The part in the map file; name, entity ID and entity groups are read from it. Assets made by the game have their own copy of the data.</summary>
    [FieldOffset(0x30)]
    [Source("vtable of an embedded CS::CSMsbPartsGeom, whose own fields aren't traced")]
    public nint MsbPart;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Display groups the asset belongs to, one bit each.</summary>
    [FieldOffset(0x90)]
    [Source("6C6120 copies the groups of the MSB part, 6C4380 joins the groups of a part's copies")]
    public fixed uint DisplayGroups[8];

    /// <summary>Environment map the asset asks for by number; negative for none.</summary>
    [FieldOffset(0x160)]
    [Source("CF0330 reads it from the MSB part, B34450 gives it to the environment map manager")]
    public short EnvMapId;

    /// <summary>hitCreateType of the param row: which collision is made for the asset.</summary>
    [FieldOffset(0x162)]
    [Source("6C6120 copies AssetEnvironmentGeometryParam.hitCreateType")]
    public byte HitCreateType;

    /// <summary>Not named yet. Seen: compared with 9; compared with 4; compared with 7.</summary>
    [FieldOffset(0x163)]
    public byte Unk_163;

    /// <summary>Distance in metres up to which the asset is drawn.</summary>
    [FieldOffset(0x164)]
    [Source("D461C0 reads PartsDrawParam.drawDist with drawFadeRange; 6CA320 makes the detail level distances from it")]
    public float DrawDistance;

    /// <summary>Distance in metres at which a distant view model and the real assets swap places.</summary>
    [FieldOffset(0x168)]
    [Source("6C6120 copies the param's DistantViewModel_BorderDist, 6CA3C0 compares the camera distance with it")]
    public float DistantModelBorderDist;

    /// <summary>Play in metres around DistantModelBorderDist, so that the swap does not flicker.</summary>
    [FieldOffset(0x16C)]
    [Source("6C6120 copies the param's DistantViewModel_PlayDist, 6CA3C0 adds and subtracts it")]
    public float DistantModelPlayDist;

    /// <summary>The asset is not loaded while the player is nearer than this distance in metres; 0 or less for no limit.</summary>
    [FieldOffset(0x170)]
    [Source("6C6120 copies LimtedActivate_BorderDist_forGrid, 6CA790 treats the asset as out of range while the player is nearer than it")]
    public float LimitedActivateDist;

    /// <summary>Play in metres around LimitedActivateDist.</summary>
    [FieldOffset(0x174)]
    [Source("6C6120 copies LimtedActivate_PlayDist_forGrid, 6CA790 adds and subtracts it")]
    public float LimitedActivatePlayDist;

    /// <summary>Moves the asset in the draw order when it is drawn without a far clip.</summary>
    [FieldOffset(0x178)]
    [Source("6C6120 copies the param's zSortOffsetForNoFarClipDraw")]
    public float DepthSortOffset;

    /// <summary>Distance in metres to the player in which the asset has its sound object; negative for always.</summary>
    [FieldOffset(0x18C)]
    [Source("6C6120 looks SoundAssetSoundObjEnableDistParam up with the model ID, 6CA790 compares the player's distance with it")]
    public float SoundObjEnableDist;

    /// <summary>The asset stands in an open world block, not in a legacy map.</summary>
    [FieldOffset(0x190)]
    [Source("6C6120 sets it from the block info; 6CAF30 then reads excludeActivateRatio with the _Grid values instead of _Legacy")]
    public bool IsOpenWorld;

    /// <summary>The asset is drawn beyond the far clip distance.</summary>
    [FieldOffset(0x194)]
    [Source("6C6120 copies the param's isNoFarClipDraw")]
    public bool IsNoFarClipDraw;

    /// <summary>The asset follows the camera sideways, as skies do.</summary>
    [FieldOffset(0x195)]
    [Source("6C6120 copies the param's isTraceCameraXZ; 6CADA0 moves the asset under the camera when it is set")]
    public bool FollowsCameraXZ;

    /// <summary>The asset is drawn in the sky phase.</summary>
    [FieldOffset(0x196)]
    [Source("6C6120 copies the param's isSkydomeDrawPhase")]
    public bool IsSkydome;

    /// <summary>The asset gets motion blur when it moves.</summary>
    [FieldOffset(0x198)]
    [Source("6C6120 sets it from the param's motionBlur_BorderDist for assets that are not static")]
    public bool HasMotionBlur;

    /// <summary>Not named yet. Seen: compared with 0; copied to another object.</summary>
    [FieldOffset(0x19B)]
    public byte Unk_19B;

    /// <summary>The asset is only loaded in multiplayer.</summary>
    [FieldOffset(0x19C)]
    [Source("6C6120 copies the param's isCreateMultiPlayOnly, the load check 6CAF30 refuses the asset without a multiplayer session")]
    public bool IsMultiplayerOnly;

    /// <summary>The part's map layer is in use.</summary>
    [FieldOffset(0x19E)]
    [Source("71A670 tests the block's layers with the part's MapStudioLayer, 6CAF30 does not load the asset when it is 0")]
    public bool IsLayerActive;

    /// <summary>The asset's files and its model.</summary>
    [FieldOffset(0x1A8)]
    [Source("constructor 6DC690")]
    public CSWorldGeomResProxy Resource;

    [FieldOffset(0x1E0)]
    public ulong Unk_1E0;

    /// <summary>Square of the distance to the player, in square metres.</summary>
    [FieldOffset(0x1E8)]
    [Source("6CA790 stores dx2+dy2+dz2 from the asset manager's PlayerPosition here, 6C28B0 compares it with the square of autoBreakAnimDistance")]
    public float PlayerDistanceSq;

    /// <summary>Detail level by the distance to the player: 0 nearest to 3 farthest, 5 for out of range.</summary>
    [FieldOffset(0x1EC)]
    [Source("6CA790 picks it from PlayerDistanceSq and LodRanges and asks for a load step from it")]
    public byte LodLevel;

    /// <summary>Squared distances of the detail levels, two for each: to enter the level and to leave it.</summary>
    [FieldOffset(0x1F0)]
    [Source("6CA320 fills four pairs from DrawDistance with 6D1EC0, 6CA790 compares PlayerDistanceSq with them")]
    public fixed float LodRanges[8];

    /// <summary>Loaded model with its broken versions and animations.</summary>
    [FieldOffset(0x210)]
    [Source("6DB4B0 gives it from the resource object when the model step loads")]
    public nint ModelResource;

    /// <summary>Loaded collision, one for each break state.</summary>
    [FieldOffset(0x218)]
    [Source("6DB890 gives it from the resource object; 6BE480 takes the collision of the break state from it")]
    public nint CollisionResource;

    /// <summary>Position, rotation and scale in the world; the last row is the position.</summary>
    [FieldOffset(0x220)]
    [Source("6C9910 sets it and hands it to the model instance (9F2BF0)")]
    public Matrix4x4 Transform;

    /// <summary>Load step: 0 nothing, 1 files, 2 model, 3 attachments, 4 everything.</summary>
    [FieldOffset(0x260)]
    [Source("6CC5C0 moves it one step at a time towards the wanted step, 5E6A90 needs 2 or more for a model")]
    public byte LoadStep;

    /// <summary>Load step the asset is going to.</summary>
    [FieldOffset(0x261)]
    [Source("6CC5C0 moves LoadStep towards it, 6C9440 compares the two")]
    public byte WantedLoadStep;

    /// <summary>Load step asked for during a change; 255 for none.</summary>
    [FieldOffset(0x262)]
    [Source("6CC5C0 takes it as the wanted step when the running change is done; starts as 255")]
    public byte NextLoadStep;

    /// <summary>
    /// Bit 0: IsModelReady. The model is set up and can be drawn (6C96F0 and the swap 6CA3C0 test it, 6CBE70 clears it when the model goes)<br/>
    /// Bit 1: IsDisplayEnabled. Events have not switched the drawing of the asset off (EMEVD 2005[03] Change Asset Enable State ends in 6C9C10, which writes it)<br/>
    /// </summary>
    [FieldOffset(0x263)]
    public byte Flags_263;
    public readonly bool IsModelReady => (Flags_263 >> 0 & 1) != 0;
    public readonly bool IsDisplayEnabled => (Flags_263 >> 1 & 1) != 0;

    /// <summary>Bit 0: IsBeingRemoved. The asset is being deleted (6CBD90 sets it; the update lists refuse the asset while it is set)</summary>
    [FieldOffset(0x264)]
    public byte Flags_264;
    public readonly bool IsBeingRemoved => (Flags_264 >> 0 & 1) != 0;

    /// <summary>How the ray tracing data of the asset is rebuilt.</summary>
    [FieldOffset(0x265)]
    [Source("6C6C00 fills it from the param's rayTracingBLASRebuildTypePreBreak, 6BC910 after a break, 6C29E0 when MoveMode changes")]
    public byte RayTracingRebuildType;

    /// <summary>
    /// Bit 12: IsInUpdateList. The asset waits in the block's update list (set by 6A7930 when it adds the asset to the block's list, tested by every update request)<br/>
    /// Bit 17: IsSoundObjEnabled. The player is near enough for the asset's sound object (6CA790 sets it inside SoundObjEnableDist and clears it outside, 1.5 m of play; set for a negative distance, clear without a sound file)<br/>
    /// Bit 18: IsInDisplayGroup. One of the asset's display groups is on (set from the shared bits of DisplayGroups and the groups in use (1DBC70, 1DBF70), tested by the load choice 6C7350)<br/>
    /// Bit 19: WasInDisplayGroup. IsInDisplayGroup of the update before (6C7350 copies IsInDisplayGroup here before it works the new value out, and starts a fade when they differ)<br/>
    /// Bit 20: IsLoadStepReached. No load or unload of the asset is running (6CC5C0 sets it when LoadStep gets to WantedLoadStep, 6C7350 clears it when a new step is asked for)<br/>
    /// Bit 23: IsInsideLimitedActivateDist. The player is nearer than LimitedActivateDist, so the asset isn't loaded (6CA790 sets it inside LimitedActivateDist and clears it outside)<br/>
    /// Bit 28-31: BreakState. How broken the asset is, and which of its models and collisions are used: 0 intact, 1 broken, 2 second broken version. The code allows 3, but nothing found sets it (constructor 6BAB80 sets 0; 6BF420 passes 1 to 6BDF70 and does nothing unless it is 0; 6BEE00 passes 2 when the collision file has a second broken collision)<br/>
    /// </summary>
    [FieldOffset(0x268)]
    public uint Flags_268;
    public readonly bool IsInUpdateList => (Flags_268 >> 12 & 1) != 0;
    public readonly bool IsSoundObjEnabled => (Flags_268 >> 17 & 1) != 0;
    public readonly bool IsInDisplayGroup => (Flags_268 >> 18 & 1) != 0;
    public readonly bool WasInDisplayGroup => (Flags_268 >> 19 & 1) != 0;
    public readonly bool IsLoadStepReached => (Flags_268 >> 20 & 1) != 0;
    public readonly bool IsInsideLimitedActivateDist => (Flags_268 >> 23 & 1) != 0;
    public readonly int BreakState => (int)(Flags_268 >> 28 & 0xF);

    /// <summary>For a distant view model: 0 hidden and the real assets shown, 1 shown, 2 waiting for the real assets, 3 being loaded.</summary>
    [FieldOffset(0x26C)]
    [Source("6CA3C0 goes through the four values with DistantModelBorderDist, and shows or hides NearInstances")]
    public byte DistantSwapState;

    /// <summary>Squared distance to the camera used for the swap with the distant view model.</summary>
    [FieldOffset(0x270)]
    [Source("6CA3C0 stores the squared camera distance here")]
    public float DistantSwapDistanceSq;

    /// <summary>Running creation of the model on another thread.</summary>
    [FieldOffset(0x278)]
    [Source("69F1F0 makes it, 6BBCC0 releases it when the model goes")]
    public CSGeomModelInsDelayCreatorIns* ModelCreation;

    /// <summary>Not named yet. Seen: address passed as rcx to 6DFC90; address passed as rcx to 6BE780; passed as xmm0 to 9F30C0.</summary>
    [FieldOffset(0x280)]
    public Vector4 Unk_280;

    /// <summary>Not named yet. Seen: passed as rdx to 9F3170; set to -1.</summary>
    [FieldOffset(0x290)]
    public uint Unk_290;

    /// <summary>Not named yet. Seen: passed as xmm0 to 9F2CD0.</summary>
    [FieldOffset(0x2B0)]
    public Vector4 Unk_2B0;

    /// <summary>Not named yet. Seen: passed as xmm3 to B98C10; passed as xmm1 to 9F2AA0; set to 1f.</summary>
    [FieldOffset(0x2E0)]
    public float Unk_2E0;

    /// <summary>Effects, sounds and other things attached to the asset.</summary>
    [FieldOffset(0x340)]
    [Source("constructor 693A10, 6943C0 fills it with the param's attachments")]
    public GeomAttachSys AttachSystem;

    /// <summary>Fades the asset in and out when it is loaded and unloaded.</summary>
    [FieldOffset(0x378)]
    [Source("constructor 6E4AA0")]
    public CSGeomActivationFadeModule ActivationFade;

    /// <summary>The distant view model that stands for this asset from afar; null for none.</summary>
    [FieldOffset(0x3A0)]
    [Source("6CB300 asks for load step 0 while the distant view model it points to has a DistantSwapState of 1")]
    public FieldInsBase* DistantViewModel;

    /// <summary>For a distant view model: the real assets and map pieces it stands for.</summary>
    [FieldOffset(0x3A8)]
    [Source("6CA3C0 loads or unloads every entry when the distant view model swaps")]
    public CSGrowableNodePool_FieldInsBase NearInstances;

    /// <summary>Handle of the environment map region the model is lit with; -1 for none.</summary>
    [FieldOffset(0x3F0)]
    [Source("6CB660 stores the handle it finds and hands it to the model instance (9F3250)")]
    public int EnvMapRegion;
}
