using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What GXSR::GXSceneContext points to at 0x10FD0. It has no vtable, so the game doesn't tell its name. Draws wet surfaces in the deferred renderer.</summary>
[GameClass("GXSR::GXSceneContext+10FD0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct GXWetRenderer
{
    /// <summary>Colour of wet surfaces.</summary>
    [FieldOffset(0x80)]
    [Source("panel 28D180 lists it; 15BA10 fills it from the blended wetness GPARAM values unless KeepsSettings is set")]
    public Vector4 OverrideAlbedo;

    /// <summary>Shininess of wet surfaces.</summary>
    [FieldOffset(0x90)]
    [Source("panel 28D180 lists it; 15BA10 fills it like OverrideAlbedo; starts at 1")]
    public float OverrideShininess;

    /// <summary>Rate that belongs to OverrideAlbedo.</summary>
    [FieldOffset(0x94)]
    [Source("panel 28D180 lists it; 15BA10 fills it like OverrideAlbedo; 28CA10 multiplies it by DebugWetRate")]
    public float AlbedoRate;

    /// <summary>Rate that belongs to OverrideShininess.</summary>
    [FieldOffset(0x98)]
    [Source("panel 28D180 lists it; 15BA10 fills it like OverrideAlbedo; 28CA10 multiplies it by DebugWetRate")]
    public float ShininessRate;

    [FieldOffset(0xA0)]
    [Source("28C7E0 makes it with entries of A0h bytes")]
    public nint ConstantBuffer;

    [FieldOffset(0xA8)]
    [Source("28C7E0 loads GXRend_Wet")]
    public nint WetShader;

    /// <summary>Leaves out surfaces without shininess.</summary>
    [FieldOffset(0xB0)]
    [Source("28C7E0 loads GXRend_Wet_IgnoreShininessZero")]
    public nint WetNoShininessShader;

    [FieldOffset(0xB8)]
    [Source("28C7E0 loads GXRend_Wet_Shadow")]
    public nint WetShadowShader;

    /// <summary>As WetShadowShader, but leaves out surfaces without shininess.</summary>
    [FieldOffset(0xC0)]
    [Source("28C7E0 loads GXRend_Wet_Shadow_IgnoreShininessZero")]
    public nint WetShadowNoShininessShader;

    [FieldOffset(0xC8)]
    [Source("28C7E0 creates it, 28C950 releases it")]
    public nint DepthStencilState;

    [FieldOffset(0xD0)]
    [Source("28C7E0 sets it at the end; 28C950 clears it")]
    public bool IsReady;

    /// <summary>The values here stay as they are.</summary>
    [FieldOffset(0xD1)]
    [Source("panel 28D180 lists it as \"Ignore From Outside\"; 15BA10 does not copy the GPARAM values while it is set")]
    public bool KeepsSettings;

    /// <summary>Surfaces without shininess are left out.</summary>
    [FieldOffset(0xD2)]
    [Source("panel 28D180 lists it as \"Ignore Shininess Zero\"; 28CA10 then picks WetNoShininessShader or WetShadowNoShininessShader; starts at 1")]
    public bool IgnoresZeroShininess;

    /// <summary>The shadow map taken from above is used.</summary>
    [FieldOffset(0xD3)]
    [Source("panel 28D180 lists it as \"Use Above Shadow\"; 28CA10 then binds a shadow map of the above shadow manager and picks WetShadowShader or WetShadowNoShininessShader; starts at 1")]
    public bool UsesAboveShadow;

    /// <summary>Which shadow map from above is used.</summary>
    [FieldOffset(0xD4)]
    [Source("28CA10 picks the entry of the above shadow manager with it; starts at 1")]
    public int AboveShadowIndex;

    [FieldOffset(0xD8)]
    [Source("panel 28D180 lists it as \"Use Stencil Mask(Deferred Decal)\"; 28CA10 then sets DepthStencilState")]
    public bool UsesStencilMask;

    [FieldOffset(0xDC)]
    [Source("panel 28D180 lists it as \"[Dbg]Wet Rate\"; 28CA10 multiplies AlbedoRate and ShininessRate by it; starts at 1")]
    public float DebugWetRate;
}
