using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSR::GXSLODItemProjector. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXSLODItemProjector")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x54)]
public unsafe struct GXSLODItemProjector
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    [Source("2550A30 sets it at the end; 2550B60 draws nothing without it")]
    public bool IsReady;

    [FieldOffset(0x10)]
    [Source("2550A30 stores it; every target is allocated from it")]
    public nint Allocator;

    /// <summary>Number of textures drawn into at once.</summary>
    [FieldOffset(0x18)]
    [Source("2550A30 counts the texture formats; 2550B60 binds this many targets")]
    public int RenderTargetCount;

    /// <summary>Array of the textures drawn into.</summary>
    [FieldOffset(0x30)]
    [Source("25518E0 creates an array of GXRenderTarget2D, one per format")]
    public nint RenderTargets;

    /// <summary>Array of the views used to draw into RenderTargets.</summary>
    [FieldOffset(0x38)]
    [Source("25518E0 creates them from RenderTargets; 2550B60 binds them")]
    public nint RenderTargetViews;

    /// <summary>Depth buffer the model is drawn with.</summary>
    [FieldOffset(0x40)]
    [Source("2551BB0 releases it")]
    public GXDepthStencilBuffer* DepthBuffer;

    [FieldOffset(0x48)]
    [Source("2550A30 makes it with 2547270 and sets it up with 25486D0")]
    public GXSLODBillboardTexParamUpdater* TextureUpdater;

    /// <summary>Which kind of projection the model is drawn with.</summary>
    [FieldOffset(0x50)]
    [Source("25514A0: 0 builds a perspective matrix, 1 calls 2551370 for an orthographic one; constructor 254FFB0 sets 1")]
    public int ProjectionMode;
}
