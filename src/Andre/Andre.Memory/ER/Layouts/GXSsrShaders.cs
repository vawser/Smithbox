using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What GXSR::GXRenderingSystem+D410 points to at 0x10. It has no vtable, so the game doesn't tell its name. Shaders and states that draw the screen space reflections.</summary>
[GameClass("GXSR::GXRenderingSystem+D410+10", Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct GXSsrShaders
{
    [FieldOffset(0x0)]
    [Source("1B42740 loads GXSsr")]
    public nint SsrShader;

    [FieldOffset(0x8)]
    [Source("1B42740 loads GXSsrNew; 1B42870 uses it for the trace unless the setting at 4 is 1 or the one at 40 is not 0")]
    public nint SsrNewShader;

    [FieldOffset(0x10)]
    [Source("1B42740 loads GXSsrNew[PrevTrav]")]
    public nint SsrNewPrevTraverseShader;

    [FieldOffset(0x18)]
    [Source("1B42740 loads GXSsrNew[PrePass]; 1B42870 draws it first")]
    public nint SsrNewPrePassShader;

    [FieldOffset(0x20)]
    [Source("1B42740 loads GXSsrNew[Debug]")]
    public nint SsrNewDebugShader;

    /// <summary>Sideways blur.</summary>
    [FieldOffset(0x28)]
    [Source("1B42740 loads GXSsrTexBlurH")]
    public nint TexBlurHShader;

    /// <summary>Up and down blur.</summary>
    [FieldOffset(0x30)]
    [Source("1B42740 loads GXSsrTexBlurV")]
    public nint TexBlurVShader;

    [FieldOffset(0x38)]
    [Source("1B42740 loads GXSsrTexBlur2")]
    public nint TexBlur2Shader;

    [FieldOffset(0x40)]
    [Source("1B42740 loads GXSsrTexDownScale")]
    public nint TexDownScaleShader;

    [FieldOffset(0x48)]
    [Source("1B42740 loads GXSsrConvertDepth")]
    public nint ConvertDepthShader;

    [FieldOffset(0x50)]
    [Source("1B42740 loads GXSsrFillDepth")]
    public nint FillDepthShader;

    [FieldOffset(0x58)]
    [Source("1B42740 loads GXSsr as a vertex shader and makes InputLayout from it")]
    public nint SsrVertexShader;

    [FieldOffset(0x60)]
    [Source("1B42740 creates it through 1AD76A0")]
    public nint InputLayout;

    [FieldOffset(0x68)]
    [Source("1B42740 makes it with entries of B0h bytes; 1B41DC0 fills it for each blur step")]
    public nint BlurConstantBuffer;

    [FieldOffset(0x74)]
    [Source("1B42740 makes the buffer only while it is 0")]
    public uint BlurConstantBufferEntrySize;

    [FieldOffset(0x78)]
    [Source("1B42740 makes it with entries of 260h bytes; 1B40520 fills it")]
    public nint SsrConstantBuffer;

    [FieldOffset(0x84)]
    [Source("1B42740 makes the buffer only while it is 0")]
    public uint SsrConstantBufferEntrySize;

    [FieldOffset(0x88)]
    [Source("1B42650 creates it through 19F24D0")]
    public nint DepthStencilState;

    [FieldOffset(0x90)]
    [Source("1B42650 creates it; 1B42870 sets it for the first pass")]
    public nint PrePassDepthStencilState;

    [FieldOffset(0x98)]
    [Source("1B42650 creates it; 1B42870 sets it for the trace that follows the first pass")]
    public nint TraceDepthStencilState;
}
