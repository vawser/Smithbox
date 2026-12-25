using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXSR::GXScreenSpaceShadowImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXScreenSpaceShadowImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x188)]
public unsafe struct GXScreenSpaceShadowImpl
{
    [FieldOffset(0x20)]
    [Source("1DC2AB0 makes it with 100h bytes; 1DC6210 fills it for the blur in two directions")]
    public nint BlurConstantBuffer;

    [FieldOffset(0x40)]
    [Source("1DC6130 loads \"GXScreenSpaceShadow\"")]
    public nint VertexShader;

    /// <summary>Four shadow samples per pixel, with cascades.</summary>
    [FieldOffset(0x48)]
    [Source("6F02392 loads the first of the ten names at 311AD70 here")]
    public nint CascadedPcf4PixelShader;

    /// <summary>Nine shadow samples per pixel, with cascades.</summary>
    [FieldOffset(0x50)]
    [Source("6F02392, second name at 311AD70")]
    public nint CascadedPcf9PixelShader;

    /// <summary>Soft shadows with cascades.</summary>
    [FieldOffset(0x58)]
    [Source("6F02392, third name at 311AD70")]
    public nint CascadedSoftPixelShader;

    [FieldOffset(0x60)]
    [Source("6F02392, fourth name at 311AD70")]
    public nint Pcf4FadePixelShader;

    [FieldOffset(0x68)]
    [Source("6F02392, fifth name at 311AD70")]
    public nint Pcf9FadePixelShader;

    [FieldOffset(0x70)]
    [Source("6F02392, sixth name at 311AD70")]
    public nint SoftFadePixelShader;

    /// <summary>Traces short shadows through the depth image.</summary>
    [FieldOffset(0x78)]
    [Source("6F02392, seventh name at 311AD70 has SSTrace")]
    public nint ScreenTracePixelShader;

    [FieldOffset(0x80)]
    [Source("6F02392, eighth name at 311AD70")]
    public nint ScreenTraceSoftPixelShader;

    [FieldOffset(0x88)]
    [Source("6F02392, ninth name at 311AD70 is \"GXScreenSpaceShadow_Blur\"")]
    public nint BlurPixelShader;

    /// <summary>Debug view of the cascades.</summary>
    [FieldOffset(0x90)]
    [Source("6F02392, last name at 311AD70")]
    public nint VizPixelShader;

    [FieldOffset(0xA0)]
    [Source("1DC2AB0 sets it up like the other input layouts (1C4C560); 1DC6900 binds it with the shaders")]
    public nint InputLayout;

    /// <summary>Depth and stencil settings of the shadow passes.</summary>
    [FieldOffset(0xA8)]
    [Source("1DC2AB0 creates them through 1B8E6F0; 1DC6900 uses the second")]
    public fixed ulong DepthStencilStates[5];

    [FieldOffset(0xD0)]
    [Source("1DC32B0 sets it after storing the camera and reprojects only when it is set")]
    public bool HasLastCamera;

    /// <summary>Projection of the last frame's camera.</summary>
    [FieldOffset(0xE0)]
    [Source("1DC32B0 stores the camera's projection at the end and reprojects with the old one")]
    public Matrix4x4 LastProjectionMatrix;

    /// <summary>View of the last frame's camera.</summary>
    [FieldOffset(0x120)]
    [Source("1DC32B0 stores the camera's view at the end and reprojects with the old one")]
    public Matrix4x4 LastViewMatrix;

    /// <summary>Seconds left of the fade from the old to the new shadow map, one per cascade.</summary>
    [FieldOffset(0x164)]
    [Source("1DC32B0 starts one at the cascade's fade time when the cascade is drawn anew and counts it down each frame")]
    public fixed float CascadeFadeTimes[4];

    /// <summary>Number of the shadow map that each cascade showed last.</summary>
    [FieldOffset(0x174)]
    [Source("1DC32B0 compares each with the cascade's own number to see that it was drawn anew")]
    public fixed uint CascadeVersions[4];

    /// <summary>One bit for each cascade that fades between shadow maps.</summary>
    [FieldOffset(0x184)]
    [Source("1DC3020 shows its bits as \"Cascade 0 Fade Enable\" to 3; 1DC32B0 only fades the cascades whose bit is set")]
    public uint CascadeFadeMask;
}
