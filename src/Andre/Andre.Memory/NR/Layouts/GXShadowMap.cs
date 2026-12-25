using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXSR::GXShadowMap. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXShadowMap")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x168)]
public unsafe struct GXShadowMap
{
    [FieldOffset(0x134)]
    [Source("1E39530 creates the depth texture with it")]
    public int Width;

    [FieldOffset(0x138)]
    [Source("1E39530 creates the depth texture with it")]
    public int Height;

    /// <summary>Texture the shadow depth is drawn into.</summary>
    [FieldOffset(0x140)]
    [Source("1E39530 creates or borrows it")]
    public GXDepthStencilBuffer* DepthTexture;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; tested for 0.</summary>
    [FieldOffset(0x150)]
    public ulong Unk_150;

    [FieldOffset(0x15E)]
    [Source("set at the end of 1E39530, cleared by 1E39490")]
    public bool IsCreated;

    /// <summary>Pool the texture was borrowed from, empty when the shadow map owns it.</summary>
    [FieldOffset(0x160)]
    [Source("1E39490 gives DepthTexture back to it")]
    public nint TexturePool;
}
