using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXBS::GXDepthStencilBuffer. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXDepthStencilBuffer")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x88)]
public unsafe struct GXDepthStencilBuffer
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Views used to draw depth into the texture.</summary>
    [FieldOffset(0x70)]
    [Source("1CA2C10 creates one per slice; 1CA3380 returns one")]
    public nint DepthStencilViews;

    /// <summary>Views that test depth without writing it, so shaders can read the texture at the same time.</summary>
    [FieldOffset(0x78)]
    [Source("1CA2C10 creates one per slice with the read-only byte set; 1CA33C0 returns one")]
    public nint ReadOnlyDepthViews;

    [FieldOffset(0x80)]
    public ulong Unk_80;
}
