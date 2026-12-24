using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>GXFFX::GXFfxGraphicsResourceManager</summary>
[GameClass("GXFFX::GXFfxGraphicsResourceManager", Vtable = 0x3D66198, Size = 0x198)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x198)]
public unsafe struct GXFfxGraphicsResourceManager
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x128)] public ulong Unk_128;
    [FieldOffset(0x130)] public ulong Unk_130;
    [FieldOffset(0x138)] public uint Unk_138;
    [FieldOffset(0x13C)] public uint Unk_13C;
    [FieldOffset(0x140)] public uint Unk_140;
    [FieldOffset(0x144)] public uint Unk_144;
    [FieldOffset(0x148)] public uint Unk_148;
    [FieldOffset(0x14C)] public uint Unk_14C;
    [FieldOffset(0x158)] public ulong Unk_158;
    [FieldOffset(0x160)] public ulong Unk_160;
}
