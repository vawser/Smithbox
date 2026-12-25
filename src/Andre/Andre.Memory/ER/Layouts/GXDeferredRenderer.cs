using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What GXSR::GXRenderingSystem points to at 0xD410. It has no vtable, so the game doesn't tell its name. Lights the scene from the G-buffer: light accumulation, subsurface scattering, ambient occlusion fields and the final composition.</summary>
[GameClass("GXSR::GXRenderingSystem+D410", Size = 0xCF8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xCF8)]
public unsafe struct GXDeferredRenderer
{
    /// <summary>Combines the G-buffer and the light buffers.</summary>
    [FieldOffset(0x0)]
    [Source("loads the \"GXDeferred_\" shaders")]
    public nint Composition;

    /// <summary>Adds up the light of every light source.</summary>
    [FieldOffset(0x8)]
    [Source("loads the \"GXLightAcc_\" shaders")]
    public GXLightingSystem* LightAccumulation;

    /// <summary>Shaders and states that draw the screen space reflections.</summary>
    [FieldOffset(0x10)]
    [Source("1B1BE90 makes it; 1B42740 loads its \"GXSsr\" shaders")]
    public GXSsrShaders* SsrShaders;

    /// <summary>Light scattering under skin.</summary>
    [FieldOffset(0x18)]
    [Source("loads the \"GXSss\" shaders")]
    public nint SubsurfaceScattering;

    [FieldOffset(0x20)]
    [Source("class known from its vtable")]
    public GXAOFieldsRenderer* AoFieldsRenderer;

    /// <summary>Memory allocator of the list of objects to destroy.</summary>
    [FieldOffset(0x28)]
    [Source("function 1B17AE0 sets up a list here; destructor 1A07880 gives its memory back through it")]
    public nint OldObjectsAllocator;

    /// <summary>Objects waiting to be destroyed, freed together by the rendering system.</summary>
    [FieldOffset(0x30)]
    [Source("function 1B184F0 destroys and frees every object from here to OldObjectsEnd, then empties the list")]
    public nint OldObjectsBegin;

    [FieldOffset(0x38)]
    [Source("end of the same list, set back to its start by function 1B184F0")]
    public nint OldObjectsEnd;

    [FieldOffset(0x40)]
    [Source("third pointer of the same list, cleared by destructor 1A07880")]
    public nint OldObjectsCapacityEnd;

    /// <summary>Memory allocator of the rasterizer states made with their own depth bias.</summary>
    [FieldOffset(0x48)]
    [Source("function 1B1B4A0 frees the entries of the map at 50h through it")]
    public nint BiasedStateAllocator;

    /// <summary>Rasterizer states with their own depth bias, found by key and slope. Used for shadow maps.</summary>
    [FieldOffset(0x50)]
    [Source("search tree: lookup 1B1BDE0 compares an entry's key and slope and returns its state; 1B1F8E0 adds the entries")]
    public nint BiasedStates;

    [FieldOffset(0x58)]
    [Source("function 1B170A0 counts it up for every entry added, 1B1B4A0 clears it")]
    public long BiasedStateCount;

    /// <summary>Rasterizer states by key: bit 0 fill mode, bits 1 and 2 cull mode, bit 3 slope bias of -3, bit 4 scissor, bit 5 multisample, bits 6 to 8 kind of depth bias.</summary>
    [FieldOffset(0x60)]
    [Source("lookup 1B1BDE0 returns the state at the key when the key's kind is below 4; 1B1F740 makes them")]
    public fixed ulong RasterizerStates[256];

    /// <summary>Depth state: nearer or equal passes, depth and stencil are written.</summary>
    [FieldOffset(0x860)]
    [Source("copy of the common depth state 148h with a stencil write added (function 1B1BE90); returned by 1B1BD10")]
    public nint StencilDepthWriteState;

    /// <summary>Depth state: nearer or equal passes, only the stencil is written.</summary>
    [FieldOffset(0x868)]
    [Source("copy of the common depth state 158h with a stencil write added (function 1B1BE90); returned by 1B1BD10")]
    public nint StencilDepthReadState;

    /// <summary>Depth state: only nearer passes, only the stencil is written.</summary>
    [FieldOffset(0x870)]
    [Source("copy of the common depth state 168h with a stencil write added (function 1B1BE90); returned by 1B1BD10")]
    public nint StencilDepthReadNearerState;

    /// <summary>Depth state: only equal depth passes, only the stencil is written.</summary>
    [FieldOffset(0x878)]
    [Source("copy of the common depth state 160h with a stencil write added (function 1B1BE90); returned by 1B1BD10")]
    public nint StencilDepthEqualState;

    /// <summary>Depth state: only nearer passes, depth and stencil are written.</summary>
    [FieldOffset(0x880)]
    [Source("copy of the common depth state 150h with a stencil write added (function 1B1BE90); returned by 1B1BD10")]
    public nint StencilDepthWriteNearerState;

    /// <summary>Blend state of decals that replace what is below them.</summary>
    [FieldOffset(0x888)]
    [Source("function 1B1BCA0 returns it for blend mode 0 of the deferred decal renderer; no blending, colour only")]
    public nint DecalOpaqueBlend;

    /// <summary>Blend state of decals that are mixed in by their alpha.</summary>
    [FieldOffset(0x890)]
    [Source("returned for blend mode 1 by function 1B1BCA0; the third target is added on top of what the alpha leaves")]
    public nint DecalAlphaBlend;

    /// <summary>Blend state of decals of which the third target is multiplied.</summary>
    [FieldOffset(0x898)]
    [Source("returned for blend mode 2 by function 1B1BCA0; the third target is multiplied")]
    public nint DecalMultiplyBlend;

    [FieldOffset(0x8A0)]
    [Source("as DecalOpaqueBlend, returned by function 1B1BCA0 when the rendering system's byte CC28h is set")]
    public nint DecalOpaqueBlend2;

    [FieldOffset(0x8A8)]
    [Source("as DecalAlphaBlend with the second target treated apart, returned when the rendering system's byte CC28h is set")]
    public nint DecalAlphaBlend2;

    [FieldOffset(0x8B0)]
    [Source("as DecalMultiplyBlend with the second target multiplied, returned when the rendering system's byte CC28h is set")]
    public nint DecalMultiplyBlend2;

    /// <summary>Blend state that writes nothing but the alpha of the third target.</summary>
    [FieldOffset(0x8B8)]
    [Source("function 1B1BE90 makes it with only the alpha of the third target written; 1AB5AC0 uses it for one kind of draw pass")]
    public nint ThirdTargetAlphaBlend;

    /// <summary>Blend state that multiplies the picture by the source alpha.</summary>
    [FieldOffset(0x8C0)]
    [Source("function 1B1BE90 makes it: source times zero plus target times source alpha, colour only")]
    public nint DarkenByAlphaBlend;

    /// <summary>Blend state that adds to the first target.</summary>
    [FieldOffset(0x8C8)]
    [Source("function 1B1BE90 makes it: first target source plus target, colour only; the second target is replaced")]
    public nint AdditiveBlend;

    /// <summary>Blend state that writes nothing but alpha.</summary>
    [FieldOffset(0x8D0)]
    [Source("function 1B1BE90 makes it with only the alpha channel written; 1B1AC80 binds it")]
    public nint AlphaOnlyBlend;

    [FieldOffset(0x8D8)]
    [Source("function 1B1BE90 fetches the pixel shader \"FeedBackBlurMaskMargePS.ppo\"")]
    public nint FeedbackBlurMaskMergeShader;

    [FieldOffset(0x8E0)]
    [Source("function 1B1BE90 fetches the pixel shader \"FeedBackBlurMaskPS.ppo\"")]
    public nint FeedbackBlurMaskShader;

    [FieldOffset(0x8E8)]
    [Source("function 1B1BE90 fetches the pixel shader \"FeedBackBlurFallOffPS.ppo\"")]
    public nint FeedbackBlurFallOffShader;

    [FieldOffset(0x8F0)]
    [Source("shader of \"GXFlver_Common_ShadowTest\" that the input layout is made from")]
    public nint ShadowTestVertexShader;

    /// <summary>Pixel shader of the shadow test.</summary>
    [FieldOffset(0x8F8)]
    [Source("the \"GXFlver_Common_ShadowTest\" shader fetched with another call than the vertex shader and bound beside it")]
    public nint ShadowTestPixelShader;

    [FieldOffset(0x900)]
    [Source("input layout made from the shadow test vertex shader")]
    public nint ShadowTestInputLayout;

    /// <summary>Ordered dither pattern of 4 by 4 pixels.</summary>
    [FieldOffset(0x910)]
    [Source("function 1B1BE90 fills it with a 4 by 4 pattern of 16 steps")]
    public GXTexture2D Dither4x4;

    [FieldOffset(0x980)]
    [Source("the same pattern with every bit turned over, made in the same loop")]
    public GXTexture2D Dither4x4Inverse;

    /// <summary>First ordered dither pattern of 8 by 8 pixels.</summary>
    [FieldOffset(0x9F0)]
    [Source("function 1B1BE90 fills it with an 8 by 8 pattern of 64 steps; used with DitherPattern 0")]
    public GXTexture2D Dither8x8A;

    [FieldOffset(0xA60)]
    [Source("the same pattern with every bit turned over, made in the same loop")]
    public GXTexture2D Dither8x8AInverse;

    /// <summary>Second ordered dither pattern of 8 by 8 pixels.</summary>
    [FieldOffset(0xAD0)]
    [Source("second 8 by 8 pattern of function 1B1BE90; used with DitherPattern 1")]
    public GXTexture2D Dither8x8B;

    [FieldOffset(0xB40)]
    [Source("the same pattern with every bit turned over, made in the same loop")]
    public GXTexture2D Dither8x8BInverse;

    /// <summary>Dither pattern of 8 by 8 pixels with only 16 steps.</summary>
    [FieldOffset(0xBB0)]
    [Source("function 1B1BE90 fills it with 8 by 8 pixels of 16 steps")]
    public GXTexture2D Dither8x8Coarse;

    [FieldOffset(0xC20)]
    [Source("the same pattern with every bit turned over, made in the same loop")]
    public GXTexture2D Dither8x8CoarseInverse;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; tested for 0.</summary>
    [FieldOffset(0xC90)]
    public ulong Unk_C90;

    /// <summary>Which of the two dither patterns is used (0 or 1).</summary>
    [FieldOffset(0xC9C)]
    [Source("picks one of two pairs of 8 by 8 dither textures at 9F0h; within a pair the frame picks the texture or its inverse")]
    public int DitherPattern;

    /// <summary>Constant depth bias of rasterizer states of kind 2.</summary>
    [FieldOffset(0xCA0)]
    [Source("function 1B1F740 puts it into the rasterizer states whose key has 2 in bits 6 to 8")]
    public int DepthBiasKind2;

    [FieldOffset(0xCA4)]
    [Source("same function, limit of the bias; starts at -0.005")]
    public float DepthBiasClampKind2;

    [FieldOffset(0xCA8)]
    [Source("same function, bias for the slope of the surface; starts at -10")]
    public float DepthBiasSlopeKind2;

    /// <summary>Constant depth bias of rasterizer states of kind 3.</summary>
    [FieldOffset(0xCAC)]
    [Source("function 1B1F740 puts it into the rasterizer states whose key has 3 in bits 6 to 8")]
    public int DepthBiasKind3;

    [FieldOffset(0xCB0)]
    [Source("same function, limit of the bias; starts at -0.005")]
    public float DepthBiasClampKind3;

    [FieldOffset(0xCB4)]
    [Source("same function, bias for the slope of the surface; starts at -10")]
    public float DepthBiasSlopeKind3;

    [FieldOffset(0xCBC)]
    public float Unk_CBC;

    [FieldOffset(0xCC8)]
    [Source("function 1A0A7F0 hands over the rendering system's allocator, constructor 1B17AE0 stores it; the AO fields renderer gets it from here")]
    public nint Allocator;

    [FieldOffset(0xCD0)]
    [Source("critical section set up in the constructor")]
    public nint Lock;
}
