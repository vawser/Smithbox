using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXBS::GXPostProcessManager</summary>
[GameClass("GXBS::GXPostProcessManager", Vtable = 0x32437A0, Size = 0xB30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB30)]
public unsafe struct GXPostProcessManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("the constructor 1C90A0 stores its argument; 1CB400 makes new render targets from it")]
    public nint Allocator;

    /// <summary>First of sixteen 64 by 64 textures of random directions in a plane.</summary>
    [FieldOffset(0x30)]
    [Source("1C9610 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 1C90A0")]
    public GXTexture2D RotationNoise0;

    [FieldOffset(0xA0)]
    [Source("1C9610 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 1C90A0")]
    public GXTexture2D RotationNoise1;

    [FieldOffset(0x110)]
    [Source("1C9610 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 1C90A0")]
    public GXTexture2D RotationNoise2;

    [FieldOffset(0x180)]
    [Source("1C9610 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 1C90A0")]
    public GXTexture2D RotationNoise3;

    [FieldOffset(0x1F0)]
    [Source("1C9610 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 1C90A0")]
    public GXTexture2D RotationNoise4;

    [FieldOffset(0x260)]
    [Source("1C9610 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 1C90A0")]
    public GXTexture2D RotationNoise5;

    [FieldOffset(0x2D0)]
    [Source("1C9610 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 1C90A0")]
    public GXTexture2D RotationNoise6;

    [FieldOffset(0x340)]
    [Source("1C9610 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 1C90A0")]
    public GXTexture2D RotationNoise7;

    [FieldOffset(0x3B0)]
    [Source("1C9610 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 1C90A0")]
    public GXTexture2D RotationNoise8;

    [FieldOffset(0x420)]
    [Source("1C9610 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 1C90A0")]
    public GXTexture2D RotationNoise9;

    [FieldOffset(0x490)]
    [Source("1C9610 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 1C90A0")]
    public GXTexture2D RotationNoise10;

    [FieldOffset(0x500)]
    [Source("1C9610 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 1C90A0")]
    public GXTexture2D RotationNoise11;

    [FieldOffset(0x570)]
    [Source("1C9610 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 1C90A0")]
    public GXTexture2D RotationNoise12;

    [FieldOffset(0x5E0)]
    [Source("1C9610 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 1C90A0")]
    public GXTexture2D RotationNoise13;

    [FieldOffset(0x650)]
    [Source("1C9610 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 1C90A0")]
    public GXTexture2D RotationNoise14;

    [FieldOffset(0x6C0)]
    [Source("1C9610 fills 64x64 random directions, each a cosine and a sine; array of 16 made by 1C90A0")]
    public GXTexture2D RotationNoise15;

    /// <summary>Random directions the filters sample, 32 by 32, in unsigned form.</summary>
    [FieldOffset(0x730)]
    [Source("1C9610 fills it with 32 by 32 random directions stored as unsigned bytes, 0 to 1 for -1 to 1")]
    public GXTexture2D NoiseTexture;

    /// <summary>Random directions in space, 32 by 32.</summary>
    [FieldOffset(0x7A0)]
    [Source("1C9610 fills it with 32 by 32 random directions stored as signed bytes")]
    public GXTexture2D SignedNoiseTexture;

    /// <summary>First of two small patterns used to spread out rounding errors.</summary>
    [FieldOffset(0x810)]
    [Source("1C9610 fills a 4 by 4 pattern")]
    public GXTexture2D DitherTexture0;

    /// <summary>Second of the two patterns, the opposite of the first.</summary>
    [FieldOffset(0x880)]
    [Source("1C9610 fills a 4 by 4 pattern, the opposite of DitherTexture0")]
    public GXTexture2D DitherTexture1;

    /// <summary>Nine constant buffers that are rewritten for each draw.</summary>
    [FieldOffset(0x940)]
    [Source("1C9610 creates nine of 100h bytes the processor can write; 1CA700 fills and binds the second for the glow blur")]
    public fixed ulong DynamicConstantBuffers[9];

    /// <summary>Four corners that cover the screen.</summary>
    [FieldOffset(0x988)]
    [Source("1C9610 creates it with 4 vertices; 1CA500 draws it")]
    public nint QuadVertexBuffer;

    /// <summary>One large triangle that covers the screen.</summary>
    [FieldOffset(0x990)]
    [Source("1C9610 creates it with 3 vertices; 1CA500 draws it")]
    public nint TriangleVertexBuffer;

    /// <summary>Whether full-screen passes draw one large triangle instead of four corners.</summary>
    [FieldOffset(0x998)]
    [Source("1CA500 draws TriangleVertexBuffer when it is set, else QuadVertexBuffer; the constructor sets 1")]
    public bool UsesFullscreenTriangle;

    /// <summary>Vertex layouts for the full-screen draws.</summary>
    [FieldOffset(0x9A0)]
    [Source("1CA270 releases both with 1CC020; 1CA500 binds the first for the full-screen draw")]
    public fixed ulong InputLayouts[2];

    /// <summary>Where the filters look up their shaders by name.</summary>
    [FieldOffset(0xA98)]
    [Source("function 1CB1A0 finds shaders by name through it")]
    public nint ShaderRepository;

    [FieldOffset(0xAA8)]
    [Source("list allocator; 1CA0A0 empties the list after it")]
    public nint OwnedTargetAllocator;

    /// <summary>Render targets this object has to release.</summary>
    [FieldOffset(0xAB0)]
    [Source("1CA0A0 releases every entry; 1CB400 looks for a free one of the wanted size")]
    public nint OwnedTargetsBegin;

    [FieldOffset(0xAB8)]
    [Source("1CA0A0 resets it to OwnedTargetsBegin")]
    public nint OwnedTargetsEnd;

    [FieldOffset(0xAC0)]
    [Source("capacity of the list at OwnedTargetsBegin")]
    public nint OwnedTargetsCapacityEnd;

    [FieldOffset(0xAC8)]
    [Source("list allocator; 1CA0A0 empties the list after it")]
    public nint OwnedTextureAllocator;

    /// <summary>Textures this object has to release.</summary>
    [FieldOffset(0xAD0)]
    [Source("1CA0A0 releases every entry")]
    public nint OwnedTexturesBegin;

    [FieldOffset(0xAD8)]
    [Source("1CA0A0 resets it to OwnedTexturesBegin")]
    public nint OwnedTexturesEnd;

    [FieldOffset(0xAE0)]
    [Source("capacity of the list at OwnedTexturesBegin")]
    public nint OwnedTexturesCapacityEnd;

    [FieldOffset(0xAE8)]
    [Source("1CB400 and 1CB610 hold it while they search the list at OwnedTargetsBegin")]
    public DLPlainSpinLock OwnedTargetsLock;

    [FieldOffset(0xAF8)]
    [Source("inferred: 1C90A0 constructs it right after OwnedTargetsLock, as the texture list comes after the target list; no function was seen to hold it")]
    public DLPlainSpinLock OwnedTexturesLock;

    /// <summary>Points to a GXBS::GXYebisFilterBase</summary>
    [FieldOffset(0xB08)]
    [Source("1C90A0 stores YebisFilter here too; 1CA270 clears it")]
    public nint ActiveYebisFilter;

    /// <summary>Points to a GXBS::GXYebisFilterBase</summary>
    [FieldOffset(0xB18)]
    [Source("1C90A0 creates it, 1CA270 destroys it")]
    public nint YebisFilter;

    [FieldOffset(0xB20)]
    [Source("1CBC10 stores the debug menu group \"PostProcessManager\" here; 1CA270 releases it")]
    public nint DebugMenu;
}
