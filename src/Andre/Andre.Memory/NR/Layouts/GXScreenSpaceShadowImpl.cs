using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXSR::GXScreenSpaceShadowImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXScreenSpaceShadowImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct GXScreenSpaceShadowImpl
{
    [FieldOffset(0x40)]
    [Source("1DC6130 loads \"GXScreenSpaceShadow\"")]
    public nint VertexShader;

    /// <summary>Four shadow samples per pixel, with cascades.</summary>
    [FieldOffset(0x48)]
    [Source("6F02392 loads the first of the ten names at 311AD70 here")]
    public nint CascadedPcf4PixelShader;

    /// <summary>Nine shadow samples per pixel, with cascades.</summary>
    [FieldOffset(0x50)]
    [Source("6F02392, second name at 311AD70")]
    public nint CascadedPcf9PixelShader;

    /// <summary>Soft shadows with cascades.</summary>
    [FieldOffset(0x58)]
    [Source("6F02392, third name at 311AD70")]
    public nint CascadedSoftPixelShader;

    [FieldOffset(0x60)]
    [Source("6F02392, fourth name at 311AD70")]
    public nint Pcf4FadePixelShader;

    [FieldOffset(0x68)]
    [Source("6F02392, fifth name at 311AD70")]
    public nint Pcf9FadePixelShader;

    [FieldOffset(0x70)]
    [Source("6F02392, sixth name at 311AD70")]
    public nint SoftFadePixelShader;

    /// <summary>Traces short shadows through the depth image.</summary>
    [FieldOffset(0x78)]
    [Source("6F02392, seventh name at 311AD70 has SSTrace")]
    public nint ScreenTracePixelShader;

    [FieldOffset(0x80)]
    [Source("6F02392, eighth name at 311AD70")]
    public nint ScreenTraceSoftPixelShader;

    [FieldOffset(0x88)]
    [Source("6F02392, ninth name at 311AD70 is \"GXScreenSpaceShadow_Blur\"")]
    public nint BlurPixelShader;

    /// <summary>Debug view of the cascades.</summary>
    [FieldOffset(0x90)]
    [Source("6F02392, last name at 311AD70")]
    public nint VizPixelShader;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;
}
