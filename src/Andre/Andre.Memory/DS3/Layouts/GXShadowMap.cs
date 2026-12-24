using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>GXSR::GXShadowMap</summary>
[GameClass("GXSR::GXShadowMap", Vtable = 0x3D63BC8, Size = 0x130)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x130)]
public unsafe struct GXShadowMap
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x100)]
    public GXDepthStencilBuffer* GXDepthStencilBuffer;

    [FieldOffset(0x110)]
    public ulong Unk_110;

    [FieldOffset(0x118)]
    public ulong Unk_118;
}
