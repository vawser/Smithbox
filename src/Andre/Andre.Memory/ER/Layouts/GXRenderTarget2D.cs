using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXBS::GXRenderTarget2D</summary>
[GameClass("GXBS::GXRenderTarget2D", Vtable = 0x2F0AE60, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct GXRenderTarget2D
{
    [FieldOffset(0x0)] public GXTexture2D Base;
    [FieldOffset(0x70)] public ulong Unk_70;
    [FieldOffset(0x78)] public ulong Unk_78;
}
