using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSWorldGeomIns. One asset (map object) of a map block; the static and the dynamic assets are built on it.</summary>
[GameClass("CS::CSWorldGeomIns", Vtable = 0x38C2E58, Size = 0x580)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x580)]
public unsafe struct CSWorldGeomIns
{
    [FieldOffset(0x0)]
    public FieldInsBase Base;

    /// <summary>Assets of the block it belongs to.</summary>
    [FieldOffset(0x10)]
    [Source("BBFD40 and BBFB00 put the asset in the update lists of this block")]
    public WorldBlockGeom* Block;

    /// <summary>Row of AssetEnvironmentGeometryParam; null when there is none.</summary>
    [FieldOffset(0x18)]
    [Source("BDC6B0 looks it up; the param getters BDD570, BDEEB0, BDD740 and others read it")]
    public nint AssetParamRow;

    /// <summary>AssetEnvironmentGeometryParam row ID, made from the model name.</summary>
    [FieldOffset(0x20)]
    [Source("BE07C0 makes it from the model name and looks the row up with it, BDC6B0 falls back to 10000000")]
    public int AssetParamId;

    /// <summary>The block again, kept with the param and map data.</summary>
    [FieldOffset(0x28)]
    [Source("BE07C0 stores its argument beside the map data")]
    public WorldBlockGeom* InfoBlock;

    /// <summary>Access to the asset's entry in the map file.</summary>
    [FieldOffset(0x30)]
    [Source("vtable of an embedded CS::CSMsbPartsGeom, whose own fields aren't traced")]
    public nint MsbPart;

    /// <summary>Not named yet. Seen: returned by BCF4F0 virtual CS::CSWorldGeomDynamicIns[198]; returned by BFAAC0 virtual CS::CSWorldGeomStaticIns[198]; returned by BE4000 virtual CS::CSWorldGeomIns[1C8].</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: returned by BFAB00 virtual CS::CSWorldGeomStaticIns[1A0]; returned by BCF640 virtual CS::CSWorldGeomDynamicIns[1A0]; returned by BE4060 virtual CS::CSWorldGeomIns[1D0].</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: passed as rdx to 15A9FD0.</summary>
    [FieldOffset(0x48)]
    public uint Unk_48;

    /// <summary>Not named yet. Seen: copied to DLUT::DLReferenceCountObject+F9C; compared with DLUT::DLReferenceCountObject+28 (FD4::FD4FileName).</summary>
    [FieldOffset(0x4C)]
    public uint Unk_4C;

    /// <summary>Display groups the asset belongs to, one bit each.</summary>
    [FieldOffset(0x88)]
    [Source("732420 reads them, BE1670 compares them with the groups that are on in the block")]
    public fixed uint DisplayGroups[8];

    /// <summary>Not named yet. Seen: points to a table of 8-byte steps (UInt64); returned by BB1240; returned by BD0D10.</summary>
    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    /// <summary>Not named yet. Seen: points to a table of 4-byte steps (UInt32).</summary>
    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    /// <summary>Not named yet. Seen: is an index into a table.</summary>
    [FieldOffset(0x100)]
    public uint Unk_100;

    /// <summary>Not named yet. Seen: compared with CS::CSWorldGeomIns+100.</summary>
    [FieldOffset(0x104)]
    public uint Unk_104;

    /// <summary>Not named yet. Seen: compared with CS::CSWorldGeomIns+140; returned by BAEE00; returned by BAEBA0.</summary>
    [FieldOffset(0x138)]
    public ulong Unk_138;

    [FieldOffset(0x140)]
    public ulong Unk_140;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x1D0)]
    public uint Unk_1D0;

    /// <summary>Environment map the asset asks for by number; negative for none.</summary>
    [FieldOffset(0x252)]
    [Source("BE07C0 takes it from the map part (1544CE0), BE7720 hands it to the environment map manager when it is not negative")]
    public short EnvMapId;

    /// <summary>What the collision is made for: 0 without the second file, 2 no collision.</summary>
    [FieldOffset(0x254)]
    [Source("BE07C0 copies the param value; BFA6C0 and C05450 decide with it which collision is made")]
    public byte HitCreateType;

    /// <summary>Distance in metres up to which the asset is drawn, with the fade range included.</summary>
    [FieldOffset(0x258)]
    [Source("BE07C0 stores PartsDrawParam.drawDist with the scale of the draw type and the fade range (15BEC40); BE58B0 reads it")]
    public float DrawDistance;

    /// <summary>For an asset that is the far model of another one: distance beyond which it is shown in place of the near asset.</summary>
    [FieldOffset(0x25C)]
    [Source("BE5510 compares the distance with it plus or minus the play below; BE7080 loads the far model and the near asset by the result")]
    public float DistantModelBorderDist;

    /// <summary>Play of the far model distance, so that the two models do not flicker.</summary>
    [FieldOffset(0x260)]
    [Source("BE5510 adds it on the way out and takes it off on the way back")]
    public float DistantModelPlayDist;

    /// <summary>The asset is not loaded while it is nearer than this distance; 0 for no limit.</summary>
    [FieldOffset(0x264)]
    [Source("BE07C0 stores PartsDrawParam.limitedActivate_BorderDist_forGrid (15BE140); BE5B50 gives assets nearer than it the level 5")]
    public float LimitedActivateDist;

    /// <summary>Play of the distance within which the asset is not loaded.</summary>
    [FieldOffset(0x268)]
    [Source("BE07C0 stores PartsDrawParam.limitedActivate_PlayDist_forGrid (15BE160)")]
    public float LimitedActivatePlayDist;

    /// <summary>Offset for the depth sorting of a model drawn beyond the far clip.</summary>
    [FieldOffset(0x26C)]
    [Source("BE07C0 stores zSortOffsetForNoFarClipDraw (15BE6F0), 10F62D0 hands it to the model")]
    public float DepthSortOffset;

    /// <summary>The draw params give a distance for the finer textures.</summary>
    [FieldOffset(0x271)]
    [Source("BE07C0 sets it when tex_lv01_BorderDist is not 0")]
    public bool HasTextureLevelDistance;

    /// <summary>The asset is drawn and has collision whatever layer the block is in.</summary>
    [FieldOffset(0x272)]
    [Source("BE07C0 sets it from bit 4 of the first display group; BEA780, BFA6C0 and BD59F0 let the asset pass where the block's layer value (BBE410) is not 0")]
    public bool IsUsedInOtherLayers;

    /// <summary>The model is drawn beyond the far clip distance.</summary>
    [FieldOffset(0x277)]
    [Source("BE07C0 copies the draw param; BE4270 then leaves the far fade off")]
    public bool IsNoFarClipDraw;

    /// <summary>The asset keeps its place under the camera, as a sky does.</summary>
    [FieldOffset(0x278)]
    [Source("BE07C0 copies isTraceCameraXZ of the draw param (15BE120); BE62A0 then moves the asset with the camera")]
    public bool FollowsCameraXZ;

    /// <summary>The asset is drawn as a sky dome.</summary>
    [FieldOffset(0x279)]
    [Source("BE07C0 copies isSkydomeDrawPhase of the draw param (15BE100)")]
    public bool IsSkydome;

    /// <summary>Motion blur is drawn for the asset.</summary>
    [FieldOffset(0x27A)]
    [Source("BE07C0 sets it from motionBlur_BorderDist for assets that can move")]
    public bool HasMotionBlur;

    /// <summary>Link to the files and the model.</summary>
    [FieldOffset(0x300)]
    [Source("constructor BFA0F0")]
    public CSWorldGeomResProxy ResourceLink;

    /// <summary>Not named yet. Seen: passed as rdx to 10F4D20; copied to another object.</summary>
    [FieldOffset(0x330)]
    public ulong Unk_330;

    /// <summary>Seconds that went by since the last update of the asset.</summary>
    [FieldOffset(0x338)]
    [Source("BC02A0 adds the frame time when it passes over the asset, BE61F0 uses it and sets it to 0")]
    public float SkippedUpdateTime;

    /// <summary>Squared distance used for loading and for the choice of the model detail.</summary>
    [FieldOffset(0x33C)]
    [Source("BE5510 compares it with the squared far model distances, BE5B50 with the limits in LodRanges and then hands it to the model")]
    public float LodDistanceSq;

    /// <summary>Squared horizontal distance to the camera or the player.</summary>
    [FieldOffset(0x340)]
    [Source("BE5CD0 compares it with the activate distance and its multiples")]
    public float DistanceXZSq;

    /// <summary>Squared height difference to the camera or the player.</summary>
    [FieldOffset(0x344)]
    [Source("BE5CD0 compares it with the activate height and its multiples")]
    public float DistanceYSq;

    /// <summary>How near the asset is for loading: 0 nearest to 3 farthest, 5 for out of range.</summary>
    [FieldOffset(0x348)]
    [Source("BE5B50, BE59E0 and BE5CD0 pick it by the distance and turn 0, 1, 2, 3 and 5 into the wanted load steps 4, 3, 2, 1 and 0")]
    public byte LoadDistanceLevel;

    /// <summary>Squared distances of the load distance levels, two for each: to enter the level and to leave it.</summary>
    [FieldOffset(0x34C)]
    [Source("BEF1E0 works them out with the draw distance; BE5B50 and BE59E0 compare the distance with them")]
    public fixed float LodRanges[8];

    /// <summary>Squared horizontal distance within which the asset is loaded.</summary>
    [FieldOffset(0x36C)]
    [Source("BE58B0 squares MissionParam.activateDistXZ for the map areas 1 and 95, BE5CD0 compares with it")]
    public float LoadDistanceXZSq;

    /// <summary>Squared height difference within which the asset is loaded.</summary>
    [FieldOffset(0x370)]
    [Source("BE58B0 squares MissionParam.activateDistY for the map areas 1 and 95, BE5CD0 compares with it")]
    public float LoadDistanceYSq;

    /// <summary>Loaded model with its broken versions and animations.</summary>
    [FieldOffset(0x378)]
    [Source("BEA150 makes the model from it; BE7410 reads its effect entry")]
    public nint ModelResource;

    /// <summary>Loaded collision, one for each break state.</summary>
    [FieldOffset(0x380)]
    [Source("BD5FC0 fetches it; BD6D20 takes the body of the break state from it")]
    public nint CollisionResource;

    /// <summary>Position, rotation and scale in the world; the last row is the position.</summary>
    [FieldOffset(0x390)]
    [Source("BE4460 sets it and hands it to the model instance (10F5E30)")]
    public Matrix4x4 Transform;

    /// <summary>Load step reached: 0 nothing, 1 files, 2 model, 3 set up, 4 complete with its physics.</summary>
    [FieldOffset(0x3D0)]
    [Source("BEA930 moves it one step at a time and calls the virtual function of each step")]
    public byte LoadStep;

    /// <summary>Load step wanted.</summary>
    [FieldOffset(0x3D1)]
    [Source("BE1670 and BEAC50 set it from the distance and the display groups")]
    public byte WantedLoadStep;

    /// <summary>Load step that was asked for while another one was still being loaded; 255 for none.</summary>
    [FieldOffset(0x3D2)]
    [Source("BE1670 keeps the wanted step here while the last one is not reached (IsLoadStepReached clear); BEA930 takes it over afterwards and stores 255")]
    public byte WaitingLoadStep;

    /// <summary>
    /// Bit 0: IsModelReady. The model is set up and can be drawn (BEA150 sets it when the model is made, BE9E30 and BE9FF0 clear it)<br/>
    /// Bit 1: IsDisplayUpdateNeeded. The display state has to be handed to the model again (BE4710, BE4A00 and the other display switches set it, BE5F10 applies the display state and clears it)<br/>
    /// Bit 4: IsDisplayEnabled. Events have not switched the drawing of the asset off (EMEVD 2005[03] Change Asset Enable State ends in BE4930, which writes it)<br/>
    /// Bit 5: IsDisplaySwitchA. One of the switches that must be on for the asset to be drawn (inferred: BE4710 writes it, BE5F10 only shows the model with all of these switches on)<br/>
    /// Bit 6: IsShownByCutscene. Cutscenes have not switched the drawing of the asset off (cutscene acts (CSRemoAnimAct, 11B57C0 on and 11B5CB0 off) write it through BE4A00)<br/>
    /// </summary>
    [FieldOffset(0x3D3)]
    public byte Flags_3D3;
    public readonly bool IsModelReady => (Flags_3D3 >> 0 & 1) != 0;
    public readonly bool IsDisplayUpdateNeeded => (Flags_3D3 >> 1 & 1) != 0;
    public readonly bool IsDisplayEnabled => (Flags_3D3 >> 4 & 1) != 0;
    public readonly bool IsDisplaySwitchA => (Flags_3D3 >> 5 & 1) != 0;
    public readonly bool IsShownByCutscene => (Flags_3D3 >> 6 & 1) != 0;

    /// <summary>
    /// Bit 0: IsShownBySky. The sky settings have not switched the drawing of the asset off; matters for sky domes (BC69C0 clears it through BE4AC0 for a list of assets and then sets it for the ones SkydomeAssetParam names; BE5F10 needs it for drawing)<br/>
    /// Bit 1: IsShownByLayer. The map layer of the asset is not hidden (BE5810 and BE5860 clear it when a mask of hidden map layers shares a bit with the asset's layer (1548440) and set it otherwise)<br/>
    /// Bit 4: IsBeingRemoved. The asset is on its way out (BE9C40 sets it; the update lists (BBFD40, BBFB00) refuse the asset after that)<br/>
    /// </summary>
    [FieldOffset(0x3D4)]
    public byte Flags_3D4;
    public readonly bool IsShownBySky => (Flags_3D4 >> 0 & 1) != 0;
    public readonly bool IsShownByLayer => (Flags_3D4 >> 1 & 1) != 0;
    public readonly bool IsBeingRemoved => (Flags_3D4 >> 4 & 1) != 0;

    /// <summary>
    /// Bit 1-3: BreakState. Break step the asset is in: 0 intact, 1 to 3 broken (BD0650 writes it; BD6D20 and BEA150 pick the model and the collision with it)<br/>
    /// Bit 7: HasNoModel. The asset has nothing to draw (BEA150 sets it when there is no model file to make the model from)<br/>
    /// </summary>
    [FieldOffset(0x3D5)]
    public byte Flags_3D5;
    public readonly int BreakState => (int)(Flags_3D5 >> 1 & 0x7);
    public readonly bool HasNoModel => (Flags_3D5 >> 7 & 1) != 0;

    /// <summary>
    /// Bit 1: IsFadingIn. The asset fades in (BE1670 sets it when the asset comes into its display group, BE62A0 clears it)<br/>
    /// Bit 2: IsFadingOut. The asset fades out (BE1670 sets it when the asset leaves its display group, BE62A0 clears it)<br/>
    /// Bit 3: IsInDisplayGroup. One of the asset's display groups is on (BE1670 sets it from the shared bits of the asset's and the block's groups)<br/>
    /// Bit 4: WasInDisplayGroup. Display group state of the update before (BE1670 keeps the last value here and starts the fades by the difference)<br/>
    /// Bit 5: IsLoadStepReached. The wanted load step has been reached (BE5F10 and BEAA80 test it; BE9C40 and BEA930 write it with the load step)<br/>
    /// </summary>
    [FieldOffset(0x3D6)]
    public byte Flags_3D6;
    public readonly bool IsFadingIn => (Flags_3D6 >> 1 & 1) != 0;
    public readonly bool IsFadingOut => (Flags_3D6 >> 2 & 1) != 0;
    public readonly bool IsInDisplayGroup => (Flags_3D6 >> 3 & 1) != 0;
    public readonly bool WasInDisplayGroup => (Flags_3D6 >> 4 & 1) != 0;
    public readonly bool IsLoadStepReached => (Flags_3D6 >> 5 & 1) != 0;

    /// <summary>
    /// Bit 1: IsWithinDistantModelBorder. The near asset is used, not the simple far model (BE5510 sets it nearer than the far model distance and clears it beyond; BE7080 does not load the far model while it is set, nor the near asset while it is clear)<br/>
    /// Bit 6: IsUpdateDue. The asset is updated in this frame. Assets that are less loaded are updated less often (BC01D0 and BC1D40 store the answer of BFEA30, which spreads the updates over the frames by the load step; BC02A0 passes over the asset without it and saves up the frame time)<br/>
    /// </summary>
    [FieldOffset(0x3D7)]
    public byte Flags_3D7;
    public readonly bool IsWithinDistantModelBorder => (Flags_3D7 >> 1 & 1) != 0;
    public readonly bool IsUpdateDue => (Flags_3D7 >> 6 & 1) != 0;

    /// <summary>Not named yet. Seen: passed as rdx to 782540.</summary>
    [FieldOffset(0x3DC)]
    public uint Unk_3DC;

    /// <summary>Model that is being made; null when none is.</summary>
    [FieldOffset(0x3E0)]
    [Source("BE1350 and BE2510 hand the making of the model to the delayed creator (BB8A60) and wait for it here")]
    public nint ModelCreation;

    /// <summary>Not named yet. Seen: address passed as rcx to C00B50; passed as xmm0 to 10F61A0; address passed as rcx to C00B70.</summary>
    [FieldOffset(0x3F0)]
    public Vector4 Unk_3F0;

    /// <summary>Not named yet. Seen: passed as rdx to 10F61E0.</summary>
    [FieldOffset(0x400)]
    public uint Unk_400;

    /// <summary>Not named yet. Seen: passed as xmm0 to 10F5F50.</summary>
    [FieldOffset(0x420)]
    public Vector4 Unk_420;

    /// <summary>Not named yet. Seen: passed as xmm1 to 10F5B00; passed as xmm3 to 13733F0.</summary>
    [FieldOffset(0x450)]
    public float Unk_450;

    /// <summary>Effects, sounds and other things that hang on the asset.</summary>
    [FieldOffset(0x4B0)]
    [Source("constructor BADFB0; BAE1D0 and BAE2D0 start and end the burn effect in it")]
    public GeomAttachSys AttachSystem;

    /// <summary>Fade of the asset.</summary>
    [FieldOffset(0x4E8)]
    [Source("points to the 40 bytes behind it; C0C6D0, C0C930 and C0CDD0 run it")]
    public nint Fade;

    /// <summary>Middle of the model in the world.</summary>
    [FieldOffset(0x530)]
    [Source("BEA150 sets it from the box of the model, BE4CD0 moves it with the world")]
    public Vector3 ModelCentre;

    /// <summary>Length of the diagonal of the model's box.</summary>
    [FieldOffset(0x53C)]
    [Source("BEA150 stores the length of the whole box of the model, from corner to corner")]
    public float ModelDiagonal;

    /// <summary>Effect that belongs to the model; -1 for none.</summary>
    [FieldOffset(0x540)]
    [Source("BEA150 copies it from the model file (its effect entry, +10), BE7410 starts the effect with it near the player")]
    public int ModelSfxId;

    /// <summary>Distance within which the model's effect runs.</summary>
    [FieldOffset(0x544)]
    [Source("BEA150 copies it from the model file (its effect entry, +C), BE5F10 starts the effect within it and ends it somewhat farther away")]
    public float ModelSfxDistance;

    /// <summary>Not named yet. Seen: compared with CS::CSWorldGeomIns+558; tested for 0; set to 0.</summary>
    [FieldOffset(0x550)]
    public ulong Unk_550;

    /// <summary>Not named yet. Seen: compared with CS::CSWorldGeomIns+550; set to 0.</summary>
    [FieldOffset(0x558)]
    public ulong Unk_558;

    /// <summary>Effect that belongs to the model and only runs near the player.</summary>
    [FieldOffset(0x568)]
    [Source("BE7410 makes an effect control object (680360) here, BE9A70 ends it farther away")]
    public nint ModelSfx;

    /// <summary>Handle of the environment map region the model is lit with; -1 for none.</summary>
    [FieldOffset(0x570)]
    [Source("BE7720 stores the handle it finds and hands it to the model instance (10F6290)")]
    public int EnvMapRegion;

    /// <summary>
    /// Bit 0: NeedsLoadUpdate. Reason for the next update: loading (BC1D40 sets it when the load step has to be worked out again)<br/>
    /// Bit 1: NeedsDisplayUpdate. Reason for the next update: display (BE4710, BE4A00 and BD0F50 set it with each display change)<br/>
    /// Bit 4: NeedsPoseUpdate. Reason for the next update: the position changed (BE4CD0 sets it after moving the asset)<br/>
    /// Bit 12: IsInUpdateList. The asset waits in the block's update list (BBFD40 sets it with the entry and refuses the asset while it is set)<br/>
    /// Bit 13: IsInDisplayUpdateList. The asset waits in the block's display update list (BBFB00 sets it with the entry and refuses the asset while it is set)<br/>
    /// Bit 14: IsDisplayUpdateWanted. The display state has to be worked out again (BE4710 and BE4A00 set it before the entry in the display list)<br/>
    /// </summary>
    [FieldOffset(0x574)]
    public ushort Flags_574;
    public readonly bool NeedsLoadUpdate => (Flags_574 >> 0 & 1) != 0;
    public readonly bool NeedsDisplayUpdate => (Flags_574 >> 1 & 1) != 0;
    public readonly bool NeedsPoseUpdate => (Flags_574 >> 4 & 1) != 0;
    public readonly bool IsInUpdateList => (Flags_574 >> 12 & 1) != 0;
    public readonly bool IsInDisplayUpdateList => (Flags_574 >> 13 & 1) != 0;
    public readonly bool IsDisplayUpdateWanted => (Flags_574 >> 14 & 1) != 0;
}
