using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXSLODItemProjector</summary>
[GameClass("GXSR::GXSLODItemProjector", Vtable = 0x305C5E0, Size = 0x68)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct GXSLODItemProjector
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("1C73590 sets it at the end; 1C736C0 draws nothing without it")]
    public bool IsReady;

    [FieldOffset(0x10)]
    [Source("1C73590 stores it; every target is allocated from it")]
    public nint Allocator;

    /// <summary>Number of textures drawn into at once.</summary>
    [FieldOffset(0x18)]
    [Source("1C73590 counts the texture formats; 1C736C0 binds this many targets")]
    public int RenderTargetCount;

    /// <summary>Array of the textures drawn into.</summary>
    [FieldOffset(0x30)]
    [Source("1C742F0 creates an array of GXRenderTarget2D, one per format")]
    public nint RenderTargets;

    /// <summary>Array of the views used to draw into RenderTargets.</summary>
    [FieldOffset(0x38)]
    [Source("1C742F0 creates them from RenderTargets; 1C736C0 binds them")]
    public nint RenderTargetViews;

    [FieldOffset(0x40)]
    public GXDepthStencilBuffer* GXDepthStencilBuffer;

    [FieldOffset(0x48)]
    public GXSLODBillboardTexParamUpdater* GXSLODBillboardTexParamUpdater;

    /// <summary>Which kind of projection the model is drawn with.</summary>
    [FieldOffset(0x50)]
    [Source("1C73F70: 0 builds a perspective matrix, 1 calls 1C73E60 for an orthographic one; set to 1 at the start")]
    public int ProjectionMode;

    /// <summary>Not named yet. Seen: passed as rcx to 13B4E0; tested for 0; set to 0.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;
}
