using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXSLODDataMaker</summary>
[GameClass("GXSR::GXSLODDataMaker", Vtable = 0x3039B50, Size = 0x700)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x700)]
public unsafe struct GXSLODDataMaker
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("set at the end of 1B59F50, cleared by 1B59D50")]
    public bool IsInitialized;

    [FieldOffset(0x18)]
    [Source("every sub-object is allocated from it")]
    public nint Allocator;

    [FieldOffset(0x20)]
    [Source("1B5A500 draws the capture and then starts saving it (1B59830) while it is set")]
    public bool SavesCapture;

    /// <summary>The billboard is drawn again without being saved.</summary>
    [FieldOffset(0x21)]
    [Source("1B5A500 also draws the capture while it is set, but only SavesCapture starts the saving")]
    public bool RedrawsCapture;

    [FieldOffset(0x28)]
    [Source("string allocator")]
    public nint DefaultFileNameAllocator;

    /// <summary>Text of the file name used when none is given.</summary>
    [FieldOffset(0x30)]
    [Source("1B59070 sets the text to \"Default.slod\"; 1B59830 uses it when it is given no name")]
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
    [Source("1B5A500 hands it to 1B59830 for the file to save")]
    public nint OutputFileName;

    [FieldOffset(0x70)]
    [Source("string length")]
    public ulong OutputFileNameLength;

    [FieldOffset(0x78)]
    [Source("1B5A500 compares it with 8 to find the text")]
    public ulong OutputFileNameCapacity;

    /// <summary>How far the saving is.</summary>
    [FieldOffset(0x88)]
    [Source("1B5A500 sets 1 after starting a save and 4 when drawing failed; 1B5B8C0 finishes the saves only while it is 1")]
    public int SaveState;

    /// <summary>First of two sets of billboard textures.</summary>
    [FieldOffset(0x90)]
    [Source("1B5AA10 passes it first to 1C75AB0, which draws into it")]
    public GXSLODBillboardResource* BillboardResource0;

    /// <summary>Second of two sets of billboard textures.</summary>
    [FieldOffset(0x98)]
    [Source("1B5AA10 passes it second to 1C75AB0, sized by the layout at 290")]
    public GXSLODBillboardResource* BillboardResource1;

    /// <summary>Size of the billboard textures in pixels.</summary>
    [FieldOffset(0x180)]
    [Source("1B5A900 and 1B5A7C0 copy it into the texture layout of new meta data, the member 1C70820 fills with grid times tile size")]
    public Vector2 TextureSize;

    [FieldOffset(0x188)]
    public uint Unk_188;

    [FieldOffset(0x1B0)]
    public GXSLODBillboardResourceMetaDataBase GXSLODBillboardResourceMetaDataBase;

    /// <summary>Draws the model into the billboard textures from every angle.</summary>
    [FieldOffset(0x2C0)]
    [Source("1B59F50 creates it; 1B5AA10 runs it")]
    public GXSLODBillboardTexProjectionOperator* BillboardProjection;

    /// <summary>Draws the model into the textures of its simple stand-in shape.</summary>
    [FieldOffset(0x2C8)]
    [Source("1B59F50 creates it; 1B6C570 loads \"ProxyTexShader\"")]
    public GXSLODProxyTexProjectionOperator* ProxyTexProjection;

    /// <summary>Draws a model into the billboard textures.</summary>
    [FieldOffset(0x2D0)]
    [Source("1B59F50 creates it; 1B5A5D0 forwards to it")]
    public GXSLODItemProjector* ItemProjector;

    /// <summary>The developer's own editor panel for making billboards.</summary>
    [FieldOffset(0x2D8)]
    [Source("1B59F50 creates it with this object as owner")]
    public GXSLODDataMakerGUI* Editor;

    [FieldOffset(0x2E0)]
    public GXSLODPreviewer GXSLODPreviewer;

    [FieldOffset(0x560)]
    [Source("list allocator, 1B58A80")]
    public nint SaveCallbacksAllocator;

    /// <summary>List of the saves that wait for the picture.</summary>
    [FieldOffset(0x568)]
    [Source("1B59830 adds a callback of 40h bytes per file; 1B5B8C0 calls them all once the picture is ready and empties the list")]
    public nint SaveCallbacksBegin;

    [FieldOffset(0x570)]
    [Source("1B59830 adds at the end; 1B5BED0 sets it back")]
    public nint SaveCallbacksEnd;

    [FieldOffset(0x578)]
    [Source("1B5B4C0 grows the list when SaveCallbacksEnd reaches it")]
    public nint SaveCallbacksCapacityEnd;

    [FieldOffset(0x580)]
    public GXSLODCaptureOperator GXSLODCaptureOperator;

    /// <summary>vtable of an embedded GXBS::GXModelMaterialPatch, whose own fields aren't traced</summary>
    [FieldOffset(0x6F0)]
    public nint GXModelMaterialPatch;
}
