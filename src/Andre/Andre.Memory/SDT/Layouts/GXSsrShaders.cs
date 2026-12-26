using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What GXSR::GXRenderingSystem+12060 points to at 0x10. It has no vtable, so the game doesn't tell its name. Shaders and states that draw the screen space reflections.</summary>
[GameClass("GXSR::GXRenderingSystem+12060+10")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct GXSsrShaders
{
    [FieldOffset(0x0)]
    [Source("305750 loads GXSsr")]
    public nint SsrShader;

    [FieldOffset(0x8)]
    [Source("305750 loads GXSsrNew; 305900 uses it for the trace unless the setting at 4 is 1 or the one at 40 is not 0")]
    public nint SsrNewShader;

    [FieldOffset(0x10)]
    [Source("305750 loads GXSsrNew[PrevTrav]")]
    public nint SsrNewPrevTraverseShader;

    [FieldOffset(0x18)]
    [Source("305750 loads GXSsrNew[PrePass]; 305900 draws it first")]
    public nint SsrNewPrePassShader;

    [FieldOffset(0x20)]
    [Source("305750 loads GXSsrNew[Debug]")]
    public nint SsrNewDebugShader;

    /// <summary>Sideways blur.</summary>
    [FieldOffset(0x28)]
    [Source("305750 loads GXSsrTexBlurH")]
    public nint TexBlurHShader;

    /// <summary>Up and down blur.</summary>
    [FieldOffset(0x30)]
    [Source("305750 loads GXSsrTexBlurV")]
    public nint TexBlurVShader;

    [FieldOffset(0x38)]
    [Source("305750 loads GXSsrTexBlur2")]
    public nint TexBlur2Shader;

    [FieldOffset(0x40)]
    [Source("305750 loads GXSsrTexDownScale")]
    public nint TexDownScaleShader;

    [FieldOffset(0x48)]
    [Source("305750 loads GXSsrConvertDepth, the last of the ten names in its table")]
    public nint ConvertDepthShader;

    [FieldOffset(0x50)]
    [Source("305750 loads GXSsr as a vertex shader and makes InputLayout from it")]
    public nint SsrVertexShader;

    /// <summary>How the vertices are read by the shader.</summary>
    [FieldOffset(0x58)]
    [Source("305750 creates it for SsrVertexShader")]
    public nint InputLayout;

    [FieldOffset(0x60)]
    [Source("305750 makes it with entries of 260h bytes; 305A90 fills it")]
    public nint SsrConstantBuffer;

    [FieldOffset(0x6C)]
    [Source("305750 makes the buffer only while it is 0")]
    public uint SsrConstantBufferEntrySize;

    [FieldOffset(0x70)]
    [Source("305750 makes it with entries of B0h bytes; 3072C0 fills it")]
    public nint BlurConstantBuffer;

    [FieldOffset(0x7C)]
    [Source("305750 makes the buffer only while it is 0")]
    public uint BlurConstantBufferEntrySize;

    [FieldOffset(0x80)]
    [Source("305630 creates it, the first of three depth states")]
    public nint DepthStencilState;

    [FieldOffset(0x88)]
    [Source("305630 creates it; 305900 sets it for the first pass")]
    public nint PrePassDepthStencilState;

    [FieldOffset(0x90)]
    [Source("305630 creates it; 305900 sets it for the trace that follows the first pass")]
    public nint TraceDepthStencilState;
}
