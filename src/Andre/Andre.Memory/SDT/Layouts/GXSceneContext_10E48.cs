using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What GXSR::GXSceneContext points to at 0x10E48. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("GXSR::GXSceneContext+10E48")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x148)]
public unsafe struct GXSceneContext_10E48
{
    [FieldOffset(0x8)]
    public byte Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x6D)]
    public byte Unk_6D;

    [FieldOffset(0x88)]
    public float Unk_88;

    [FieldOffset(0x90)]
    public GXDepthStencilBuffer GXDepthStencilBuffer;

    [FieldOffset(0x130)]
    public ulong Unk_130;

    [FieldOffset(0x138)]
    public ulong Unk_138;

    [FieldOffset(0x140)]
    public GXTextureBase* GXTextureBase;
}
