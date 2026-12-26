using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXScreenSpaceShadow. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXScreenSpaceShadow", Vtable = 0x324CF68)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct GXScreenSpaceShadow
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Screen image of the shadows.</summary>
    [FieldOffset(0x8)]
    [Source("23F130 makes it; 23FB10 draws the shadows into it")]
    public GXRenderTarget2D* ShadowTexture;

    /// <summary>Work image for blurring the shadows.</summary>
    [FieldOffset(0x10)]
    [Source("23F130 makes it; 23FB10 draws into it when the blur count is odd")]
    public GXRenderTarget2D* BlurTexture;

    /// <summary>Shadows of the last frame, for the fade between shadow maps.</summary>
    [FieldOffset(0x18)]
    [Source("23F130 makes it when the setup asks for it; 27E310 copies the finished shadows into it")]
    public GXRenderTarget2D* LastShadowTexture;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Draws the shadows with the settings of the shadow map.</summary>
    [FieldOffset(0x28)]
    [Source("second word of the setup; 13DD90 puts the new GXScreenSpaceShadowImpl there")]
    public GXScreenSpaceShadowImpl* Implementation;

    [FieldOffset(0x30)]
    [Source("23F130 sets it when it takes the textures from TexturePool")]
    public bool AreTexturesPooled;

    /// <summary>Pool the two textures were borrowed from.</summary>
    [FieldOffset(0x38)]
    [Source("23F130 takes ShadowTexture and BlurTexture from it and stores it")]
    public nint TexturePool;
}
