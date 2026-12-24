using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXFFX::GXFfxManager</summary>
[GameClass("GXFFX::GXFfxManager", Vtable = 0x306CD68, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct GXFfxManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x20)]
    public ulong Unk_20;
}
