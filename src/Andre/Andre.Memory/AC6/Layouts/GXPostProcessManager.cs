using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXBS::GXPostProcessManager</summary>
[GameClass("GXBS::GXPostProcessManager", Vtable = 0x3E5A558, Size = 0xB80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB80)]
public unsafe struct GXPostProcessManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("23B1790 allocates the constant buffers from it")]
    public nint Allocator;

    /// <summary>First of sixteen 64 by 64 textures of random directions in a plane.</summary>
    [FieldOffset(0x10)]
    [Source("23B1790 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 23AE3C0")]
    public GXTexture2D RotationNoise0;

    [FieldOffset(0x80)]
    [Source("23B1790 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 23AE3C0")]
    public GXTexture2D RotationNoise1;

    [FieldOffset(0xF0)]
    [Source("23B1790 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 23AE3C0")]
    public GXTexture2D RotationNoise2;

    [FieldOffset(0x160)]
    [Source("23B1790 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 23AE3C0")]
    public GXTexture2D RotationNoise3;

    [FieldOffset(0x1D0)]
    [Source("23B1790 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 23AE3C0")]
    public GXTexture2D RotationNoise4;

    [FieldOffset(0x240)]
    [Source("23B1790 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 23AE3C0")]
    public GXTexture2D RotationNoise5;

    [FieldOffset(0x2B0)]
    [Source("23B1790 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 23AE3C0")]
    public GXTexture2D RotationNoise6;

    [FieldOffset(0x320)]
    [Source("23B1790 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 23AE3C0")]
    public GXTexture2D RotationNoise7;

    [FieldOffset(0x390)]
    [Source("23B1790 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 23AE3C0")]
    public GXTexture2D RotationNoise8;

    [FieldOffset(0x400)]
    [Source("23B1790 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 23AE3C0")]
    public GXTexture2D RotationNoise9;

    [FieldOffset(0x470)]
    [Source("23B1790 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 23AE3C0")]
    public GXTexture2D RotationNoise10;

    [FieldOffset(0x4E0)]
    [Source("23B1790 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 23AE3C0")]
    public GXTexture2D RotationNoise11;

    [FieldOffset(0x550)]
    [Source("23B1790 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 23AE3C0")]
    public GXTexture2D RotationNoise12;

    [FieldOffset(0x5C0)]
    [Source("23B1790 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 23AE3C0")]
    public GXTexture2D RotationNoise13;

    [FieldOffset(0x630)]
    [Source("23B1790 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 23AE3C0")]
    public GXTexture2D RotationNoise14;

    [FieldOffset(0x6A0)]
    [Source("23B1790 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 23AE3C0")]
    public GXTexture2D RotationNoise15;

    /// <summary>Random directions the filters sample, 32 by 32, in unsigned form.</summary>
    [FieldOffset(0x710)]
    [Source("23B1790 fills it with 32 by 32 random directions stored as unsigned bytes, 0 to 1 for -1 to 1")]
    public GXTexture2D NoiseTexture;

    /// <summary>Random directions in space, 32 by 32.</summary>
    [FieldOffset(0x780)]
    [Source("23B1790 fills it with 32 by 32 random directions stored as signed bytes")]
    public GXTexture2D SignedNoiseTexture;

    /// <summary>First of two small patterns used to spread out rounding errors.</summary>
    [FieldOffset(0x7F0)]
    [Source("23B1790 fills a 4 by 4 pattern")]
    public GXTexture2D DitherTexture0;

    /// <summary>Second of the two patterns, the opposite of the first.</summary>
    [FieldOffset(0x860)]
    [Source("23B1790 fills a 4 by 4 pattern, the opposite of DitherTexture0")]
    public GXTexture2D DitherTexture1;

    /// <summary>Nine constant buffer pointers for the pixel shaders.</summary>
    [FieldOffset(0x8D0)]
    [Source("23B1790 creates nine, named \"PostProcess:PSConstant[%d]\"")]
    public fixed ulong PixelConstantBuffers[9];

    /// <summary>Nine constant buffers that are rewritten for each draw.</summary>
    [FieldOffset(0x918)]
    [Source("23B1790 creates nine of 100h bytes the processor can write; 23B0BA0 fills and binds the second for the glow blur")]
    public fixed ulong DynamicConstantBuffers[9];

    [FieldOffset(0x960)]
    [Source("23B1790 creates it with 0x40 bytes")]
    public nint ConstantBuffer;

    /// <summary>Four corners that cover the screen.</summary>
    [FieldOffset(0x970)]
    [Source("23B1790 creates it with 4 vertices; 23B05A0 draws it")]
    public nint QuadVertexBuffer;

    /// <summary>One large triangle that covers the screen.</summary>
    [FieldOffset(0x978)]
    [Source("23B1790 creates it with 3 vertices; 23B05A0 draws it")]
    public nint TriangleVertexBuffer;

    /// <summary>Whether full-screen passes draw one large triangle instead of four corners.</summary>
    [FieldOffset(0x980)]
    [Source("23B05A0 draws TriangleVertexBuffer when it is set, else QuadVertexBuffer; the constructor sets 1")]
    public bool UsesFullscreenTriangle;

    /// <summary>Vertex layouts for the full-screen draws.</summary>
    [FieldOffset(0x988)]
    [Source("23B07B0 releases three input layouts; 23B05A0 binds the first for the full-screen draw")]
    public fixed ulong InputLayouts[3];

    /// <summary>Where the filters look up their shaders by name.</summary>
    [FieldOffset(0xAA8)]
    [Source("23B1680 finds shaders by name through it (120 in the part at InputLayouts)")]
    public nint ShaderRepository;

    [FieldOffset(0xAB8)]
    [Source("the constructor 23AE3C0 stores it as the list allocator")]
    public nint OwnedTargetAllocator;

    /// <summary>Render targets this object has to release.</summary>
    [FieldOffset(0xAC0)]
    [Source("23B2C30 releases every entry; 23AE8F0 looks for a free one of the wanted size")]
    public nint OwnedTargetsBegin;

    [FieldOffset(0xAC8)]
    [Source("23B2C30 resets it to OwnedTargetsBegin")]
    public nint OwnedTargetsEnd;

    [FieldOffset(0xAD0)]
    [Source("the constructor 23AE3C0 sets up the list with it")]
    public nint OwnedTargetsCapacityEnd;

    [FieldOffset(0xAD8)]
    [Source("the constructor 23AE3C0 stores it as the list allocator")]
    public nint OwnedTextureAllocator;

    /// <summary>Textures this object has to release.</summary>
    [FieldOffset(0xAE0)]
    [Source("23B2C30 releases every entry")]
    public nint OwnedTexturesBegin;

    [FieldOffset(0xAE8)]
    [Source("23B2C30 resets it to OwnedTexturesBegin")]
    public nint OwnedTexturesEnd;

    [FieldOffset(0xAF0)]
    [Source("the constructor 23AE3C0 sets up the list with it")]
    public nint OwnedTexturesCapacityEnd;

    [FieldOffset(0xAF8)]
    [Source("23AE8F0 and 23B2560 hold it while they search the list at OwnedTargetsBegin")]
    public nint OwnedTargetsLock;

    /// <summary>Points to a GXBS::GXYebisFilterBase</summary>
    [FieldOffset(0xB58)]
    [Source("23AE3C0 sets it to YebisFilter; 23B24A0 passes the screen size on to it")]
    public nint ActiveYebisFilter;

    /// <summary>Points to a GXBS::GXYebisFilterBase</summary>
    [FieldOffset(0xB68)]
    [Source("23AE3C0 creates it, 23B07B0 destroys it")]
    public nint YebisFilter;
}
