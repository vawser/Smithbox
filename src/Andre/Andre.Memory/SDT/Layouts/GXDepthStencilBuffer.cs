using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXBS::GXDepthStencilBuffer</summary>
[GameClass("GXBS::GXDepthStencilBuffer", Vtable = 0x3248BD8, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct GXDepthStencilBuffer
{
    [FieldOffset(0x0)] public GXTexture2D Base;
    [FieldOffset(0x70)] public ulong Unk_70;
}
