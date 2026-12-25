using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXBS::GXGlowFilter. Its size isn't known: the struct ends at the last field found. The older glow effect: a blurred copy of the image added on top.</summary>
[GameClass("GXBS::GXGlowFilter")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct GXGlowFilter
{
    [FieldOffset(0x8)]
    [Source("1D634F0 copies it in 7637E0F; label BlurSampleScale in 1E1D7E0")]
    public float BlurSampleScale;

    [FieldOffset(0xC)]
    [Source("1D634F0 copies it in 7637E0F; label RgbScale in 1E1D7E0")]
    public float BlurRgbScale;

    [FieldOffset(0x10)]
    [Source("1D634F0 copies it in 7637E0F; label AlphaScale in 1E1D7E0")]
    public float BlurAlphaScale;

    [FieldOffset(0x14)]
    [Source("1D634F0 copies it in 7637E0F; label Blur Smoothness in 1E1D7E0")]
    public float BlurSmoothness;

    [FieldOffset(0x18)]
    [Source("1D634F0 copies it in 7637E0F; label FinalColorScale in 1E1D7E0")]
    public float FinalColorScale;

    /// <summary>Number of blur levels, each at half the size of the one before.</summary>
    [FieldOffset(0x1C)]
    [Source("1D634F0 copies it in 7637E0F; label NumLevels in 1E1D7E0")]
    public int LevelCount;

    /// <summary>When true, the glow settings keep their values and new ones are not copied in.</summary>
    [FieldOffset(0x20)]
    [Source("1D634F0 copies the settings only while it is 0")]
    public bool IgnoresSettings;

    [FieldOffset(0x21)]
    [Source("1D634F0 copies it in 7637E0F; label Enable in 1E1D7E0")]
    public bool IsEnabled;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; tested for 0.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Half size copy of the scene the glow starts from.</summary>
    [FieldOffset(0x30)]
    [Source("1D61E40 releases it; 1D62380 makes it like Elden Ring's 1B8B090")]
    public GXRenderTarget2D* HalfTexture;

    /// <summary>The glow's blurred images.</summary>
    [FieldOffset(0x38)]
    [Source("1D62130 gives eight textures back to the pool")]
    public fixed ulong BlurLevels[8];

    [FieldOffset(0x78)]
    [Source("1D61E40 and 1D62130 use it with the constant buffer functions")]
    public nint ConstantBuffer;

    [FieldOffset(0x88)]
    [Source("1D61E40 destroys it like the other filters' input layouts")]
    public nint InputLayout;
}
