using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>hkReferencedObject. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("hkReferencedObject", Vtable = 0x29E3978)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x6B)]
public unsafe struct hkReferencedObject
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x63)]
    public ulong Unk_63;
}
