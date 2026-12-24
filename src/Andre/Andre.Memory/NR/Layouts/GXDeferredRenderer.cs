using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What GXSR::GXRenderingSystem points to at 0xDA50. It has no vtable, so the game doesn't tell its name. Lights the scene from the G-buffer: light accumulation, subsurface scattering, ambient occlusion fields and the final composition.</summary>
[GameClass("GXSR::GXRenderingSystem+DA50")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD31)]
public unsafe struct GXDeferredRenderer
{
    /// <summary>Combines the G-buffer and the light buffers.</summary>
    [FieldOffset(0x0)]
    [Source("function 1CE54E0 gives it to 1CE5550, which loads \"GXLightCmbAlbedo\", \"GXLightComposite\" and the other light shaders")]
    public nint Composition;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0xF8)]
    public nint Unk_F8;

    [FieldOffset(0x118)]
    public nint Unk_118;

    [FieldOffset(0x220)]
    public ulong Unk_220;

    [FieldOffset(0x228)]
    public ulong Unk_228;

    [FieldOffset(0x238)]
    public GXDeferredRenderer_238* Unk_238;

    [FieldOffset(0x250)]
    public GXDeferredRenderer_250* Unk_250;

    [FieldOffset(0x258)]
    public GXDeferredRenderer_258* Unk_258;

    [FieldOffset(0x260)]
    public GXDeferredRenderer_260* Unk_260;

    [FieldOffset(0x268)]
    public nint Unk_268;

    [FieldOffset(0x270)]
    public nint Unk_270;

    [FieldOffset(0x278)]
    public nint Unk_278;

    [FieldOffset(0x298)]
    public ulong Unk_298;

    [FieldOffset(0x2C0)]
    public ulong Unk_2C0;

    [FieldOffset(0x2C8)]
    public ulong Unk_2C8;

    [FieldOffset(0x2D0)]
    public ulong Unk_2D0;

    [FieldOffset(0x2D8)]
    public ulong Unk_2D8;

    [FieldOffset(0x2E0)]
    public ulong Unk_2E0;

    [FieldOffset(0x2E8)]
    public ulong Unk_2E8;

    [FieldOffset(0x2F0)]
    public ulong Unk_2F0;

    [FieldOffset(0x2F8)]
    public ulong Unk_2F8;

    [FieldOffset(0x300)]
    public ulong Unk_300;

    [FieldOffset(0x438)]
    public ulong Unk_438;

    [FieldOffset(0x440)]
    public ulong Unk_440;

    [FieldOffset(0x450)]
    public uint Unk_450;

    [FieldOffset(0x454)]
    public uint Unk_454;

    [FieldOffset(0x45C)]
    public uint Unk_45C;

    [FieldOffset(0x460)]
    public byte Unk_460;

    [FieldOffset(0x8C0)]
    public ulong Unk_8C0;

    [FieldOffset(0x8C8)]
    public ulong Unk_8C8;

    [FieldOffset(0x8D0)]
    public ulong Unk_8D0;

    [FieldOffset(0x8D8)]
    public ulong Unk_8D8;

    [FieldOffset(0x8E0)]
    public ulong Unk_8E0;

    [FieldOffset(0x8E8)]
    public ulong Unk_8E8;

    [FieldOffset(0x8F0)]
    public ulong Unk_8F0;

    [FieldOffset(0x928)]
    [Source("function 1CE5800 fetches the shader \"GXFlver_Common_ShadowTest\" and makes the input layout from it")]
    public nint ShadowTestVertexShader;

    /// <summary>Pixel shader of the shadow test.</summary>
    [FieldOffset(0x930)]
    [Source("the \"GXFlver_Common_ShadowTest\" shader, fetched by 1CE5800 with another call than the vertex shader and bound beside it")]
    public nint ShadowTestPixelShader;

    [FieldOffset(0x938)]
    [Source("function 1CE5800 makes it from the shadow test vertex shader")]
    public nint ShadowTestInputLayout;

    [FieldOffset(0x988)]
    public ulong Unk_988;

    /// <summary>Which of the two dither patterns is used (0 or 1).</summary>
    [FieldOffset(0xCC4)]
    [Source("picks one of two pairs of 8 by 8 dither textures at A20h (function 1D0AE40); within a pair the frame picks the texture or its inverse")]
    public int DitherPattern;

    [FieldOffset(0xCC8)]
    public uint Unk_CC8;

    [FieldOffset(0xCCC)]
    public float Unk_CCC;

    [FieldOffset(0xCD0)]
    public float Unk_CD0;

    [FieldOffset(0xCD4)]
    public byte Unk_CD4;

    [FieldOffset(0xCE4)]
    public byte Unk_CE4;

    [FieldOffset(0xCEC)]
    public float Unk_CEC;

    [FieldOffset(0xD30)]
    public byte Unk_D30;
}
