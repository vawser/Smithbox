using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What GXSR::GXRenderingSystem points to at 0xDA50. It has no vtable, so the game doesn't tell its name. Lights the scene from the G-buffer: light accumulation, subsurface scattering, ambient occlusion fields and the final composition.</summary>
[GameClass("GXSR::GXRenderingSystem+DA50")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD31)]
public unsafe struct GXDeferredRenderer
{
    /// <summary>Combines the G-buffer and the light buffers.</summary>
    [FieldOffset(0x0)]
    [Source("function 1CE54E0 gives it to 1CE5550, which loads \"GXLightCmbAlbedo\", \"GXLightComposite\" and the other light shaders")]
    public nint Composition;

    /// <summary>Adds up the light of every light source.</summary>
    [FieldOffset(0x8)]
    [Source("function 1CE3BE0 makes it (468h bytes) and 1CF1E90 sets it up with buffers named \"GXLightingSystem: …\"")]
    public GXLightingSystem* LightAccumulation;

    /// <summary>Sorts screen tiles by the environment maps that light them.</summary>
    [FieldOffset(0x10)]
    [Source("function 1CE3BE0 makes it; 1DC2750 loads its shader \"GXRend_DeferredRendering_ClassifyEnvId\"")]
    public nint EnvMapClassification;

    /// <summary>Shaders and states that draw the screen space reflections.</summary>
    [FieldOffset(0x18)]
    [Source("function 1CE3BE0 makes it (A0h bytes); 1D105E0 loads its \"GXSsr\" shaders")]
    public GXSsrShaders* SsrShaders;

    /// <summary>Light scattering under skin.</summary>
    [FieldOffset(0x20)]
    [Source("function 1CE3BE0 makes it; 1D127F0 loads its shaders \"GXSss\", \"GXSssBlurX\" and \"GXSssBlurY\"")]
    public nint SubsurfaceScattering;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); passed as rdx to 1289E45.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: compared with GXDeferredRenderer&lt;GXSR::GXRenderingSystem+DA50&gt;+38; points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Memory allocator of the rasterizer states made with their own depth bias.</summary>
    [FieldOffset(0x48)]
    [Source("constructor 1CDACB0 sets up the map here; 1CE98E0 frees a removed entry through it")]
    public nint BiasedStateAllocator;

    /// <summary>Rasterizer states with their own depth bias, found by key and slope. Used for shadow maps.</summary>
    [FieldOffset(0x50)]
    [Source("search tree: lookup 1CE3B20 compares an entry's key and slope and returns its state; 1CE7FE0 adds the entries")]
    public nint BiasedStates;

    [FieldOffset(0x58)]
    [Source("function 1CE7FE0 compares it with the largest size of the map before it adds an entry")]
    public long BiasedStateCount;

    /// <summary>Rasterizer states by key: bit 0 fill mode, bits 1 and 2 cull mode, bit 3 slope bias of -3, bit 4 scissor, bit 5 multisample, bits 6 to 8 kind of depth bias.</summary>
    [FieldOffset(0x60)]
    [Source("lookup 1CE3B20 returns the state at the key when the key's kind is below 4; 1CE7DF0 makes them")]
    public fixed ulong RasterizerStates[256];

    /// <summary>Depth states that also write the stencil. Test: 0 nearer or equal, 1 equal, 2 nearer.</summary>
    [FieldOffset(0x860)]
    [Source("function 1CE3BE0 makes them from the common depth states with a stencil write added; 1CE3A90 picks one by (no depth write) x 3 + test")]
    public fixed ulong StencilWriteStates[6];

    /// <summary>Depth states that only draw where the stencil has the wanted value; same order as StencilWriteStates.</summary>
    [FieldOffset(0x890)]
    [Source("function 1CE3BE0 makes them from the common depth states with an equal test of the stencil; 1CE3BC0 picks one in the same way")]
    public fixed ulong StencilTestStates[6];

    /// <summary>Blend state of decals that replace what is below them.</summary>
    [FieldOffset(0x8C0)]
    [Source("function 1CE3A10 returns it for blend mode 0; no blending, colour only")]
    public nint DecalOpaqueBlend;

    /// <summary>Blend state of decals that are mixed in by their alpha.</summary>
    [FieldOffset(0x8C8)]
    [Source("returned for blend mode 1 by function 1CE3A10; the third target is added on top of what the alpha leaves")]
    public nint DecalAlphaBlend;

    /// <summary>Blend state of decals of which the third target is multiplied.</summary>
    [FieldOffset(0x8D0)]
    [Source("returned for blend mode 2 by function 1CE3A10; the third target is multiplied")]
    public nint DecalMultiplyBlend;

    [FieldOffset(0x8D8)]
    [Source("as DecalOpaqueBlend, returned by function 1CE3A10 when the rendering system's byte D228h is set")]
    public nint DecalOpaqueBlend2;

    [FieldOffset(0x8E0)]
    [Source("as DecalAlphaBlend with the second target treated apart, returned when the rendering system's byte D228h is set")]
    public nint DecalAlphaBlend2;

    [FieldOffset(0x8E8)]
    [Source("as DecalMultiplyBlend with the second target multiplied, returned when the rendering system's byte D228h is set")]
    public nint DecalMultiplyBlend2;

    /// <summary>Not named yet. Seen: returned by 1CE3B10; passed as xmm0 to 1E0CA20; passed as rdx to 1E0CA20.</summary>
    [FieldOffset(0x8F0)]
    public ulong Unk_8F0;

    [FieldOffset(0x928)]
    [Source("function 1CE5800 fetches the shader \"GXFlver_Common_ShadowTest\" and makes the input layout from it")]
    public nint ShadowTestVertexShader;

    /// <summary>Pixel shader of the shadow test.</summary>
    [FieldOffset(0x930)]
    [Source("the \"GXFlver_Common_ShadowTest\" shader, fetched by 1CE5800 with another call than the vertex shader and bound beside it")]
    public nint ShadowTestPixelShader;

    [FieldOffset(0x938)]
    [Source("function 1CE5800 makes it from the shadow test vertex shader")]
    public nint ShadowTestInputLayout;

    /// <summary>Ordered dither pattern of 4 by 4 pixels.</summary>
    [FieldOffset(0x940)]
    [Source("constructor 1CDACB0 makes two textures here; function 1CE7520 binds the first")]
    public GXTexture2D Dither4x4;

    /// <summary>First ordered dither pattern of 8 by 8 pixels.</summary>
    [FieldOffset(0xA20)]
    [Source("first of four textures that function 1D0AE40 picks from with DitherPattern")]
    public GXTexture2D Dither8x8A;

    [FieldOffset(0xA90)]
    [Source("second of the four; function 1D0AE40 takes it in every other frame")]
    public GXTexture2D Dither8x8AInverse;

    /// <summary>Second ordered dither pattern of 8 by 8 pixels.</summary>
    [FieldOffset(0xB00)]
    [Source("third of the four, for DitherPattern 1")]
    public GXTexture2D Dither8x8B;

    [FieldOffset(0xB70)]
    [Source("last of the four; function 1D0AE40 takes it in every other frame")]
    public GXTexture2D Dither8x8BInverse;

    /// <summary>Which of the two dither patterns is used (0 or 1).</summary>
    [FieldOffset(0xCC4)]
    [Source("picks one of two pairs of 8 by 8 dither textures at A20h (function 1D0AE40); within a pair the frame picks the texture or its inverse")]
    public int DitherPattern;

    /// <summary>Constant depth bias of rasterizer states of kind 2.</summary>
    [FieldOffset(0xCC8)]
    [Source("function 1CE7DF0 puts it into the rasterizer states of kind 2")]
    public int DepthBiasKind2;

    [FieldOffset(0xCCC)]
    [Source("same function, limit of the bias; starts at 0")]
    public float DepthBiasClampKind2;

    [FieldOffset(0xCD0)]
    [Source("same function, bias for the slope of the surface; starts at 0")]
    public float DepthBiasSlopeKind2;

    /// <summary>Rasterizer states of kind 2 have no depth bias.</summary>
    [FieldOffset(0xCD4)]
    [Source("function 1CE7DF0 sets it when the three values of kind 2 above are all 0")]
    public bool IsKind2Unbiased;

    /// <summary>Constant depth bias of rasterizer states of kind 3.</summary>
    [FieldOffset(0xCD8)]
    [Source("function 1CE7DF0 puts it into the rasterizer states of kind 3")]
    public int DepthBiasKind3;

    [FieldOffset(0xCDC)]
    [Source("same function, limit of the bias; starts at -0.005")]
    public float DepthBiasClampKind3;

    [FieldOffset(0xCE0)]
    [Source("same function, bias for the slope of the surface; starts at -10")]
    public float DepthBiasSlopeKind3;

    [FieldOffset(0xCE4)]
    public byte Unk_CE4;

    /// <summary>Not named yet. Seen: passed as xmm0 to 1BBE100; passed as xmm0 to 1C83C40; passed as xmm1 to 1BBE100.</summary>
    [FieldOffset(0xCEC)]
    public float Unk_CEC;

    [FieldOffset(0xCF8)]
    [Source("constructor 1CDACB0 stores its argument here")]
    public nint Allocator;

    [FieldOffset(0xD00)]
    [Source("critical section set up by constructor 1CDACB0 with function 216B8F0")]
    public nint Lock;

    /// <summary>Not named yet. Seen: compared with 2.</summary>
    [FieldOffset(0xD30)]
    public byte Unk_D30;
}
