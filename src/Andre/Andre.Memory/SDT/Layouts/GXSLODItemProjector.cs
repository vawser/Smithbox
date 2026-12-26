using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXSLODItemProjector</summary>
[GameClass("GXSR::GXSLODItemProjector", Vtable = 0x32663B0, Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct GXSLODItemProjector
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("3C0B20 sets it at the end")]
    public bool IsReady;

    [FieldOffset(0x10)]
    [Source("3C0B20 stores it; every target is allocated from it")]
    public nint Allocator;

    /// <summary>Number of textures drawn into at once.</summary>
    [FieldOffset(0x18)]
    [Source("3C0B20 stores it; 3C0CA0 and 3C1FA0 go through as many targets")]
    public int RenderTargetCount;

    /// <summary>Array of the textures drawn into.</summary>
    [FieldOffset(0x30)]
    [Source("3C1B60 creates an array of GXRenderTarget2D, one per format")]
    public nint RenderTargets;

    /// <summary>Array of the views used to draw into RenderTargets.</summary>
    [FieldOffset(0x38)]
    [Source("3C1B60 creates them; 3C0CA0 clears each")]
    public nint RenderTargetViews;

    [FieldOffset(0x40)]
    [Source("3C1B60 makes it; 3C0CA0 clears it")]
    public GXDepthStencilBuffer* DepthBuffer;

    [FieldOffset(0x48)]
    [Source("3C1B60 creates it, the first of two")]
    public nint DepthStencilState;

    [FieldOffset(0x50)]
    [Source("3C1B60 creates it, the second of two; 19A690 uses it when it draws the model")]
    public nint ItemDepthStencilState;

    [FieldOffset(0x58)]
    [Source("3C0B20 makes it")]
    public GXSLODBillboardTexParamUpdater* TexParamUpdater;

    /// <summary>Not named yet. Seen: compared with 1; passed as rcx to 3C0E30; tested for 0.</summary>
    [FieldOffset(0x60)]
    public uint Unk_60;

    /// <summary>Not named yet. Seen: passed as rcx to 123500; tested for 0; set to 0.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;
}
