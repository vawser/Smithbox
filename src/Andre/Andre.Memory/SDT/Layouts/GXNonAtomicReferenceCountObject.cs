using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXBS::GXNonAtomicReferenceCountObject. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXNonAtomicReferenceCountObject", Vtable = 0x29A97A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct GXNonAtomicReferenceCountObject
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
