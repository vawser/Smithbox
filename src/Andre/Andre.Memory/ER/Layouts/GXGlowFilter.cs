using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXBS::GXGlowFilter. Its size isn't known: the struct ends at the last field found. The older glow effect: a blurred copy of the image added on top.</summary>
[GameClass("GXBS::GXGlowFilter", Vtable = 0x303D6E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA1)]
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

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x90)]
    public byte Unk_90;

    [FieldOffset(0xA0)]
    public byte Unk_A0;
}
