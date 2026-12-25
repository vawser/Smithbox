using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSR::GXShadowMap. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXShadowMap")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x148)]
public unsafe struct GXShadowMap
{
    [FieldOffset(0x114)]
    [Source("263FA30 creates the depth texture with it")]
    public int Width;

    [FieldOffset(0x118)]
    [Source("263FA30 creates the depth texture with it")]
    public int Height;

    /// <summary>Texture the shadow depth is drawn into.</summary>
    [FieldOffset(0x120)]
    [Source("263FA30 creates or borrows it")]
    public GXDepthStencilBuffer* DepthTexture;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; tested for 0.</summary>
    [FieldOffset(0x130)]
    public ulong Unk_130;

    [FieldOffset(0x13E)]
    [Source("set at the end of 263FA30, cleared by 263F930")]
    public bool IsCreated;

    /// <summary>Pool the texture was borrowed from, empty when the shadow map owns it.</summary>
    [FieldOffset(0x140)]
    [Source("263F930 gives DepthTexture back to it")]
    public nint TexturePool;
}
