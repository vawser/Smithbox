using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSSfxImp</summary>
[GameClass("CS::CSSfxImp", Vtable = 0x2BC5450, Size = 0x2B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2B0)]
public unsafe struct CSSfx
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the list at UpdatedSfxListHead</summary>
    [FieldOffset(0x10)]
    [Source("constructor D90460 gives it the heap; D94420 frees nodes with it")]
    public nint UpdatedSfxListAllocator;

    /// <summary>Sentinel node of the list of effect instances that are updated each frame</summary>
    [FieldOffset(0x18)]
    [Source("D94420 walks it each frame, updates the effect in each node (+10) and removes the ones that ended")]
    public nint UpdatedSfxListHead;

    /// <summary>Number of effect instances in the update list</summary>
    [FieldOffset(0x20)]
    [Source("D94420 lowers it for each effect that ended")]
    public long UpdatedSfxCount;

    /// <summary>Allocator of the list at NewSfxListHead</summary>
    [FieldOffset(0x28)]
    [Source("D982F0 allocates a node with it for each new effect")]
    public nint NewSfxListAllocator;

    /// <summary>Sentinel node of the list of effect instances created since the last update</summary>
    [FieldOffset(0x30)]
    [Source("D982F0 and D92C30 append new effects; D94420 moves them all to the update list (D99FE0)")]
    public nint NewSfxListHead;

    /// <summary>Number of effect instances waiting to join the update list</summary>
    [FieldOffset(0x38)]
    [Source("D982F0 raises it for each new effect")]
    public long NewSfxCount;

    /// <summary>Shaders of the effects</summary>
    [FieldOffset(0x40)]
    [Source("constructor D90460 creates it and hands it to the scene control")]
    public CSFfxShaderContainer* ShaderContainer;

    /// <summary>
    /// Textures of the effects<br/>
    /// Points to a CS::CSFfxGxTextureRepository<br/>
    /// </summary>
    [FieldOffset(0x48)]
    [Source("constructor D90460 creates it and hands it to the scene control")]
    public nint TextureRepository;

    /// <summary>Models of the effects</summary>
    [FieldOffset(0x50)]
    [Source("constructor D90460 creates it and hands it to the scene control")]
    public CSFfxFlverContainer* ModelContainer;

    /// <summary>
    /// Starts the sounds of the effects<br/>
    /// Points to a CS::CSFfxSoundManager<br/>
    /// </summary>
    [FieldOffset(0x58)]
    [Source("constructor D90460 creates it and hands it to the scene control")]
    public nint SoundManager;

    /// <summary>Runs the effects and holds their settings</summary>
    [FieldOffset(0x60)]
    [Source("constructor D90460 creates it with 1C9EEF0")]
    public GXFfxSceneCtrl* SceneControl;

    /// <summary>Render layer that holds the effects</summary>
    [FieldOffset(0x68)]
    [Source("constructor D90460 creates it and adds the scene control's entity; D94BC0 adds it to a render scene, D97270 takes it out")]
    public GXSgLayerFlat* SceneLayer;

    /// <summary>External values for effects that end: value 0 (terminate) set to 1</summary>
    [FieldOffset(0x70)]
    [Source("created with external value 0 = 1 (D90460); D8ECF0 and D8BCC0 apply it to effects that have to end")]
    public nint EndSfxParameters;

    /// <summary>External values that all running effects get: rain, time of day, player light and blood</summary>
    [FieldOffset(0x78)]
    [Source("created with the values 1, 2, 3000 and 10000; D94420 updates them each frame")]
    public nint SharedSfxParameters;

    /// <summary>External values 2000, 2100 and 2200 for effects that nothing else sets</summary>
    [FieldOffset(0x80)]
    [Source("constructor D90460 creates it with 2000, 2100 and 2200")]
    public nint DefaultSfxParameters;

    /// <summary>Whether the effect manager is ready</summary>
    [FieldOffset(0x88)]
    [Source("set to 1 at the end of the constructor D90460")]
    public bool IsInitialized;

    /// <summary>Whether effects should pause</summary>
    [FieldOffset(0x89)]
    [Source("set by CSPauseMan (5556F0) and the cutscene code (BD4320, BD45A0)")]
    public bool IsPauseRequested;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x8A)]
    public byte Unk_8A;

    /// <summary>Whether the disguise effects of the current place are kept loaded</summary>
    [FieldOffset(0x8B)]
    [Source("D9A110 clears it with the disguise data; D9A2B0 does nothing while it is 0")]
    public bool IsMapMimicryEnabled;

    /// <summary>Row of MapMimicryEstablishmentParam with the disguises for the current place; -1 or a missing row = row 0</summary>
    [FieldOffset(0x8C)]
    [Source("400090 looks it up as a row of MapMimicryEstablishmentParam (D41880) and falls back to row 0")]
    public int MapMimicryParamId;

    /// <summary>Seconds the place has asked for another disguise row, changes at 3</summary>
    [FieldOffset(0x90)]
    [Source("D9A2B0 adds the frame time while the place asks for another row and switches at 3")]
    public float MapMimicryChangeTime;

    /// <summary>Effect IDs of the disguises whose files are loaded</summary>
    [FieldOffset(0x98)]
    [Source("D9A2B0 fills it from MapMimicryEstablishmentParam.mimicrySfxId0 to 2; D97C70 releases SfxBnd_mimic of each")]
    public fixed int MapMimicrySfxIds[3];

    /// <summary>Number of IDs in MapMimicrySfxIds, at most 3</summary>
    [FieldOffset(0xA8)]
    [Source("D9A2B0 raises it for each ID, D9A110 lowers it")]
    public long MapMimicrySfxCount;

    /// <summary>Allocator of the list at FileListHead</summary>
    [FieldOffset(0xB0)]
    [Source("D92450 allocates a node with it")]
    public nint FileListAllocator;

    /// <summary>Sentinel node of the list of effect files that were asked for</summary>
    [FieldOffset(0xB8)]
    [Source("D92450 appends each effect file it loads; D94920 drops the ones that are done")]
    public nint FileListHead;

    /// <summary>Number of effect files in the list</summary>
    [FieldOffset(0xC0)]
    [Source("D92450 raises it, D94920 lowers it")]
    public long FileCount;

    /// <summary>Whether the effects of the map markers have to be made again</summary>
    [FieldOffset(0xC8)]
    [Source("D94160 sets it with a new list of markers, D9A630 clears it after it made the effects again")]
    public bool AreMapMarkersChanged;

    /// <summary>Allocator of the list of map markers</summary>
    [FieldOffset(0xD0)]
    [Source("head of the vector that D91F70 copies")]
    public nint MapMarkerListAllocator;

    /// <summary>Start of the list of map markers to show in the world, 30h bytes each</summary>
    [FieldOffset(0xD8)]
    [Source("D94160 copies the markers of the world map screen to it (889360) and adds the player's position")]
    public nint MapMarkersBegin;

    /// <summary>End of the list of map markers to show in the world</summary>
    [FieldOffset(0xE0)]
    [Source("end of the vector at +D8 (D91F70); D9A630 empties the list after use")]
    public nint MapMarkersEnd;

    /// <summary>End of the memory of that list</summary>
    [FieldOffset(0xE8)]
    [Source("D91F70 compares the needed size with it")]
    public nint MapMarkersCapacityEnd;

    /// <summary>Allocator of the list of marker effects</summary>
    [FieldOffset(0xF0)]
    [Source("head of the vector that D9C170 appends to")]
    public nint MapMarkerSfxAllocator;

    /// <summary>Start of the list of marker effects (beams of light) in the world, 50h bytes each</summary>
    [FieldOffset(0xF8)]
    [Source("D9A630 makes a CSMapMarkerSfxIns for each marker and moves and fades them each frame")]
    public nint MapMarkerSfxBegin;

    /// <summary>End of the list of marker effects</summary>
    [FieldOffset(0x100)]
    [Source("end of the vector at +F8 (D9A630)")]
    public nint MapMarkerSfxEnd;

    /// <summary>End of the memory of that list</summary>
    [FieldOffset(0x108)]
    [Source("D9C170 compares the end with it before it enlarges the list")]
    public nint MapMarkerSfxCapacityEnd;

    [FieldOffset(0x110)]
    public CSExtparamResolver_forSfx* ExtparamResolver_forSfx;

    /// <summary>Expression that gives a map marker's opacity from its distance</summary>
    [FieldOffset(0x118)]
    [Source("D9A630 puts the distance in MapMarkerFadeResolver and asks it (611270) for the opacity")]
    public ExpressionFile* MapMarkerFadeExpression;

    /// <summary>Player light scale the effects have now</summary>
    [FieldOffset(0x120)]
    [Source("D94420 moves it toward the value of D97360 and gives it to the effects as external value 3000")]
    public float CurrentPlayerLightScale;

    /// <summary>Change of the light scale per second</summary>
    [FieldOffset(0x124)]
    [Source("D94420 multiplies the frame time with it for the step of CurrentPlayerLightScale; set to 1")]
    public float PlayerLightFadeSpeed;

    /// <summary>Whether CurrentPlayerLightScale has reached the wanted value</summary>
    [FieldOffset(0x128)]
    [Source("D94420 sets it when the scale has arrived and clears it when the wanted value changes")]
    public bool IsPlayerLightReached;

    /// <summary>Whether the running effects are updated</summary>
    [FieldOffset(0x129)]
    [Source("D94420 copies it to the scene control's IsUpdateEnabled each frame")]
    public bool IsUpdateEnabled;

    /// <summary>Not named yet. Seen: passed as r9 to 5253A70; set to CS::CSSfxViewerStep+510+9.</summary>
    [FieldOffset(0x12B)]
    public byte Unk_12B;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x12D)]
    public byte Unk_12D;

    /// <summary>Not named yet. Seen: set to 10f.</summary>
    [FieldOffset(0x134)]
    public float Unk_134;

    [FieldOffset(0x180)]
    public uint Unk_180;

    [FieldOffset(0x184)]
    public uint Unk_184;

    [FieldOffset(0x188)]
    public uint Unk_188;

    [FieldOffset(0x18C)]
    public uint Unk_18C;

    /// <summary>Draws the effect IDs and boxes for debugging</summary>
    [FieldOffset(0x1A0)]
    [Source("the scene control switches its drawing")]
    public SfxDebugDrawer* DebugDrawer;

    /// <summary>Not named yet. Seen: set to the result of 1267BB5; compared with 0; passed as rcx to 54B002B.</summary>
    [FieldOffset(0x1A8)]
    public nint Unk_1A8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt32); points to an object: calls its virtual 10.</summary>
    [FieldOffset(0x1B0)]
    public ulong Unk_1B0;

    /// <summary>Debug: rain value given to effects, -1 = from the weather</summary>
    [FieldOffset(0x1C0)]
    [Source("D94420 and D97F90 use it instead of the weather when it is 0 or more")]
    public int ForcedRain;

    /// <summary>Debug: time of day given to effects, -1 = from the world</summary>
    [FieldOffset(0x1C4)]
    [Source("D94420 and D97F90 use it instead of the world time when it is 0 or more")]
    public float ForcedTimeOfDay;

    /// <summary>Debug: external value 1000 of new effects, -1 = normal</summary>
    [FieldOffset(0x1C8)]
    [Source("D97F90 uses it instead of 1 when it is 0 or more")]
    public float ForcedValue1000;

    /// <summary>Debug: external value 2000 of new effects, -1 = normal</summary>
    [FieldOffset(0x1CC)]
    [Source("D97F90 uses it instead of the caller's value when it is 0 or more")]
    public int ForcedValue2000;

    /// <summary>Debug: external value 2100 of new effects, -1 = normal</summary>
    [FieldOffset(0x1D0)]
    [Source("D97F90 uses it instead of the caller's value when it is 0 or more")]
    public int ForcedValue2100;

    /// <summary>Debug: external value 2200 of new effects, -1 = normal</summary>
    [FieldOffset(0x1D4)]
    [Source("D97F90 uses it instead of the caller's value when it is 0 or more")]
    public int ForcedValue2200;

    /// <summary>Debug: player light scale for effects, -1 = from the game</summary>
    [FieldOffset(0x1D8)]
    [Source("D97360 returns it, limited to 0-10, when it is 0 or more")]
    public float ForcedPlayerLightScale;

    /// <summary>Debug: blood setting given to effects (-1, 0 or 1), -2 = from the options</summary>
    [FieldOffset(0x1DC)]
    [Source("D972C0 returns it unless it is -2 or less, else the blood option's value")]
    public int ForcedBloodSetting;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 11B190.</summary>
    [FieldOffset(0x1E0)]
    public ulong Unk_1E0;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x1E8)]
    public ulong Unk_1E8;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x200)]
    public ulong Unk_200;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x210)]
    public ulong Unk_210;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x218)]
    public ulong Unk_218;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x230)]
    public ulong Unk_230;

    /// <summary>Not named yet. Seen: compared with CS::CSSfxImp+240; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0.</summary>
    [FieldOffset(0x238)]
    public ulong Unk_238;

    /// <summary>Not named yet. Seen: compared with a calculation with CS::CSSfxImp+238; compared with CS::CSSfxImp+238; set to 0.</summary>
    [FieldOffset(0x240)]
    public ulong Unk_240;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x250)]
    public ulong Unk_250;

    /// <summary>Not named yet. Seen: compared with CS::CSSfxImp+260; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0.</summary>
    [FieldOffset(0x258)]
    public ulong Unk_258;

    /// <summary>Not named yet. Seen: compared with a calculation with CS::CSSfxImp+258; compared with CS::CSSfxImp+258; set to 0.</summary>
    [FieldOffset(0x260)]
    public ulong Unk_260;

    [FieldOffset(0x270)]
    public TCSDebugSfxReloadListenerProxy_CSSfx TCSDebugSfxReloadListenerProxy_CSSfx;

    /// <summary>Debug: shows data of the map markers</summary>
    [FieldOffset(0x280)]
    [Source("D9A630 draws the player's position and data of each marker when set")]
    public bool DrawMapMarkerInfo;

    /// <summary>Debug: hides the map markers in the world</summary>
    [FieldOffset(0x281)]
    [Source("D9A630 hides every marker effect when set")]
    public bool HideMapMarkers;

    /// <summary>Debug: opacity of the map markers, -1 = by distance</summary>
    [FieldOffset(0x284)]
    [Source("D9A630 and D994A0 use it instead of the expression when it is above 0")]
    public float ForcedMapMarkerOpacity;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 4C526B8.</summary>
    [FieldOffset(0x288)]
    public ulong Unk_288;

    /// <summary>Not named yet. Seen: set to the result of 4C526B8; points to an object: reads its +0 (UInt64); copied to another object.</summary>
    [FieldOffset(0x290)]
    public ulong Unk_290;

    /// <summary>Not named yet. Seen: sub 1.</summary>
    [FieldOffset(0x2A4)]
    public uint Unk_2A4;

    /// <summary>Debug: no new effects are created</summary>
    [FieldOffset(0x2A8)]
    [Source("D98400, D985B0 and D98720 create no effect when it is set")]
    public bool BlockSfxCreation;
}
