using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>GXBS::GXTexture2D</summary>
[GameClass("GXBS::GXTexture2D", Vtable = 0x3D1D528, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct GXTexture2D
{
    [FieldOffset(0x0)]
    public GXNonAtomicReferenceCountObject Base;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x58)]
    public uint Unk_58;

    [FieldOffset(0x60)]
    public ulong Unk_60;
}
