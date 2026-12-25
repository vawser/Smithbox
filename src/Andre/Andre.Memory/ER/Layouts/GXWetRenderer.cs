using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What GXSR::GXSceneContext points to at 0xC0B0. It has no vtable, so the game doesn't tell its name. Draws wet surfaces in the deferred renderer.</summary>
[GameClass("GXSR::GXSceneContext+C0B0", Size = 0x120)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x120)]
public unsafe struct GXWetRenderer
{
    [FieldOffset(0xE0)]
    [Source("1B516C0 makes it with entries of E0h bytes")]
    public nint ConstantBuffer;

    [FieldOffset(0xE8)]
    [Source("1B516C0 loads GXRend_Wet")]
    public nint WetShader;

    [FieldOffset(0xF0)]
    [Source("1B516C0 loads GXRend_Wet_Shadow")]
    public nint WetShadowShader;

    [FieldOffset(0xF8)]
    [Source("1B516C0 loads GXRend_Wet_Shadow_Offset")]
    public nint WetShadowOffsetShader;

    [FieldOffset(0x100)]
    [Source("1B516C0 creates it through 19F24D0")]
    public nint DepthStencilState;

    [FieldOffset(0x108)]
    [Source("1B516C0 sets it when everything was made, else clears it")]
    public bool IsReady;
}
