using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXScreenSpaceShadowImpl</summary>
[GameClass("GXSR::GXScreenSpaceShadowImpl", Vtable = 0x304C3E8, Size = 0x180)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x180)]
public unsafe struct GXScreenSpaceShadowImpl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded GXSR::GXFlverShaderReloadListener, whose own fields aren't traced</summary>
    [FieldOffset(0x8)]
    public nint GXFlverShaderReloadListener;

    [FieldOffset(0x10)]
    [Source("1BDF060 makes it with 230h bytes; 1BE0110 fills it for the shadow shaders")]
    public nint ConstantBuffer;

    [FieldOffset(0x20)]
    [Source("1BDF060 makes it with 100h bytes; 1BE1D30 fills it for BlurPixelShader")]
    public nint BlurConstantBuffer;

    [FieldOffset(0x30)]
    [Source("1BE2480 loads \"GXScreenSpaceShadow\"")]
    public nint VertexShader;

    [FieldOffset(0x38)]
    [Source("1BE2480 loads \"GXScreenSpaceShadow_PCF4\"")]
    public nint Pcf4PixelShader;

    [FieldOffset(0x40)]
    [Source("1BE2480 loads \"GXScreenSpaceShadow_PCF9\"")]
    public nint Pcf9PixelShader;

    /// <summary>Four shadow samples per pixel, with cascades.</summary>
    [FieldOffset(0x48)]
    [Source("1BE2480 loads the first of the seven names at 304C438 here")]
    public nint CascadedPcf4PixelShader;

    /// <summary>Nine shadow samples per pixel, with cascades.</summary>
    [FieldOffset(0x50)]
    [Source("1BE2480, second name at 304C438")]
    public nint CascadedPcf9PixelShader;

    /// <summary>Soft shadows with cascades.</summary>
    [FieldOffset(0x58)]
    [Source("1BE2480, third name at 304C438")]
    public nint CascadedSoftPixelShader;

    [FieldOffset(0x60)]
    [Source("1BE2480, fourth name at 304C438")]
    public nint Pcf4FadePixelShader;

    [FieldOffset(0x68)]
    [Source("1BE2480, fifth name at 304C438")]
    public nint Pcf9FadePixelShader;

    [FieldOffset(0x70)]
    [Source("1BE2480, sixth name at 304C438")]
    public nint SoftFadePixelShader;

    /// <summary>Debug view of the cascades.</summary>
    [FieldOffset(0x78)]
    [Source("1BE2480, last name at 304C438")]
    public nint VizPixelShader;

    [FieldOffset(0x80)]
    [Source("1BE2480 loads \"GXScreenSpaceShadow_Blur\"")]
    public nint BlurPixelShader;

    [FieldOffset(0x88)]
    [Source("1BE2480 makes it with 1AD76A0")]
    public nint InputLayout;

    /// <summary>Depth and stencil settings of the shadow passes.</summary>
    [FieldOffset(0x90)]
    [Source("1BDF060 creates them through 19F24D0; 1BE0110 uses the second")]
    public fixed ulong DepthStencilStates[5];

    [FieldOffset(0xC0)]
    [Source("1BDF870 sets it after storing the camera and reprojects only when it is set")]
    public bool HasLastCamera;

    /// <summary>Projection of the last frame's camera.</summary>
    [FieldOffset(0xD0)]
    [Source("1BDF870 stores the camera's projection at the end and reprojects with the old one")]
    public Matrix4x4 LastProjectionMatrix;

    /// <summary>View of the last frame's camera.</summary>
    [FieldOffset(0x110)]
    [Source("1BDF870 stores the camera's view at the end; 1BE1B80 moves it when the world origin shifts")]
    public Matrix4x4 LastViewMatrix;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x150)]
    public byte Unk_150;

    /// <summary>Seconds left of the fade from the old to the new shadow map, one per cascade.</summary>
    [FieldOffset(0x154)]
    [Source("1BE25A0 starts one at the cascade's fade time when the cascade is drawn anew and counts it down each frame")]
    public fixed float CascadeFadeTimes[4];

    /// <summary>Number of the shadow map that each cascade showed last.</summary>
    [FieldOffset(0x164)]
    [Source("1BE25A0 compares each with the cascade's own number to see that it was drawn anew")]
    public fixed uint CascadeVersions[4];

    /// <summary>One bit for each cascade that fades between shadow maps.</summary>
    [FieldOffset(0x174)]
    [Source("1BE25A0 only fades the cascades whose bit is set; starts at 0Fh")]
    public uint CascadeFadeMask;
}
