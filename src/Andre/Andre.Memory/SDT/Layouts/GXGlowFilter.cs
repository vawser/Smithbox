using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXBS::GXGlowFilter. The older glow effect: a blurred copy of the image added on top.</summary>
[GameClass("GXBS::GXGlowFilter", Vtable = 0x324D7F8, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct GXGlowFilter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("2D7BB0 copies the setting; label in 246580")]
    public float BlurSampleScale;

    [FieldOffset(0xC)]
    [Source("2D7BB0 copies the setting; label in 246580")]
    public float BlurRgbScale;

    [FieldOffset(0x10)]
    [Source("2D7BB0 copies the setting; label in 246580")]
    public float BlurAlphaScale;

    [FieldOffset(0x14)]
    [Source("2D7BB0 copies the setting; label in 246580")]
    public float BlurSmoothness;

    [FieldOffset(0x18)]
    [Source("2D7BB0 copies the setting; label in 246580")]
    public float FinalColorScale;

    /// <summary>Number of blur levels, each at half the size of the one before.</summary>
    [FieldOffset(0x1C)]
    [Source("2D7BB0 copies the setting; label in 246580")]
    public int LevelCount;

    /// <summary>When true, the glow settings keep their values and new ones are not copied in.</summary>
    [FieldOffset(0x20)]
    [Source("2D7BB0 copies the settings only while it is 0; label IgnoreParamFromOutside in 246580")]
    public bool IgnoresSettings;

    [FieldOffset(0x21)]
    [Source("2D7BB0 copies the setting; label Enable in 246580")]
    public bool IsEnabled;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; points to an object: reads its +8 (UInt32).</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Half size copy of the scene the glow starts from.</summary>
    [FieldOffset(0x30)]
    [Source("244E80 makes it half the size of the scene; 2451F0 blurs it while UsesHalfTexture is on")]
    public GXRenderTarget2D* HalfTexture;

    /// <summary>The glow's blurred images.</summary>
    [FieldOffset(0x38)]
    [Source("244E80 takes eight textures from the pool, the first a quarter of the size and each next one half of that")]
    public fixed ulong BlurLevels[8];

    [FieldOffset(0x78)]
    [Source("244E80 makes it with 10h bytes")]
    public nint ConstantBuffer;

    [FieldOffset(0x88)]
    [Source("244CD0 clears it; 244DD0 releases it with 1BAE00, as it is done for the other input layouts")]
    public nint InputLayout;

    [FieldOffset(0x90)]
    [Source("2451F0 takes HalfTexture while it is set and the pointer at 28 when not; the constructor sets 1")]
    public bool UsesHalfTexture;

    /// <summary>The texture whose size the filter is made for.</summary>
    [FieldOffset(0x98)]
    [Source("first word of the setup 244E80 copies; it takes the width and height from this texture")]
    public nint SizeSourceTexture;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xA0)]
    public byte Unk_A0;
}
