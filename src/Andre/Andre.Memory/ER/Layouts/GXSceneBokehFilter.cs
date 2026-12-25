using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXBS::GXSceneBokehFilter. Blurs the scene image in steps, with an optional fade.</summary>
[GameClass("GXBS::GXSceneBokehFilter", Vtable = 0x304C318, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct GXSceneBokehFilter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("1BDE060 sets it when all five shaders were found")]
    public bool IsReady;

    [FieldOffset(0xC)]
    [Source("1BDE060 makes the textures from it; 1BDE200 divides by it")]
    public int Width;

    [FieldOffset(0x10)]
    [Source("1BDE060 makes the textures from it; 1BDE200 divides by it")]
    public int Height;

    [FieldOffset(0x14)]
    [Source("1BDE200 takes the SimpleBlurCB shaders when it is set")]
    public bool UsesCbBlur;

    [FieldOffset(0x18)]
    [Source("1BDE060 makes it with D0h bytes")]
    public nint ConstantBuffer;

    /// <summary>Blur, blur with fade, both again as CB variants, and downsample.</summary>
    [FieldOffset(0x28)]
    [Source("1BDE060 loads the five \"SceneBokeh_\" names listed at 3C2CAC8")]
    public fixed ulong PixelShaders[5];

    /// <summary>The scene at six sizes, each half the one before.</summary>
    [FieldOffset(0x50)]
    [Source("1BDE060 takes them from the pool, each half the size of the one before")]
    public fixed ulong Textures[6];

    [FieldOffset(0x8D)]
    [Source("1BDE200 takes the SimpleBlurCB shaders when it is set, also while UsesCbBlur is off")]
    public bool ForcesCbBlur;
}
