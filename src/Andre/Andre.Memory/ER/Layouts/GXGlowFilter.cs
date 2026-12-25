using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXBS::GXGlowFilter. The older glow effect: a blurred copy of the image added on top.</summary>
[GameClass("GXBS::GXGlowFilter", Vtable = 0x303D6E0, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct GXGlowFilter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("1B8C460; label BlurSampleScale in 1C3C530, group Deprecated")]
    public float BlurSampleScale;

    [FieldOffset(0xC)]
    [Source("1B8C460; label Blur RgbScale, group Deprecated")]
    public float BlurRgbScale;

    [FieldOffset(0x10)]
    [Source("1B8C460; label Blur AlphaScale, group Deprecated")]
    public float BlurAlphaScale;

    [FieldOffset(0x14)]
    [Source("1B8C460; label Blur Smoothness")]
    public float BlurSmoothness;

    [FieldOffset(0x18)]
    [Source("1B8C460; label Glow Final ColorScale")]
    public float FinalColorScale;

    /// <summary>Number of blur levels, each at half the size of the one before.</summary>
    [FieldOffset(0x1C)]
    [Source("1B8C460; label Glow NumLevels")]
    public int LevelCount;

    /// <summary>When true, the glow settings keep their values and new ones are not copied in.</summary>
    [FieldOffset(0x20)]
    [Source("1B8C460 copies the settings only while it is 0; the constructor sets 0")]
    public bool IgnoresSettings;

    [FieldOffset(0x21)]
    [Source("1B8C460; label Enable")]
    public bool IsEnabled;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; points to an object: reads its +48 (UInt64).</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Half size copy of the scene the glow starts from.</summary>
    [FieldOffset(0x30)]
    [Source("1B8B090 makes it half the size of the scene; 1B8B330 blurs it while UsesHalfTexture is on")]
    public GXRenderTarget2D* HalfTexture;

    /// <summary>The glow's blurred images.</summary>
    [FieldOffset(0x38)]
    [Source("1B8B090 takes eight textures from the pool, the first a quarter of the size and each next one half of that")]
    public fixed ulong BlurLevels[8];

    [FieldOffset(0x78)]
    [Source("1B8B090 makes it with 10h bytes")]
    public nint ConstantBuffer;

    [FieldOffset(0x88)]
    [Source("same constructor and destructor as the other filters' input layouts (1AD7620, 1AD7630)")]
    public nint InputLayout;

    [FieldOffset(0x90)]
    [Source("1B8B330 takes HalfTexture while it is set and the pointer at 28 when not; the constructor sets 1")]
    public bool UsesHalfTexture;

    /// <summary>The texture whose size the filter is made for.</summary>
    [FieldOffset(0x98)]
    [Source("first word of the setup 1B8B090 copies; it takes the width and height from this texture")]
    public nint SizeSourceTexture;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xA0)]
    public byte Unk_A0;
}
