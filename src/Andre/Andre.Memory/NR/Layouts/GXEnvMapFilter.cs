using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXSR::GXEnvMapFilter. Its size isn't known: the struct ends at the last field found. Blurs an environment map into the versions used for rough surfaces.</summary>
[GameClass("GXSR::GXEnvMapFilter")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xAC)]
public unsafe struct GXEnvMapFilter
{
    [FieldOffset(0x8)]
    [Source("1CD1850 allocates the targets from it; 1CD12F0 frees the shaders with it")]
    public nint Allocator;

    [FieldOffset(0x10)]
    [Source("1CD13F0 loads \"CubeMapFilteringVSShader\"")]
    public nint VertexShader;

    [FieldOffset(0x18)]
    [Source("1CD13F0 loads \"CubeMapFilteringPSShader\"")]
    public nint PixelShader;

    /// <summary>How the vertices are read by the shader.</summary>
    [FieldOffset(0x20)]
    [Source("1CD13F0 creates it for the vertex shader from a list of two elements")]
    public nint InputLayout;

    /// <summary>Constant buffer for the filter shader.</summary>
    [FieldOffset(0x28)]
    [Source("1CD12F0 releases it as a constant buffer")]
    public nint FilterConstants;

    [FieldOffset(0x30)]
    [Source("1CD12F0 releases it; 1CD1B30 makes it, same place as in Elden Ring")]
    public nint VertexBuffer;

    [FieldOffset(0x38)]
    [Source("1CD12F0 releases it, same place as in Elden Ring")]
    public nint IndexBuffer;

    /// <summary>Not named yet. Seen: compared with GXSR::GXEnvMapFilter+50; points to an object: reads its +0 (UInt64); add 8.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Not named yet. Seen: compared with a calculation with GXSR::GXEnvMapFilter+48; compared with GXSR::GXEnvMapFilter+48.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x60)]
    [Source("allocator of the list at TargetsBegin (1CD1850)")]
    public nint TargetsAllocator;

    /// <summary>List of images drawn into, three pointers for each step.</summary>
    [FieldOffset(0x68)]
    [Source("1CD1850 creates GXRenderToTexture entries here; 1CD1120 draws into each")]
    public nint TargetsBegin;

    [FieldOffset(0x70)]
    [Source("1CD1850 sets it; 1CD1D50 releases the entries up to it")]
    public nint TargetsEnd;

    [FieldOffset(0x78)]
    [Source("1CD1850 grows the list when it is too small")]
    public nint TargetsCapacityEnd;

    /// <summary>Cube face that is filtered this time.</summary>
    [FieldOffset(0xA0)]
    [Source("1CD1850 resets it, same place as in Elden Ring")]
    public int FaceIndex;

    /// <summary>Not named yet. Seen: compared with 5; set to 0.</summary>
    [FieldOffset(0xA8)]
    public uint Unk_A8;
}
