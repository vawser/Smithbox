using System.Runtime.InteropServices;

namespace Andre.Memory.DS2S;

/// <summary>AppFlverShaderReloadListener. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("AppFlverShaderReloadListener", Vtable = 0x10DD958)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1F30)]
public unsafe struct AppFlverShaderReloadListener
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded AppSystemMessageListener, whose own fields aren't traced</summary>
    [FieldOffset(0x8)]
    public nint AppSystemMessageListener;

    [FieldOffset(0x20)]
    public KatanaDrawScene KatanaDrawScene;

    [FieldOffset(0x1D20)]
    public GXLightManager GXLightManager;

    /// <summary>vtable of an embedded GXMotionBlurFilter, whose own fields aren't traced</summary>
    [FieldOffset(0x1F10)]
    public nint GXMotionBlurFilter;

    /// <summary>vtable of an embedded GXCubeMapBlurFilter, whose own fields aren't traced</summary>
    [FieldOffset(0x1F18)]
    public nint GXCubeMapBlurFilter;

    [FieldOffset(0x1F28)]
    public ulong Unk_1F28;
}
