using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What GXSR::GXSceneContext points to at 0xBF48. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("GXSR::GXSceneContext+BF48")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct GXSceneContext_BF48
{
    [FieldOffset(0x18)]
    public GXRenderTarget2D* GXRenderTarget2D;

    [FieldOffset(0x20)]
    public GXRenderTarget2D* GXRenderTarget2D_20;
}
