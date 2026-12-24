using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXBS::GXAtomicReferenceCountObject</summary>
[GameClass("GXBS::GXAtomicReferenceCountObject", Vtable = 0x2C94B70, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct GXAtomicReferenceCountObject
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
