using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXBS::GXDepthStencilBuffer</summary>
[GameClass("GXBS::GXDepthStencilBuffer", Vtable = 0x2F275C0, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct GXDepthStencilBuffer
{
    [FieldOffset(0x0)] public GXTexture2D Base;
    [FieldOffset(0x70)] public ulong Unk_70;
    [FieldOffset(0x78)] public ulong Unk_78;
    [FieldOffset(0x9C)] public byte Unk_9C;
}
