using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXBS::GXSceneBokehFilter. Blurs the scene image in steps, with an optional fade.</summary>
[GameClass("GXBS::GXSceneBokehFilter", Vtable = 0x3FA2610, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct GXSceneBokehFilter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("25CC690 sets it when all five shaders were found")]
    public bool IsReady;

    [FieldOffset(0xC)]
    [Source("25CC690 makes the textures from it; 25CC830 divides by it")]
    public int Width;

    [FieldOffset(0x10)]
    [Source("25CC690 makes the textures from it; 25CC830 divides by it")]
    public int Height;

    [FieldOffset(0x14)]
    [Source("25CC830 takes the SimpleBlurCB shaders when it is set")]
    public bool UsesCbBlur;

    [FieldOffset(0x18)]
    [Source("25CC690 makes it with D0h bytes")]
    public nint ConstantBuffer;

    /// <summary>Blur, blur with fade, both again as CB variants, and downsample.</summary>
    [FieldOffset(0x28)]
    [Source("25CC690 loads five shaders in a loop")]
    public fixed ulong PixelShaders[5];

    /// <summary>The scene at six sizes, each half the one before.</summary>
    [FieldOffset(0x50)]
    [Source("25CC690 takes them from the pool, each half the size of the one before")]
    public fixed ulong Textures[6];

    [FieldOffset(0x80)]
    [Source("label Enable in 25CC210; 2675860 draws the filter only when it is set")]
    public bool IsEnabled;

    [FieldOffset(0x84)]
    [Source("label BokehRadiusRate in 25CC210; 10 by default, 25CC080")]
    public float BokehRadiusRate;

    /// <summary>Screen height the blur radius is given for.</summary>
    [FieldOffset(0x88)]
    [Source("label ScreenBaseHeight in 25CC210; 1080 by default, 25CC080")]
    public int ScreenBaseHeight;

    /// <summary>Rounds sizes to even numbers when the image is halved.</summary>
    [FieldOffset(0x8C)]
    [Source("label Div2Alignment in 25CC210; 25CD360 tests it when it shrinks the image; 1 by default")]
    public bool AlignsDownsample;

    [FieldOffset(0x8D)]
    [Source("25CC830 takes the SimpleBlurCB shaders when it is set, also while UsesCbBlur is off")]
    public bool ForcesCbBlur;
}
