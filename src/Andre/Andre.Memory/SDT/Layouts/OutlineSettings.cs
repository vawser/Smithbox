using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What GXBS::GXOutlineFilter points to at 0xB8. It has no vtable, so the game doesn't tell its name. How the outlines look, as the debug menu shows it.</summary>
[GameClass("GXBS::GXOutlineFilter+B8", Size = 0x44)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x44)]
public unsafe struct OutlineSettings
{
    [FieldOffset(0x0)]
    [Source("label \"TempAA Stabilize\" in 264630")]
    public bool StabilizesTempAA;

    /// <summary>How soft the outline is.</summary>
    [FieldOffset(0x4)]
    [Source("label \"BlurSigma\" in 264630; starts at 1")]
    public float BlurSigma;

    /// <summary>Side of the edge that is drawn, and how it is blurred.</summary>
    [FieldOffset(0x8)]
    [Source("label \"Mode\" in 264630 with \"GaussOutside\", \"GaussInside\", \"BoxOutside\", \"BoxInside\"")]
    public int Mode;

    [FieldOffset(0xC)]
    [Source("label \"DrawSceneDirect\" in 264630")]
    public bool DrawsSceneDirect;

    [FieldOffset(0xD)]
    [Source("label \"InversedExposure\" in 264630")]
    public bool InvertsExposure;

    /// <summary>Colour of outline kind 0, one byte each for red, green, blue and alpha.</summary>
    [FieldOffset(0x10)]
    [Source("label \"OutlineColor[%d]\" in 264630, four of 8 bytes; starts red")]
    public uint OutlineColor0;

    /// <summary>Colour of outline kind 1.</summary>
    [FieldOffset(0x18)]
    [Source("label \"OutlineColor[%d]\" in 264630; starts green")]
    public uint OutlineColor1;

    /// <summary>Colour of outline kind 2.</summary>
    [FieldOffset(0x20)]
    [Source("label \"OutlineColor[%d]\" in 264630; starts blue")]
    public uint OutlineColor2;

    /// <summary>Colour of outline kind 3.</summary>
    [FieldOffset(0x28)]
    [Source("label \"OutlineColor[%d]\" in 264630; starts yellow")]
    public uint OutlineColor3;

    [FieldOffset(0x30)]
    [Source("label \"BlendModeRate[%d]\" in 264630, four floats")]
    public fixed float BlendModeRates[4];
}
