using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What GXSR::GXSceneContext points to at 0xC0C0. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("GXSR::GXSceneContext+C0C0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1BC)]
public unsafe struct GXSceneContext_C0C0
{
    [FieldOffset(0x10)] public GXTexture2D* GXTexture2D;
    [FieldOffset(0x18)] public GXTexture2D* GXTexture2D_18;
    [FieldOffset(0x20)] public GXTexture2D* GXTexture2D_20;
    [FieldOffset(0x28)] public GXTexture2D* GXTexture2D_28;
    [FieldOffset(0x30)] public GXTexture2D* GXTexture2D_30;
    [FieldOffset(0x40)] public GXTexture2D* GXTexture2D_40;
    [FieldOffset(0x1B8)] public float Unk_1B8;
}
