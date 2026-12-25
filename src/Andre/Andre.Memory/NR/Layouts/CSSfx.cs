using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSSfxImp</summary>
[GameClass("CS::CSSfxImp", Vtable = 0x2CB5A38, Size = 0x2D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2D0)]
public unsafe struct CSSfx
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the list at UpdatedSfxListHead</summary>
    [FieldOffset(0x10)]
    [Source("constructor EDA3B0 gives it the heap; destructor EDB440 frees the nodes at +18 with it")]
    public nint UpdatedSfxListAllocator;

    /// <summary>Sentinel node of the list of effect instances that are updated each frame</summary>
    [FieldOffset(0x18)]
    [Source("constructor EDA3B0 makes the empty node; destructor EDB440 frees every node")]
    public nint UpdatedSfxListHead;

    /// <summary>Number of effect instances in the update list</summary>
    [FieldOffset(0x20)]
    [Source("destructor EDB440 clears it with the list at +18")]
    public long UpdatedSfxCount;

    /// <summary>Allocator of the list at NewSfxListHead</summary>
    [FieldOffset(0x28)]
    [Source("EDD730 and EDF820 allocate a node with it for each new effect")]
    public nint NewSfxListAllocator;

    /// <summary>Sentinel node of the list of effects made since the last update</summary>
    [FieldOffset(0x30)]
    [Source("EDD730, EDF820, EE06B0 and EE0B10 append new effects")]
    public nint NewSfxListHead;

    /// <summary>Number of effects made since the last update</summary>
    [FieldOffset(0x38)]
    [Source("EDD730 raises it")]
    public long NewSfxCount;

    /// <summary>Shaders of the effects</summary>
    [FieldOffset(0x40)]
    [Source("constructor EDA3B0 creates it and hands it to the scene control")]
    public CSFfxShaderContainer* ShaderContainer;

    /// <summary>
    /// Textures of the effects<br/>
    /// Points to a CS::CSFfxGxTextureRepository<br/>
    /// </summary>
    [FieldOffset(0x48)]
    [Source("constructor EDA3B0 creates it and hands it to the scene control")]
    public nint TextureRepository;

    /// <summary>Models of the effects</summary>
    [FieldOffset(0x50)]
    [Source("constructor EDA3B0 creates it and hands it to the scene control")]
    public CSFfxFlverContainer* ModelContainer;

    /// <summary>
    /// Starts the sounds of the effects<br/>
    /// Points to a CS::CSFfxSoundManager<br/>
    /// </summary>
    [FieldOffset(0x58)]
    [Source("constructor EDA3B0 creates it and hands it to the scene control")]
    public nint SoundManager;

    /// <summary>Runs the effects and holds their settings</summary>
    [FieldOffset(0x60)]
    [Source("constructor EDA3B0 creates it (1E8AE90)")]
    public GXFfxSceneCtrl* SceneControl;

    /// <summary>Scene layer the effects are drawn in</summary>
    [FieldOffset(0x68)]
    [Source("EDE7C0 adds it to the scene, EDFB10 removes it")]
    public GXSgLayerFlat* SceneLayer;

    /// <summary>Parameters given to an effect that ends</summary>
    [FieldOffset(0x70)]
    [Source("ED8C00 and ED5AF0 apply it to an effect")]
    public nint EndSfxParameters;

    /// <summary>Parameters shared by all effects</summary>
    [FieldOffset(0x78)]
    [Source("ED8410, ED8C90 and EE0240 give it to new effects")]
    public nint SharedSfxParameters;

    /// <summary>Parameters an effect starts with</summary>
    [FieldOffset(0x80)]
    [Source("the constructor fills it with the external values 2000, 2100 and 2200 (EDAD4F)")]
    public nint DefaultSfxParameters;

    /// <summary>Whether the effect manager is ready</summary>
    [FieldOffset(0x88)]
    [Source("EDAF1E sets it at the end of the constructor EDA3B0")]
    public bool IsInitialized;

    /// <summary>Whether effects should pause</summary>
    [FieldOffset(0x89)]
    [Source("set by the pause code 566EA0 and the cutscene code D14A50 and D14C00")]
    public bool IsPauseRequested;

    /// <summary>Not named yet. Seen: compared with 0; set to 1.</summary>
    [FieldOffset(0x8A)]
    public byte Unk_8A;

    /// <summary>Allocator of the list at FileListHead</summary>
    [FieldOffset(0x90)]
    [Source("inferred: EDB440 frees the nodes of the list at +98 with it")]
    public nint FileListAllocator;

    /// <summary>Head node of the list of requested effect files</summary>
    [FieldOffset(0x98)]
    [Source("inferred: destructor EDB440 empties the list; it is the third list, as in ER")]
    public nint FileListHead;

    /// <summary>Allocator of the list of map markers with an effect</summary>
    [FieldOffset(0xB0)]
    [Source("inferred: EDB440 frees the vector at +B8 with it")]
    public nint MapMarkerListAllocator;

    /// <summary>Start of the list of map markers with an effect</summary>
    [FieldOffset(0xB8)]
    [Source("inferred: destructor EDB440 frees the vector; it sits beside the marker effects as in ER")]
    public nint MapMarkersBegin;

    /// <summary>End of the list of map markers with an effect</summary>
    [FieldOffset(0xC0)]
    [Source("inferred: end of the vector at +B8 (destructor EDB440)")]
    public nint MapMarkersEnd;

    /// <summary>End of the memory of the list of map markers</summary>
    [FieldOffset(0xC8)]
    [Source("inferred: end of the memory of the vector at +B8 (EDB440)")]
    public nint MapMarkersCapacityEnd;

    /// <summary>Allocator of the list of effects of the map markers</summary>
    [FieldOffset(0xD0)]
    [Source("EDB440 frees the vector at +D8 with it (EDB360)")]
    public nint MapMarkerSfxAllocator;

    /// <summary>Start of the list of effects of the map markers</summary>
    [FieldOffset(0xD8)]
    [Source("EDDAF0 and EE1370 walk the list")]
    public nint MapMarkerSfxBegin;

    /// <summary>End of the list of effects of the map markers</summary>
    [FieldOffset(0xE0)]
    [Source("end of the vector at +D8 (EDDAF0)")]
    public nint MapMarkerSfxEnd;

    /// <summary>End of the memory of the list of effects of the map markers</summary>
    [FieldOffset(0xE8)]
    [Source("end of the memory of the vector at +D8 (EDB360)")]
    public nint MapMarkerSfxCapacityEnd;

    /// <summary>Debug: how effect IDs are drawn, 0 = not</summary>
    [FieldOffset(0x1A0)]
    [Source("constructor EDA3B0 turns the drawing of effect IDs on when it isn't 0 and passes on whether it is 2")]
    public int DebugIdDrawMode;

    /// <summary>Draws the effect IDs and boxes for debugging</summary>
    [FieldOffset(0x1B0)]
    [Source("constructor EDA3B0 creates it and stores it in the scene control's +120")]
    public SfxDebugDrawer* DebugDrawer;

    /// <summary>Not named yet. Seen: passed as rcx to ED3A30; passed as rcx to 6BE7969; passed as rcx to 1650506.</summary>
    [FieldOffset(0x1B8)]
    public ulong Unk_1B8;

    /// <summary>Not named yet. Seen: passed as rcx to 11D620; passed as rcx to 1F77B10; tested for 0.</summary>
    [FieldOffset(0x1C0)]
    public ulong Unk_1C0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x1F8)]
    public ulong Unk_1F8;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x200)]
    public ulong Unk_200;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x218)]
    public ulong Unk_218;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x228)]
    public ulong Unk_228;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x230)]
    public ulong Unk_230;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x2A0)]
    public ulong Unk_2A0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0x2A8)]
    public ulong Unk_2A8;

    /// <summary>Debug: no new effects are made</summary>
    [FieldOffset(0x2C0)]
    [Source("EDEA70 and EDE990 make no effect while it is set")]
    public bool BlockSfxCreation;
}
