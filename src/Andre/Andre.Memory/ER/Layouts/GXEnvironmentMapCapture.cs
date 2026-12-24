using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What GXSR::GXRenderingSystem points to at 0x139D0. It has no vtable, so the game doesn't tell its name. Draws the scene into the six faces of a cube map, one face per step, then filters it for diffuse and specular light.</summary>
[GameClass("GXSR::GXRenderingSystem+139D0", Size = 0x18AE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18AE0)]
public unsafe struct GXEnvironmentMapCapture
{
    [FieldOffset(0x0)]
    [Source("scene context the faces are drawn with")]
    public GXSceneContext FaceContext;

    /// <summary>Cube map as drawn, before filtering.</summary>
    [FieldOffset(0xC4B0)]
    [Source("faces are drawn into it")]
    public GXTextureCube* CapturedCube;

    /// <summary>Cube the filters work from, so that capturing can go on.</summary>
    [FieldOffset(0xC4B8)]
    [Source("CapturedCube is copied into it once all faces are drawn; both filters read it")]
    public GXTextureCube* WorkingCube;

    [FieldOffset(0xC4C0)]
    public uint Unk_C4C0;

    /// <summary>2 and 3 while the last picture is being filtered, 4 stopped.</summary>
    [FieldOffset(0xC4C4)]
    [Source("set to 2 once all faces are drawn and copied; while it is 2 or 3 no new copy is made, at 4 the capture stops")]
    public int CaptureState;

    [FieldOffset(0xC4C8)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1;

    [FieldOffset(0xC4F8)]
    [Source("the capture runs even when none is requested")]
    public bool IsForced;

    [FieldOffset(0xC4F9)]
    public byte Unk_C4F9;

    [FieldOffset(0xC500)]
    public ulong Unk_C500;

    [FieldOffset(0xC508)]
    public ulong Unk_C508;

    [FieldOffset(0xC510)]
    public ulong Unk_C510;

    [FieldOffset(0xC518)]
    public ulong Unk_C518;

    [FieldOffset(0xC520)]
    public byte Unk_C520;

    [FieldOffset(0xC521)]
    public byte Unk_C521;

    [FieldOffset(0xC523)]
    public byte Unk_C523;

    /// <summary>Face being drawn (0-5).</summary>
    [FieldOffset(0xC524)]
    [Source("cube face the camera is turned to")]
    public int FaceIndex;

    [FieldOffset(0xC530)]
    public uint Unk_C530;

    [FieldOffset(0xC538)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_C538;

    [FieldOffset(0xC571)]
    [Source("the diffuse filter is not run when set")]
    public bool SkipDiffuseFilter;

    /// <summary>Filtered cube map for diffuse light.</summary>
    [FieldOffset(0xC578)]
    [Source("result of the 8 pixel filter")]
    public GXTextureCube* DiffuseCube;

    [FieldOffset(0xC588)]
    [Source("made with the diffuse size, samples and mip count")]
    public GXEnvMapFilter* DiffuseFilter;

    [FieldOffset(0xC590)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_C590;

    [FieldOffset(0xC5C0)]
    public byte Unk_C5C0;

    [FieldOffset(0xC5C9)]
    [Source("the specular filter is not run when set")]
    public bool SkipSpecularFilter;

    /// <summary>Filtered cube map for specular light.</summary>
    [FieldOffset(0xC5D0)]
    [Source("result of the 128 pixel filter with 7 mips")]
    public GXTextureCube* SpecularCube;

    [FieldOffset(0xC5E0)]
    [Source("made with the specular size, samples and mip count")]
    public GXEnvMapFilter* SpecularFilter;

    /// <summary>Width of a diffuse cube face in pixels.</summary>
    [FieldOffset(0xC5EC)]
    [Source("starts at 8, size of the diffuse cube")]
    public int DiffuseSize;

    [FieldOffset(0xC5F0)]
    [Source("given to the diffuse filter")]
    public int DiffuseSampleCount;

    [FieldOffset(0xC5F4)]
    [Source("starts at 1, mip count of the diffuse cube")]
    public int DiffuseMipCount;

    /// <summary>Width of a specular cube face in pixels.</summary>
    [FieldOffset(0xC5FC)]
    [Source("starts at 128, size of the specular cube")]
    public int SpecularSize;

    [FieldOffset(0xC600)]
    [Source("starts at 1024, given to the specular filter")]
    public int SpecularSampleCount;

    [FieldOffset(0xC604)]
    [Source("starts at 7, mip count of the specular cube")]
    public int SpecularMipCount;

    [FieldOffset(0xC60C)]
    public float Unk_C60C;

    [FieldOffset(0xC620)]
    [Source("second scene context constructed in place")]
    public GXSceneContext SecondContext;

    [FieldOffset(0x18AD0)]
    public ulong Unk_18AD0;
}
