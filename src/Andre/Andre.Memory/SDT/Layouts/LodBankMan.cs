using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::LodBankManImp. Holds the parameters that set at which distance simpler models are used</summary>
[GameClass("NS_SPRJ::LodBankManImp", Vtable = 0x2B90490, Size = 0x98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct LodBankMan
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded LodParam; null while it is not there</summary>
    [FieldOffset(0x68)]
    [Source("108E010 stores the file named LodParam; 108E270 clears it when that file is unloaded")]
    public ParamResCap* LodParam;

    /// <summary>The LodPlatform settings in use; the default at 78 until the file is loaded</summary>
    [FieldOffset(0x70)]
    [Source("108E0A0 points it to the LodPlatform row for the window's display quality; F3AC20 reads two factors and 108E290 a switch from it")]
    public nint PlatformLod;

    /// <summary>Factor of the distance at which the first simpler model is used, in the default settings</summary>
    [FieldOffset(0x78)]
    [Source("108DB10 sets it to 1; the first value of a LodPlatform row (lv01_BorderDist_Scale), with which F3AC20 multiplies the first distance of a LodParam row")]
    public float DefaultLv01Scale;

    /// <summary>Factor of the distance at which the second simpler model is used, in the default settings</summary>
    [FieldOffset(0x7C)]
    [Source("108DB10 sets it to 1; the second value of a LodPlatform row (lv12_BorderDist_Scale), with which F3AC20 multiplies the second distance of a LodParam row")]
    public float DefaultLv12Scale;

    /// <summary>True to override the texture LOD setting of the LodParam rows, in the default settings</summary>
    [FieldOffset(0x80)]
    [Source("108DB10 sets it; textureLod_Overwrite of a LodPlatform row, which 108E290 returns from the settings in use to the map parts 853D40")]
    public bool DefaultTextureLodOverwrite;
}
