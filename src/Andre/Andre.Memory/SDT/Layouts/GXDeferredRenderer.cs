using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What GXSR::GXRenderingSystem points to at 0x12060. It has no vtable, so the game doesn't tell its name. Lights the scene from the G-buffer: light accumulation, subsurface scattering, ambient occlusion fields and the final composition.</summary>
[GameClass("GXSR::GXRenderingSystem+12060")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xBF0)]
public unsafe struct GXDeferredRenderer
{
    /// <summary>Combines the G-buffer and the light buffers.</summary>
    [FieldOffset(0x0)]
    [Source("2678C0 makes it and 269640 loads its \"GXDeferred_\" shaders")]
    public nint Composition;

    /// <summary>Adds up the light of every light source.</summary>
    [FieldOffset(0x8)]
    [Source("2678C0 makes it with 280320; 281100 loads its \"GXLightAcc_\" shaders")]
    public GXLightingSystem* LightAccumulation;

    /// <summary>Not named yet. Seen: set to a new object of A0h bytes; points to an object: reads its +58 (UInt64); passed as rcx to 305750.</summary>
    [FieldOffset(0x10)]
    public GXSsrShaders* Unk_10;

    /// <summary>Light scattering under skin.</summary>
    [FieldOffset(0x18)]
    [Source("2678C0 makes it; 2E38E0 loads the \"GXSss\" shaders into it")]
    public nint SubsurfaceScattering;

    [FieldOffset(0x20)]
    [Source("2678C0 makes it, 268E60 frees it; class known from its vtable")]
    public GXAOFieldsRenderer* AoFieldsRenderer;

    /// <summary>Memory allocator of the list of objects to destroy.</summary>
    [FieldOffset(0x28)]
    [Source("constructor 267650 sets up a list here; destructor 159090 gives its memory back through it")]
    public nint OldObjectsAllocator;

    /// <summary>Objects waiting to be destroyed, freed together by the rendering system.</summary>
    [FieldOffset(0x30)]
    [Source("function 269540 destroys and frees every object from here to OldObjectsEnd, then empties the list")]
    public nint OldObjectsBegin;

    [FieldOffset(0x38)]
    [Source("end of the same list, set back to its start by function 269540")]
    public nint OldObjectsEnd;

    [FieldOffset(0x40)]
    [Source("third pointer of the same list, cleared by destructor 159090")]
    public nint OldObjectsCapacityEnd;

    /// <summary>Memory allocator of the rasterizer states made with their own depth bias.</summary>
    [FieldOffset(0x48)]
    [Source("268E60 and 26A320 free the entries of BiasedStates through it")]
    public nint BiasedStateAllocator;

    /// <summary>Rasterizer states with their own depth bias, found by key and slope. Used for shadow maps.</summary>
    [FieldOffset(0x50)]
    [Source("search tree: lookup 26A4B0 compares an entry's key and slope and returns its state; 269EF0 adds the entries")]
    public nint BiasedStates;

    [FieldOffset(0x58)]
    [Source("27BDA0 counts it up for every entry added to the tree BiasedStates")]
    public long BiasedStateCount;

    /// <summary>Rasterizer states by key: bit 0 fill mode, bits 1 and 2 cull mode, bit 3 slope bias of -3, bit 4 scissor, bit 5 multisample, bits 6 to 8 kind of depth bias.</summary>
    [FieldOffset(0x60)]
    [Source("269C50 makes one for every key; a debug editor change makes them again")]
    public fixed ulong RasterizerStates[256];

    /// <summary>Depth state: nearer or equal passes, depth and stencil are written.</summary>
    [FieldOffset(0x860)]
    [Source("2678C0 copies the common depth state 1F0h, which 1E4CA0 makes, and adds a stencil write")]
    public nint StencilDepthWriteState;

    /// <summary>Depth state: nearer or equal passes, only the stencil is written.</summary>
    [FieldOffset(0x868)]
    [Source("2678C0 copies the common depth state 200h, which 1E4CA0 makes, and adds a stencil write")]
    public nint StencilDepthReadState;

    /// <summary>Depth state: only nearer passes, only the stencil is written.</summary>
    [FieldOffset(0x870)]
    [Source("2678C0 copies the common depth state 210h, which 1E4CA0 makes, and adds a stencil write")]
    public nint StencilDepthReadNearerState;

    /// <summary>Depth state: only equal depth passes, only the stencil is written.</summary>
    [FieldOffset(0x878)]
    [Source("2678C0 copies the common depth state 208h, which 1E4CA0 makes, and adds a stencil write")]
    public nint StencilDepthEqualState;

    /// <summary>Depth state: only nearer passes, depth and stencil are written.</summary>
    [FieldOffset(0x880)]
    [Source("2678C0 copies the common depth state 1F8h, which 1E4CA0 makes, and adds a stencil write")]
    public nint StencilDepthWriteNearerState;

    /// <summary>Blend state of decals that replace what is below them.</summary>
    [FieldOffset(0x888)]
    [Source("15B870 returns it for blend mode 0; 2678C0 makes it without blending, colour only")]
    public nint DecalOpaqueBlend;

    /// <summary>Blend state of decals that are mixed in by their alpha.</summary>
    [FieldOffset(0x890)]
    [Source("15B870 returns it for blend mode 1; 2678C0 makes it with source alpha, the third target added on top of what the alpha leaves")]
    public nint DecalAlphaBlend;

    /// <summary>Blend state of decals of which the third target is multiplied.</summary>
    [FieldOffset(0x898)]
    [Source("15B870 returns it for blend mode 2; 2678C0 makes the third target multiply")]
    public nint DecalMultiplyBlend;

    /// <summary>As DecalOpaqueBlend, for the other order of render targets. This is the one the game uses.</summary>
    [FieldOffset(0x8A0)]
    [Source("15B870 returns it instead of DecalOpaqueBlend when byte 11808h of the rendering system is set, as SprjGraphicsImp does in F81A70")]
    public nint DecalOpaqueBlend2;

    /// <summary>As DecalAlphaBlend, for the other order of render targets. This is the one the game uses.</summary>
    [FieldOffset(0x8A8)]
    [Source("15B870 returns it instead of DecalAlphaBlend when byte 11808h of the rendering system is set; 2678C0 treats the second target apart")]
    public nint DecalAlphaBlend2;

    /// <summary>As DecalMultiplyBlend, for the other order of render targets. This is the one the game uses.</summary>
    [FieldOffset(0x8B0)]
    [Source("15B870 returns it instead of DecalMultiplyBlend when byte 11808h of the rendering system is set; 2678C0 makes the second target multiply")]
    public nint DecalMultiplyBlend2;

    /// <summary>Blend state that writes nothing but the alpha of the fourth target.</summary>
    [FieldOffset(0x8B8)]
    [Source("2678C0 makes it with only the alpha of the fourth target written; 19EEF0 and 19D9C0 use it for one kind of draw pass")]
    public nint FourthTargetAlphaBlend;

    /// <summary>Blend state that multiplies the picture by the source alpha.</summary>
    [FieldOffset(0x8C0)]
    [Source("2678C0 makes it: source times zero plus target times source alpha, colour only")]
    public nint DarkenByAlphaBlend;

    /// <summary>Blend state that adds to the first target.</summary>
    [FieldOffset(0x8C8)]
    [Source("2678C0 makes it: first target source plus target, colour only; the second target is replaced")]
    public nint AdditiveBlend;

    /// <summary>Blend state that writes nothing but alpha.</summary>
    [FieldOffset(0x8D0)]
    [Source("2678C0 makes it with only the alpha written; 271710 sets it")]
    public nint AlphaOnlyBlend;

    [FieldOffset(0x8D8)]
    [Source("2678C0 fetches the pixel shader \"FeedBackBlurMaskMargePS.ppo\"")]
    public nint FeedbackBlurMaskMergeShader;

    [FieldOffset(0x8E0)]
    [Source("2678C0 fetches the pixel shader \"FeedBackBlurMaskPS.ppo\"")]
    public nint FeedbackBlurMaskShader;

    [FieldOffset(0x8E8)]
    [Source("2678C0 fetches the pixel shader \"FeedBackBlurFallOffPS.ppo\"")]
    public nint FeedbackBlurFallOffShader;

    [FieldOffset(0x8F0)]
    [Source("2699A0 loads \"GXFlver_Common_ShadowTest\" and makes the input layout from it")]
    public nint ShadowTestVertexShader;

    /// <summary>Pixel shader of the shadow test.</summary>
    [FieldOffset(0x8F8)]
    [Source("2699A0 loads \"GXFlver_Common_ShadowTest\" with another call than the vertex shader")]
    public nint ShadowTestPixelShader;

    [FieldOffset(0x900)]
    [Source("2699A0 makes it from ShadowTestVertexShader")]
    public nint ShadowTestInputLayout;

    /// <summary>Ordered dither pattern of 4 by 4 pixels.</summary>
    [FieldOffset(0x910)]
    [Source("2678C0 fills it with a 4 by 4 pattern of 16 steps")]
    public GXTexture2D Dither4x4;

    /// <summary>The same pattern with every bit turned over.</summary>
    [FieldOffset(0x980)]
    [Source("267650 constructs two textures of this pattern in a row; 2678C0 fills the second with the values turned over")]
    public GXTexture2D Dither4x4Inverse;

    /// <summary>Ordered dither pattern of 8 by 8 pixels.</summary>
    [FieldOffset(0x9F0)]
    [Source("2678C0 fills it with an 8 by 8 pattern of 64 steps; 27E310 and 252D30 use it while UsesDither4x4 is 0")]
    public GXTexture2D Dither8x8A;

    /// <summary>The same pattern with every bit turned over, used every other frame.</summary>
    [FieldOffset(0xA60)]
    [Source("2678C0 fills it like the first one, with the values turned over; 2F9960 takes the first or the second by the frame count")]
    public GXTexture2D Dither8x8AInverse;

    /// <summary>Dither pattern of 8 by 8 pixels with only 16 steps.</summary>
    [FieldOffset(0xAD0)]
    [Source("27E310 and 252D30 use it while UsesDither4x4 is set")]
    public GXTexture2D Dither8x8Coarse;

    /// <summary>The same pattern with every bit turned over, used every other frame.</summary>
    [FieldOffset(0xB40)]
    [Source("2678C0 fills it like the first one, with the values turned over; 2F9960 takes the first or the second by the frame count")]
    public GXTexture2D Dither8x8CoarseInverse;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; points to an object: reads its +8 (UInt32).</summary>
    [FieldOffset(0xBB0)]
    public ulong Unk_BB0;

    /// <summary>Which dither pattern is used: off Dither8x8A, on Dither8x8Coarse.</summary>
    [FieldOffset(0xBB8)]
    [Source("277D20; label \"UseDither4x4\"; 2F9960 takes the textures at AD0 when set, else those at 9F0")]
    public bool UsesDither4x4;

    /// <summary>Constant depth bias used while drawing the velocity map.</summary>
    [FieldOffset(0xBBC)]
    [Source("269C50 puts it into the rasterizer states whose key has 2 in bits 6 to 8; label \"VeloMap Depth Bias\" in 278620")]
    public int DepthBiasKind2;

    /// <summary>Limit of the bias.</summary>
    [FieldOffset(0xBC0)]
    [Source("269C50; label \"VeloMap Depth Bias Clamp\"; starts at -0.005")]
    public float DepthBiasClampKind2;

    /// <summary>Bias for the slope of the surface.</summary>
    [FieldOffset(0xBC4)]
    [Source("269C50; label \"VeloMap SlopeScaled Depth Bias\"; starts at -10")]
    public float DepthBiasSlopeKind2;

    /// <summary>Meant for reflections that point back at the camera. Nothing was found that reads it.</summary>
    [FieldOffset(0xBC8)]
    [Source("2785A0; label \"[Ssr] Fade To Viewer Param\"; starts at -0.8")]
    public float SsrFadeToViewer;

    /// <summary>Highest exponent of the highlights, as a power of two.</summary>
    [FieldOffset(0xBCC)]
    [Source("277D20; label \"Specular Power Exp\"; starts at 11; 275760 hands it to the light shaders")]
    public float SpecularPowerExponent;

    /// <summary>Nothing was found that reads it.</summary>
    [FieldOffset(0xBD0)]
    [Source("278620; label \"Enable VeloMap Dilation\"; constructor 267650 sets 1")]
    public bool VelocityDilationEnabled;

    [FieldOffset(0xBD8)]
    [Source("15A190 hands over the rendering system's allocator, constructor 267650 stores it; 2678C0 passes it to the AO fields renderer")]
    public nint Allocator;

    [FieldOffset(0xBE0)]
    [Source("constructor 267650 sets it up; 159090 destroys it")]
    public DLPlainSpinLock Lock;
}
