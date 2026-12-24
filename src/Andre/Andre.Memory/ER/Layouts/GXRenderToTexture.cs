using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXBS::GXRenderToTexture</summary>
[GameClass("GXBS::GXRenderToTexture", Vtable = 0x2F29CB0, Size = 0x68)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct GXRenderToTexture
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x18)] public GXRenderTarget2D* GXRenderTarget2D;
    [FieldOffset(0x20)] public GXDepthStencilBuffer* GXDepthStencilBuffer;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x40)] public ulong Unk_40;
}
