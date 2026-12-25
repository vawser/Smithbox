using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWorldGeomIns. One asset (map object) of a map block; the static and the dynamic assets are built on it.</summary>
[GameClass("CS::CSWorldGeomIns", Vtable = 0x2C338F0, Size = 0x440)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x440)]
public unsafe struct CSWorldGeomIns
{
    [FieldOffset(0x0)]
    public FieldInsBase Base;

    /// <summary>The map block's asset list that owns the asset.</summary>
    [FieldOffset(0x10)]
    [Source("6E73A0 and 6E7350 put the asset into the update lists of this block")]
    public WorldBlockGeom* Block;

    /// <summary>The same block again, kept by the asset's info.</summary>
    [FieldOffset(0x18)]
    [Source("same block pointer kept by the info part, 7007A0 reads the block through it")]
    public WorldBlockGeom* InfoBlock;

    /// <summary>AssetEnvironmentGeometryParam row of the asset.</summary>
    [FieldOffset(0x20)]
    [Source("7007A0 reads hitCreateType (+0C), behaviorType (+0D) and isCreateMultiPlayOnly (+102) through it")]
    public nint AssetParamRow;

    /// <summary>AssetEnvironmentGeometryParam row ID, made from the model name: AEG099_990 gives 99990.</summary>
    [FieldOffset(0x28)]
    [Source("7007A0 fills it beside AssetParamRow and looks SoundAssetSoundObjEnableDistParam up with the model")]
    public int AssetParamId;

    /// <summary>The part in the map file; name, entity ID and entity groups are read from it. Assets made by the game have their own copy of the data.</summary>
    [FieldOffset(0x30)]
    [Source("vtable of an embedded CS::CSMsbPartsGeom, whose own fields aren't traced")]
    public nint MsbPart;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +68 (UInt64); points to an object: reads its +60 (UInt64).</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Display groups the asset belongs to, one bit each.</summary>
    [FieldOffset(0x90)]
    [Source("7019E0 and 701F00 test the groups in use of the block with it")]
    public fixed uint DisplayGroups[8];

    /// <summary>Environment map the asset asks for by number; negative for none.</summary>
    [FieldOffset(0x160)]
    [Source("7007A0 reads it from the MSB part")]
    public short EnvMapId;

    /// <summary>hitCreateType of the param row: which collision is made for the asset.</summary>
    [FieldOffset(0x162)]
    [Source("7007A0 copies AssetEnvironmentGeometryParam.hitCreateType")]
    public byte HitCreateType;

    /// <summary>Distance in metres up to which the asset is drawn.</summary>
    [FieldOffset(0x164)]
    [Source("7007A0 takes it from PartsDrawParam.drawDist with drawFadeRange (E970D0), 7010E0 makes LodRanges from it")]
    public float DrawDistance;

    /// <summary>Distance in metres at which a distant view model and the real assets swap places.</summary>
    [FieldOffset(0x168)]
    [Source("7007A0 copies PartsDrawParam.DistantViewModel_BorderDist, 705480 compares the camera distance with it")]
    public float DistantModelBorderDist;

    /// <summary>Play in metres around DistantModelBorderDist, so that the swap does not flicker.</summary>
    [FieldOffset(0x16C)]
    [Source("7007A0 copies PartsDrawParam.DistantViewModel_PlayDist, 705480 adds and subtracts it")]
    public float DistantModelPlayDist;

    /// <summary>The asset is not loaded while the player is nearer than this distance in metres; 0 or less for no limit.</summary>
    [FieldOffset(0x170)]
    [Source("7007A0 copies PartsDrawParam.LimtedActivate_BorderDist_forGrid (E968D0), 705790 treats the asset as out of range while the player is nearer than it")]
    public float LimitedActivateDist;

    /// <summary>Play in metres around LimitedActivateDist.</summary>
    [FieldOffset(0x174)]
    [Source("7007A0 copies PartsDrawParam.LimtedActivate_PlayDist_forGrid, 705790 adds and subtracts it")]
    public float LimitedActivatePlayDist;

    /// <summary>Moves the asset in the draw order when it is drawn without a far clip.</summary>
    [FieldOffset(0x178)]
    [Source("7007A0 copies PartsDrawParam.zSortOffsetForNoFarClipDraw")]
    public float DepthSortOffset;

    /// <summary>Distance in metres to the player in which the asset has its sound object; negative for always.</summary>
    [FieldOffset(0x18C)]
    [Source("7007A0 looks SoundAssetSoundObjEnableDistParam up with the model ID, -1 without a row; 705790 compares the player's distance with it")]
    public float SoundObjEnableDist;

    /// <summary>The asset cannot move or break.</summary>
    [FieldOffset(0x190)]
    [Source("7007A0 sets it for a behaviorType of 1 or no param; motion blur and IsMultiplayerOnly are refused for it")]
    public bool IsStatic;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x191)]
    public byte Unk_191;

    /// <summary>The asset is drawn beyond the far clip distance.</summary>
    [FieldOffset(0x196)]
    [Source("7007A0 copies PartsDrawParam.isNoFarClipDraw (E970A0)")]
    public bool IsNoFarClipDraw;

    /// <summary>The asset follows the camera sideways, as skies do.</summary>
    [FieldOffset(0x197)]
    [Source("7007A0 sets it with E968B0; 705BB0 then puts the asset at the camera's x and z and keeps its own height")]
    public bool FollowsCameraXZ;

    /// <summary>The asset is drawn in the sky phase.</summary>
    [FieldOffset(0x198)]
    [Source("7007A0 copies PartsDrawParam.isSkydomeDrawPhase (E96890)")]
    public bool IsSkydome;

    /// <summary>The asset gets motion blur when it moves.</summary>
    [FieldOffset(0x19A)]
    [Source("7007A0 sets it from PartsDrawParam.motionBlur_BorderDist for assets that are not static")]
    public bool HasMotionBlur;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x19B)]
    public byte Unk_19B;

    /// <summary>The asset is only loaded in multiplayer.</summary>
    [FieldOffset(0x19D)]
    [Source("7007A0 copies the asset param's isCreateMultiPlayOnly, the load check 705EF0 tests it")]
    public bool IsMultiplayerOnly;

    /// <summary>The part's map layer is in use.</summary>
    [FieldOffset(0x19F)]
    [Source("75BCF0 tests the block's layers with the part's layer, 701F00 does not load the asset when it is 0")]
    public bool IsLayerActive;

    /// <summary>The asset's files and its model.</summary>
    [FieldOffset(0x1B0)]
    [Source("constructor 7179A0")]
    public CSWorldGeomResProxy Resource;

    /// <summary>Not named yet. Seen: passed as rdx to AE3CC0.</summary>
    [FieldOffset(0x1E8)]
    public ulong Unk_1E8;

    /// <summary>Square of the distance to the player, in square metres.</summary>
    [FieldOffset(0x1F0)]
    [Source("705790 stores dx2+dy2+dz2 from the asset manager's PlayerPosition here")]
    public float PlayerDistanceSq;

    /// <summary>Detail level by the distance to the player: 0 nearest to 3 farthest, 5 for out of range.</summary>
    [FieldOffset(0x1F4)]
    [Source("705790 picks it from PlayerDistanceSq and LodRanges and asks for a load step from it")]
    public byte LodLevel;

    /// <summary>Squared distances of the detail levels, two for each: to enter the level and to leave it.</summary>
    [FieldOffset(0x1F8)]
    [Source("constructor 7010E0 fills four pairs from DrawDistance with 70D0A0, 705790 compares PlayerDistanceSq with them")]
    public fixed float LodRanges[8];

    /// <summary>Loaded model with its broken versions and animations.</summary>
    [FieldOffset(0x218)]
    [Source("706D00 takes it from the resource object (7167A0), 706990 clears it when the model goes")]
    public nint ModelResource;

    /// <summary>Loaded collision, one for each break state.</summary>
    [FieldOffset(0x220)]
    [Source("6FAA50 stores it when the model step loads, 6FA830 clears it; 6FB1A0 makes the physics body from it")]
    public nint CollisionResource;

    /// <summary>Position, rotation and scale in the world; the last row is the position.</summary>
    [FieldOffset(0x230)]
    [Source("706280 sets it, 705480 takes the position from its last row")]
    public Matrix4x4 Transform;

    /// <summary>Load step: 0 nothing, 1 files, 2 model, 3 attachments, 4 everything.</summary>
    [FieldOffset(0x270)]
    [Source("7070A0 moves it one step at a time towards the wanted step")]
    public byte LoadStep;

    /// <summary>Load step the asset is going to.</summary>
    [FieldOffset(0x271)]
    [Source("7019E0 compares it with the asked step and stores that")]
    public byte WantedLoadStep;

    /// <summary>Load step asked for during a change; 255 for none.</summary>
    [FieldOffset(0x272)]
    [Source("7070A0 takes it as the wanted step when the running change is done and sets it back to 255")]
    public byte NextLoadStep;

    /// <summary>
    /// Bit 0: IsModelReady. The model is set up and can be drawn (706D00 sets it when the model is made, 706990 clears it when the model goes)<br/>
    /// Bit 1: IsDisplayEnabled. Events have not switched the drawing of the asset off (EMEVD 2005[03] Change Asset Enable State ends in 704CD0, which writes it)<br/>
    /// </summary>
    [FieldOffset(0x273)]
    public byte Flags_273;
    public readonly bool IsModelReady => (Flags_273 >> 0 & 1) != 0;
    public readonly bool IsDisplayEnabled => (Flags_273 >> 1 & 1) != 0;

    /// <summary>Bit 0: IsBeingRemoved. The asset is being deleted (706870 sets it; the update lists refuse the asset while it is set)</summary>
    [FieldOffset(0x274)]
    public byte Flags_274;
    public readonly bool IsBeingRemoved => (Flags_274 >> 0 & 1) != 0;

    /// <summary>
    /// Bit 12: IsInUpdateList. The asset waits in the block's update list (6E73A0 sets it when it adds the asset to the block's list)<br/>
    /// Bit 17: IsSoundObjEnabled. The player is near enough for the asset's sound object (705790 sets it inside SoundObjEnableDist and clears it outside, 1.5 m of play; set for a negative distance, clear without a sound file)<br/>
    /// Bit 18: IsInDisplayGroup. One of the asset's display groups is on (7019E0 clears and sets it from the shared bits of DisplayGroups and the groups in use)<br/>
    /// Bit 19: WasInDisplayGroup. IsInDisplayGroup of the update before (7019E0 copies IsInDisplayGroup here before it works the new value out, and starts a fade when they differ)<br/>
    /// Bit 20: IsLoadStepReached. No load or unload of the asset is running (7070A0 sets it when LoadStep gets to the wanted step, 7019E0 clears it when a new step is asked for)<br/>
    /// Bit 23: IsInsideLimitedActivateDist. The player is nearer than LimitedActivateDist, so the asset isn't loaded (705790 sets it inside LimitedActivateDist and clears it outside)<br/>
    /// Bit 28-31: BreakState. How broken the asset is, and which of its models and collisions are used: 0 intact, 1 broken, 2 second broken version. The code allows 3, but nothing found sets it (constructor 6F4770 sets 0; 6F9650 passes 1 and does nothing unless it is 0; 6F9200 passes 2 when the collision file has a second broken collision; 6FB1A0 limits it to 3)<br/>
    /// </summary>
    [FieldOffset(0x278)]
    public uint Flags_278;
    public readonly bool IsInUpdateList => (Flags_278 >> 12 & 1) != 0;
    public readonly bool IsSoundObjEnabled => (Flags_278 >> 17 & 1) != 0;
    public readonly bool IsInDisplayGroup => (Flags_278 >> 18 & 1) != 0;
    public readonly bool WasInDisplayGroup => (Flags_278 >> 19 & 1) != 0;
    public readonly bool IsLoadStepReached => (Flags_278 >> 20 & 1) != 0;
    public readonly bool IsInsideLimitedActivateDist => (Flags_278 >> 23 & 1) != 0;
    public readonly int BreakState => (int)(Flags_278 >> 28 & 0xF);

    /// <summary>Not named yet. Seen: changed by a calculation with itself (or a calculation with CS::CSWorldGeomIns+27C); bits 4 tested; bits 10h tested.</summary>
    [FieldOffset(0x27C)]
    public byte Unk_27C;

    /// <summary>For a distant view model: 0 hidden and the real assets shown, 1 shown, 2 waiting for the real assets, 3 being loaded.</summary>
    [FieldOffset(0x27D)]
    [Source("705480 goes through the four values with DistantModelBorderDist, and shows or hides NearInstances")]
    public byte DistantSwapState;

    /// <summary>Squared distance to the camera used for the swap with the distant view model.</summary>
    [FieldOffset(0x280)]
    [Source("705480 stores the squared camera distance here")]
    public float DistantSwapDistanceSq;

    /// <summary>Running creation of the model on another thread.</summary>
    [FieldOffset(0x288)]
    [Source("706990 releases it when the model goes")]
    public CSGeomModelInsDelayCreatorIns* ModelCreation;

    /// <summary>Not named yet. Seen: address passed as rcx to 71B820; address passed as rcx to 5602DE; address passed as rcx to 6DC1CC3.</summary>
    [FieldOffset(0x290)]
    public Vector4 Unk_290;

    /// <summary>Not named yet. Seen: passed as rdx to AE5B00; set to -1.</summary>
    [FieldOffset(0x2A0)]
    public uint Unk_2A0;

    /// <summary>Not named yet. Seen: passed as xmm0 to AE5690.</summary>
    [FieldOffset(0x2C0)]
    public Vector4 Unk_2C0;

    /// <summary>Not named yet. Seen: passed as xmm3 to CD9170; passed as xmm1 to AE5460; set to 1f.</summary>
    [FieldOffset(0x2F0)]
    public float Unk_2F0;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x319)]
    public byte Unk_319;

    /// <summary>Effects, sounds and other things attached to the asset.</summary>
    [FieldOffset(0x350)]
    [Source("constructor 6D34C0")]
    public GeomAttachSys AttachSystem;

    /// <summary>Fades the asset in and out when it is loaded and unloaded.</summary>
    [FieldOffset(0x388)]
    [Source("constructor 720800")]
    public CSGeomActivationFadeModule ActivationFade;

    /// <summary>The distant view model that stands for this asset from afar; null for none.</summary>
    [FieldOffset(0x3B0)]
    [Source("the load check 705EF0 asks the object for its type and tests its DistantSwapState for 1")]
    public FieldInsBase* DistantViewModel;

    /// <summary>For a distant view model: the real assets and map pieces it stands for.</summary>
    [FieldOffset(0x3B8)]
    [Source("705480 loads or unloads every entry when the distant view model swaps")]
    public CSGrowableNodePool_FieldInsBase NearInstances;

    /// <summary>Handle of the environment map region the model is lit with; -1 for none.</summary>
    [FieldOffset(0x400)]
    [Source("706280 stores the handle and hands it to the model instance (AE5BE0)")]
    public int EnvMapRegion;
}
