using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXShadowMap</summary>
[GameClass("GXSR::GXShadowMap", Vtable = 0x30588E8, Size = 0x150)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x150)]
public unsafe struct GXShadowMap
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x120)] public GXDepthStencilBuffer* GXDepthStencilBuffer;
    [FieldOffset(0x130)] public ulong Unk_130;
    [FieldOffset(0x140)] public ulong Unk_140;
}
