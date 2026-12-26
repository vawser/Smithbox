using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXLightBase. One light placed in the world. Point and spot lights are built on it.</summary>
[GameClass("GXSR::GXLightBase", Vtable = 0x3249228, Size = 0x190)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x190)]
public unsafe struct GXLightBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Position in the axes of 3DS Max, shown in the debug menu only.</summary>
    [FieldOffset(0x10)]
    [Source("updates 20FE40 and 210A50 store the position there after moving it through ParentMatrix; debug menu 210140 lists it as \"3DS Max:Position\"")]
    public Vector4 ShownPosition;

    /// <summary>Point the light looks at, in the axes of 3DS Max.</summary>
    [FieldOffset(0x20)]
    [Source("updates 20FE40 and 210A50 store the lit point there; debug menu 210140 lists it as \"3DS Max:TargetPos\"")]
    public Vector4 ShownTarget;

    /// <summary>Where the light comes from.</summary>
    [FieldOffset(0x30)]
    [Source("EADB80, a filter for lights of one category, compares it; 153AB0 sets it to the same name for every light of a file (123F00); 156A50 sets \"DebugGenerate[GraphicsFramework]\"")]
    public DLString Category;

    /// <summary>
    /// Kinds of scene the light is used in, one bit each; it must share a bit with the viewer, as SecondDrawMask must.<br/>
    /// Bit 7: IsInReflections. The light is also used in reflected scenes (debug menu 20DAA0 lists the mask as "DrawReflectScene"; bit 7 is the one 153AB0 sets by the light's entry)<br/>
    /// </summary>
    [FieldOffset(0x60)]
    [Source("3B9710 skips a light that shares no bit with the viewer; 153AB0 copies it from its caller and sets or clears bit 7 by a flag of the light's entry; starts with every bit but 7 (20D5F0)")]
    public uint DrawMask;
    public readonly bool IsInReflections => (DrawMask >> 7 & 1) != 0;

    /// <summary>More kinds of scene the light is used in; it must share a bit with the viewer as well.</summary>
    [FieldOffset(0x64)]
    [Source("3B9710 tests it like DrawMask; 153AB0 copies it together with DrawMask; starts at 1")]
    public uint SecondDrawMask;

    /// <summary>Red, green and blue, and the brightness as the fourth number.</summary>
    [FieldOffset(0x70)]
    [Source("debug menu 20DAA0 lists it as \"DiffuseColor\"; 388130 squares the first three numbers and multiplies them by the fourth")]
    public Vector4 DiffuseColour;

    /// <summary>Colour of the highlight, and its brightness as the fourth number.</summary>
    [FieldOffset(0x80)]
    [Source("debug menu 20DAA0 lists it as \"SpecularColor\"; 388130 squares the first three numbers and multiplies them by the fourth")]
    public Vector4 SpecularColour;

    /// <summary>Radius of the light source itself. Must not be 0.</summary>
    [FieldOffset(0x90)]
    [Source("debug menu 20DAA0 lists it as \"SrcRadius\"; starts at 1; 388218 and 389455 hand 1 divided by it to the drawing")]
    public float SourceRadius;

    /// <summary>How dark the shadow of the light is; 0 for no shadow.</summary>
    [FieldOffset(0x94)]
    [Source("debug menu 20DAA0 lists it as \"ShadowIntensity\"; starts at 1; 38850E hands it to the drawing, which leaves the shadow out when it is not above 0")]
    public float ShadowIntensity;

    [FieldOffset(0x98)]
    [Source("debug menu 20DAA0 lists it as \"Translucency Intensity\"; starts at 1; 388468 and 3895CC hand it to the drawing")]
    public float TranslucencyIntensity;

    [FieldOffset(0x9C)]
    [Source("debug menu 20DAA0 lists it as \"Translucency Power\"; starts at 1; 388474 and 3895D8 hand it to the drawing")]
    public float TranslucencyPower;

    /// <summary>Which irradiance volumes use the light. The volumes ask with every bit set, so only 0 leaves the light out.</summary>
    [FieldOffset(0xA0)]
    [Source("1539E0 passes every light with a common bit to the irradiance volumes, but asks with all bits set (2E0D70); only the constructor writes it, with 1")]
    public uint VolumeMask;

    /// <summary>Weight of the light against others; its size and distance count as well.</summary>
    [FieldOffset(0xA4)]
    [Source("debug menu 20DAA0 lists it as \"Priority\"; starts at 100; 3884CB multiplies it by the diameter of the light and divides by its distance from the camera, at least 0.1")]
    public int Priority;

    /// <summary>1 point light, 2 spot light.</summary>
    [FieldOffset(0xA8)]
    [Source("constructor argument: 20FD20 of the point light gives 1, 210700 of the spot light gives 2")]
    public int LightType;

    /// <summary>How the highlight is worked out: Blinn or Phong.</summary>
    [FieldOffset(0xAC)]
    [Source("debug menu 20DAA0 lists it as \"Shading\" with Blinn and Phong; 388130 compares it with 1")]
    public int ShadingType;

    [FieldOffset(0xB0)]
    [Source("debug menu 20DAA0 lists it as \"Enable\"; 1539E0 skips a light without it")]
    public bool IsEnabled;

    /// <summary>The light casts shadows.</summary>
    [FieldOffset(0xB1)]
    [Source("debug menu 20DAA0 lists it as \"Shadow\"; 38851E checks it together with ShadowIntensity")]
    public bool CastsShadow;

    /// <summary>The shadow map is kept instead of being drawn again each frame.</summary>
    [FieldOffset(0xB2)]
    [Source("debug menu 20DAA0 lists it as \"Shadow Cache\"; 388546 copies it and 388750 passes it on when it asks for the shadow map")]
    public bool UsesShadowCache;

    [FieldOffset(0xB3)]
    [Source("debug menu 20DAA0 lists it as \"Bake Shadow\"; 2E1BA0 picks another shader with it when it draws the light into an irradiance volume")]
    public bool HasBakedShadow;

    /// <summary>The other side of the faces is drawn into the shadow map.</summary>
    [FieldOffset(0xB4)]
    [Source("debug menu 20DAA0 lists it as \"Shadow CullFlip\"; starts at 1; 388553 copies it and 388750 passes it on when it asks for the shadow map")]
    public bool ShadowCullFlip;

    [FieldOffset(0xB8)]
    [Source("debug menu 20DAA0 lists it as \"Shadow DepthBias\"; starts at 2; 38855D copies it and 388750 passes it on when it asks for the shadow map")]
    public int ShadowDepthBias;

    /// <summary>Distance up to which the light is drawn; 0 for automatic.</summary>
    [FieldOffset(0xBC)]
    [Source("debug menu 20DAA0 lists it as \"ViewDist\"; 20D9C0 fades the light out there and uses a distance worked out from its size when it is 0")]
    public float ViewDistance;

    [FieldOffset(0xD0)]
    [Source("153190 gives every light the next number; 1563B0 finds a light by it")]
    public int LightNumber;

    /// <summary>Frame in which the light was last inside the view.</summary>
    [FieldOffset(0xD8)]
    [Source("visibility tests 210010 and 210E00 copy the frame counter when the light passes")]
    public nint LastVisibleFrame;

    /// <summary>Its direct light is part of the irradiance volumes.</summary>
    [FieldOffset(0xE0)]
    [Source("debug menu 20DAA0 lists it as \"Irradiance Volume Direct Light\"; 153190 picks the list of the manager by it")]
    public bool IsVolumeDirectLight;

    /// <summary>Its bounced light is part of the irradiance volumes.</summary>
    [FieldOffset(0xE1)]
    [Source("debug menu 20DAA0 lists it as \"Irradiance Volume Indirect Light\"; 2E1BA0 leaves the light out of the indirect pass without it")]
    public bool IsVolumeIndirectLight;

    /// <summary>Factor on the light's colour for its direct light in the irradiance volumes.</summary>
    [FieldOffset(0xE4)]
    [Source("debug menu 20DAA0 lists it as \"Irradiance Volume Direct Scale\"; starts at 1; 2E1F23 multiplies the colour by it in the direct pass")]
    public float VolumeDirectScale;

    /// <summary>Factor on the light's colour for its bounced light in the irradiance volumes.</summary>
    [FieldOffset(0xE8)]
    [Source("debug menu 20DAA0 lists it as \"Irradiance Volume Indirect Scale\"; starts at 1; 2E1F2F multiplies the colour by it in the indirect pass")]
    public float VolumeIndirectScale;

    /// <summary>Seconds of the running fade; below 0 while fading out, 0 when there is none.</summary>
    [FieldOffset(0xEC)]
    [Source("20D8F0 divides FadeTimer by it; 153190 stores the time for fading in, 153360 stores it with a minus sign for fading out")]
    public float FadeDuration;

    /// <summary>Seconds since the fade began.</summary>
    [FieldOffset(0xF0)]
    [Source("20D8F0 adds the frame time to it")]
    public float FadeTimer;

    /// <summary>Brightness from the fade, 0 to 1.</summary>
    [FieldOffset(0xF4)]
    [Source("20D8F0 works it out from FadeTimer and FadeDuration")]
    public float FadeFactor;

    /// <summary>How much the light shows in fog.</summary>
    [FieldOffset(0xF8)]
    [Source("debug menu 20DAA0 lists it as \"ScatteringScale\"; starts at 1; 3883B1 multiplies the colour by it when the light is drawn for the fog")]
    public float ScatteringScale;

    /// <summary>How much the blinking also changes the light in fog: 0 not at all, 1 fully.</summary>
    [FieldOffset(0xFC)]
    [Source("debug menu 20DAA0 lists it as \"ScatteringBlinkInfluence\"; 3883A5 weakens the blinking by it when the light is drawn for the fog")]
    public float ScatteringBlinkInfluence;

    [FieldOffset(0x100)]
    [Source("debug menu 20DAA0 lists it as \"EnableOverrideScatteringG\"; 3881BB uses ScatteringG only with it and -1 otherwise")]
    public bool OverridesScatteringG;

    /// <summary>Direction in which fog scatters this light, used when OverridesScatteringG is set.</summary>
    [FieldOffset(0x104)]
    [Source("debug menu 20DAA0 lists it as \"OverrideScatteringG\"; starts at 0.2; 3881C4 hands it to the drawing")]
    public float ScatteringG;

    /// <summary>How much the light is kept from changing with the exposure of the picture.</summary>
    [FieldOffset(0x108)]
    [Source("debug menu 20DAA0 lists it as \"AntiExposureRate\"; 3883F1 multiplies the colour by 2 to the power of minus this times the exposure")]
    public float AntiExposureRate;

    /// <summary>Effects and maps no longer move the light.</summary>
    [FieldOffset(0x10C)]
    [Source("debug menu 20DAA0 lists it as \"Ignore setup from outside(Pos)\"; 477EE0 does not move the light when it is set")]
    public bool KeepsPosition;

    /// <summary>Effects and maps no longer change the other values.</summary>
    [FieldOffset(0x10D)]
    [Source("debug menu 20DAA0 lists it as \"Ignore setup from outside(Other)\"; 210F20 leaves when it is set")]
    public bool KeepsOtherValues;

    /// <summary>Only shown in the debug menu; nothing uses it.</summary>
    [FieldOffset(0x10E)]
    [Source("debug menu 20DAA0 lists it as \"Dbg Draw Axis\"; a search for the offset finds no reader")]
    public bool DrawsDebugAxes;

    /// <summary>Name of the light.</summary>
    [FieldOffset(0x110)]
    [Source("153AB0 sets it from the light's entry (123F00); 477440 sets \"FXPointLight #\" and a number")]
    public DLString Name;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; tested for 0.</summary>
    [FieldOffset(0x140)]
    public ulong Unk_140;

    /// <summary>Place of the map part the light came with.</summary>
    [FieldOffset(0x150)]
    [Source("153AB0 stores the place of the light's file there; 20FE40 passes its inverse on to get ShownPosition")]
    public Matrix4x4 ParentMatrix;
}
