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

    /// <summary>Random noise the filters sample.</summary>
    [FieldOffset(0x710)]
    [Source("1C03510 fills it with 32 by 32 random values")]
    public GXTexture2D NoiseTexture;

    /// <summary>First of two small patterns used to spread out rounding errors.</summary>
    [FieldOffset(0x7F0)]
    [Source("1C036E8 fills a 4 by 4 pattern")]
    public GXTexture2D DitherTexture0;

    [FieldOffset(0x860)]
    [Source("1C036E8 fills a 4 by 4 pattern")]
    public GXTexture2D DitherTexture1;

    /// <summary>Nine constant buffer pointers for the pixel shaders.</summary>
    [FieldOffset(0x8D0)]
    [Source("1C02AE0 creates nine, named \"PostProcess:PSConstant[%d]\"")]
    public fixed ulong PixelConstantBuffers[9];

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

    [FieldOffset(0xB58)]
    public GXYebisFilterBase* GXYebisFilterBase;

    [FieldOffset(0xB60)]
    public ulong Unk_B60;

    [FieldOffset(0xB68)]
    public GXYebisFilterBase* GXYebisFilterBase_B68;

    [FieldOffset(0xB70)]
    public ulong Unk_B70;
}
