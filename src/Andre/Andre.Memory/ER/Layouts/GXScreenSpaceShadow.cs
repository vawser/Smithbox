using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXScreenSpaceShadow</summary>
[GameClass("GXSR::GXScreenSpaceShadow", Vtable = 0x303CCF0, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct GXScreenSpaceShadow
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Screen image of the shadows.</summary>
    [FieldOffset(0x8)]
    [Source("1B85CC0 makes it with the size of the setup; 1B86150 draws straight into it when no blur is wanted")]
    public GXRenderTarget2D* ShadowTexture;

    /// <summary>Work image for blurring the shadows.</summary>
    [FieldOffset(0x10)]
    [Source("1B85CC0 makes it like the first; 1B86150 starts in it when the number of blur passes is odd")]
    public GXRenderTarget2D* BlurTexture;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; tested for 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +70 (UInt64); points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Draws the shadows with the settings of the shadow map.</summary>
    [FieldOffset(0x28)]
    [Source("second word of the setup; 1A20880 puts the new GXScreenSpaceShadowImpl there")]
    public GXScreenSpaceShadowImpl* Implementation;

    [FieldOffset(0x30)]
    [Source("1B85CC0 sets it when the images came from the pool of the setup")]
    public bool AreTexturesPooled;

    /// <summary>Pool the images were borrowed from.</summary>
    [FieldOffset(0x38)]
    [Source("1B85CC0 stores the third word of the setup; the images are given back to it")]
    public nint TexturePool;
}
