using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXEnvMapFilter. Blurs an environment map into the versions used for rough surfaces.</summary>
[GameClass("GXSR::GXEnvMapFilter", Vtable = 0x2F2BEF0, Size = 0xB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct GXEnvMapFilter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("1B12F30 allocates the targets from it; 1B12990 frees the shaders with it")]
    public nint Allocator;

    [FieldOffset(0x10)]
    [Source("1B12A80 loads \"CubeMapFilteringVSShader\"")]
    public nint VertexShader;

    [FieldOffset(0x18)]
    [Source("1B12A80 loads \"CubeMapFilteringPSShader\"")]
    public nint PixelShader;

    /// <summary>How the vertices are read by the shader.</summary>
    [FieldOffset(0x20)]
    [Source("1B12A80 creates it for the vertex shader from a list of two elements")]
    public nint InputLayout;

    /// <summary>Constant buffer for the filter shader.</summary>
    [FieldOffset(0x28)]
    [Source("1B134A0 writes the face, roughness and sample count into it and binds it to the pixel shader")]
    public nint FilterConstants;

    [FieldOffset(0x30)]
    [Source("1B134A0 binds it as vertex buffer")]
    public nint VertexBuffer;

    [FieldOffset(0x38)]
    [Source("1B134A0 binds it with 16-bit indices")]
    public nint IndexBuffer;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; set to argument rdx.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: compared with GXSR::GXEnvMapFilter+50; points to an object: reads its +0 (UInt64); add 8.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Not named yet. Seen: compared with a calculation with GXSR::GXEnvMapFilter+48; compared with GXSR::GXEnvMapFilter+48; set to 0.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x60)]
    [Source("list allocator, set to the constructor's argument")]
    public nint TargetsAllocator;

    /// <summary>List of images drawn into, six pointers (one per cube face) for each mip level.</summary>
    [FieldOffset(0x68)]
    [Source("1B12F30 creates GXRenderToTexture entries here; 1B12790 copies each into the result")]
    public nint TargetsBegin;

    [FieldOffset(0x70)]
    [Source("1B12F30 sets it; 1B133B0 releases the entries up to it")]
    public nint TargetsEnd;

    /// <summary>Cube map that is blurred.</summary>
    [FieldOffset(0x80)]
    [Source("1B150A0 passes the capture's WorkingCube here; 1B12C60 hands it to the draw")]
    public GXTextureCube* SourceCube;

    /// <summary>Cube map the result is copied to.</summary>
    [FieldOffset(0x88)]
    [Source("1B150A0 passes DiffuseCube or SpecularCube here; 1B12790 copies the targets into its faces and mips")]
    public GXTextureCube* ResultCube;

    /// <summary>Cube face that is filtered this time.</summary>
    [FieldOffset(0xA0)]
    [Source("1B12790 adds one each time and holds it to 0-5; 1B12C60 picks one of the six targets with it")]
    public int FaceIndex;

    /// <summary>Not named yet. Seen: set to 1f.</summary>
    [FieldOffset(0xA4)]
    public float Unk_A4;

    /// <summary>Not named yet. Seen: set to 0.5f.</summary>
    [FieldOffset(0xA8)]
    public float Unk_A8;

    /// <summary>Not named yet. Seen: set to 42000000h.</summary>
    [FieldOffset(0xAC)]
    public ulong Unk_AC;

    /// <summary>Not named yet. Seen: set to 24f.</summary>
    [FieldOffset(0xB4)]
    public float Unk_B4;
}
