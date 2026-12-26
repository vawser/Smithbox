using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXBS::GXSceneBokehFilter. Blurs the scene image in steps, with an optional fade.</summary>
[GameClass("GXBS::GXSceneBokehFilter", Vtable = 0x32505C0, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct GXSceneBokehFilter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("265F90 sets it when all five shaders were found")]
    public bool IsReady;

    [FieldOffset(0xC)]
    [Source("266300 divides by it for the image size")]
    public int Width;

    [FieldOffset(0x10)]
    [Source("266300 divides by it, as it does by Width")]
    public int Height;

    [FieldOffset(0x14)]
    [Source("266300 takes the CB shaders when it is set")]
    public bool UsesCbBlur;

    [FieldOffset(0x18)]
    [Source("265F90 makes it with 90h bytes")]
    public nint ConstantBuffer;

    /// <summary>Blur, blur with fade, both again as CB variants, and downsample.</summary>
    [FieldOffset(0x28)]
    [Source("265F90 loads five shaders by the names in a table; 266300 picks one")]
    public fixed ulong PixelShaders[5];

    /// <summary>The scene at six sizes.</summary>
    [FieldOffset(0x50)]
    [Source("265F90 takes them from the pool, 266170 gives them back; 266300 draws from one to the next")]
    public fixed ulong Textures[6];

    [FieldOffset(0x80)]
    [Source("label \"Enable\" in 266F40")]
    public bool IsEnabled;

    [FieldOffset(0x84)]
    [Source("label \"BokehRadiusRate\" in 266F40; starts at 10")]
    public float BokehRadiusRate;

    [FieldOffset(0x88)]
    [Source("label \"ScreenBaseHeight\" in 266F40; starts at 1080")]
    public int ScreenBaseHeight;

    [FieldOffset(0x8C)]
    [Source("label \"Div2Alignment\" in 266F40; starts on")]
    public bool AlignsToEvenSize;

    [FieldOffset(0x8D)]
    [Source("label \"ForceCheckerboard\" in 266F40; 266300 then takes the CB shaders")]
    public bool ForcesCbBlur;
}
