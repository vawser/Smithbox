using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What GXSR::GXRenderingSystem points to at 0x40. It has no vtable, so the game doesn't tell its name. Draws the scene into the six faces of a cube map, one face per step, then filters it for diffuse and specular light.</summary>
[GameClass("GXSR::GXRenderingSystem+40", Size = 0x19690)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x19690)]
public unsafe struct GXEnvironmentMapCapture
{
    /// <summary>Scene context the cube faces are drawn with.</summary>
    [FieldOffset(0x0)]
    [Source("constructor 1C882F0 runs the scene context constructor on the start of the capture")]
    public GXSceneContext FaceContext;

    /// <summary>Cube map as drawn, before filtering.</summary>
    [FieldOffset(0xCA80)]
    [Source("faces are drawn into it")]
    public GXTextureCube* CapturedCube;

    /// <summary>Cube the filters work from, so that capturing can go on.</summary>
    [FieldOffset(0xCA88)]
    [Source("CapturedCube is copied into it once all faces are drawn; both filters read it")]
    public GXTextureCube* WorkingCube;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xCA90)]
    public uint Unk_CA90;

    /// <summary>How far the capture is.</summary>
    [FieldOffset(0xCA94)]
    [Source("function 1C888B0 does nothing at 4 and sets 2 when it begins a face")]
    public int CaptureState;

    [FieldOffset(0xCAC8)]
    [Source("the capture runs even when none is requested")]
    public bool IsForced;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xCAC9)]
    public byte Unk_CAC9;

    [FieldOffset(0xCAF0)]
    public byte Unk_CAF0;

    /// <summary>Not named yet. Seen: passed as r9 to 1C86D20; set to argument rdx.</summary>
    [FieldOffset(0xCAF1)]
    public byte Unk_CAF1;

    /// <summary>Face being drawn (0-5).</summary>
    [FieldOffset(0xCAF4)]
    [Source("cube face the camera is turned to")]
    public int FaceIndex;

    /// <summary>Not named yet. Seen: returned by 1C88720; passed as xmm0 to 1C88BE0; asked for through 1C88720 by 1C34970.</summary>
    [FieldOffset(0xCB38)]
    public byte Unk_CB38;

    [FieldOffset(0xCB41)]
    [Source("function 1C88610 does not run the diffuse filter when set")]
    public bool SkipDiffuseFilter;

    /// <summary>Filtered cube map for diffuse light.</summary>
    [FieldOffset(0xCB48)]
    [Source("result of the 8 pixel filter")]
    public GXTextureCube* DiffuseCube;

    [FieldOffset(0xCB58)]
    [Source("made with the diffuse size, samples and mip count")]
    public GXEnvMapFilter* DiffuseFilter;

    /// <summary>The captured cube lights the scene.</summary>
    [FieldOffset(0xCB90)]
    [Source("getter 1C88730; 1C34970 takes the cube from 1C88AD0 instead of the scene's own when it is set")]
    public bool UsesSpecularCube;

    [FieldOffset(0xCB99)]
    [Source("function 1C88610 does not run the specular filter when set")]
    public bool SkipSpecularFilter;

    /// <summary>Filtered cube map for specular light.</summary>
    [FieldOffset(0xCBA0)]
    [Source("result of the 128 pixel filter with 7 mips")]
    public GXTextureCube* SpecularCube;

    [FieldOffset(0xCBB0)]
    [Source("made with the specular size, samples and mip count")]
    public GXEnvMapFilter* SpecularFilter;

    /// <summary>Width of a diffuse cube face in pixels.</summary>
    [FieldOffset(0xCBC0)]
    [Source("constructor 1C882F0 sets 8")]
    public int DiffuseSize;

    /// <summary>Samples taken for each pixel of the diffuse cube.</summary>
    [FieldOffset(0xCBC4)]
    [Source("constructor 1C882F0 sets 9192")]
    public int DiffuseSampleCount;

    [FieldOffset(0xCBC8)]
    [Source("constructor 1C882F0 sets 1")]
    public int DiffuseMipCount;

    /// <summary>Width of a specular cube face in pixels.</summary>
    [FieldOffset(0xCBD4)]
    [Source("constructor 1C882F0 sets 128")]
    public int SpecularSize;

    /// <summary>Samples taken for each pixel of the specular cube.</summary>
    [FieldOffset(0xCBD8)]
    [Source("constructor 1C882F0 sets 1024")]
    public int SpecularSampleCount;

    [FieldOffset(0xCBDC)]
    [Source("constructor 1C882F0 sets 7")]
    public int SpecularMipCount;

    /// <summary>Not named yet. Seen: compared with 2.</summary>
    [FieldOffset(0xCBF0)]
    public uint Unk_CBF0;

    /// <summary>Second scene context, beside the one at the start.</summary>
    [FieldOffset(0xCC00)]
    [Source("constructor 1C882F0 runs the scene context constructor a second time and writes the next member at 19680; function 1C88BD0 returns its address")]
    public GXSceneContext SecondContext;
}
