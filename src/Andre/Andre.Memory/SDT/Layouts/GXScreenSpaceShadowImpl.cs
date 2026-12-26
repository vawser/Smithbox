using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXScreenSpaceShadowImpl</summary>
[GameClass("GXSR::GXScreenSpaceShadowImpl", Vtable = 0x3251280, Size = 0x170)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x170)]
public unsafe struct GXScreenSpaceShadowImpl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded GXSR::GXFlverShaderReloadListener, whose own fields aren't traced</summary>
    [FieldOffset(0x8)]
    public nint GXFlverShaderReloadListener;

    [FieldOffset(0x10)]
    [Source("27D4F0 makes it with 210h bytes; 27E310 fills it for the shadow shaders")]
    public nint ConstantBuffer;

    [FieldOffset(0x20)]
    [Source("27D4F0 makes it with 100h bytes; 27F240 fills it for the blur")]
    public nint BlurConstantBuffer;

    [FieldOffset(0x30)]
    [Source("27F000 loads \"GXScreenSpaceShadow\"")]
    public nint VertexShader;

    [FieldOffset(0x38)]
    [Source("27F000 loads \"GXScreenSpaceShadow_PCF4\"")]
    public nint Pcf4PixelShader;

    [FieldOffset(0x40)]
    [Source("27F000 loads \"GXScreenSpaceShadow_PCF9\"")]
    public nint Pcf9PixelShader;

    /// <summary>Four shadow samples per pixel, with cascades.</summary>
    [FieldOffset(0x48)]
    [Source("27F000 loads \"GXScreenSpaceCascadedShadow_PCF4\", first of six names at 321CD30")]
    public nint CascadedPcf4PixelShader;

    /// <summary>Nine shadow samples per pixel, with cascades.</summary>
    [FieldOffset(0x50)]
    [Source("27F000 loads \"GXScreenSpaceCascadedShadow_PCF9\"")]
    public nint CascadedPcf9PixelShader;

    /// <summary>Soft shadows with cascades.</summary>
    [FieldOffset(0x58)]
    [Source("27F000 loads \"GXScreenSpaceCascadedShadow_Soft\"")]
    public nint CascadedSoftPixelShader;

    /// <summary>Four samples, with a fade from the old to the new shadow map.</summary>
    [FieldOffset(0x60)]
    [Source("27F000 loads \"GXScreenSpaceCascadedShadow_PCF4_Fade\"")]
    public nint Pcf4FadePixelShader;

    [FieldOffset(0x68)]
    [Source("27F000 loads \"GXScreenSpaceCascadedShadow_PCF9_Fade\"")]
    public nint Pcf9FadePixelShader;

    [FieldOffset(0x70)]
    [Source("27F000 loads \"GXScreenSpaceCascadedShadow_Soft_Fade\"")]
    public nint SoftFadePixelShader;

    [FieldOffset(0x78)]
    [Source("27F000 loads \"GXScreenSpaceShadow_Blur\"")]
    public nint BlurPixelShader;

    [FieldOffset(0x80)]
    [Source("27F000 makes it from VertexShader; 27D800 releases it")]
    public nint InputLayout;

    /// <summary>Depth and stencil settings of the shadow passes.</summary>
    [FieldOffset(0x88)]
    [Source("27D4F0 creates five; 27F880 binds them")]
    public fixed ulong DepthStencilStates[5];

    [FieldOffset(0xB0)]
    [Source("27D9F0 sets it after storing the camera and reprojects only when it is set")]
    public bool HasLastCamera;

    /// <summary>Projection of the last frame's camera.</summary>
    [FieldOffset(0xC0)]
    [Source("27D9F0 stores the camera's projection at the end and reprojects with the old one")]
    public Matrix4x4 LastProjectionMatrix;

    /// <summary>View of the last frame's camera.</summary>
    [FieldOffset(0x100)]
    [Source("27D9F0 stores the camera's view at the end; 27FB00 moves it when the world origin shifts")]
    public Matrix4x4 LastViewMatrix;

    /// <summary>The shadows of the last frame were kept.</summary>
    [FieldOffset(0x140)]
    [Source("27E310 sets it after copying the finished shadows into LastShadowTexture; 27D9F0 only fades when it is set")]
    public bool HasLastShadow;

    /// <summary>Seconds left of the fade from the old to the new shadow map, one per cascade.</summary>
    [FieldOffset(0x144)]
    [Source("27D9F0 counts it down every frame and starts it again when the cascade's version changes")]
    public fixed float CascadeFadeTimes[4];

    /// <summary>RedrawCount of the map each cascade showed last; a new number starts the fade.</summary>
    [FieldOffset(0x154)]
    [Source("27D9F0 compares it with RedrawCount of the cascade's kept map and stores that")]
    public fixed uint CascadeVersions[4];

    /// <summary>One bit per cascade: that cascade fades to a new shadow map instead of switching at once.</summary>
    [FieldOffset(0x164)]
    [Source("27D9F0 tests one bit per cascade; the constructor sets 0Fh")]
    public uint FadingCascades;
}
