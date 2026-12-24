using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>hkReferencedObject. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("hkReferencedObject", Vtable = 0x2BE3040)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x14)]
public unsafe struct hkReferencedObject
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public uint Unk_10;
}
