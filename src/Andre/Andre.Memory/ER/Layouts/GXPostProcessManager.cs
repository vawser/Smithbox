using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXBS::GXPostProcessManager</summary>
[GameClass("GXBS::GXPostProcessManager", Vtable = 0x2F19F88, Size = 0xB60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB60)]
public unsafe struct GXPostProcessManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("1A60070 allocates the constant buffers from it")]
    public nint Allocator;

    /// <summary>Not named yet. Seen: set to the result of 1F206F0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>First of sixteen 64 by 64 textures of random directions in a plane.</summary>
    [FieldOffset(0x30)]
    [Source("1A60070 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 1A5D520")]
    public GXTexture2D RotationNoise0;

    [FieldOffset(0xA0)]
    [Source("1A60070 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 1A5D520")]
    public GXTexture2D RotationNoise1;

    [FieldOffset(0x110)]
    [Source("1A60070 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 1A5D520")]
    public GXTexture2D RotationNoise2;

    [FieldOffset(0x180)]
    [Source("1A60070 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 1A5D520")]
    public GXTexture2D RotationNoise3;

    [FieldOffset(0x1F0)]
    [Source("1A60070 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 1A5D520")]
    public GXTexture2D RotationNoise4;

    [FieldOffset(0x260)]
    [Source("1A60070 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 1A5D520")]
    public GXTexture2D RotationNoise5;

    [FieldOffset(0x2D0)]
    [Source("1A60070 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 1A5D520")]
    public GXTexture2D RotationNoise6;

    [FieldOffset(0x340)]
    [Source("1A60070 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 1A5D520")]
    public GXTexture2D RotationNoise7;

    [FieldOffset(0x3B0)]
    [Source("1A60070 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 1A5D520")]
    public GXTexture2D RotationNoise8;

    [FieldOffset(0x420)]
    [Source("1A60070 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 1A5D520")]
    public GXTexture2D RotationNoise9;

    [FieldOffset(0x490)]
    [Source("1A60070 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 1A5D520")]
    public GXTexture2D RotationNoise10;

    [FieldOffset(0x500)]
    [Source("1A60070 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 1A5D520")]
    public GXTexture2D RotationNoise11;

    [FieldOffset(0x570)]
    [Source("1A60070 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 1A5D520")]
    public GXTexture2D RotationNoise12;

    [FieldOffset(0x5E0)]
    [Source("1A60070 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 1A5D520")]
    public GXTexture2D RotationNoise13;

    [FieldOffset(0x650)]
    [Source("1A60070 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 1A5D520")]
    public GXTexture2D RotationNoise14;

    [FieldOffset(0x6C0)]
    [Source("1A60070 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 1A5D520")]
    public GXTexture2D RotationNoise15;

    /// <summary>Random directions the filters sample, 32 by 32, in unsigned form.</summary>
    [FieldOffset(0x730)]
    [Source("1A60070 fills it with 32 by 32 random directions stored as unsigned bytes, 0 to 1 for -1 to 1")]
    public GXTexture2D NoiseTexture;

    /// <summary>Random directions in space, 32 by 32.</summary>
    [FieldOffset(0x7A0)]
    [Source("1A60070 fills it with 32 by 32 random directions stored as signed bytes")]
    public GXTexture2D SignedNoiseTexture;

    /// <summary>First of two small patterns used to spread out rounding errors.</summary>
    [FieldOffset(0x810)]
    [Source("1A60070 fills a 4 by 4 pattern")]
    public GXTexture2D DitherTexture0;

    /// <summary>Second of the two patterns, the opposite of the first.</summary>
    [FieldOffset(0x880)]
    [Source("1A60070 fills a 4 by 4 pattern, the opposite of DitherTexture0")]
    public GXTexture2D DitherTexture1;

    /// <summary>Nine constant buffer pointers for the pixel shaders.</summary>
    [FieldOffset(0x8F0)]
    [Source("1A60070 creates nine, named \"PostProcess:PSConstant[%d]\"")]
    public fixed ulong PixelConstantBuffers[9];

    /// <summary>Nine constant buffers that are rewritten for each draw.</summary>
    [FieldOffset(0x938)]
    [Source("1A60070 creates nine of 100h bytes the processor can write; 1A5F590 fills and binds the second for the glow blur")]
    public fixed ulong DynamicConstantBuffers[9];

    [FieldOffset(0x980)]
    [Source("1A60070 creates it with 0x40 bytes")]
    public nint ConstantBuffer;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; address passed as rdx to 1E8A230.</summary>
    [FieldOffset(0x988)]
    public ulong Unk_988;

    /// <summary>Four corners that cover the screen.</summary>
    [FieldOffset(0x990)]
    [Source("1A60070 creates it with 4 vertices; 1A5F0D0 draws it")]
    public nint QuadVertexBuffer;

    /// <summary>One large triangle that covers the screen.</summary>
    [FieldOffset(0x998)]
    [Source("1A60070 creates it with 3 vertices; 1A5F0D0 draws it")]
    public nint TriangleVertexBuffer;

    /// <summary>Whether full-screen passes draw one large triangle instead of four corners.</summary>
    [FieldOffset(0x9A0)]
    [Source("1A5F0D0 draws TriangleVertexBuffer when it is set, else QuadVertexBuffer; the constructor sets 1")]
    public bool UsesFullscreenTriangle;

    /// <summary>Vertex layouts for the full-screen draws.</summary>
    [FieldOffset(0x9A8)]
    [Source("1A5F220 releases three input layouts; 1A5F0D0 binds the first for the full-screen draw")]
    public fixed ulong InputLayouts[3];

    /// <summary>Where the filters look up their shaders by name.</summary>
    [FieldOffset(0xAC8)]
    [Source("function 1A5FF70 finds shaders by name through it")]
    public nint ShaderRepository;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; tested for 0.</summary>
    [FieldOffset(0xAD0)]
    public ulong Unk_AD0;

    [FieldOffset(0xAD8)]
    [Source("list allocator; 1A61380 empties the list after it")]
    public nint OwnedTargetAllocator;

    /// <summary>Render targets this object has to release.</summary>
    [FieldOffset(0xAE0)]
    [Source("1A61380 releases every entry; 1A5DA60 looks for a free one of the wanted size")]
    public nint OwnedTargetsBegin;

    [FieldOffset(0xAE8)]
    [Source("1A61380 resets it to OwnedTargetsBegin")]
    public nint OwnedTargetsEnd;

    [FieldOffset(0xAF0)]
    [Source("capacity of the list at OwnedTargetsBegin")]
    public nint OwnedTargetsCapacityEnd;

    [FieldOffset(0xAF8)]
    [Source("list allocator; 1A61380 empties the list after it")]
    public nint OwnedTextureAllocator;

    /// <summary>Textures this object has to release.</summary>
    [FieldOffset(0xB00)]
    [Source("1A61380 releases every entry")]
    public nint OwnedTexturesBegin;

    [FieldOffset(0xB08)]
    [Source("1A61380 resets it to OwnedTexturesBegin")]
    public nint OwnedTexturesEnd;

    [FieldOffset(0xB10)]
    [Source("capacity of the list at OwnedTexturesBegin")]
    public nint OwnedTexturesCapacityEnd;

    [FieldOffset(0xB18)]
    [Source("1A5DA60 and 1A60DC0 hold it while they search the list at OwnedTargetsBegin")]
    public DLPlainSpinLock OwnedTargetsLock;

    [FieldOffset(0xB28)]
    [Source("inferred: second lock, after OwnedTargetsLock as the texture list comes after the target list")]
    public DLPlainSpinLock OwnedTexturesLock;

    /// <summary>Points to a GXBS::GXYebisFilterBase</summary>
    [FieldOffset(0xB38)]
    [Source("1A5D520 sets it to YebisFilter; 1A60D00 passes the screen size on to it")]
    public nint ActiveYebisFilter;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 38; points to an object: calls its virtual 0.</summary>
    [FieldOffset(0xB40)]
    public ulong Unk_B40;

    /// <summary>Points to a GXBS::GXYebisFilterBase</summary>
    [FieldOffset(0xB48)]
    [Source("1A5D520 creates it, 1A5F220 destroys it")]
    public nint YebisFilter;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); passed as rcx to 13B4E0.</summary>
    [FieldOffset(0xB50)]
    public ulong Unk_B50;
}
