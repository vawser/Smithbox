using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXSR::GXSLODItemProjector. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXSLODItemProjector")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct GXSLODItemProjector
{
    [FieldOffset(0x8)]
    [Source("1E5F750 sets it at the end and does nothing when it is already set")]
    public bool IsReady;

    [FieldOffset(0x10)]
    [Source("1E5F750 stores it; 1E609E0 frees every target with it")]
    public nint Allocator;

    /// <summary>Number of textures drawn into at once.</summary>
    [FieldOffset(0x18)]
    [Source("1E5F750 counts the texture formats in 4-byte steps")]
    public int RenderTargetCount;

    /// <summary>Array of the textures drawn into.</summary>
    [FieldOffset(0x30)]
    [Source("1E609E0 destroys it as an array of objects before RenderTargetViews; 1E60740 gets the count to make them")]
    public nint RenderTargets;

    /// <summary>Array of the views used to draw into RenderTargets.</summary>
    [FieldOffset(0x38)]
    [Source("1E609E0 frees an array of pointers, one per format")]
    public nint RenderTargetViews;

    /// <summary>Depth buffer the model is drawn with.</summary>
    [FieldOffset(0x40)]
    [Source("1E609E0 releases it")]
    public GXDepthStencilBuffer* DepthBuffer;

    [FieldOffset(0x48)]
    public GXSLODBillboardTexParamUpdater* GXSLODBillboardTexParamUpdater;
}
