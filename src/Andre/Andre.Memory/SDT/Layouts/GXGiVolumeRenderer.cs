using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXGiVolumeRenderer</summary>
[GameClass("GXSR::GXGiVolumeRenderer", Vtable = 0x3259CF0, Size = 0x1D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1D8)]
public unsafe struct GXGiVolumeRenderer
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("2DBB21 makes its objects with it")]
    public nint Allocator;

    [FieldOffset(0x10)]
    [Source("2DBAD0 sets it when everything is made")]
    public bool IsInitialized;

    [FieldOffset(0x18)]
    [Source("2DBAD0 makes it (397820); 2DBCB0 destroys it")]
    public GXVoxelRenderer* VoxelRenderer;

    [FieldOffset(0x20)]
    public GXRenderTarget2D* GXRenderTarget2D;

    [FieldOffset(0x28)]
    [Source("2E1380 loads \"GXGiVolume_Lighting_Iv\" as a pixel shader")]
    public nint LightingIvPixelShader;

    [FieldOffset(0x30)]
    [Source("2E1380 loads \"GXGiVolume_Lighting_Iv_DecodeHDR\" as a pixel shader")]
    public nint LightingIvDecodeHdrPixelShader;

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes; passed as rcx to 1F7ED0; tested for 0.</summary>
    [FieldOffset(0x38)]
    public nint Unk_38;

    [FieldOffset(0x40)]
    [Source("2E1380 loads \"GXGiVolume_LPV_RsmFiltering\" as a pixel shader")]
    public nint LpvRsmFilteringPixelShader;

    [FieldOffset(0x48)]
    [Source("2E1380 loads \"GXGiVolume_LPV_Injection\" as a vertex shader")]
    public nint LpvInjectionVertexShader;

    [FieldOffset(0x50)]
    [Source("2E1380 loads \"GXGiVolume_LPV_Injection_Offset\" as a vertex shader")]
    public nint LpvInjectionOffsetVertexShader;

    [FieldOffset(0x58)]
    [Source("2E1380 loads \"GXGiVolume_LPV_Injection\" as a geometry shader")]
    public nint LpvInjectionGeometryShader;

    [FieldOffset(0x60)]
    [Source("2E1380 loads \"GXGiVolume_LPV_Injection_Sh\" as a pixel shader")]
    public nint LpvInjectionShPixelShader;

    [FieldOffset(0x68)]
    [Source("2E1380 loads \"GXGiVolume_LPV_Injection_Sh_Dbg\" as a pixel shader")]
    public nint LpvInjectionShDbgPixelShader;

    [FieldOffset(0x70)]
    [Source("2E1380 loads \"GXGiVolume_LPV_Propagation\" as a vertex shader")]
    public nint LpvPropagationVertexShader;

    [FieldOffset(0x78)]
    [Source("2E1380 loads \"GXGiVolume_LPV_Propagation\" as a geometry shader")]
    public nint LpvPropagationGeometryShader;

    [FieldOffset(0x80)]
    [Source("2E1380 loads \"GXGiVolume_Geometry_Sh\" as a vertex shader")]
    public nint GeometryShVertexShader;

    [FieldOffset(0x88)]
    [Source("2E1380 loads \"GXGiVolume_Geometry_Sh\" as a geometry shader")]
    public nint GeometryShGeometryShader;

    [FieldOffset(0x90)]
    [Source("2E1380 loads \"GXGiVolume_Geometry_Sh\" as a pixel shader")]
    public nint GeometryShPixelShader;

    [FieldOffset(0x98)]
    [Source("2E1380 loads \"GXGiVolume_Vct\" as a vertex shader")]
    public nint VctVertexShader;

    [FieldOffset(0xA0)]
    [Source("2E1380 loads \"GXGiVolume_Vct\" as a geometry shader")]
    public nint VctGeometryShader;

    [FieldOffset(0xA8)]
    [Source("2E1380 loads \"GXGiVolume_Vct\" as a pixel shader")]
    public nint VctPixelShader;

    [FieldOffset(0xB8)]
    [Source("2E1380 loads \"GXGiVolume_Vct_Bounce\" as a pixel shader")]
    public nint VctBouncePixelShader;

    [FieldOffset(0xC8)]
    [Source("2E1380 loads \"GXGiVolume_Vct_NoCascade\" as a pixel shader")]
    public nint VctNoCascadePixelShader;

    [FieldOffset(0xD8)]
    [Source("2E1380 loads \"GXGiVolume_Vct_NoCascade_Bounce\" as a pixel shader")]
    public nint VctNoCascadeBouncePixelShader;

    [FieldOffset(0xE8)]
    [Source("2E1380 loads \"GXGiVolume_Vct_Cascade\" as a pixel shader")]
    public nint VctCascadePixelShader;

    [FieldOffset(0xF0)]
    [Source("2E1380 loads \"GXGiVolume_EncodeHDR\" as a pixel shader")]
    public nint EncodeHdrPixelShader;

    [FieldOffset(0xF8)]
    [Source("2E1380 loads \"GXGiVolume_LPVInjPointLight\" as a pixel shader")]
    public nint LpvPointLightShader;

    [FieldOffset(0x100)]
    [Source("2E1380 loads \"GXGiVolume_LPVInjPointLight_Legacy\" as a pixel shader")]
    public nint LpvPointLightLegacyShader;

    [FieldOffset(0x108)]
    [Source("2E1380 loads \"GXGiVolume_LPVInjPointLight_Shadow\" as a pixel shader")]
    public nint LpvPointLightShadowShader;

    [FieldOffset(0x110)]
    [Source("2E1380 loads \"GXGiVolume_LPVInjPointLight_Shadow_Legacy\" as a pixel shader")]
    public nint LpvPointLightShadowLegacyShader;

    [FieldOffset(0x118)]
    [Source("2E1380 loads \"GXGiVolume_IVInjPointLight\" as a pixel shader")]
    public nint IvPointLightShader;

    [FieldOffset(0x120)]
    [Source("2E1380 loads \"GXGiVolume_IVInjPointLight_Legacy\" as a pixel shader")]
    public nint IvPointLightLegacyShader;

    [FieldOffset(0x128)]
    [Source("2E1380 loads \"GXGiVolume_IVInjPointLight_Shadow\" as a pixel shader")]
    public nint IvPointLightShadowShader;

    [FieldOffset(0x130)]
    [Source("2E1380 loads \"GXGiVolume_IVInjPointLight_Shadow_Legacy\" as a pixel shader")]
    public nint IvPointLightShadowLegacyShader;

    [FieldOffset(0x138)]
    [Source("2E1380 loads \"GXGiVolume_LPVInjSpotLight\" as a pixel shader")]
    public nint LpvSpotLightShader;

    [FieldOffset(0x140)]
    [Source("2E1380 loads \"GXGiVolume_LPVInjSpotLight_Legacy\" as a pixel shader")]
    public nint LpvSpotLightLegacyShader;

    [FieldOffset(0x148)]
    [Source("2E1380 loads \"GXGiVolume_LPVInjSpotLight_Shadow\" as a pixel shader")]
    public nint LpvSpotLightShadowShader;

    [FieldOffset(0x150)]
    [Source("2E1380 loads \"GXGiVolume_LPVInjSpotLight_Shadow_Legacy\" as a pixel shader")]
    public nint LpvSpotLightShadowLegacyShader;

    [FieldOffset(0x158)]
    [Source("2E1380 loads \"GXGiVolume_IVInjSpotLight\" as a pixel shader")]
    public nint IvSpotLightShader;

    [FieldOffset(0x160)]
    [Source("2E1380 loads \"GXGiVolume_IVInjSpotLight_Legacy\" as a pixel shader")]
    public nint IvSpotLightLegacyShader;

    [FieldOffset(0x168)]
    [Source("2E1380 loads \"GXGiVolume_IVInjSpotLight_Shadow\" as a pixel shader")]
    public nint IvSpotLightShadowShader;

    [FieldOffset(0x170)]
    [Source("2E1380 loads \"GXGiVolume_IVInjSpotLight_Shadow_Legacy\" as a pixel shader")]
    public nint IvSpotLightShadowLegacyShader;

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes; passed as rcx to 1F7ED0; tested for 0.</summary>
    [FieldOffset(0x178)]
    public nint Unk_178;

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes; passed as rcx to 1F7ED0; tested for 0.</summary>
    [FieldOffset(0x180)]
    public nint Unk_180;

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes; passed as rcx to 1F7ED0; tested for 0.</summary>
    [FieldOffset(0x188)]
    public nint Unk_188;

    [FieldOffset(0x190)]
    [Source("2E1820 makes it as a \"CGBlendState\"")]
    public nint BlendState;

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes; passed as rcx to 1F7ED0; tested for 0.</summary>
    [FieldOffset(0x198)]
    public nint Unk_198;

    [FieldOffset(0x1A0)]
    [Source("2E1380 loads \"GXGiVolume_Clear\" as a compute shader")]
    public nint ClearComputeShader;

    [FieldOffset(0x1A8)]
    [Source("2E1380 loads \"GXGiVolume_Simple\" as a compute shader")]
    public nint SimpleComputeShader;

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes; passed as rcx to 1F7ED0; tested for 0.</summary>
    [FieldOffset(0x1B0)]
    public nint Unk_1B0;

    [FieldOffset(0x1B8)]
    [Source("2E1380 loads \"GXGiVolume_Test_Input2\" as a vertex shader")]
    public nint TestInputVertexShader;

    [FieldOffset(0x1C0)]
    [Source("2E1380 loads \"GXGiVolume_Test_Input2\" as a geometry shader")]
    public nint TestInputGeometryShader;

    [FieldOffset(0x1C8)]
    [Source("2E1380 loads \"GXGiVolume_Test_Input2\" as a pixel shader")]
    public nint TestInputPixelShader;

    [FieldOffset(0x1D0)]
    [Source("2DBAD0 fills 32768 numbers, 0 and up, and makes it")]
    public nint IndexBuffer;
}
