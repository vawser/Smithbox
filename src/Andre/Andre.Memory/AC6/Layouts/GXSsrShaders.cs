using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What GXSR::GXRenderingSystem+D600 points to at 0x10. It has no vtable, so the game doesn't tell its name. Shaders and states that draw the screen space reflections.</summary>
[GameClass("GXSR::GXRenderingSystem+D600+10")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct GXSsrShaders
{
    [FieldOffset(0x0)]
    [Source("function 24F1000 loads eleven shaders in the order of their names; this one is GXSsr")]
    public nint SsrShader;

    [FieldOffset(0x8)]
    [Source("function 24F1000 loads eleven shaders in the order of their names; this one is GXSsrNew")]
    public nint SsrNewShader;

    [FieldOffset(0x10)]
    [Source("function 24F1000 loads eleven shaders in the order of their names; this one is GXSsrNew[PrevTrav]")]
    public nint SsrNewPrevTraverseShader;

    [FieldOffset(0x18)]
    [Source("function 24F1000 loads eleven shaders in the order of their names; this one is GXSsrNew[PrePass]")]
    public nint SsrNewPrePassShader;

    [FieldOffset(0x20)]
    [Source("function 24F1000 loads eleven shaders in the order of their names; this one is GXSsrNew[Debug]")]
    public nint SsrNewDebugShader;

    [FieldOffset(0x28)]
    [Source("function 24F1000 loads eleven shaders in the order of their names; this one is GXSsrTexBlurH")]
    public nint BlurHorizontalShader;

    [FieldOffset(0x30)]
    [Source("function 24F1000 loads eleven shaders in the order of their names; this one is GXSsrTexBlurV")]
    public nint BlurVerticalShader;

    [FieldOffset(0x38)]
    [Source("function 24F1000 loads eleven shaders in the order of their names; this one is GXSsrTexBlur2")]
    public nint Blur2Shader;

    [FieldOffset(0x40)]
    [Source("function 24F1000 loads eleven shaders in the order of their names; this one is GXSsrTexDownScale")]
    public nint TexDownScaleShader;

    [FieldOffset(0x48)]
    [Source("function 24F1000 loads eleven shaders in the order of their names; this one is GXSsrConvertDepth")]
    public nint ConvertDepthShader;

    [FieldOffset(0x50)]
    [Source("function 24F1000 loads eleven shaders in the order of their names; this one is GXSsrFillDepth")]
    public nint FillDepthShader;

    [FieldOffset(0x58)]
    [Source("function 24F1000 loads GXSsr as a vertex shader and makes InputLayout from it")]
    public nint SsrVertexShader;

    [FieldOffset(0x60)]
    [Source("function 24F1000 creates it through 24189D0")]
    public nint InputLayout;

    [FieldOffset(0x68)]
    [Source("function 24F1000 makes it with entries of B0h bytes; 24F04F0 fills it for each blur step")]
    public nint BlurConstantBuffer;

    [FieldOffset(0x74)]
    [Source("function 24F1000 makes the buffer only while it is 0")]
    public uint BlurConstantBufferEntrySize;

    [FieldOffset(0x78)]
    [Source("function 24F1000 makes it with entries of 260h bytes; 24EE890 fills it")]
    public nint SsrConstantBuffer;

    [FieldOffset(0x84)]
    [Source("function 24F1000 makes the buffer only while it is 0")]
    public uint SsrConstantBufferEntrySize;

    [FieldOffset(0x88)]
    [Source("function 24F0E50 creates it through 23A9660")]
    public nint DepthStencilState;

    [FieldOffset(0x90)]
    [Source("function 24F0E50 creates it; 24F1230 sets it for the first pass")]
    public nint PrePassDepthStencilState;

    [FieldOffset(0x98)]
    [Source("function 24F0E50 creates it; 24F1230 sets it for the trace that follows the first pass")]
    public nint TraceDepthStencilState;
}
