using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What GXSR::GXSceneContext points to at 0xC138. It has no vtable, so the game doesn't tell its name. Draws wet surfaces in the deferred renderer.</summary>
[GameClass("GXSR::GXSceneContext+C138")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x109)]
public unsafe struct GXWetRenderer
{
    [FieldOffset(0xE0)]
    [Source("function 24FABC0 makes it with entries of E0h bytes")]
    public nint ConstantBuffer;

    [FieldOffset(0xE8)]
    [Source("function 24FABC0 loads three shaders in order; the first name is GXRend_Wet")]
    public nint WetShader;

    [FieldOffset(0xF0)]
    [Source("function 24FABC0 loads three shaders in order; the second name is GXRend_Wet_Shadow")]
    public nint WetShadowShader;

    [FieldOffset(0xF8)]
    [Source("function 24FABC0 loads three shaders in order; the third name is GXRend_Wet_Shadow_Offset")]
    public nint WetShadowOffsetShader;

    [FieldOffset(0x100)]
    [Source("function 24FABC0 creates it through 23A9660")]
    public nint DepthStencilState;

    [FieldOffset(0x108)]
    [Source("function 24FABC0 sets it when everything was made, else clears it")]
    public bool IsReady;
}
