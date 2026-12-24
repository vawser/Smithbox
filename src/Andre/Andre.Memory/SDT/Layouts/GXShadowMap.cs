using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXShadowMap</summary>
[GameClass("GXSR::GXShadowMap", Vtable = 0x32633D8, Size = 0x140)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x140)]
public unsafe struct GXShadowMap
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x110)]
    public GXDepthStencilBuffer* GXDepthStencilBuffer;

    [FieldOffset(0x120)]
    public ulong Unk_120;

    [FieldOffset(0x128)]
    public ulong Unk_128;
}
