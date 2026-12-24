using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What GXSR::GXSceneContext points to at 0xBF18. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("GXSR::GXSceneContext+BF18")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x148)]
public unsafe struct GXSceneContext_BF18
{
    [FieldOffset(0x8)] public byte Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public uint Unk_18;
    [FieldOffset(0x6D)] public byte Unk_6D;
    [FieldOffset(0x90)] public GXDepthStencilBuffer GXDepthStencilBuffer;
    [FieldOffset(0x130)] public ulong Unk_130;
    [FieldOffset(0x138)] public ulong Unk_138;
    [FieldOffset(0x140)] public GXRenderTarget2D* GXRenderTarget2D;
}
