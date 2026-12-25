using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSR::GXEnvMapFilter. Blurs an environment map into the versions used for rough surfaces.</summary>
[GameClass("GXSR::GXEnvMapFilter", Vtable = 0x3E78420, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct GXEnvMapFilter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("24B0030 allocates the targets from it; 24AF9B0 frees the shaders with it")]
    public nint Allocator;

    [FieldOffset(0x10)]
    [Source("24AFAB0 loads \"CubeMapFilteringVSShader\"")]
    public nint VertexShader;

    [FieldOffset(0x18)]
    [Source("24AFAB0 loads \"CubeMapFilteringPSShader\"")]
    public nint PixelShader;

    /// <summary>How the vertices are read by the shader.</summary>
    [FieldOffset(0x20)]
    [Source("24AFAB0 creates it for the vertex shader from a list of two elements")]
    public nint InputLayout;

    /// <summary>Constant buffer for the filter shader.</summary>
    [FieldOffset(0x28)]
    [Source("24B05B0 writes the face, roughness and sample count into it and binds it to the pixel shader")]
    public nint FilterConstants;

    [FieldOffset(0x30)]
    [Source("24B05B0 binds it as vertex buffer")]
    public nint VertexBuffer;

    [FieldOffset(0x38)]
    [Source("24B05B0 binds it with 16-bit indices")]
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
    [Source("24B0D40 empties the list it belongs to; 24AF290 sets it to the constructor's argument")]
    public nint TargetsAllocator;

    /// <summary>List of images drawn into, six pointers (one per cube face) for each mip level.</summary>
    [FieldOffset(0x68)]
    [Source("24B0030 creates GXRenderToTexture entries here; 24AF4D0 copies each into the result")]
    public nint TargetsBegin;

    [FieldOffset(0x70)]
    [Source("24B0030 sets it; 24B04A0 releases the entries up to it")]
    public nint TargetsEnd;

    [FieldOffset(0x78)]
    [Source("constructor 24AF290 clears it with TargetsBegin and TargetsEnd; the list runs from TargetsAllocator")]
    public nint TargetsCapacityEnd;

    /// <summary>Cube map that is blurred.</summary>
    [FieldOffset(0x80)]
    [Source("23B9F10 passes the capture's WorkingCube here; 24AFCA0 hands it to the draw")]
    public GXTextureCube* SourceCube;

    /// <summary>Cube map the result is copied to.</summary>
    [FieldOffset(0x88)]
    [Source("23B9F10 passes DiffuseCube or SpecularCube here; 24AF4D0 copies the targets into its faces and mips")]
    public GXTextureCube* ResultCube;

    /// <summary>The filter works for specular light, not for diffuse light.</summary>
    [FieldOffset(0x90)]
    [Source("24AFFF0 copies the filter settings of the capture (C77C or C790) here; its first value is 0 for diffuse and 1 for specular light")]
    public bool IsSpecular;

    /// <summary>Width of a face of the result in pixels.</summary>
    [FieldOffset(0x94)]
    [Source("24AFFF0 copies it from DiffuseSize or SpecularSize")]
    public int Size;

    /// <summary>Samples taken for each pixel.</summary>
    [FieldOffset(0x98)]
    [Source("24AFFF0 copies it from DiffuseSampleCount or SpecularSampleCount")]
    public int SampleCount;

    [FieldOffset(0x9C)]
    [Source("24AFFF0 copies it from DiffuseMipCount or SpecularMipCount")]
    public int MipCount;

    /// <summary>Cube face that is filtered this time.</summary>
    [FieldOffset(0xA8)]
    [Source("24AF4D0 adds one each time and holds it to 0-5; 24AFCA0 picks one of the six targets with it")]
    public int FaceIndex;

    /// <summary>Not named yet. Seen: set to 1f.</summary>
    [FieldOffset(0xAC)]
    public float Unk_AC;

    /// <summary>Not named yet. Seen: set to 0.5f.</summary>
    [FieldOffset(0xB0)]
    public float Unk_B0;

    /// <summary>Not named yet. Seen: set to 42000000h.</summary>
    [FieldOffset(0xB4)]
    public ulong Unk_B4;

    /// <summary>Not named yet. Seen: set to 24f.</summary>
    [FieldOffset(0xBC)]
    public float Unk_BC;
}
