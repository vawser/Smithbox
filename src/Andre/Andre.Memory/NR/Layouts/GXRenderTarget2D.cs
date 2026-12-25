using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXBS::GXRenderTarget2D. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXRenderTarget2D")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct GXRenderTarget2D
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: compared with argument rdx; compared with 0; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: copied to GXBS::GXRenderToTexture+28 ColorShaderResourceView; compared with 0; copied to another object.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Not named yet. Seen: address passed as rcx to virtual 8 of GXBS::GXRenderTarget2D.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Views used to draw into the texture.</summary>
    [FieldOffset(0x78)]
    [Source("array indexed by slice and mip, returned as the render target when one is bound")]
    public nint RenderTargetViews;
}
