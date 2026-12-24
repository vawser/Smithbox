using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXBS::GXRenderTarget2D. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXRenderTarget2D")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct GXRenderTarget2D
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Views used to draw into the texture.</summary>
    [FieldOffset(0x78)]
    [Source("array indexed by slice and mip, returned as the render target when one is bound")]
    public nint RenderTargetViews;
}
