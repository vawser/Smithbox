using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>DLUT::DLNonCopyable. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLUT::DLNonCopyable", Vtable = 0x12EAC98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct DLNonCopyable
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;
}
