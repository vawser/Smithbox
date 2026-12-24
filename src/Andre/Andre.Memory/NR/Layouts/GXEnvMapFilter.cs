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

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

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

    [FieldOffset(0xA8)]
    public uint Unk_A8;
}
