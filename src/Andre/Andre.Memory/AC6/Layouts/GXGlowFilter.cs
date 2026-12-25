using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXBS::GXGlowFilter. label Blur RgbScale in its menu 2315A10; 23175B0 copies it from the settings | The older glow effect: a blurred copy of the image added on top.</summary>
[GameClass("GXBS::GXGlowFilter", Vtable = 0x3E43E18, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct GXGlowFilter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("label Blur SampleScale in its menu 2315A10; 23175B0 copies it from the settings")]
    public float BlurSampleScale;

    [FieldOffset(0xC)]
    [Source("label Blur RgbScale in its menu 2315A10; 23175B0 copies it from the settings")]
    public float BlurRgbScale;

    [FieldOffset(0x10)]
    [Source("label Blur AlphaScale in its menu 2315A10; 23175B0 copies it from the settings")]
    public float BlurAlphaScale;

    [FieldOffset(0x14)]
    [Source("label Blur Smoothness in its menu 2315A10; 23175B0 copies it from the settings")]
    public float BlurSmoothness;

    [FieldOffset(0x18)]
    [Source("label Glow Final ColorScale in its menu 2315A10; 23175B0 copies it from the settings")]
    public float FinalColorScale;

    /// <summary>Number of blur levels, each at half the size of the one before.</summary>
    [FieldOffset(0x1C)]
    [Source("label Glow NumLevels in its menu 2315A10; 23175B0 copies it from the settings")]
    public int LevelCount;

    /// <summary>When true, the glow settings keep their values and new ones are not copied in.</summary>
    [FieldOffset(0x20)]
    [Source("label IgnoreParamFromOutside in its menu 2315A10; 23175B0 copies nothing while it is set")]
    public bool IgnoresSettings;

    [FieldOffset(0x21)]
    [Source("label Enable in 2315A10")]
    public bool IsEnabled;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; points to an object: reads its +48 (UInt64).</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Half size copy of the scene the glow starts from.</summary>
    [FieldOffset(0x30)]
    [Source("23161E0 makes it half the size of the scene; 2316480 blurs it while UsesHalfTexture is on")]
    public GXRenderTarget2D* HalfTexture;

    /// <summary>The glow's blurred images.</summary>
    [FieldOffset(0x38)]
    [Source("23161E0 takes eight textures from the pool, the first a quarter of the size and each next one half of that")]
    public fixed ulong BlurLevels[8];

    [FieldOffset(0x78)]
    [Source("23161E0 makes it with 10h bytes")]
    public nint ConstantBuffer;

    [FieldOffset(0x88)]
    [Source("the constructor 2315820 builds it with the constructor of the other filters' input layouts (2418940)")]
    public nint InputLayout;

    [FieldOffset(0x90)]
    [Source("2316480 takes HalfTexture while it is set and the pointer at 28 when not; the constructor sets 1")]
    public bool UsesHalfTexture;

    /// <summary>The texture whose size the filter is made for.</summary>
    [FieldOffset(0x98)]
    [Source("first word of the setup 23161E0 copies; it takes the width and height from this texture")]
    public nint SizeSourceTexture;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xA0)]
    public byte Unk_A0;
}
