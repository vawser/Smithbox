using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXBS::GXDepthScaleFilter</summary>
[GameClass("GXBS::GXDepthScaleFilter", Vtable = 0x3F98878, Size = 0xF8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF8)]
public unsafe struct GXDepthScaleFilter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public GXRenderToTexture GXRenderToTexture;

    [FieldOffset(0x70)]
    public GXRenderToTexture GXRenderToTexture_70;

    [FieldOffset(0xE0)]
    [Source("25937C0 loads \"ScreenSpaceQuadShader.vpo\"")]
    public nint VertexShader;

    [FieldOffset(0xE8)]
    [Source("25937C0 loads \"DepthScale2x2OutputDepth.ppo\"")]
    public nint PixelShader;

    /// <summary>Shader for depth with several samples per pixel.</summary>
    [FieldOffset(0xF0)]
    [Source("25937C0 loads \"DepthScale2x2OutputDepthMS.ppo\"")]
    public nint MultisamplePixelShader;
}
