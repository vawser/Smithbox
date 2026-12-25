using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What GXSR::GXCompartmentShadowScene points to at 0x1240. It has no vtable, so the game doesn't tell its name. Copy of the shadow data the renderer works with while the next frame is prepared.</summary>
[GameClass("GXSR::GXCompartmentShadowScene+1240")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xDB0)]
public unsafe struct CompartmentShadowRenderData
{
    [FieldOffset(0x0)]
    [Source("2588410 copies ShadowMap of the scene into it (23EFE70)")]
    public GXShadowMap ShadowMap;

    /// <summary>Shadow map of cascade 0.</summary>
    [FieldOffset(0x150)]
    [Source("2588410 copies the first of CascadeShadowMaps into it (23EFE70), 150h bytes each")]
    public GXShadowMap CascadeShadowMap0;

    /// <summary>Shadow map of cascade 1.</summary>
    [FieldOffset(0x2A0)]
    [Source("2588410, second of the four")]
    public GXShadowMap CascadeShadowMap1;

    /// <summary>Shadow map of cascade 2.</summary>
    [FieldOffset(0x3F0)]
    [Source("2588410, third of the four")]
    public GXShadowMap CascadeShadowMap2;

    /// <summary>Shadow map of cascade 3.</summary>
    [FieldOffset(0x540)]
    [Source("2588410, last of the four")]
    public GXShadowMap CascadeShadowMap3;

    [FieldOffset(0x690)]
    [Source("2588410 copies CacheRenderShadowMap of the scene into it (23EFE70) or releases it (263F930)")]
    public GXShadowMap CacheRenderShadowMap;

    /// <summary>Values handed to the shaders.</summary>
    [FieldOffset(0xC10)]
    [Source("2588410 copies the 1A0h bytes at A60 of the scene here, with the matrices of the cascades 80h bytes in")]
    public fixed float ShaderValues[104];
}
