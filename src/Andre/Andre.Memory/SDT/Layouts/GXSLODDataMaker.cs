using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXSLODDataMaker</summary>
[GameClass("GXSR::GXSLODDataMaker", Vtable = 0x325AC28, Size = 0x12130)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x12130)]
public unsafe struct GXSLODDataMaker
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("2EB3B0 sets it when everything is made and does nothing when it is set")]
    public bool IsInitialized;

    [FieldOffset(0x18)]
    [Source("every sub-object is allocated from it")]
    public nint Allocator;

    [FieldOffset(0x20)]
    [Source("2EC470 draws the capture and then starts saving it (2EDB40) while it is set")]
    public bool SavesCapture;

    /// <summary>The billboard is drawn again without being saved.</summary>
    [FieldOffset(0x21)]
    [Source("2EC470 also draws the capture while it is set, but only SavesCapture starts the saving")]
    public bool RedrawsCapture;

    [FieldOffset(0x28)]
    [Source("string allocator")]
    public nint DefaultFileNameAllocator;

    /// <summary>Text of the file name used when none is given.</summary>
    [FieldOffset(0x30)]
    [Source("2EAC70 sets the text to \"Default.slod\"; 2EDB40 uses it when it is given no name")]
    public nint DefaultFileName;

    [FieldOffset(0x40)]
    [Source("string length")]
    public ulong DefaultFileNameLength;

    [FieldOffset(0x48)]
    [Source("string capacity, starts at 7")]
    public ulong DefaultFileNameCapacity;

    /// <summary>Not named yet. Seen: set to 1.</summary>
    [FieldOffset(0x50)]
    public byte Unk_50;

    [FieldOffset(0x58)]
    [Source("string allocator")]
    public nint OutputFileNameAllocator;

    /// <summary>Text of the name of the file to save.</summary>
    [FieldOffset(0x60)]
    [Source("2EC470 hands it to 2EDB40 for the file to save")]
    public nint OutputFileName;

    [FieldOffset(0x70)]
    [Source("string length")]
    public ulong OutputFileNameLength;

    [FieldOffset(0x78)]
    [Source("2EC470 compares it with 8 to find the text")]
    public ulong OutputFileNameCapacity;

    /// <summary>How far the saving is.</summary>
    [FieldOffset(0x88)]
    [Source("2EC470 sets 1 after starting a save and 4 when drawing failed; 2EBF60 finishes the saves only while it is 1")]
    public int SaveState;

    /// <summary>Billboard textures being made.</summary>
    [FieldOffset(0x90)]
    [Source("2EB3B0 makes it; 2ED890 makes its textures again before each capture")]
    public GXSLODBillboardResource* BillboardResource0;

    /// <summary>Layout of the billboard that is made.</summary>
    [FieldOffset(0x98)]
    [Source("constructor 2EAC70 makes it; 2EDE80 sets its angle step, tile size and fade angle")]
    public GXSLODBillboardResourceMetaDataBase MetaData;

    [FieldOffset(0x148)]
    [Source("constructor 2EAC70 sets it to 6; 2EB3B0 makes as many targets")]
    public int RenderTargetCount;

    /// <summary>Size of the whole billboard texture in pixels.</summary>
    [FieldOffset(0x14C)]
    [Source("2EDE80 stores the tile size times the number of tiles")]
    public Vector2 TextureSize;

    [FieldOffset(0x158)]
    [Source("first member of the list TextureFormatsBegin")]
    public nint TextureFormatsAllocator;

    /// <summary>Formats of the textures.</summary>
    [FieldOffset(0x160)]
    [Source("constructor 2EAC70 fills the list; 2EB3B0 makes the targets from it")]
    public nint TextureFormatsBegin;

    [FieldOffset(0x168)]
    [Source("end of the same list")]
    public nint TextureFormatsEnd;

    [FieldOffset(0x170)]
    [Source("third pointer of the same list")]
    public nint TextureFormatsCapacityEnd;

    [FieldOffset(0x178)]
    [Source("2EB3B0 makes it; 2ED890 draws the billboard through it")]
    public GXSLODBillboardTexProjectionOperator* BillboardProjection;

    [FieldOffset(0x180)]
    [Source("2EB3B0 makes it and gives it ItemProjector")]
    public GXSLODProxyTexProjectionOperator* ProxyTexProjection;

    /// <summary>Draws a model into the billboard textures.</summary>
    [FieldOffset(0x188)]
    [Source("2EB3B0 makes it and gives it to both projections; 3C2B70 draws with it")]
    public GXSLODItemProjector* ItemProjector;

    /// <summary>Debug panel of the maker.</summary>
    [FieldOffset(0x190)]
    [Source("2EB3B0 makes it with this object as owner")]
    public GXSLODDataMakerGUI* Editor;

    /// <summary>Texture size the targets were made for.</summary>
    [FieldOffset(0x198)]
    [Source("2ED890 compares it with the new texture size and makes the targets again when they differ")]
    public Vector2 ProjectorSize;

    [FieldOffset(0x1A0)]
    [Source("constructor 2EAC70 sets up an object with the vtable of this class")]
    public GXSLODPreviewer Previewer;

    [FieldOffset(0x3C0)]
    [Source("first member of the list SaveCallbacksBegin")]
    public nint SaveCallbacksAllocator;

    /// <summary>List of the saves that wait for the picture.</summary>
    [FieldOffset(0x3C8)]
    [Source("2EDB40 adds a callback of 40h bytes per file; 2EBF60 calls them all once the picture is ready and empties the list")]
    public nint SaveCallbacksBegin;

    [FieldOffset(0x3D0)]
    [Source("2EDB40 adds at the end; 2F14A0 sets it back")]
    public nint SaveCallbacksEnd;

    [FieldOffset(0x3D8)]
    [Source("third pointer of the list SaveCallbacksBegin")]
    public nint SaveCallbacksCapacityEnd;

    /// <summary>Scene context the model is drawn with.</summary>
    [FieldOffset(0x3E0)]
    [Source("constructor 2EAC70 sets up a scene context here")]
    public GXSceneContext CaptureContext;

    [FieldOffset(0x11B30)]
    [Source("constructor 2EAC70 sets up an object with the vtable of this class")]
    public GXSLODCaptureOperator CaptureOperator;

    [FieldOffset(0x11CA0)]
    [Source("constructor 2EAC70 sets up an object with the vtable of this class; 2EB3B0 starts it")]
    public GXSLODBillboardTexParamUpdater TexParamUpdater;

    /// <summary>Textures of the stand-in shape.</summary>
    [FieldOffset(0x11E10)]
    [Source("2EB3B0 makes it with the target settings at 11EC8, next to those of the stand-in shape")]
    public GXSLODBillboardResource* ProxyResource;

    [FieldOffset(0x11E18)]
    [Source("vtable of an embedded GXSR::GXSLODProxyModelResourceMetaData, whose own fields aren't traced")]
    public nint ProxyMetaData;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 2F09A0.</summary>
    [FieldOffset(0x11ED8)]
    public ulong Unk_11ED8;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x11EE0)]
    public ulong Unk_11EE0;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x11EF8)]
    public uint Unk_11EF8;

    /// <summary>Not named yet. Seen: set to 20h.</summary>
    [FieldOffset(0x11EFC)]
    public uint Unk_11EFC;

    [FieldOffset(0x11F00)]
    public uint Unk_11F00;

    /// <summary>vtable of an embedded GXBS::GXModelMaterialPatch, whose own fields aren't traced</summary>
    [FieldOffset(0x11F08)]
    public nint GXModelMaterialPatch;

    [FieldOffset(0x11F14)]
    [Source("3C5A90 copies it from the panel's \"Padding\" switch")]
    public bool UsesPadding;

    /// <summary>Which texture is copied to the clipboard.</summary>
    [FieldOffset(0x11F18)]
    [Source("3C5B30 sets it from the panel's choice; starts at 2")]
    public int ShownTextureType;

    [FieldOffset(0x11F1C)]
    [Source("3C5CB0 copies it from the panel's \"CamDist\"; starts at 0.75")]
    public float CaptureCameraDistance;

    /// <summary>Not named yet. Seen: compared with GXSR::GXSLODDataMaker+11F30; is an index into a table; add 160h.</summary>
    [FieldOffset(0x11F28)]
    public ulong Unk_11F28;

    /// <summary>Not named yet. Seen: compared with GXSR::GXSLODDataMaker+11F28; compared with a calculation with GXSR::GXSLODDataMaker+11F28; sub GXSR::GXSLODDataMaker+11F28.</summary>
    [FieldOffset(0x11F30)]
    public ulong Unk_11F30;

    /// <summary>Not named yet. Seen: copied to GXSR::GXSLODDataMaker+12000; set to GXSR::GXSLODDataMaker+11FB0.</summary>
    [FieldOffset(0x11F60)]
    public ulong Unk_11F60;

    /// <summary>Not named yet. Seen: copied to GXSR::GXSLODDataMaker+12008; set to GXSR::GXSLODDataMaker+11FB8.</summary>
    [FieldOffset(0x11F68)]
    public ulong Unk_11F68;

    /// <summary>Not named yet. Seen: copied to GXSR::GXSLODDataMaker+11F60.</summary>
    [FieldOffset(0x11FB0)]
    public ulong Unk_11FB0;

    /// <summary>Not named yet. Seen: copied to GXSR::GXSLODDataMaker+11F68.</summary>
    [FieldOffset(0x11FB8)]
    public ulong Unk_11FB8;

    /// <summary>Not named yet. Seen: shr 20h; set to 0; set to 200h.</summary>
    [FieldOffset(0x12010)]
    public ulong Unk_12010;

    /// <summary>Not named yet. Seen: set to the result of 1A0EBC0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x120F0)]
    public ulong Unk_120F0;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x120F8)]
    public ulong Unk_120F8;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x12110)]
    public byte Unk_12110;

    /// <summary>vtable of an embedded GXBS::GXTestVolume, whose own fields aren't traced</summary>
    [FieldOffset(0x12118)]
    public nint GXTestVolume;
}
