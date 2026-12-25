using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What GXSR::GXCascadedShadowScene points to at 0x1760. It has no vtable, so the game doesn't tell its name. Copy of the shadow data the renderer works with while the next frame is prepared.</summary>
[GameClass("GXSR::GXCascadedShadowScene+1760")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1484)]
public unsafe struct CascadedShadowRenderData
{
    [FieldOffset(0x0)]
    [Source("23F4BB0 copies ShadowMap of the scene into it (23EFE70)")]
    public GXShadowMap ShadowMap;

    /// <summary>Shadow map of cascade 0.</summary>
    [FieldOffset(0x150)]
    [Source("23F4BB0 copies the shadow map of cascade 0, at 160 of the scene, into it (23EFE70), 150h bytes each")]
    public GXShadowMap CascadeShadowMap0;

    /// <summary>Shadow map of cascade 1.</summary>
    [FieldOffset(0x2A0)]
    [Source("23F4BB0, second of the four")]
    public GXShadowMap CascadeShadowMap1;

    /// <summary>Shadow map of cascade 2.</summary>
    [FieldOffset(0x3F0)]
    [Source("23F4BB0, third of the four")]
    public GXShadowMap CascadeShadowMap2;

    /// <summary>Shadow map of cascade 3.</summary>
    [FieldOffset(0x540)]
    [Source("23F4BB0, last of the four")]
    public GXShadowMap CascadeShadowMap3;

    [FieldOffset(0x690)]
    [Source("23F4BB0 copies CacheRenderShadowMap of the scene into it (23EFE70) or releases it (263F930)")]
    public GXShadowMap CacheRenderShadowMap;

    /// <summary>Values handed to the shaders.</summary>
    [FieldOffset(0xC10)]
    [Source("23F4BB0 copies the 190h bytes at BE0 of the scene here, with the matrices of the cascades 80h bytes in")]
    public fixed float ShaderValues[100];

    /// <summary>State of the kept shadow map of cascade 0.</summary>
    [FieldOffset(0xDA0)]
    [Source("23F4BB0 copies 680h bytes from CascadeCache0 of the scene here, four blocks of 1A0h")]
    public ShadowCascadeCache CascadeCache0;

    /// <summary>State of the kept shadow map of cascade 1.</summary>
    [FieldOffset(0xF40)]
    [Source("23F4BB0, second of the four blocks")]
    public ShadowCascadeCache CascadeCache1;

    /// <summary>State of the kept shadow map of cascade 2.</summary>
    [FieldOffset(0x10E0)]
    [Source("23F4BB0, third of the four blocks")]
    public ShadowCascadeCache CascadeCache2;

    /// <summary>State of the kept shadow map of cascade 3.</summary>
    [FieldOffset(0x1280)]
    [Source("23F4BB0, last of the four blocks")]
    public ShadowCascadeCache CascadeCache3;

    /// <summary>Number of cascades in use, 1 to 4.</summary>
    [FieldOffset(0x1480)]
    [Source("23F4BB0 copies CascadeCount of the scene (16F4)")]
    public int CascadeCount;
}
