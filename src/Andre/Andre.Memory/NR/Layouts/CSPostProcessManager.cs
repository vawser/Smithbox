using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSPostProcessManager</summary>
[GameClass("CS::CSPostProcessManager", Vtable = 0x2C91048, Size = 0xB80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB80)]
public unsafe struct CSPostProcessManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("the constructor 1BFFCE0 stores its argument; 1C02AE0 allocates the constant buffers from it")]
    public nint Allocator;

    /// <summary>First of sixteen 64 by 64 textures of random directions in a plane.</summary>
    [FieldOffset(0x10)]
    [Source("the constructor 1BFFCE0 makes an array of 16 here; 1C02AE0 fills each with cosine and sine of random angles")]
    public GXTexture2D RotationNoise0;

    [FieldOffset(0x80)]
    [Source("the constructor 1BFFCE0 makes an array of 16 here; 1C02AE0 fills each with cosine and sine of random angles")]
    public GXTexture2D RotationNoise1;

    [FieldOffset(0xF0)]
    [Source("the constructor 1BFFCE0 makes an array of 16 here; 1C02AE0 fills each with cosine and sine of random angles")]
    public GXTexture2D RotationNoise2;

    [FieldOffset(0x160)]
    [Source("the constructor 1BFFCE0 makes an array of 16 here; 1C02AE0 fills each with cosine and sine of random angles")]
    public GXTexture2D RotationNoise3;

    [FieldOffset(0x1D0)]
    [Source("the constructor 1BFFCE0 makes an array of 16 here; 1C02AE0 fills each with cosine and sine of random angles")]
    public GXTexture2D RotationNoise4;

    [FieldOffset(0x240)]
    [Source("the constructor 1BFFCE0 makes an array of 16 here; 1C02AE0 fills each with cosine and sine of random angles")]
    public GXTexture2D RotationNoise5;

    [FieldOffset(0x2B0)]
    [Source("the constructor 1BFFCE0 makes an array of 16 here; 1C02AE0 fills each with cosine and sine of random angles")]
    public GXTexture2D RotationNoise6;

    [FieldOffset(0x320)]
    [Source("the constructor 1BFFCE0 makes an array of 16 here; 1C02AE0 fills each with cosine and sine of random angles")]
    public GXTexture2D RotationNoise7;

    [FieldOffset(0x390)]
    [Source("the constructor 1BFFCE0 makes an array of 16 here; 1C02AE0 fills each with cosine and sine of random angles")]
    public GXTexture2D RotationNoise8;

    [FieldOffset(0x400)]
    [Source("the constructor 1BFFCE0 makes an array of 16 here; 1C02AE0 fills each with cosine and sine of random angles")]
    public GXTexture2D RotationNoise9;

    [FieldOffset(0x470)]
    [Source("the constructor 1BFFCE0 makes an array of 16 here; 1C02AE0 fills each with cosine and sine of random angles")]
    public GXTexture2D RotationNoise10;

    [FieldOffset(0x4E0)]
    [Source("the constructor 1BFFCE0 makes an array of 16 here; 1C02AE0 fills each with cosine and sine of random angles")]
    public GXTexture2D RotationNoise11;

    [FieldOffset(0x550)]
    [Source("the constructor 1BFFCE0 makes an array of 16 here; 1C02AE0 fills each with cosine and sine of random angles")]
    public GXTexture2D RotationNoise12;

    [FieldOffset(0x5C0)]
    [Source("the constructor 1BFFCE0 makes an array of 16 here; 1C02AE0 fills each with cosine and sine of random angles")]
    public GXTexture2D RotationNoise13;

    [FieldOffset(0x630)]
    [Source("the constructor 1BFFCE0 makes an array of 16 here; 1C02AE0 fills each with cosine and sine of random angles")]
    public GXTexture2D RotationNoise14;

    [FieldOffset(0x6A0)]
    [Source("the constructor 1BFFCE0 makes an array of 16 here; 1C02AE0 fills each with cosine and sine of random angles")]
    public GXTexture2D RotationNoise15;

    /// <summary>Random directions the filters sample, 32 by 32, in unsigned form.</summary>
    [FieldOffset(0x710)]
    [Source("1C02AE0 fills it with 32 by 32 random directions, stored as unsigned bytes")]
    public GXTexture2D NoiseTexture;

    /// <summary>Random directions in space, 32 by 32.</summary>
    [FieldOffset(0x780)]
    [Source("1C02AE0 fills it with 32 by 32 random directions, stored as signed bytes")]
    public GXTexture2D SignedNoiseTexture;

    /// <summary>First of two small patterns used to spread out rounding errors.</summary>
    [FieldOffset(0x7F0)]
    [Source("1C036E8 fills a 4 by 4 pattern")]
    public GXTexture2D DitherTexture0;

    /// <summary>Second of the two patterns, the opposite of the first.</summary>
    [FieldOffset(0x860)]
    [Source("1C036E8 fills a 4 by 4 pattern, the opposite of DitherTexture0")]
    public GXTexture2D DitherTexture1;

    /// <summary>Nine constant buffer pointers for the pixel shaders.</summary>
    [FieldOffset(0x8D0)]
    [Source("1C02AE0 creates nine, named \"PostProcess:PSConstant[%d]\"")]
    public fixed ulong PixelConstantBuffers[9];

    /// <summary>Nine constant buffers that are rewritten for each draw.</summary>
    [FieldOffset(0x918)]
    [Source("function 1C02AE0 creates nine here, like the ER function 1A60070; 1C017F0 releases them")]
    public fixed ulong DynamicConstantBuffers[9];

    [FieldOffset(0x960)]
    [Source("1C02CFC creates it with 0x40 bytes")]
    public nint ConstantBuffer;

    /// <summary>Four corners that cover the screen.</summary>
    [FieldOffset(0x970)]
    [Source("1C03DD3 creates it with 4 vertices of 24 bytes")]
    public nint QuadVertexBuffer;

    /// <summary>One large triangle that covers the screen.</summary>
    [FieldOffset(0x978)]
    [Source("1C03EA2 creates it with 3 vertices of 24 bytes")]
    public nint TriangleVertexBuffer;

    /// <summary>Whether full-screen passes draw one large triangle instead of four corners.</summary>
    [FieldOffset(0x980)]
    [Source("function 1C016A0 draws TriangleVertexBuffer when it is set, else QuadVertexBuffer; the constructor sets 1")]
    public bool UsesFullscreenTriangle;

    /// <summary>Vertex layouts for the full-screen draws.</summary>
    [FieldOffset(0x988)]
    [Source("function 1C016A0 binds the first for the full-screen draw")]
    public fixed ulong InputLayouts[3];

    /// <summary>Where the filters look up their shaders by name.</summary>
    [FieldOffset(0xAA8)]
    [Source("function 1C02A10 finds shaders by name through it")]
    public nint ShaderRepository;

    [FieldOffset(0xAB8)]
    [Source("list allocator; 1C04710 empties the list after it")]
    public nint OwnedTargetAllocator;

    /// <summary>Render targets this object has to release.</summary>
    [FieldOffset(0xAC0)]
    [Source("1C04710 releases every entry")]
    public nint OwnedTargetsBegin;

    [FieldOffset(0xAC8)]
    [Source("1C04710 resets it to OwnedTargetsBegin")]
    public nint OwnedTargetsEnd;

    [FieldOffset(0xAD0)]
    [Source("capacity of the list at OwnedTargetsBegin")]
    public nint OwnedTargetsCapacityEnd;

    [FieldOffset(0xAD8)]
    [Source("list allocator; 1C04710 empties the list after it")]
    public nint OwnedTextureAllocator;

    /// <summary>Textures this object has to release.</summary>
    [FieldOffset(0xAE0)]
    [Source("1C04710 releases every entry")]
    public nint OwnedTexturesBegin;

    [FieldOffset(0xAE8)]
    [Source("1C04710 resets it to OwnedTexturesBegin")]
    public nint OwnedTexturesEnd;

    [FieldOffset(0xAF0)]
    [Source("capacity of the list at OwnedTexturesBegin")]
    public nint OwnedTexturesCapacityEnd;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0xAF8)]
    public nint DLNonCopyable;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0xB28)]
    public nint DLNonCopyable_B28;

    /// <summary>The Yebis effects filter in use.</summary>
    [FieldOffset(0xB58)]
    [Source("the constructor 1BFFCE0 sets it to the same object as YebisFilter; 1C040A0 passes the screen size to it")]
    public GXYebisFilterBase* ActiveYebisFilter;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 38; points to an object: calls its virtual 0.</summary>
    [FieldOffset(0xB60)]
    public ulong Unk_B60;

    /// <summary>The Yebis effects filter this object owns.</summary>
    [FieldOffset(0xB68)]
    [Source("the constructor 1BFFCE0 creates it; 1C017F0 deletes it")]
    public GXYebisFilterBase* YebisFilter;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); passed as rcx to 11D620.</summary>
    [FieldOffset(0xB70)]
    public ulong Unk_B70;
}
