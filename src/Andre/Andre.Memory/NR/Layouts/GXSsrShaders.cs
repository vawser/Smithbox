using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What GXSR::GXRenderingSystem+DA50 points to at 0x18. It has no vtable, so the game doesn't tell its name. Shaders and states that draw the screen space reflections.</summary>
[GameClass("GXSR::GXRenderingSystem+DA50+18", Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct GXSsrShaders
{
    [FieldOffset(0x0)]
    [Source("1D105E0 loads GXSsr")]
    public nint SsrShader;

    [FieldOffset(0x8)]
    [Source("1D105E0 loads GXSsrNew; 1D10700 uses it for the trace unless the setting at 4 is 1 or the one at 40 is not 0")]
    public nint SsrNewShader;

    [FieldOffset(0x10)]
    [Source("1D105E0 loads GXSsrNew[PrevTrav]")]
    public nint SsrNewPrevTraverseShader;

    [FieldOffset(0x18)]
    [Source("1D105E0 loads GXSsrNew[PrePass]")]
    public nint SsrNewPrePassShader;

    [FieldOffset(0x20)]
    [Source("1D105E0 loads GXSsrNew[Debug]")]
    public nint SsrNewDebugShader;

    /// <summary>Sideways blur.</summary>
    [FieldOffset(0x28)]
    [Source("1D105E0 loads GXSsrTexBlurH")]
    public nint TexBlurHShader;

    /// <summary>Up and down blur.</summary>
    [FieldOffset(0x30)]
    [Source("1D105E0 loads GXSsrTexBlurV")]
    public nint TexBlurVShader;

    [FieldOffset(0x38)]
    [Source("1D105E0 loads GXSsrTexBlur2")]
    public nint TexBlur2Shader;

    [FieldOffset(0x40)]
    [Source("1D105E0 loads GXSsrTexDownScale")]
    public nint TexDownScaleShader;

    [FieldOffset(0x48)]
    [Source("1D105E0 loads GXSsrConvertDepth")]
    public nint ConvertDepthShader;

    [FieldOffset(0x50)]
    [Source("1D105E0 loads GXSsrFillDepth")]
    public nint FillDepthShader;

    [FieldOffset(0x58)]
    [Source("1D105E0 loads GXSsr as a vertex shader and makes InputLayout from it")]
    public nint SsrVertexShader;

    [FieldOffset(0x60)]
    [Source("1D105E0 creates it through 1C4C580")]
    public nint InputLayout;

    [FieldOffset(0x68)]
    [Source("1D105E0 makes it with entries of B0h bytes")]
    public nint BlurConstantBuffer;

    [FieldOffset(0x74)]
    [Source("1D105E0 makes the buffer only while it is 0")]
    public uint BlurConstantBufferEntrySize;

    [FieldOffset(0x78)]
    [Source("1D105E0 makes it with entries of 260h bytes")]
    public nint SsrConstantBuffer;

    [FieldOffset(0x84)]
    [Source("1D105E0 makes the buffer only while it is 0")]
    public uint SsrConstantBufferEntrySize;

    [FieldOffset(0x88)]
    [Source("1D10500 creates it through 1B8E6F0")]
    public nint DepthStencilState;

    [FieldOffset(0x90)]
    [Source("1D10500 creates it; 1D10700 sets it for the first pass")]
    public nint PrePassDepthStencilState;

    [FieldOffset(0x98)]
    [Source("1D10500 creates it; 1D10700 sets it for the trace that follows the first pass")]
    public nint TraceDepthStencilState;
}
