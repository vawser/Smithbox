using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>GXBS::GXTextureCube</summary>
[GameClass("GXBS::GXTextureCube", Vtable = 0x3D48D78, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct GXTextureCube
{
    [FieldOffset(0x0)]
    public GXNonAtomicReferenceCountObject Base;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x58)]
    public uint Unk_58;
}
