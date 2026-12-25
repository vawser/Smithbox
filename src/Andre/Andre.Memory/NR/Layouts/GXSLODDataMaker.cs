using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXSR::GXSLODDataMaker. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXSLODDataMaker")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x6C0)]
public unsafe struct GXSLODDataMaker
{
    [FieldOffset(0x10)]
    [Source("1D33290 returns at once when it is set and sets it at the end")]
    public bool IsInitialized;

    [FieldOffset(0x18)]
    [Source("1D33290 stores its argument and allocates every part from it")]
    public nint Allocator;

    [FieldOffset(0x20)]
    [Source("1D33820 draws the capture and then starts saving it (1D32B70) while it is set")]
    public bool SavesCapture;

    /// <summary>The billboard is drawn again without being saved.</summary>
    [FieldOffset(0x21)]
    [Source("1D33820 also draws the capture while it is set, but only SavesCapture starts the saving")]
    public bool RedrawsCapture;

    /// <summary>Text of the file name used when none is given.</summary>
    [FieldOffset(0x30)]
    [Source("1D32B70 uses it when it is given no name")]
    public nint DefaultFileName;

    /// <summary>Text of the name of the file to save.</summary>
    [FieldOffset(0x60)]
    [Source("1D33820 hands it to 1D32B70 for the file to save")]
    public nint OutputFileName;

    /// <summary>How far the saving is.</summary>
    [FieldOffset(0x88)]
    [Source("1D33820 sets 1 after starting a save and 4 when drawing failed; 1D33C90 finishes the saves only while it is 1")]
    public int SaveState;

    /// <summary>First of two sets of billboard textures.</summary>
    [FieldOffset(0x90)]
    [Source("1D33290 creates it")]
    public GXSLODBillboardResource* BillboardResource0;

    /// <summary>Second of two sets of billboard textures.</summary>
    [FieldOffset(0x98)]
    [Source("1D33290 creates it")]
    public GXSLODBillboardResource* BillboardResource1;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); passed as rcx to 11D620.</summary>
    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    /// <summary>Not named yet. Seen: address passed as r8 to 1E5E3B0.</summary>
    [FieldOffset(0x180)]
    public ulong Unk_180;

    [FieldOffset(0x188)]
    public uint Unk_188;

    /// <summary>Not named yet. Seen: address passed as rcx to 1B84DE0.</summary>
    [FieldOffset(0x280)]
    public ulong Unk_280;

    [FieldOffset(0x300)]
    [Source("1D33290 creates it and gives it ItemProjector")]
    public GXSLODBillboardTexProjectionOperator* BillboardProjection;

    [FieldOffset(0x308)]
    [Source("1D33290 creates it; 1D47010 loads \"ProxyTexShader\"")]
    public GXSLODProxyTexProjectionOperator* ProxyTexProjection;

    /// <summary>Draws a model into the billboard textures.</summary>
    [FieldOffset(0x310)]
    [Source("1D33290 creates it")]
    public GXSLODItemProjector* ItemProjector;

    /// <summary>The developer's own editor panel for far models.</summary>
    [FieldOffset(0x318)]
    [Source("1D33290 creates it with this object as owner")]
    public GXSLODDataMakerGUI* Editor;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x330)]
    public byte Unk_330;

    [FieldOffset(0x4C0)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1;

    [FieldOffset(0x4F0)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_4F0;

    [FieldOffset(0x520)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_520;

    [FieldOffset(0x5D0)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_5D0;

    [FieldOffset(0x600)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_600;

    [FieldOffset(0x630)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_630;

    [FieldOffset(0x660)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_660;

    [FieldOffset(0x690)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_690;
}
