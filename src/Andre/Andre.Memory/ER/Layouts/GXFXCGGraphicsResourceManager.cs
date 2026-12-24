using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXFXCG::GXFXCGGraphicsResourceManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXFXCG::GXFXCGGraphicsResourceManager", Vtable = 0x3071118)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x148)]
public unsafe struct GXFXCGGraphicsResourceManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x130)]
    public ulong Unk_130;

    [FieldOffset(0x138)]
    public uint Unk_138;

    [FieldOffset(0x13C)]
    public uint Unk_13C;

    [FieldOffset(0x144)]
    public uint Unk_144;
}
