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
    public nint LightAccumulation;

    [FieldOffset(0x10)]
    public GXDeferredRenderer_10* Unk_10;

    /// <summary>Light scattering under skin.</summary>
    [FieldOffset(0x18)]
    [Source("loads the \"GXSss\" shaders")]
    public nint SubsurfaceScattering;

    [FieldOffset(0x20)]
    [Source("class known from its vtable")]
    public GXAOFieldsRenderer* AoFieldsRenderer;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x60)]
    [Source("sampler states are stored and looked up by index")]
    public fixed ulong Samplers[256];

    [FieldOffset(0x860)]
    public ulong Unk_860;

    [FieldOffset(0x868)]
    public ulong Unk_868;

    [FieldOffset(0x870)]
    public ulong Unk_870;

    [FieldOffset(0x878)]
    public ulong Unk_878;

    [FieldOffset(0x880)]
    public ulong Unk_880;

    [FieldOffset(0x888)]
    public ulong Unk_888;

    [FieldOffset(0x890)]
    public ulong Unk_890;

    [FieldOffset(0x898)]
    public ulong Unk_898;

    [FieldOffset(0x8A0)]
    public ulong Unk_8A0;

    [FieldOffset(0x8A8)]
    public ulong Unk_8A8;

    [FieldOffset(0x8B0)]
    public ulong Unk_8B0;

    [FieldOffset(0x8B8)]
    public ulong Unk_8B8;

    [FieldOffset(0x8C0)]
    public ulong Unk_8C0;

    [FieldOffset(0x8C8)]
    public ulong Unk_8C8;

    [FieldOffset(0x8D0)]
    public ulong Unk_8D0;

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

    [FieldOffset(0x910)]
    public ulong Unk_910;

    [FieldOffset(0x9F0)]
    public ulong Unk_9F0;

    [FieldOffset(0xBB0)]
    public ulong Unk_BB0;

    [FieldOffset(0xC90)]
    public ulong Unk_C90;

    /// <summary>Which of the two dither patterns is used (0 or 1).</summary>
    [FieldOffset(0xC9C)]
    [Source("picks one of two pairs of 8 by 8 dither textures at 9F0h; within a pair the frame picks the texture or its inverse")]
    public int DitherPattern;

    [FieldOffset(0xCA0)]
    public uint Unk_CA0;

    [FieldOffset(0xCA4)]
    public float Unk_CA4;

    [FieldOffset(0xCA8)]
    public float Unk_CA8;

    [FieldOffset(0xCAC)]
    public uint Unk_CAC;

    [FieldOffset(0xCB0)]
    public float Unk_CB0;

    [FieldOffset(0xCB4)]
    public float Unk_CB4;

    [FieldOffset(0xCBC)]
    public float Unk_CBC;

    [FieldOffset(0xCC8)]
    public ulong Unk_CC8;

    [FieldOffset(0xCD0)]
    [Source("critical section set up in the constructor")]
    public nint Lock;
}
