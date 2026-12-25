using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What GXSR::GXRenderingSystem points to at 0xD600. It has no vtable, so the game doesn't tell its name. Lights the scene from the G-buffer: light accumulation, subsurface scattering, ambient occlusion fields and the final composition.</summary>
[GameClass("GXSR::GXRenderingSystem+D600", Size = 0xD30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD30)]
public unsafe struct GXDeferredRenderer
{
    /// <summary>Combines the G-buffer and the light buffers.</summary>
    [FieldOffset(0x0)]
    [Source("function 24BB4A0 makes it with E8h bytes; 24BCFF0 loads its \"GXDeferred_\" shaders")]
    public nint Composition;

    /// <summary>Adds up the light of every light source.</summary>
    [FieldOffset(0x8)]
    [Source("function 24BB4A0 makes it with 5D0h bytes; 24CE040 loads its \"GXLightAcc_\" shaders")]
    public GXLightingSystem* LightAccumulation;

    /// <summary>Shaders and states that draw the screen space reflections.</summary>
    [FieldOffset(0x10)]
    [Source("function 24BB4A0 makes it with A0h bytes and sets it up with 24F0E50")]
    public GXSsrShaders* SsrShaders;

    /// <summary>Light scattering under skin.</summary>
    [FieldOffset(0x18)]
    [Source("function 24BB4A0 makes it with 50h bytes; 24F4220 loads its \"GXSss\" shaders")]
    public nint SubsurfaceScattering;

    [FieldOffset(0x20)]
    [Source("function 24BB4A0 makes it, constructor 2430CE0")]
    public GXAOFieldsRenderer* AoFieldsRenderer;

    /// <summary>Memory allocator of the list of objects to destroy.</summary>
    [FieldOffset(0x28)]
    [Source("constructor 24B4010 sets up a list here; destructor 22E3F10 gives its memory back through it")]
    public nint OldObjectsAllocator;

    /// <summary>Objects waiting to be destroyed, freed together by the rendering system.</summary>
    [FieldOffset(0x30)]
    [Source("function 24B6A10 destroys and frees every object from here to OldObjectsEnd, then empties the list")]
    public nint OldObjectsBegin;

    [FieldOffset(0x38)]
    [Source("end of the same list, set back to its start by function 24B6A10")]
    public nint OldObjectsEnd;

    [FieldOffset(0x40)]
    [Source("third pointer of the same list, cleared by constructor 24B4010")]
    public nint OldObjectsCapacityEnd;

    /// <summary>Memory allocator of the rasterizer states made with their own depth bias.</summary>
    [FieldOffset(0x48)]
    [Source("function 24BF730 adds entries to the map at 50h through it")]
    public nint BiasedStateAllocator;

    /// <summary>Rasterizer states with their own depth bias, found by key and slope. Used for shadow maps.</summary>
    [FieldOffset(0x50)]
    [Source("search tree: lookup 24BB2CF compares an entry's key and slope and returns its state; 24BF730 adds the entries")]
    public nint BiasedStates;

    [FieldOffset(0x58)]
    [Source("function 24B2C40 counts it up for every entry added")]
    public long BiasedStateCount;

    /// <summary>Rasterizer states by key: bit 0 fill mode, bits 1 and 2 cull mode, bit 3 slope bias of -3, bit 4 scissor, bit 5 multisample, bits 6 to 8 kind of depth bias.</summary>
    [FieldOffset(0x60)]
    [Source("lookup 24BB2CF returns the state at the key when the key's kind is below 4; 24BF560 makes them")]
    public fixed ulong RasterizerStates[256];

    /// <summary>Depth state: nearer or equal passes, depth and stencil are written.</summary>
    [FieldOffset(0x860)]
    [Source("function 24BB4A0: base state 148h of the state library, whose stencil part replaces and always passes, write mask FFh")]
    public nint StencilWriteState;

    [FieldOffset(0x868)]
    [Source("function 24BB4A0 copies StencilWriteDepthEqualState into it")]
    public nint StencilWriteDepthEqualState2;

    /// <summary>Depth state: only nearer passes, depth and stencil are written.</summary>
    [FieldOffset(0x870)]
    [Source("function 24BB4A0: base state 150h of the state library")]
    public nint StencilWriteDepthNearerState;

    /// <summary>Depth state: nearer or equal passes, only the stencil is written.</summary>
    [FieldOffset(0x878)]
    [Source("function 24BB4A0: base state 158h of the state library, which does not write depth")]
    public nint StencilWriteDepthReadState;

    /// <summary>Depth state: only equal depth passes, only the stencil is written.</summary>
    [FieldOffset(0x880)]
    [Source("function 24BB4A0: base state 160h of the state library")]
    public nint StencilWriteDepthEqualState;

    /// <summary>Depth state: only nearer passes, only the stencil is written.</summary>
    [FieldOffset(0x888)]
    [Source("function 24BB4A0: base state 168h of the state library, which does not write depth")]
    public nint StencilWriteDepthReadNearerState;

    /// <summary>Depth state: nearer or equal passes where the stencil matches, depth is written.</summary>
    [FieldOffset(0x890)]
    [Source("function 24BB4A0: as StencilWriteState, but the stencil must be equal and is not written")]
    public nint StencilTestState;

    [FieldOffset(0x898)]
    [Source("function 24BB4A0 copies StencilTestDepthEqualState into it")]
    public nint StencilTestDepthEqualState2;

    /// <summary>Depth state: only nearer passes where the stencil matches, depth is written.</summary>
    [FieldOffset(0x8A0)]
    [Source("function 24BB4A0: base state 150h with the stencil test")]
    public nint StencilTestDepthNearerState;

    /// <summary>Depth state: nearer or equal passes where the stencil matches, nothing is written.</summary>
    [FieldOffset(0x8A8)]
    [Source("function 24BB4A0: base state 158h with the stencil test")]
    public nint StencilTestDepthReadState;

    /// <summary>Depth state: only equal depth passes where the stencil matches, nothing is written.</summary>
    [FieldOffset(0x8B0)]
    [Source("function 24BB4A0: base state 160h with the stencil test")]
    public nint StencilTestDepthEqualState;

    /// <summary>Depth state: only nearer passes where the stencil matches, nothing is written.</summary>
    [FieldOffset(0x8B8)]
    [Source("function 24BB4A0: base state 168h with the stencil test")]
    public nint StencilTestDepthReadNearerState;

    /// <summary>Blend state of decals that replace what is below them.</summary>
    [FieldOffset(0x8C0)]
    [Source("function 24BB4A0 makes it, 24BB1B0 returns it for kind 0")]
    public nint DecalOpaqueBlend;

    /// <summary>Blend state of decals that are mixed in by their alpha.</summary>
    [FieldOffset(0x8C8)]
    [Source("function 24BB4A0 makes it, 24BB1B0 returns it for kind 1")]
    public nint DecalAlphaBlend;

    /// <summary>Blend state of decals of which the third target is multiplied.</summary>
    [FieldOffset(0x8D0)]
    [Source("function 24BB4A0 makes it, 24BB1B0 returns it for kind 2")]
    public nint DecalMultiplyBlend;

    [FieldOffset(0x8D8)]
    [Source("as DecalOpaqueBlend, returned by 24BB1B0 when the rendering system's byte CDD8h is set")]
    public nint DecalOpaqueBlend2;

    [FieldOffset(0x8E0)]
    [Source("as DecalAlphaBlend with the second target treated apart, returned by 24BB1B0 when the rendering system's byte CDD8h is set")]
    public nint DecalAlphaBlend2;

    [FieldOffset(0x8E8)]
    [Source("as DecalMultiplyBlend with the second target multiplied, returned by 24BB1B0 when the rendering system's byte CDD8h is set")]
    public nint DecalMultiplyBlend2;

    /// <summary>Blend state that writes nothing but the alpha of the third target.</summary>
    [FieldOffset(0x8F0)]
    [Source("function 24BB4A0 makes it with only the alpha of the third target written; getter 24BB2B0")]
    public nint ThirdTargetAlphaBlend;

    /// <summary>Blend state that multiplies the picture by the source alpha.</summary>
    [FieldOffset(0x8F8)]
    [Source("function 24BB4A0 makes it: source times zero plus target times source alpha, colour only")]
    public nint DarkenByAlphaBlend;

    /// <summary>Blend state that adds to the first target.</summary>
    [FieldOffset(0x900)]
    [Source("function 24BB4A0 makes it: first target source plus target, colour only; the second target is replaced")]
    public nint AdditiveBlend;

    /// <summary>Blend state that writes nothing but alpha.</summary>
    [FieldOffset(0x908)]
    [Source("function 24BB4A0 makes it with only the alpha channel written; 24BA1C0 binds it")]
    public nint AlphaOnlyBlend;

    [FieldOffset(0x910)]
    [Source("function 24BB4A0 loads \"FeedBackBlurMaskMargePS.ppo\", first of the three names at 4D701B8, into it; first shader of the feedback blur 24B96F0")]
    public nint FeedbackBlurMaskMergeShader;

    [FieldOffset(0x918)]
    [Source("function 24BB4A0 loads \"FeedBackBlurMaskPS.ppo\", second of the three names at 4D701B8, into it; second shader of the feedback blur 24B96F0")]
    public nint FeedbackBlurMaskShader;

    [FieldOffset(0x920)]
    [Source("function 24BB4A0 loads \"FeedBackBlurFallOffPS.ppo\", third of the three names at 4D701B8, into it; third shader of the feedback blur 24B96F0")]
    public nint FeedbackBlurFallOffShader;

    [FieldOffset(0x928)]
    [Source("function 24BD100 loads \"GXFlver_Common_ShadowTest\" and makes the input layout from it")]
    public nint ShadowTestVertexShader;

    /// <summary>Pixel shader of the shadow test.</summary>
    [FieldOffset(0x930)]
    [Source("function 24BD100 loads \"GXFlver_Common_ShadowTest\" with another call than the vertex shader; 24483B0 binds it beside that")]
    public nint ShadowTestPixelShader;

    [FieldOffset(0x938)]
    [Source("function 24BD100 makes it from the shadow test vertex shader")]
    public nint ShadowTestInputLayout;

    /// <summary>Ordered dither pattern of 4 by 4 pixels.</summary>
    [FieldOffset(0x940)]
    [Source("function 24BB4A0 fills it with a 4 by 4 pattern of 16 steps")]
    public GXTexture2D Dither4x4;

    /// <summary>Ordered dither pattern of 4 by 4 pixels, inverted.</summary>
    [FieldOffset(0x9B0)]
    [Source("function 24BB4A0 fills it in the second round of the loop for Dither4x4, with every value inverted")]
    public GXTexture2D Dither4x4Inverse;

    /// <summary>First ordered dither pattern of 8 by 8 pixels.</summary>
    [FieldOffset(0xA20)]
    [Source("function 24BB4A0 fills it with an 8 by 8 pattern of 64 steps; 230EEF0 uses it and Dither8x8AInverse with DitherPattern 0")]
    public GXTexture2D Dither8x8A;

    /// <summary>First ordered dither pattern of 8 by 8 pixels, inverted.</summary>
    [FieldOffset(0xA90)]
    [Source("function 24BB4A0 fills it in the second round of the loop for Dither8x8A, with every value inverted; 230EEF0 picks one of the two")]
    public GXTexture2D Dither8x8AInverse;

    /// <summary>Second ordered dither pattern of 8 by 8 pixels.</summary>
    [FieldOffset(0xB00)]
    [Source("function 24BB4A0 fills it with the second of its two 8 by 8 patterns of 64 steps; 230EEF0 uses it and Dither8x8BInverse with DitherPattern 1")]
    public GXTexture2D Dither8x8B;

    /// <summary>Second ordered dither pattern of 8 by 8 pixels, inverted.</summary>
    [FieldOffset(0xB70)]
    [Source("function 24BB4A0 fills it in the second round of the loop for Dither8x8B, with every value inverted; 230EEF0 picks one of the two")]
    public GXTexture2D Dither8x8BInverse;

    /// <summary>Dither pattern of 8 by 8 pixels with only 16 steps.</summary>
    [FieldOffset(0xBE0)]
    [Source("function 24BB4A0 fills it, first of two textures")]
    public GXTexture2D Dither8x8Coarse;

    /// <summary>Dither pattern of 8 by 8 pixels with only 16 steps, inverted.</summary>
    [FieldOffset(0xC50)]
    [Source("function 24BB4A0 fills it in the same loop as Dither8x8Coarse, second of two textures, with every value inverted")]
    public GXTexture2D Dither8x8CoarseInverse;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; tested for 0.</summary>
    [FieldOffset(0xCC0)]
    public ulong Unk_CC0;

    /// <summary>Which of the two dither patterns is used (0 or 1).</summary>
    [FieldOffset(0xCCC)]
    [Source("function 230EEF0 picks one of two pairs of 8 by 8 dither textures at A20h with it; setter 24BEAF0, called with 1 at the end of 22E8C20")]
    public int DitherPattern;

    /// <summary>Constant depth bias of rasterizer states of kind 2.</summary>
    [FieldOffset(0xCD0)]
    [Source("function 24BF560 puts it into the rasterizer states whose key has 2 in bits 6 to 8")]
    public int DepthBiasKind2;

    /// <summary>Limit of the depth bias of kind 2.</summary>
    [FieldOffset(0xCD4)]
    [Source("function 24BF560 puts it beside DepthBiasKind2")]
    public float DepthBiasClampKind2;

    /// <summary>Depth bias of kind 2 for the slope of the surface.</summary>
    [FieldOffset(0xCD8)]
    [Source("function 24BF560 puts it beside DepthBiasKind2")]
    public float DepthBiasSlopeKind2;

    [FieldOffset(0xCDC)]
    [Source("function 24BF560 sets it when the three values of kind 2 are all 0")]
    public bool IsDepthBiasKind2Zero;

    /// <summary>Constant depth bias of rasterizer states of kind 3.</summary>
    [FieldOffset(0xCE0)]
    [Source("function 24BF560 puts it into the rasterizer states whose key has 3 in bits 6 to 8")]
    public int DepthBiasKind3;

    /// <summary>Limit of the depth bias of kind 3.</summary>
    [FieldOffset(0xCE4)]
    [Source("function 24BF560 puts it beside DepthBiasKind3; the constructor sets -0.005, 24BB4A0 then the renderer's settings")]
    public float DepthBiasClampKind3;

    /// <summary>Depth bias of kind 3 for the slope of the surface.</summary>
    [FieldOffset(0xCE8)]
    [Source("function 24BF560 puts it beside DepthBiasKind3; the constructor sets -10, 24BB4A0 then the renderer's settings")]
    public float DepthBiasSlopeKind3;

    [FieldOffset(0xCF0)]
    public float Unk_CF0;

    [FieldOffset(0xCF8)]
    [Source("function 22E8C20 hands over the rendering system's allocator, constructor 24B4010 stores it; the AO fields renderer gets it from here")]
    public nint Allocator;

    [FieldOffset(0xD00)]
    [Source("constructor 24B4010 builds it in place")]
    public DLPlainLightMutex Lock;
}
