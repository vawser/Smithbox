using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXFFX::GXFfxGraphicsResourceManager</summary>
[GameClass("GXFFX::GXFfxGraphicsResourceManager", Vtable = 0x306E1F8, Size = 0x198)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x198)]
public unsafe struct GXFfxGraphicsResourceManager
{
    [FieldOffset(0x0)]
    public GXFXCGGraphicsResourceManager Base;

    [FieldOffset(0x150)]
    public ulong Unk_150;

    [FieldOffset(0x158)]
    public ulong Unk_158;

    [FieldOffset(0x160)]
    public ulong Unk_160;

    [FieldOffset(0x178)]
    public ulong Unk_178;
}
