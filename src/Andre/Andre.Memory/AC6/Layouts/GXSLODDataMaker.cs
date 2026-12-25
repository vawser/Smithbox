using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSR::GXSLODDataMaker. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXSLODDataMaker")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x6A8)]
public unsafe struct GXSLODDataMaker
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x10)]
    [Source("set at the end of 22F3FE0, cleared by 22F3A80")]
    public bool IsInitialized;

    [FieldOffset(0x18)]
    [Source("the constructor 22F2DF0 stores its argument and gives it to every part")]
    public nint Allocator;

    [FieldOffset(0x20)]
    [Source("22F4600 draws the capture and then starts saving it (22F3470) while it is set")]
    public bool SavesCapture;

    /// <summary>The billboard is drawn again without being saved.</summary>
    [FieldOffset(0x21)]
    [Source("22F4600 also draws the capture while it is set, but only SavesCapture starts the saving")]
    public bool RedrawsCapture;

    [FieldOffset(0x28)]
    [Source("22F2DF0 sets up the string with 247BC0")]
    public nint DefaultFileNameAllocator;

    /// <summary>Text of the file name used when none is given.</summary>
    [FieldOffset(0x30)]
    [Source("22F2DF0 sets the text to \"Default.slod\"; 22F3470 uses it when it is given no name")]
    public nint DefaultFileName;

    [FieldOffset(0x40)]
    [Source("length of the string that 247BC0 sets up")]
    public ulong DefaultFileNameLength;

    [FieldOffset(0x48)]
    [Source("capacity of the string that 247BC0 sets up, starts at 7")]
    public ulong DefaultFileNameCapacity;

    [FieldOffset(0x50)]
    public byte Unk_50;

    [FieldOffset(0x58)]
    [Source("22F2DF0 sets up the string with 247BC0")]
    public nint OutputFileNameAllocator;

    /// <summary>Text of the name of the file to save.</summary>
    [FieldOffset(0x60)]
    [Source("22F4600 hands it to 22F3470 for the file to save")]
    public nint OutputFileName;

    [FieldOffset(0x70)]
    [Source("length of the string that 247BC0 sets up")]
    public ulong OutputFileNameLength;

    [FieldOffset(0x78)]
    [Source("22F4600 compares it with 8 to find the text")]
    public ulong OutputFileNameCapacity;

    /// <summary>How far the saving is.</summary>
    [FieldOffset(0x88)]
    [Source("22F4600 sets 1 after starting a save and 4 when drawing failed; 22F5F90 finishes the saves only while it is 1")]
    public int SaveState;

    /// <summary>First of two sets of billboard textures.</summary>
    [FieldOffset(0x90)]
    [Source("22F5040 passes it first to 25536A0, which draws into it")]
    public GXSLODBillboardResource* BillboardResource0;

    /// <summary>Second of two sets of billboard textures.</summary>
    [FieldOffset(0x98)]
    [Source("22F5040 passes it second to 25536A0, sized by the layout at 1D0")]
    public GXSLODBillboardResource* BillboardResource1;

    [FieldOffset(0xA0)]
    public GXSLODResourceMetaData GXSLODResourceMetaData;

    /// <summary>Size of the billboard textures in pixels.</summary>
    [FieldOffset(0x180)]
    [Source("22F4F00 and 22F4DB0 copy it into the texture layout of new meta data, the member 254CA00 fills with grid times tile size")]
    public Vector2 TextureSize;

    [FieldOffset(0x188)]
    public uint Unk_188;

    [FieldOffset(0x1D0)]
    public GXSLODResourceMetaData GXSLODResourceMetaData_1D0;

    /// <summary>Not named yet. Seen: address passed as r8 to 22F4FE0; address passed as r8 to 254EA80.</summary>
    [FieldOffset(0x2B0)]
    public ulong Unk_2B0;

    [FieldOffset(0x2B8)]
    public uint Unk_2B8;

    /// <summary>Draws the model into the billboard textures from every angle.</summary>
    [FieldOffset(0x300)]
    [Source("22F3FE0 creates it; 22F5040 runs it")]
    public GXSLODBillboardTexProjectionOperator* BillboardProjection;

    /// <summary>Draws the model into the textures of its simple stand-in shape.</summary>
    [FieldOffset(0x308)]
    [Source("22F3FE0 creates it; 252D6B0 loads \"ProxyTexShader\"")]
    public GXSLODProxyTexProjectionOperator* ProxyTexProjection;

    /// <summary>Draws a model into the billboard textures.</summary>
    [FieldOffset(0x310)]
    [Source("22F3FE0 creates it with room for the billboard formats and gives it to the projection")]
    public GXSLODItemProjector* ItemProjector;

    /// <summary>The developer's own editor panel for making billboards.</summary>
    [FieldOffset(0x318)]
    [Source("22F3FE0 creates it with this object as owner")]
    public GXSLODDataMakerGUI* Editor;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x330)]
    public byte Unk_330;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; passed as r8 to 254F610.</summary>
    [FieldOffset(0x338)]
    public ulong Unk_338;

    /// <summary>Not named yet. Seen: set to the result of 254EBC0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0.</summary>
    [FieldOffset(0x470)]
    public ulong Unk_470;

    [FieldOffset(0x510)]
    [Source("list allocator, 22F2700")]
    public nint SaveCallbacksAllocator;

    /// <summary>List of the saves that wait for the picture.</summary>
    [FieldOffset(0x518)]
    [Source("22F3470 adds a callback of 40h bytes per file; 22F5F90 calls them all once the picture is ready and empties the list")]
    public nint SaveCallbacksBegin;

    [FieldOffset(0x520)]
    [Source("22F3470 adds at the end; 22F65E0 sets it back")]
    public nint SaveCallbacksEnd;

    [FieldOffset(0x528)]
    [Source("22F5B00 grows the list when SaveCallbacksEnd reaches it")]
    public nint SaveCallbacksCapacityEnd;

    [FieldOffset(0x530)]
    public GXSLODCaptureOperator GXSLODCaptureOperator;

    /// <summary>vtable of an embedded GXBS::GXModelMaterialPatch, whose own fields aren't traced</summary>
    [FieldOffset(0x6A0)]
    public nint GXModelMaterialPatch;
}
