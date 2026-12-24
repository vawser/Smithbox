using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>DLUT::DLNonCopyable. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLUT::DLNonCopyable", Vtable = 0xCD4FF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct DLNonCopyable
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x4)]
    public uint Unk_4;
}
