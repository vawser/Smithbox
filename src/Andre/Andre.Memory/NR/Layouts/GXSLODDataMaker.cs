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
    public byte Unk_20;

    [FieldOffset(0x21)]
    public byte Unk_21;

    [FieldOffset(0x88)]
    public uint Unk_88;

    /// <summary>First of two sets of billboard textures.</summary>
    [FieldOffset(0x90)]
    [Source("1D33290 creates it")]
    public GXSLODBillboardResource* BillboardResource0;

    /// <summary>Second of two sets of billboard textures.</summary>
    [FieldOffset(0x98)]
    [Source("1D33290 creates it")]
    public GXSLODBillboardResource* BillboardResource1;

    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    [FieldOffset(0x180)]
    public ulong Unk_180;

    [FieldOffset(0x188)]
    public uint Unk_188;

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
